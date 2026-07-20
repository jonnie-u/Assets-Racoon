#if VRC_SDK3A_AVATARS
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDK3.Avatars.Components;
using VRC.SDKBase;

namespace AssetsRacoon.Editor.VRChat
{
    public static class AvatarProcessor
    {
        // VRC_AvatarDescriptor.Viseme enum順（sil, PP, FF, TH, DD, kk, CH, SS, nn, RR, aa, E, ih, oh, ou）
        private static readonly string[] VisemeOrder =
        {
            "sil", "pp", "ff", "th", "dd", "kk", "ch", "ss", "nn", "rr", "aa", "e", "ih", "oh", "ou"
        };

        /// <summary>
        /// FBXをシーンに配置しVRCAvatarDescriptorとLipSyncを設定する
        /// </summary>
        /// <param name="fbxAssetPath">Assets内のFBXパス</param>
        /// <returns>シーンに配置されたアバターのインスタンス</returns>
        public static GameObject Process(string fbxAssetPath)
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxAssetPath);
            if (prefabAsset == null)
            {
                Debug.LogError($"FBXアセットが読み込めませんでした: {fbxAssetPath}");
                return null;
            }

            GameObject instance =
                PrefabUtility.InstantiatePrefab(prefabAsset, SceneManager.GetActiveScene()) as GameObject;
            if (instance == null)
            {
                Debug.LogError("アバターのシーン配置に失敗しました。");
                return null;
            }

            instance.transform.position = Vector3.zero;
            Undo.RegisterCreatedObjectUndo(instance, "Instantiate Avatar");

            var descriptor = Undo.AddComponent<VRCAvatarDescriptor>(instance);
            descriptor.ViewPosition = CalculateViewPosition(instance);

            SetupVisemes(descriptor, instance);

            EditorSceneManager.MarkSceneDirty(instance.scene);
            Selection.activeGameObject = instance;

            Debug.Log("アバターのDescriptor設定が完了しました。");
            return instance;
        }

        private static Vector3 CalculateViewPosition(GameObject instance)
        {
            Animator animator = instance.GetComponent<Animator>();
            Vector3 worldViewPosition;

            if (animator != null && animator.isHuman)
            {
                Transform leftEye = animator.GetBoneTransform(HumanBodyBones.LeftEye);
                Transform rightEye = animator.GetBoneTransform(HumanBodyBones.RightEye);
                Transform head = animator.GetBoneTransform(HumanBodyBones.Head);

                if (leftEye != null && rightEye != null)
                {
                    worldViewPosition = (leftEye.position + rightEye.position) / 2f;
                }
                else if (head != null)
                {
                    worldViewPosition = head.position + Vector3.up * 0.06f;
                }
                else
                {
                    worldViewPosition = instance.transform.TransformPoint(new Vector3(0f, 1.6f, 0.2f));
                }
            }
            else
            {
                // 非Humanoidのフォールバック
                worldViewPosition = instance.transform.TransformPoint(new Vector3(0f, 1.6f, 0.2f));
            }

            worldViewPosition += instance.transform.forward * 0.05f;
            return instance.transform.InverseTransformPoint(worldViewPosition);
        }

        private static void SetupVisemes(VRCAvatarDescriptor descriptor, GameObject instance)
        {
            SkinnedMeshRenderer face = instance
                .GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .FirstOrDefault(HasVisemeBlendShape);

            if (face == null)
            {
                Debug.LogWarning(Constants.WarnNoVisemeBlendShapes);
                descriptor.lipSync = VRC_AvatarDescriptor.LipSyncStyle.Default;
                return;
            }

            descriptor.lipSync = VRC_AvatarDescriptor.LipSyncStyle.VisemeBlendShape;
            descriptor.VisemeSkinnedMesh = face;

            Mesh mesh = face.sharedMesh;
            var visemeBlendShapes = new string[15];
            for (int i = 0; i < VisemeOrder.Length; i++)
            {
                visemeBlendShapes[i] = FindBlendShapeName(mesh, VisemeOrder[i]);
            }

            descriptor.VisemeBlendShapes = visemeBlendShapes;
        }

        private static bool HasVisemeBlendShape(SkinnedMeshRenderer smr)
        {
            Mesh mesh = smr.sharedMesh;
            if (mesh == null)
            {
                return false;
            }

            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                if (mesh.GetBlendShapeName(i)
                    .StartsWith(Constants.VisemeBlendShapePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string FindBlendShapeName(Mesh mesh, string visemeSuffix)
        {
            if (mesh == null)
            {
                return "";
            }

            // ① "vrc.v_<suffix>" との完全一致（大文字小文字無視）
            string exactTarget = Constants.VisemeBlendShapePrefix + visemeSuffix;
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string name = mesh.GetBlendShapeName(i);
                if (string.Equals(name, exactTarget, StringComparison.OrdinalIgnoreCase))
                {
                    return name;
                }
            }

            // ② "v_<suffix>" で終わるものにフォールバック（Containsは使わない。"e"等の誤マッチを避けるため）
            string endsWithTarget = "v_" + visemeSuffix;
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string name = mesh.GetBlendShapeName(i);
                if (name.EndsWith(endsWithTarget, StringComparison.OrdinalIgnoreCase))
                {
                    return name;
                }
            }

            return "";
        }
    }
}
#endif
