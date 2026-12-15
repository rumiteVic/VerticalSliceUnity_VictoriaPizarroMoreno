// Copyright (c) 2026 FinottiGames. All rights reserved.
// FG Welcome Center - Unity Editor tools.
// Use is subject to the applicable Unity Asset Store EULA.
// Redistribution or resale is not permitted except as expressly allowed
// by the applicable license or with prior written permission from FinottiGames.

using UnityEditor;
using UnityEngine;

namespace FinottiGames.WelcomeCenter
{
    // Editor-only configuration. One asset per published product.
    public sealed class FGWelcomeConfig : ScriptableObject
    {
        [Header("Product")]
        public string productName = "New FinottiGames Package";
        [Min(0)] public int assetStoreId;
        public string productVersion = "1.0";
        public Texture2D coverImage;
        public const string PublisherName = "FinottiGames";

        [Header("Getting started")]
        [TextArea(3, 8)] public string gettingStarted =
            "Open the documentation and explore the included demo scenes. " +
            "Check the render pipeline requirements before adding assets to your own scene.";
        [Tooltip("Assign a local PDF, README or other documentation asset.")]
        public Object documentation;
        [Tooltip("Assign the product's root folder from the Project window.")]
        public DefaultAsset productFolder;
        public SceneAsset[] demoScenes = new SceneAsset[0];

        [Header("External links (only opened on click)")]
        [Tooltip("Full HTTPS Asset Store product URL. If empty, the product ID is used.")]
        public string storeUrl;
        [Tooltip("Optional full HTTPS reviews URL. If empty, #reviews is appended to the store URL.")]
        public string reviewsUrl;
        public string supportUrl;
        public string communityUrl;
        [TextArea(3, 8)] public string feedbackMessage =
            "After exploring the package, I'd love to hear your honest feedback. " +
            "Your review helps me improve the assets and future updates. " +
            "Already building something with these assets? I'd love to see your project too!";
        public bool showReviewButton = true;

        [Header("First import")]
        [Tooltip("Show once per product, per local project, only when practical resources are assigned.")]
        public bool showOnFirstImport = true;

        internal string StoreLink
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(storeUrl)) return storeUrl.Trim();
                return assetStoreId > 0 ? "https://assetstore.unity.com/packages/slug/" + assetStoreId : "";
            }
        }

        internal string ReviewLink
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(reviewsUrl)) return reviewsUrl.Trim();
                string link = StoreLink;
                if (string.IsNullOrEmpty(link)) return "";
                int hash = link.IndexOf('#');
                return (hash >= 0 ? link.Substring(0, hash) : link) + "#reviews";
            }
        }

        internal bool HasPracticalResources
        {
            get
            {
                if (documentation != null) return true;
                if (productFolder != null && AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(productFolder))) return true;
                if (demoScenes != null)
                    foreach (SceneAsset scene in demoScenes) if (scene != null) return true;
                return false;
            }
        }
    }
}
