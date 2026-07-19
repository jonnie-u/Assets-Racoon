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

        var container = new GameObject(Constants.PhysBonesContainerName);
        Undo.RegisterCreatedObjectUndo(container, "Create PhysBones Container");
        container.transform.SetParent(avatarRoot.transform, false);

        foreach (Transform bone in roots)
        {
            string suffix = bone.name.Substring(Constants.PhysBoneRootPrefix.Length);
            string childName = string.IsNullOrEmpty(suffix) ? bone.name : suffix;

            var child = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(child, "Create PhysBone");
            child.transform.SetParent(container.transform, false);

            var physBone = Undo.AddComponent<VRCPhysBone>(child);
            physBone.rootTransform = bone;
        }

        Debug.Log($"PhysBoneの設定が完了しました: {roots.Count}件");
    }
}
#endif
