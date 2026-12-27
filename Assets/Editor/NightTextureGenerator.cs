using System.IO;
using UnityEditor;
using UnityEngine;

public static class NightTextureGenerator
{
    [MenuItem("Tools/Generate Night Clearing Textures")]
    public static void GenerateAll()
    {
        string skyDir = "Assets/Textures/Skybox";
        string pbrDir = "Assets/Textures/PBR";
        Directory.CreateDirectory(skyDir);
        Directory.CreateDirectory(pbrDir);

        GenerateSkybox(skyDir);
        GeneratePBRTextures(pbrDir);

        AssetDatabase.Refresh();
        ConfigureImporters(skyDir, pbrDir);
        CreateAndAssignSkyboxMaterial(skyDir);

        Debug.Log("[NightTextureGenerator] Skybox and PBR textures generated successfully!");
    }

    private static void GenerateSkybox(string dir)
    {
        string[] faces = { "Front", "Back", "Left", "Right", "Up", "Down" };
        int size = 512;

        for (int f = 0; f < faces.Length; f++)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var rng = new System.Random(1000 + f * 73);
            bool isUp = faces[f] == "Up";
            bool isDown = faces[f] == "Down";

            Color horizon = new Color(0.04f, 0.07f, 0.16f, 1f);
            Color zenith = new Color(0.01f, 0.015f, 0.045f, 1f);
            Color nebulaCol = new Color(0.10f, 0.14f, 0.28f, 1f);

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    Color col;

                    if (isDown)
                    {
                        col = horizon * 0.6f;
                    }
                    else if (isUp)
                    {
                        float n = Mathf.PerlinNoise(u * 3.5f + 10f, v * 3.5f + 10f);
                        col = Color.Lerp(zenith, nebulaCol, Mathf.Pow(n, 3f) * 0.6f);
                    }
                    else
                    {
                        float grad = Mathf.Pow(v, 0.65f);
                        col = Color.Lerp(horizon, zenith, grad);
                        float n = Mathf.PerlinNoise(u * 4f + f * 5f, v * 4f);
                        col = Color.Lerp(col, nebulaCol, Mathf.Pow(n, 3.2f) * v * 0.5f);
                    }

                    tex.SetPixel(x, y, col);
                }
            }

            if (!isDown)
            {
                int starCount = isUp ? 420 : 240;
                for (int i = 0; i < starCount; i++)
                {
                    int sx = rng.Next(2, size - 2);
                    int sy = isUp ? rng.Next(2, size - 2) : rng.Next((int)(size * 0.25f), size - 2);
                    float brightness = (float)rng.NextDouble() * 0.7f + 0.3f;

                    Color tint = (i % 5 == 0) ? new Color(0.75f, 0.88f, 1f) :
                                 (i % 7 == 0) ? new Color(1f, 0.92f, 0.72f) : Color.white;
                    Color starCol = tint * brightness;
                    starCol.a = 1f;

                    tex.SetPixel(sx, sy, starCol);

                    if (brightness > 0.78f)
                    {
                        Color halo = starCol * 0.45f;
                        halo.a = 1f;
                        tex.SetPixel(sx + 1, sy, Color.Lerp(tex.GetPixel(sx + 1, sy), halo, 0.7f));
                        tex.SetPixel(sx - 1, sy, Color.Lerp(tex.GetPixel(sx - 1, sy), halo, 0.7f));
                        tex.SetPixel(sx, sy + 1, Color.Lerp(tex.GetPixel(sx, sy + 1), halo, 0.7f));
                        tex.SetPixel(sx, sy - 1, Color.Lerp(tex.GetPixel(sx, sy - 1), halo, 0.7f));
                    }
                }
            }

            tex.Apply();
            File.WriteAllBytes($"{dir}/Sky_{faces[f]}.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }

    private static void GeneratePBRTextures(string dir)
    {
        int size = 512;
        float[,] height = new float[size, size];

        for (int y = 0; y < size; y++)
        {
            float v = (float)y / size;
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float h = 0.5f;
                h += 0.22f * Mathf.Sin(u * Mathf.PI * 4f) * Mathf.Cos(v * Mathf.PI * 4f);
                h += 0.14f * Mathf.Sin((u + v) * Mathf.PI * 8f + 1.2f);
                h += 0.08f * Mathf.Cos((u - v * 2f) * Mathf.PI * 16f);
                h += 0.05f * Mathf.Sin(u * Mathf.PI * 32f) * Mathf.Sin(v * Mathf.PI * 32f);
                height[x, y] = Mathf.Clamp01(h);
            }
        }

        Texture2D albedo = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Texture2D normal = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Texture2D metSmooth = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Texture2D ao = new Texture2D(size, size, TextureFormat.RGBA32, false);

        Color darkMoss = new Color(0.08f, 0.14f, 0.16f, 1f);
        Color nightStone = new Color(0.20f, 0.26f, 0.34f, 1f);

        for (int y = 0; y < size; y++)
        {
            int ym = (y - 1 + size) % size;
            int yp = (y + 1) % size;

            for (int x = 0; x < size; x++)
            {
                int xm = (x - 1 + size) % size;
                int xp = (x + 1) % size;
                float h = height[x, y];

                // 1. Albedo
                albedo.SetPixel(x, y, Color.Lerp(darkMoss, nightStone, h));

                // 2. Normal Map
                float dx = (height[xp, y] - height[xm, y]) * 4.0f;
                float dy = (height[x, yp] - height[x, ym]) * 4.0f;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                normal.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));

                // 3. Metallic (R) + Smoothness (A)
                float metallic = h > 0.65f ? 0.25f : 0.05f;
                float smoothness = Mathf.Lerp(0.18f, 0.55f, h);
                metSmooth.SetPixel(x, y, new Color(metallic, metallic, metallic, smoothness));

                // 4. Ambient Occlusion
                float occ = Mathf.Lerp(0.45f, 1.0f, h);
                ao.SetPixel(x, y, new Color(occ, occ, occ, 1f));
            }
        }

        albedo.Apply();
        normal.Apply();
        metSmooth.Apply();
        ao.Apply();

        File.WriteAllBytes($"{dir}/NightStone_Albedo.png", albedo.EncodeToPNG());
        File.WriteAllBytes($"{dir}/NightStone_Normal.png", normal.EncodeToPNG());
        File.WriteAllBytes($"{dir}/NightStone_MetallicSmoothness.png", metSmooth.EncodeToPNG());
        File.WriteAllBytes($"{dir}/NightStone_AO.png", ao.EncodeToPNG());

        Object.DestroyImmediate(albedo);
        Object.DestroyImmediate(normal);
        Object.DestroyImmediate(metSmooth);
        Object.DestroyImmediate(ao);
    }

    private static void ConfigureImporters(string skyDir, string pbrDir)
    {
        string[] faces = { "Front", "Back", "Left", "Right", "Up", "Down" };
        foreach (string f in faces)
        {
            string path = $"{skyDir}/Sky_{f}.png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.mipmapEnabled = false;
                imp.filterMode = FilterMode.Bilinear;
                imp.SaveAndReimport();
            }
        }

        string[] pbrFiles = { "NightStone_Albedo.png", "NightStone_Normal.png", "NightStone_MetallicSmoothness.png", "NightStone_AO.png" };
        foreach (string file in pbrFiles)
        {
            string path = $"{pbrDir}/{file}";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = file.Contains("Normal") ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = true;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 4;
                imp.SaveAndReimport();
            }
        }
    }

    private static void CreateAndAssignSkyboxMaterial(string skyDir)
    {
        string matPath = "Assets/Materials/NightStarrySkybox.mat";
        Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (skyMat == null)
        {
            skyMat = new Material(Shader.Find("Skybox/6 Sided"));
            AssetDatabase.CreateAsset(skyMat, matPath);
        }

        skyMat.SetTexture("_FrontTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Front.png"));
        skyMat.SetTexture("_BackTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Back.png"));
        skyMat.SetTexture("_LeftTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Left.png"));
        skyMat.SetTexture("_RightTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Right.png"));
        skyMat.SetTexture("_UpTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Up.png"));
        skyMat.SetTexture("_DownTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{skyDir}/Sky_Down.png"));

        EditorUtility.SetDirty(skyMat);
        AssetDatabase.SaveAssets();

        RenderSettings.skybox = skyMat;
        DynamicGI.UpdateEnvironment();
    }
}