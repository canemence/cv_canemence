using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupParquetFloor
{
    private const string TexFolder = "Assets/Textures";
    private const string MatFolder = "Assets/Materials";
    private const string TexPath = TexFolder + "/WoodParquet_Albedo.png";
    private const string MatPath = MatFolder + "/Floor_Parquet.mat";

    public static string Run()
    {
        if (!Directory.Exists(TexFolder)) Directory.CreateDirectory(TexFolder);
        if (!Directory.Exists(MatFolder)) Directory.CreateDirectory(MatFolder);

        // 1024x1024 seamless warm oak staggered plank parquet texture
        const int size = 1024;
        const int rows = 8;        // 8 horizontal plank rows per tile
        const int cols = 2;        // 2 planks per row, staggered by 50%
        int rowH = size / rows;    // 128px per plank height
        int plankW = size / cols;  // 512px per plank length

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var pixels = new Color32[size * size];

        // Dark grey / anthracite wood parquet palette variations per plank
        Color[] plankTones =
        {
            new Color(0.28f, 0.29f, 0.31f),
            new Color(0.24f, 0.25f, 0.27f),
            new Color(0.32f, 0.33f, 0.35f),
            new Color(0.22f, 0.23f, 0.25f),
            new Color(0.26f, 0.27f, 0.29f),
            new Color(0.30f, 0.31f, 0.33f)
        };
        Color seamCol = new Color(0.10f, 0.11f, 0.13f);

        for (int y = 0; y < size; y++)
        {
            int row = y / rowH;
            int localY = y % rowH;
            int stagger = (row % 2 == 1) ? (plankW / 2) : ((row % 4 == 2) ? (plankW / 4) : 0);

            for (int x = 0; x < size; x++)
            {
                int sx = (x + stagger) % size;
                int col = sx / plankW;
                int localX = sx % plankW;

                // Deterministic hash per plank
                int hash = ((row * 37) ^ (col * 91) ^ 17) & 0x7fffffff;
                Color baseCol = plankTones[hash % plankTones.Length];

                // Subtle wood grain waves along the plank length (X)
                float gx = (localX + (hash % 251)) * 0.014f;
                float gy = (localY + ((hash / 7) % 131)) * 0.11f;
                float wave = Mathf.PerlinNoise(gx, gy * 0.35f);
                float fineGrain = Mathf.Sin(gy * 2.2f + wave * 5.5f) * 0.5f + 0.5f;
                float microNoise = Mathf.PerlinNoise(gx * 4.0f, gy * 1.4f);

                float shade = 0.86f + fineGrain * 0.14f + (microNoise - 0.5f) * 0.09f;

                // Subtle edge bevel shading near plank borders
                bool isSeamH = localY <= 2 || localY >= rowH - 2;
                bool isSeamV = localX <= 2 || localX >= plankW - 2;
                Color c;
                if (isSeamH || isSeamV)
                {
                    c = seamCol;
                }
                else
                {
                    float bevel = 1f;
                    if (localY <= 5 || localX <= 5) bevel = 1.05f;
                    else if (localY >= rowH - 5 || localX >= plankW - 5) bevel = 0.92f;
                    c = baseCol * (shade * bevel);
                }

                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        File.WriteAllBytes(TexPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(TexPath, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(TexPath) as TextureImporter;
        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.anisoLevel = 8;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
        }

        var loadedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath);
        var mat = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, MatPath);
        }

        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseMap", loadedTex);
        mat.SetTextureScale("_BaseMap", new Vector2(3.5f, 3.5f));
        mat.SetFloat("_Smoothness", 0.38f);
        mat.SetFloat("_Metallic", 0.0f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();

        var floor = GameObject.Find("Floor");
        if (floor != null)
        {
            var rend = floor.GetComponent<Renderer>();
            if (rend != null)
                rend.sharedMaterial = mat;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Oak parquet floor texture & material applied to Floor!";
    }
}
