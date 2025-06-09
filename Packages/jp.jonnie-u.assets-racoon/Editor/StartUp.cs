using AssetsRacoon.Editor.MVVM.Views;
using UnityEditor;
using UnityEngine;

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
        if (!AssetDatabase.IsValidFolder(Constants.FBXFolder))
        {
            EditorApplication.delayCall += SetupWizardView.Open;
        }
    }
}
