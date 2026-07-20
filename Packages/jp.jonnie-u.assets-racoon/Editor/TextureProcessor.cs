using System.IO;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    public static class TextureProcessor
    {
        /// <summary>
        /// 指定されたフォルダ内のすべてのファイルをAssetsにコピーする
        /// </summary>
        /// <param name="folderPath">テクスチャのフォルダパス</param>
        /// <param name="avatarName">コピー先のアバター名（Assets/<アバター名>/Textures に展開する）</param>
        public static void Process(string folderPath, string avatarName)
        {
            string texturesFolder = AvatarPaths.GetTexturesFolder(avatarName);
            DirectoryUtility.CreateIfNotExists(texturesFolder);

            string sourceRoot = Path.GetFullPath(folderPath);
            string[] files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
            string[] allowedExtensions = { ".png", ".jpg", ".jpeg", ".tga", ".psd" };

            foreach (string file in files)
            {
                string extension = Path.GetExtension(file).ToLower();
                if (!System.Array.Exists(allowedExtensions, ext => ext == extension))
                    continue;

                string relative = Path.GetRelativePath(sourceRoot, Path.GetFullPath(file));
                string destinationFile = PathUtility.NormalizePath(
                    Path.Combine(texturesFolder, relative));

                try
                {
                    DirectoryUtility.CreateIfNotExists(Path.GetDirectoryName(destinationFile));
                    File.Copy(file, destinationFile, overwrite: true);
                }
                catch (IOException ex)
                {
                    Debug.LogError($"Failed to copy {relative}: {ex.Message}");
                }
            }

            AssetDatabase.Refresh();
        }
    }
}
