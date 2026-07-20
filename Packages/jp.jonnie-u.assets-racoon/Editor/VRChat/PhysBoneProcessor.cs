#if VRC_SDK3A_AVATARS
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Dynamics.PhysBone.Components;

namespace AssetsRacoon.Editor.VRChat
{
    public static class PhysBoneProcessor
    {
        /// <summary>
        /// pb_root_ で始まるボーンを検出し、PhysBonesコンテナ配下にVRCPhysBoneを設定する
        /// </summary>
        /// <param name="avatarRoot">アバターのルートGameObject</param>
        public static void Process(GameObject avatarRoot)
        {
            List<Transform> roots = avatarRoot
                .GetComponentsInChildren<Transform>(true)
                .Where(t => t.name.StartsWith(Constants.PhysBoneRootPrefix, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (roots.Count == 0)
            {
                Debug.Log(Constants.InfoNoPhysBoneRoots);
                return;
            }

            // 再実行時に重複しないよう、既存のPhysBonesコンテナがあれば再利用する
            Transform containerTransform = avatarRoot.transform.Find(Constants.PhysBonesContainerName);
            GameObject container;
            if (containerTransform != null)
            {
                container = containerTransform.gameObject;
            }
            else
            {
                container = new GameObject(Constants.PhysBonesContainerName);
                Undo.RegisterCreatedObjectUndo(container, "Create PhysBones Container");
                container.transform.SetParent(avatarRoot.transform, false);
            }

            // 再実行時に重複しないよう、既存のPhysBoneが参照しているTransformを収集する
            var existingRoots = new HashSet<Transform>(
                container.GetComponentsInChildren<VRCPhysBone>(true)
                    .Where(pb => pb.rootTransform != null)
                    .Select(pb => pb.rootTransform));

            int createdCount = 0;
            foreach (Transform bone in roots)
            {
                if (existingRoots.Contains(bone))
                {
                    continue; // このボーンには既にPhysBoneが設定済み（冪等性の確保）
                }

                string suffix = bone.name.Substring(Constants.PhysBoneRootPrefix.Length);
                string baseName = string.IsNullOrEmpty(suffix) ? bone.name : suffix;
                string childName = GameObjectUtility.GetUniqueNameForSibling(container.transform, baseName);

                var child = new GameObject(childName);
                Undo.RegisterCreatedObjectUndo(child, "Create PhysBone");
                child.transform.SetParent(container.transform, false);

                var physBone = Undo.AddComponent<VRCPhysBone>(child);
                physBone.rootTransform = bone;

                existingRoots.Add(bone);
                createdCount++;
            }

            Debug.Log($"PhysBoneの設定が完了しました: {createdCount}件");
        }
    }
}
#endif
