using System;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    /// <summary>
    /// VRChat SDK依存の処理を疎結合に呼び出すためのフック。
    /// SDKが導入されている場合、AssetsRacoon.Editor.VRChat側のAvatarSetupBridgeが
    /// エディタ起動時にHandlerを登録する。未導入の場合はnullのまま。
    /// </summary>
    public static class AvatarSetupHook
    {
        /// <summary>
        /// Assets内のFBXパスを受け取り、シーンに配置したアバターを返す処理
        /// </summary>
        public static Func<string, GameObject> Handler;
    }
}
