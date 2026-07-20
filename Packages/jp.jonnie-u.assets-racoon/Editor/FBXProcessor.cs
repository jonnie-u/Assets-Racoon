using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    public static class FBXProcessor
    {
        /// <summary>
        /// 指定されたファイルをAsettsにコピーしVRChat向けの設定を行う
        /// </summary>
        /// <remarks>
        /// 上書き確認は呼び出し元（SetupWizard）で事前に行う想定のため、ここでは無条件にコピーする
        /// </remarks>
        /// <param name="fbxPath">FBXファイルのパス</param>
        /// <param name="avatarName">展開先のアバター名（Assets/<アバター名>/FBX・Materials に展開する）</param>
        /// <param name="extractedMaterialPaths">抽出に成功したマテリアルのAssetsパス一覧</param>
        /// <returns>Assets内に配置されたFBXのパス</returns>
        public static string Process(string fbxPath, string avatarName, out List<string> extractedMaterialPaths)
        {
            string destinationDirectory = AvatarPaths.GetFBXFolder(avatarName);
            string materialsDirectory = AvatarPaths.GetMaterialsFolder(avatarName);

            DirectoryUtility.CreateIfNotExists(destinationDirectory);
            DirectoryUtility.CreateIfNotExists(materialsDirectory);

            // 元のファイル名をそのまま使わず、アバター名＋拡張子にする
            // （元のファイル名にはOSによって使用できない文字が含まれている可能性があるため。
            //   SetupWizardの事前チェックと同じ規則で構築するため、両者のパスは一致する）
            string fileName = avatarName + Path.GetExtension(fbxPath);
            string destinationPath = PathUtility.NormalizePath(Path.Combine(destinationDirectory, fileName));

            File.Copy(fbxPath, destinationPath, true);

            AssetDatabase.Refresh();
            ConfigureFBXImporter(destinationPath);
            extractedMaterialPaths = ExtractMaterials(destinationPath, materialsDirectory);
            Debug.Log("FBXとマテリアルの処理が完了しました。");

            return destinationPath;
        }

        private static void ConfigureFBXImporter(string assetPath)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer != null)
            {
                // カメラをインポートしない
                importer.importCameras = false;
                // ライトをインポートしない
                importer.importLights = false;
                // メッシュの読み取りを許可する
                importer.isReadable = true;
                // Animation TypeをHumanoidにする
                importer.animationType = ModelImporterAnimationType.Human;
                // Blend Shape NormalをNoneにする
                importer.importBlendShapeNormals = ModelImporterNormals.None;

                importer.SaveAndReimport();
                Debug.Log($"FBXのインポート設定を変更しました: {assetPath}");
            }
            else
            {
                Debug.LogError($"ModelImporterが取得できませんでした: {assetPath}");
            }
        }

        private static List<string> ExtractMaterials(string assetPath, string destinationPath)
        {
            var extractedMaterialPaths = new List<string>();

            foreach (Object material in AssetDatabase.LoadAllAssetsAtPath(assetPath))
            {
                if (material is Material mat)
                {
                    string path = Path.Combine(destinationPath, mat.name) + ".mat";
                    path = AssetDatabase.GenerateUniqueAssetPath(path);
                    string result = AssetDatabase.ExtractAsset(material, path);

                    if (!string.IsNullOrEmpty(result))
                    {
                        Debug.LogError($"マテリアルの抽出に失敗しました: {result}");
                    }
                    else
                    {
                        extractedMaterialPaths.Add(path);
                    }
                }
            }

            if (extractedMaterialPaths.Count > 0)
            {
                AssetDatabase.WriteImportSettingsIfDirty(assetPath);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
            Debug.Log($"マテリアルの抽出が完了しました: {destinationPath}");

            return extractedMaterialPaths;
        }
    }
}
