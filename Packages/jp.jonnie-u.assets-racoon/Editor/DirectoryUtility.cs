using System.IO;

namespace AssetsRacoon.Editor
{
    public static class DirectoryUtility
    {
        public static void CreateIfNotExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
