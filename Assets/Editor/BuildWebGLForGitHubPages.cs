using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildWebGLForGitHubPages
{
    private const string MainFontPath = "Assets/UI/Fonts/SegoeUI_Turkish_SDF.asset";
    private const string SymbolFontPath = "Assets/UI/Fonts/SegoeUI_Symbol_SDF.asset";
    private const string OutputDir = "docs";

    public static string PrepareFontsAndSettings()
    {
        BakeStaticWebFont(MainFontPath, BuildTurkishCharset());
        BakeStaticWebFont(SymbolFontPath, "★☆✓✕• ");

        // Ensure SampleScene is in Build Settings
        const string scenePath = "Assets/Scenes/SampleScene.unity";
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        // GitHub Pages compatible WebGL settings
        PlayerSettings.companyName = "CanEmence";
        PlayerSettings.productName = "Can Emence 3D CV";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
        PlayerSettings.WebGL.emscriptenArgs = "";
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.runInBackground = true;

        AssetDatabase.SaveAssets();
        return "Static Turkish/Symbol WebGL fonts baked and GitHub Pages WebGL settings applied!";
    }

    public static string BuildToDocs()
    {
        PrepareFontsAndSettings();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            if (!switched)
                return "Error: Failed to switch build target to WebGL.";
        }

        // Preserve custom full-screen index.html and vercel.json across rebuilds
        string savedIndexHtml = File.Exists(Path.Combine(OutputDir, "index.html"))
            ? File.ReadAllText(Path.Combine(OutputDir, "index.html"))
            : null;
        string savedVercelJson = File.Exists(Path.Combine(OutputDir, "vercel.json"))
            ? File.ReadAllText(Path.Combine(OutputDir, "vercel.json"))
            : null;

        if (Directory.Exists(OutputDir))
            Directory.Delete(OutputDir, true);
        Directory.CreateDirectory(OutputDir);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = OutputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            return $"Error: WebGL build failed ({report.summary.result}), errors={report.summary.totalErrors}";

        // Restore full-screen index.html and vercel.json + keep .nojekyll
        if (!string.IsNullOrEmpty(savedIndexHtml))
            File.WriteAllText(Path.Combine(OutputDir, "index.html"), savedIndexHtml);
        if (!string.IsNullOrEmpty(savedVercelJson))
            File.WriteAllText(Path.Combine(OutputDir, "vercel.json"), savedVercelJson);
        File.WriteAllText(Path.Combine(OutputDir, ".nojekyll"), "");

        double mb = report.summary.totalSize / (1024.0 * 1024.0);
        return $"WebGL build succeeded! Output: {OutputDir}/ ({mb:F2} MB, {report.summary.totalTime.TotalSeconds:F1}s)";
    }

    private static string BuildTurkishCharset()
    {
        var sb = new StringBuilder();
        for (int c = 32; c <= 126; c++)
            sb.Append((char)c);
        sb.Append("ÇçĞğİıÖöŞşÜü•—–…°%₺©®™");
        return sb.ToString();
    }

    private static void BakeStaticWebFont(string assetPath, string chars)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (font == null) return;

        // Temporarily ensure DynamicOS so TryAddCharacters pulls every needed glyph into the baked atlas
        if (font.atlasPopulationMode == AtlasPopulationMode.Static)
            font.atlasPopulationMode = AtlasPopulationMode.DynamicOS;

        font.TryAddCharacters(chars, out _);
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(font);
    }
}
