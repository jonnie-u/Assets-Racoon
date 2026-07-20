namespace AssetsRacoon.Editor
{
    public static class PathUtility
    {
        public static string NormalizePath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            return path.Replace('\\', '/');
        }
    }
}
