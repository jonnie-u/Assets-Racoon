public static class PathUtility
{
    public static string NormalizePath(string path)
    {
        return path.Replace('\\', '/');
    }
}
