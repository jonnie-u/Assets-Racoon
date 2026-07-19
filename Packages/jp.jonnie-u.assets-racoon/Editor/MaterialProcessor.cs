using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class MaterialProcessor
{
    /// <summary>
    /// マテリアルにシェーダーを適用し、名前が一致するテクスチャを_MainTexに割り当てる
    /// </summary>
    /// <param name="materialAssetPaths">対象となるマテリアルのAssetsパス一覧</param>
    /// <param name="shader">適用するシェーダー（nullの場合はシェーダー変更をスキップ）</param>
    public static void Process(List<string> materialAssetPaths, Shader shader)
    {
        if (materialAssetPaths == null || materialAssetPaths.Count == 0)
        {
            return;
        }

        if (shader == null)
        {
            Debug.LogWarning(Constants.WarnShaderNotFound);
        }

        string texturesFolder = Constants.TexturesFolder.TrimEnd('/');
        string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { texturesFolder });
        List<Texture2D> textures = textureGuids
            .Select(guid => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(tex => tex != null)
            .ToList();

        foreach (string materialPath in materialAssetPaths)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (mat == null)
            {
                continue;
            }

            if (shader != null)
            {
                mat.shader = shader;
            }

            Texture2D matched = FindBestTextureMatch(mat.name, textures);
            if (matched == null)
            {
                Debug.Log($"マテリアル「{mat.name}」に一致するテクスチャが見つかりませんでした。");
            }
            else if (mat.HasProperty(Constants.MainTexProperty))
            {
                mat.SetTexture(Constants.MainTexProperty, matched);
            }

            EditorUtility.SetDirty(mat);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("マテリアルへのシェーダー・テクスチャ割り当てが完了しました。");
    }

    private static Texture2D FindBestTextureMatch(string materialName, List<Texture2D> textures)
    {
        // ① 大文字小文字を無視した完全一致
        Texture2D exact = textures.FirstOrDefault(
            t => string.Equals(t.name, materialName, System.StringComparison.OrdinalIgnoreCase));
        if (exact != null)
        {
            return exact;
        }

        // ② 双方向の部分一致（重なりが最長のものを優先）
        Texture2D best = null;
        int bestScore = 0;
        string matLower = materialName.ToLowerInvariant();

        foreach (Texture2D tex in textures)
        {
            string texLower = tex.name.ToLowerInvariant();
            int score = 0;

            if (texLower.Contains(matLower))
            {
                score = matLower.Length;
            }
            else if (matLower.Contains(texLower))
            {
                score = texLower.Length;
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = tex;
            }
        }

        return best;
    }
}
