using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    public static class MaterialProcessor
    {
        /// <summary>
        /// マテリアルにシェーダーを適用し、名前が一致するテクスチャを_MainTexに割り当てる
        /// </summary>
        /// <param name="materialAssetPaths">対象となるマテリアルのAssetsパス一覧</param>
        /// <param name="shader">適用するシェーダー（nullの場合はシェーダー変更をスキップ）</param>
        /// <param name="avatarName">テクスチャ探索の対象となるアバター名（このアバターのTexturesフォルダのみを探索する）</param>
        public static void Process(List<string> materialAssetPaths, Shader shader, string avatarName)
        {
            if (materialAssetPaths == null || materialAssetPaths.Count == 0)
            {
                return;
            }

            if (shader == null)
            {
                Debug.LogWarning(Constants.WarnShaderNotFound);
            }

            // テクスチャはパス（文字列）でマッチングし、一致したものだけロードする
            string texturesFolder = AvatarPaths.GetTexturesFolder(avatarName);
            List<string> texturePaths = AssetDatabase
                .FindAssets("t:Texture2D", new[] { texturesFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => !string.IsNullOrEmpty(path))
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

                string matchedPath = FindBestTextureMatch(mat.name, texturePaths);
                if (matchedPath == null)
                {
                    Debug.Log($"マテリアル「{mat.name}」に一致するテクスチャが見つかりませんでした。");
                }
                else if (mat.HasProperty(Constants.MainTexProperty))
                {
                    Texture2D matched = AssetDatabase.LoadAssetAtPath<Texture2D>(matchedPath);
                    if (matched != null)
                    {
                        mat.SetTexture(Constants.MainTexProperty, matched);
                    }
                }

                EditorUtility.SetDirty(mat);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("マテリアルへのシェーダー・テクスチャ割り当てが完了しました。");
        }

        private static string FindBestTextureMatch(string materialName, List<string> texturePaths)
        {
            // ① 大文字小文字を無視した完全一致
            string exact = texturePaths.FirstOrDefault(path => string.Equals(
                Path.GetFileNameWithoutExtension(path),
                materialName,
                System.StringComparison.OrdinalIgnoreCase));
            if (exact != null)
            {
                return exact;
            }

            // ② 双方向の部分一致（重なりが最長のものを優先）
            string best = null;
            int bestScore = 0;
            string matLower = materialName.ToLowerInvariant();

            foreach (string path in texturePaths)
            {
                string texLower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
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
                    best = path;
                }
            }

            return best;
        }
    }
}
