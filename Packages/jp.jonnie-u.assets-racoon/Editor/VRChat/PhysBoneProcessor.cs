#if VRC_SDK3A_AVATARS
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Dynamics.PhysBone.Components;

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

        int createdCount = 0;
        foreach (Transform bone in roots)
        {
            string suffix = bone.name.Substring(Constants.PhysBoneRootPrefix.Length);
            string childName = string.IsNullOrEmpty(suffix) ? bone.name : suffix;

            // 同名の設定が既にある場合はスキップ（冪等性の確保）
            if (container.transform.Find(childName) != null)
            {
                continue;
            }

            var child = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(child, "Create PhysBone");
            child.transform.SetParent(container.transform, false);

            var physBone = Undo.AddComponent<VRCPhysBone>(child);
            physBone.rootTransform = bone;
            createdCount++;
        }

        Debug.Log($"PhysBoneの設定が完了しました: {createdCount}件");
    }
}
#endif
