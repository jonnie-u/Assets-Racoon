using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AssetsRacoon.Editor
{
    public static class TextureNameMatcher
    {
        /// <summary>マテリアル名に最も適合するテクスチャパスを返す（見つからなければnull）</summary>
        public static string FindBest(string materialName, IReadOnlyList<string> texturePaths)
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
