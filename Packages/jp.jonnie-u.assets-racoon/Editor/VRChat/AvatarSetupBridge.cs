#if VRC_SDK3A_AVATARS
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor.VRChat
{
    /// <summary>
    /// VRChat SDK依存の処理をAvatarSetupHookに登録するブリッジ。
    /// このアセンブリはSDK導入時のみコンパイルされるため、
    /// 未導入環境ではHandlerが登録されず本体側でスキップされる。
    /// </summary>
    [InitializeOnLoad]
    public static class AvatarSetupBridge
    {
        static AvatarSetupBridge()
        {
            AvatarSetupHook.Handler = ProcessAvatar;
        }

        private static GameObject ProcessAvatar(string fbxAssetPath)
        {
            GameObject avatar = AvatarProcessor.Process(fbxAssetPath);
            if (avatar != null)
            {
                PhysBoneProcessor.Process(avatar);
            }

            return avatar;
        }
    }
}
#endif
