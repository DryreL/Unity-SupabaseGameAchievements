using System;
using UnityEditor;

namespace DryreLHub.SupabaseGameAchievements.Editor
{
    /// <summary>
    /// SVG icons under a <c>Resources/Achievements</c> folder are imported as textured sprites, so <c>Resources.Load&lt;Sprite&gt;</c>,
    /// the toast and the dashboard previews treat them like a PNG. The importer's default (a vector sprite) needs its own material
    /// in uGUI. Only the first import is touched: settings chosen later in the Inspector stay.
    /// </summary>
    /// <remarks>The importer is reached by name: it is built into Unity 6 and a separate package (com.unity.vectorgraphics) before.</remarks>
    internal sealed class AchievementSvgIconImport : AssetPostprocessor
    {
        private const int TextureSize = 256;

        private void OnPreprocessAsset()
        {
            if (!IsIconPath(assetPath) || !assetImporter.importSettingsMissing) return;
            var importer = assetImporter.GetType();
            var svgType = importer.GetProperty("SvgType");
            if (importer.Name != "SVGImporter" || svgType == null) return;

            svgType.SetValue(assetImporter, Enum.Parse(svgType.PropertyType, "TexturedSprite"));
            foreach (string size in new[] { "TextureSize", "TextureWidth", "TextureHeight" })
                importer.GetProperty(size)?.SetValue(assetImporter, TextureSize);
        }

        internal static bool IsIconPath(string path) =>
            path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase) && path.IndexOf("/Resources/Achievements/", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
