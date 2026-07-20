using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    [InitializeOnLoad]
    public class Startup
    {
        static Startup()
        {
            if (Application.isBatchMode)
            {
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }
            // このプロジェクトで既にセットアップが完了していれば実行しない
            if (EditorPrefs.GetBool(SetupCompletedKey, false))
            {
                return;
            }

            EditorApplication.delayCall += SetupWizard.Open;
        }

        /// <summary>
        /// セットアップ完了フラグのEditorPrefsキー。
        /// EditorPrefsはマシン単位で共有されるため、プロジェクト固有のproductGUIDを含めることで
        /// 別プロジェクトを開いた際に誤って完了扱いにならないようにする。
        /// </summary>
        internal static string SetupCompletedKey =>
            $"AssetsRacoon.SetupCompleted.{PlayerSettings.productGUID}";
    }
}
