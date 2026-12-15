// Copyright (c) 2026 FinottiGames. All rights reserved.
// FG Welcome Center - Unity Editor tools.
// Use is subject to the applicable Unity Asset Store EULA.
// Redistribution or resale is not permitted except as expressly allowed
// by the applicable license or with prior written permission from FinottiGames.

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FinottiGames.WelcomeCenter
{
    internal static class FGWelcomeState
    {
        private static string Prefix => "FinottiGames.WelcomeCenter.v1." + Hash128.Compute(Application.dataPath).ToString() + ".";
        private static string ProductKey(FGWelcomeConfig c) => Prefix + "Seen." +
            (c.assetStoreId > 0 ? c.assetStoreId.ToString() : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(c)));

        internal static bool Disabled
        {
            get => EditorPrefs.GetBool(Prefix + "Disabled", false);
            set => EditorPrefs.SetBool(Prefix + "Disabled", value);
        }
        internal static bool Seen(FGWelcomeConfig c) => EditorPrefs.GetBool(ProductKey(c), false);
        internal static void MarkSeen(FGWelcomeConfig c) => EditorPrefs.SetBool(ProductKey(c), true);
        internal static void Reset(FGWelcomeConfig c) => EditorPrefs.DeleteKey(ProductKey(c));

        internal static FGWelcomeConfig[] FindConfigs()
        {
            return AssetDatabase.FindAssets("t:FGWelcomeConfig", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<FGWelcomeConfig>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(c => c != null)
                .OrderBy(c => c.productName, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        internal static bool IsHttps(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri uri) &&
                uri.Scheme == Uri.UriSchemeHttps && !string.IsNullOrEmpty(uri.Host) && string.IsNullOrEmpty(uri.UserInfo);
        }

        internal static bool IsStoreLink(string url)
        {
            return IsHttps(url) && Uri.TryCreate(url, UriKind.Absolute, out Uri uri) &&
                string.Equals(uri.Host, "assetstore.unity.com", StringComparison.OrdinalIgnoreCase) &&
                uri.AbsolutePath.StartsWith("/packages/", StringComparison.Ordinal);
        }
    }

    // Runs after Unity finishes asset imports. No network calls, and no UI in batch mode.
    internal sealed class FGWelcomeImport : AssetPostprocessor
    {
        private static bool scheduled;
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
            string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {
            if (Application.isBatchMode || AssetDatabase.IsAssetImportWorkerProcess()) return;
            if (didDomainReload || importedAssets.Any(IsConfigCandidate) || movedAssets.Any(IsConfigCandidate))
                Schedule();
        }

        private static bool IsConfigCandidate(string path) => path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase);

        private static void Schedule()
        {
            if (scheduled || FGWelcomeState.Disabled) return;
            scheduled = true;
            EditorApplication.update += CheckWhenReady;
        }

        private static void CheckWhenReady()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
            EditorApplication.update -= CheckWhenReady;
            scheduled = false;
            if (FGWelcomeState.Disabled || Application.isBatchMode) return;
            FGWelcomeConfig[] pending = FGWelcomeState.FindConfigs()
                .Where(c => c.showOnFirstImport && c.HasPracticalResources && !FGWelcomeState.Seen(c)).ToArray();
            if (pending.Length == 0) return;
            FGWelcomeWindow.ShowProducts(pending[0]);
            // A single welcome center offers all newly imported products via the selector.
            // Do not open a separate window for each product in the same import batch.
            foreach (FGWelcomeConfig config in pending) FGWelcomeState.MarkSeen(config);
        }
    }

    public sealed class FGWelcomeWindow : EditorWindow
    {
        [SerializeField] private FGWelcomeConfig selected;
        private FGWelcomeConfig[] configs;
        private Vector2 scroll;
        private GUIStyle headline, paragraph, footer;

        [MenuItem("Tools/FinottiGames/Welcome Center", priority = 100)]
        public static void Open() => ShowProducts(null);

        internal static void ShowProducts(FGWelcomeConfig config)
        {
            var window = GetWindow<FGWelcomeWindow>();
            window.titleContent = new GUIContent("FinottiGames");
            window.minSize = new Vector2(420, 400);
            window.Refresh(config);
            window.Show();
            window.Focus();
        }

        private void Refresh(FGWelcomeConfig preferred)
        {
            configs = FGWelcomeState.FindConfigs();
            if (preferred != null && configs.Contains(preferred)) selected = preferred;
            else if (selected == null || !configs.Contains(selected)) selected = configs.FirstOrDefault();
            scroll = Vector2.zero;
            Repaint();
        }

        private void OnProjectChange()
        {
            configs = null;
            Repaint();
        }

        private void OnGUI()
        {
            if (headline == null)
            {
                headline = new GUIStyle(EditorStyles.boldLabel) { fontSize = 21, wordWrap = true, richText = false };
                paragraph = new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = 12, richText = false };
                footer = new GUIStyle(EditorStyles.wordWrappedMiniLabel) { richText = false };
            }
            if (configs == null) Refresh(selected);

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("FINOTTIGAMES  /  GETTING STARTED", EditorStyles.miniBoldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(65))) Refresh(selected);
            }

            if (configs.Length == 0 || selected == null)
            {
                EditorGUILayout.HelpBox("No FinottiGames package configuration found. Import a supported package with its welcome configuration.", MessageType.Info);
                return;
            }

            using (var view = new EditorGUILayout.ScrollViewScope(scroll))
            {
                scroll = view.scrollPosition;
                using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
                {
                    GUILayout.Space(10);
                    if (configs.Length > 1)
                    {
                        string[] names = configs.Select(c => c.productName).ToArray();
                        int index = Mathf.Max(0, Array.IndexOf(configs, selected));
                        int next = EditorGUILayout.Popup("Installed packages", index, names);
                        if (next != index) { selected = configs[next]; scroll = Vector2.zero; }
                    }
                    DrawCover(selected.coverImage);
                    GUILayout.Space(8);
                    EditorGUILayout.LabelField(FGWelcomeConfig.PublisherName + "  /  WELCOME", EditorStyles.miniBoldLabel);
                    EditorGUILayout.LabelField(selected.productName, headline);
                    if (!string.IsNullOrWhiteSpace(selected.productVersion))
                        EditorGUILayout.LabelField("Version " + selected.productVersion, EditorStyles.miniLabel);
                    GUILayout.Space(8);
                    DrawGettingStarted(selected);
                    GUILayout.Space(8);
                    DrawFeedback(selected);
                    GUILayout.Space(8);
                }
            }

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                bool disabled = EditorGUILayout.ToggleLeft("Don't show welcome windows automatically in this project", FGWelcomeState.Disabled);
                if (disabled != FGWelcomeState.Disabled) FGWelcomeState.Disabled = disabled;
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label("Tools > FinottiGames > Welcome Center", footer);
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Close", GUILayout.Width(85), GUILayout.Height(24))) Close();
                }
            }
        }

        private static void DrawCover(Texture2D cover)
        {
            Rect rect = GUILayoutUtility.GetAspectRect(16f / 9f, GUILayout.ExpandWidth(true), GUILayout.MaxHeight(290));
            EditorGUI.DrawRect(rect, EditorGUIUtility.isProSkin ? new Color(.13f, .17f, .16f) : new Color(.80f, .86f, .83f));
            if (cover != null) GUI.DrawTexture(rect, cover, ScaleMode.ScaleToFit, true);
            else GUI.Label(rect, "FINOTTIGAMES", new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, fontSize = 20 });
        }

        private void DrawGettingStarted(FGWelcomeConfig c)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Getting started", EditorStyles.boldLabel);
                EditorGUILayout.LabelField(c.gettingStarted ?? "", paragraph);
                GUILayout.Space(5);
                if (c.documentation != null && GUILayout.Button("Open documentation", GUILayout.Height(30)))
                    AssetDatabase.OpenAsset(c.documentation);
                if (c.productFolder != null && AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(c.productFolder)) &&
                    GUILayout.Button("Locate package assets", GUILayout.Height(28)))
                {
                    Selection.activeObject = c.productFolder;
                    EditorGUIUtility.PingObject(c.productFolder);
                }
                if (c.demoScenes != null)
                {
                    foreach (SceneAsset scene in c.demoScenes)
                    {
                        if (scene == null) continue;
                        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                        {
                            if (GUILayout.Button("Open demo: " + scene.name, GUILayout.Height(26)))
                            {
                                string path = AssetDatabase.GetAssetPath(scene);
                                if (!string.IsNullOrEmpty(path) && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                                    EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                            }
                        }
                    }
                }
                if (FGWelcomeState.IsHttps(c.supportUrl)) ExternalButton("Contact & support", c.supportUrl);
            }
        }

        private void DrawFeedback(FGWelcomeConfig c)
        {
            bool review = c.showReviewButton && FGWelcomeState.IsStoreLink(c.ReviewLink);
            bool community = FGWelcomeState.IsHttps(c.communityUrl);
            if (!review && !community) return;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Your feedback matters", EditorStyles.boldLabel);
                EditorGUILayout.LabelField(c.feedbackMessage ?? "", paragraph);
                GUILayout.Space(5);
                if (review) ExternalButton("Leave an honest review (Asset Store)", c.ReviewLink);
                if (community) ExternalButton("Share your project / community", c.communityUrl);
                EditorGUILayout.LabelField("Optional. Links open in your browser when clicked.", footer);
            }
        }

        private static void ExternalButton(string label, string url)
        {
            if (FGWelcomeState.IsHttps(url) && GUILayout.Button(new GUIContent(label, url), GUILayout.Height(28)))
                Application.OpenURL(url);
        }
    }
}
