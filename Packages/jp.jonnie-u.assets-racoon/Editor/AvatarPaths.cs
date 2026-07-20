using System.IO;

namespace AssetsRacoon.Editor
{
    /// <summary>
    /// アバター単位のフォルダ構成（Assets/<アバター名>/FBX|Materials|Textures）のパスを提供する
    /// </summary>
    public static class AvatarPaths
    {
        public static string GetAvatarRoot(string avatarName) => $"Assets/{avatarName}";
        public static string GetFBXFolder(string avatarName) => $"Assets/{avatarName}/FBX";
        public static string GetMaterialsFolder(string avatarName) => $"Assets/{avatarName}/Materials";
        public static string GetTexturesFolder(string avatarName) => $"Assets/{avatarName}/Textures";

        /// <summary>
        /// FBXファイル名からフォルダ名として安全なアバター名を作る。
        /// 使用不可能な文字は '_' に置換し、空になった場合は "Avatar" を返す。
        /// </summary>
        public static string SanitizeAvatarName(string rawName)
        {
            if (string.IsNullOrEmpty(rawName))
            {
                return "Avatar";
            }

            char[] invalid = Path.GetInvalidFileNameChars();
            var builder = new System.Text.StringBuilder(rawName.Length);
            foreach (char c in rawName)
            {
                builder.Append(System.Array.IndexOf(invalid, c) >= 0 ? '_' : c);
            }

            string sanitized = builder.ToString().Trim().TrimEnd('.');
            return string.IsNullOrEmpty(sanitized) ? "Avatar" : sanitized;
        }
    }
}
