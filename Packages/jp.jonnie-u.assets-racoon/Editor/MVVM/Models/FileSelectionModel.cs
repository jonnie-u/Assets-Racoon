using System.IO;
using UnityEditor;

namespace AssetsRacoon.Editor.MVVM.Models
{
    public class FileSelectionModel
    {
        public string SelectFBXFile(string initialDirectory = "")
        {
            return EditorUtility.OpenFilePanel("Select FBX File", initialDirectory, "fbx");
        }

        public string SelectTextureFolder(string initialDirectory = "")
        {
            return EditorUtility.OpenFolderPanel("Select Texture Folder", initialDirectory, "");
        }

        public bool IsValidFBXPath(string path)
        {
            return !string.IsNullOrEmpty(path) && 
                   File.Exists(path) && 
                   Path.GetExtension(path).ToLower() == ".fbx";
        }

        public bool IsValidTextureFolderPath(string path)
        {
            return !string.IsNullOrEmpty(path) && Directory.Exists(path);
        }
    }
}