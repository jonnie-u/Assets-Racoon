using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor.MVVM.Models
{
    public class AssetProcessingModel
    {
        public ProcessingResult ProcessFBX(string sourcePath)
        {
            try
            {
                if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                {
                    return ProcessingResult.CreateFailure("Invalid FBX file path.");
                }

                string destinationDirectory = Constants.FBXFolder;
                string materialsDirectory = Constants.MaterialsFolder;

                CreateDirectoryIfNotExists(destinationDirectory);
                CreateDirectoryIfNotExists(materialsDirectory);

                string fileName = Path.GetFileName(sourcePath);
                string destinationPath = Path.Combine(destinationDirectory, fileName);

                if (File.Exists(destinationPath))
                {
                    Debug.LogWarning($"FBX file already exists: {destinationPath}");
                }

                File.Copy(sourcePath, destinationPath, true);
                AssetDatabase.Refresh();

                ConfigureFBXImporter(destinationPath);
                ExtractMaterials(destinationPath, materialsDirectory);

                return ProcessingResult.CreateSuccess(
                    "FBX processing completed successfully.",
                    new[] { destinationPath }
                );
            }
            catch (Exception ex)
            {
                Debug.LogError($"FBX processing failed: {ex.Message}");
                return ProcessingResult.CreateFailure($"FBX processing failed: {ex.Message}");
            }
        }

        public ProcessingResult ProcessTextures(string sourceFolderPath)
        {
            try
            {
                if (string.IsNullOrEmpty(sourceFolderPath) || !Directory.Exists(sourceFolderPath))
                {
                    return ProcessingResult.CreateFailure("Invalid texture folder path.");
                }

                string destinationDirectory = Constants.TexturesFolder;
                CreateDirectoryIfNotExists(destinationDirectory);

                var processedFiles = new System.Collections.Generic.List<string>();
                string[] files = Directory.GetFiles(sourceFolderPath, "*.*", SearchOption.AllDirectories);
                string[] allowedExtensions = { ".png", ".jpg", ".jpeg", ".tga", ".psd" };

                foreach (string file in files)
                {
                    string extension = Path.GetExtension(file).ToLower();
                    if (Array.Exists(allowedExtensions, ext => ext == extension))
                    {
                        string fileName = Path.GetFileName(file);
                        string destinationFile = Path.Combine(destinationDirectory, fileName).Replace("\\", "/");

                        File.Copy(file, destinationFile, overwrite: true);
                        processedFiles.Add(destinationFile);
                    }
                }

                AssetDatabase.Refresh();

                return ProcessingResult.CreateSuccess(
                    $"Texture processing completed. {processedFiles.Count} files processed.",
                    processedFiles.ToArray()
                );
            }
            catch (Exception ex)
            {
                Debug.LogError($"Texture processing failed: {ex.Message}");
                return ProcessingResult.CreateFailure($"Texture processing failed: {ex.Message}");
            }
        }

        private void CreateDirectoryIfNotExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private void ConfigureFBXImporter(string assetPath)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer != null)
            {
                importer.importCameras = false;
                importer.importLights = false;
                importer.isReadable = true;
                importer.animationType = ModelImporterAnimationType.Human;
                importer.importBlendShapeNormals = ModelImporterNormals.None;

                importer.SaveAndReimport();
                Debug.Log($"FBX import settings configured: {assetPath}");
            }
            else
            {
                throw new InvalidOperationException($"Could not get ModelImporter for: {assetPath}");
            }
        }

        private void ExtractMaterials(string assetPath, string destinationPath)
        {
            foreach (UnityEngine.Object material in AssetDatabase.LoadAllAssetsAtPath(assetPath))
            {
                if (material is Material mat)
                {
                    string path = Path.Combine(destinationPath, mat.name) + ".mat";
                    path = AssetDatabase.GenerateUniqueAssetPath(path);
                    string result = AssetDatabase.ExtractAsset(material, path);

                    if (!string.IsNullOrEmpty(result))
                    {
                        throw new InvalidOperationException($"Material extraction failed: {result}");
                    }
                }
            }

            AssetDatabase.Refresh();
            Debug.Log($"Material extraction completed: {destinationPath}");
        }
    }
}