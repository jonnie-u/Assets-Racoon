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
            if (IsSetupCompleted())
            {
                return;
            }

            EditorApplication.delayCall += SetupWizard.Open;
        }

        /// <summary>
        /// セットアップが完了しているかどうかを、Assets配下のフォルダ構成から判定する。
        /// EditorPrefsはマシン単位のローカル設定であり、クローン先の別マシンには引き継がれない。
        /// フォルダの有無で判定すれば、クローン先でも判定がリポジトリと一緒に移動する。
        /// </summary>
        private static bool IsSetupCompleted()
        {
            foreach (string sub in AssetDatabase.GetSubFolders("Assets"))
            {
                if (AssetDatabase.IsValidFolder(sub + "/FBX"))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
