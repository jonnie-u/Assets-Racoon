using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class SetupWizard : EditorWindow
{
    private string selectedFBXPath = "";
    private string selectedTexturePath = "";

    private string[] shaderNames;
    private int selectedShaderIndex;

    [MenuItem("Tools/Setup Wizard")]
    public static void Open()
    {
        var window = GetWindow<SetupWizard>(Constants.ApplicationName);
        window.minSize = new Vector2(400, 340);
        window.position = new Rect(
            (Screen.currentResolution.width - 400) / 2,
            (Screen.currentResolution.height - 340) / 2,
            400,
            340
        );
    }

    private void OnEnable()
    {
        // プロジェクト内のシェーダーを列挙（内部用のHidden/シェーダーは除外）
        shaderNames = ShaderUtil.GetAllShaderInfo()
            .Select(info => info.name)
            .Where(name => !name.StartsWith("Hidden/"))
            .Distinct()
            .OrderBy(name => name, System.StringComparer.Ordinal)
            .ToArray();

        if (shaderNames.Length == 0)
        {
            shaderNames = new[] { Constants.DefaultShaderName };
        }

        selectedShaderIndex = System.Array.IndexOf(shaderNames, Constants.DefaultShaderName);
        if (selectedShaderIndex < 0)
        {
            selectedShaderIndex = 0;
        }
    }

    private void OnGUI()
    {
        // タイトル（左揃え）
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 18,
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(10, 0, 10, 10), // 上下左右の余白
        };
        GUILayout.Label(Constants.Title, titleStyle);

        GUILayout.Space(12);

        // FBXファイル選択セクション
        DrawFileSelector("FBX", ref selectedFBXPath, "fbx");

        GUILayout.Space(10);

        // テクスチャフォルダ選択セクション
        DrawFolderSelector("Textures", ref selectedTexturePath);

        GUILayout.Space(10);

        // シェーダー選択セクション
        selectedShaderIndex = EditorGUILayout.Popup("Shader", selectedShaderIndex, shaderNames);

        GUILayout.Space(20);

        // ボタンエリア
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Clear", GUILayout.Height(26), GUILayout.Width(80)))
        {
            selectedFBXPath = "";
            selectedTexturePath = "";
        }

        GUILayout.FlexibleSpace();

        if (GUILayout.Button(Constants.ButtonCancel, GUILayout.Height(26), GUILayout.Width(80)))
        {
            Close();
        }

        if (GUILayout.Button(Constants.ButtonNext, GUILayout.Height(26), GUILayout.Width(80)))
        {
            if (string.IsNullOrEmpty(selectedFBXPath) || string.IsNullOrEmpty(selectedTexturePath))
            {
                EditorUtility.DisplayDialog(
                    Constants.ErrorTitle,
                    Constants.ErrorNoFBXPath,
                    Constants.OK
                );
            }
            else
            {
                // Process Textures
                TextureProcessor.Process(selectedTexturePath);

                try
                {
                    string fbxAssetPath = FBXProcessor.Process(selectedFBXPath, out List<string> materialPaths);

                    Shader shader = Shader.Find(shaderNames[selectedShaderIndex]);
                    MaterialProcessor.Process(materialPaths, shader);

                    // VRChat SDK導入時はAvatarSetupBridgeがHandlerを登録している
                    if (AvatarSetupHook.Handler != null)
                    {
                        AvatarSetupHook.Handler(fbxAssetPath);
                    }
                    else
                    {
                        Debug.LogWarning(Constants.WarnNoVRCSDK);
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogException(ex);
                }

                Close();
            }
        }
        GUILayout.EndHorizontal();
    }

    private void DrawFileSelector(string label, ref string path, string extension)
    {
        GUILayout.BeginHorizontal();

        GUIStyle labelStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleLeft,
            fixedWidth = 60, // ラベルの固定幅
            fixedHeight = 26,
        };

        // ラベル
        GUILayout.Label(label, labelStyle);

        // 「Choose」ボタン
        if (GUILayout.Button("Choose", GUILayout.Height(26), GUILayout.Width(80)))
        {
            string selectedPath = EditorUtility.OpenFilePanel(
                $"Select {label} File",
                "",
                extension
            );
            if (!string.IsNullOrEmpty(selectedPath))
            {
                path = selectedPath;
            }
        }

        // 選択されたパスの表示 (helpBox サイズ調整)
        GUIStyle helpBoxStyle = new GUIStyle(EditorStyles.helpBox)
        {
            fontSize = 12, // テキストサイズを調整
            alignment = TextAnchor.MiddleLeft,
        };
        GUILayout.Label(
            !string.IsNullOrEmpty(path) ? path : "No file selected",
            helpBoxStyle,
            GUILayout.Height(26), // 高さ調整
            GUILayout.ExpandWidth(true)
        // GUILayout.Width(180) // 幅を適宜調整
        );

        GUILayout.EndHorizontal();
    }

    private void DrawFolderSelector(string label, ref string path)
    {
        GUILayout.BeginHorizontal();

        GUIStyle labelStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleLeft,
            fixedWidth = 60, // ラベルの固定幅
            fixedHeight = 26,
        };

        // ラベル
        GUILayout.Label(label, labelStyle); // ラベルの幅を調整

        // 「Choose」ボタン
        if (GUILayout.Button("Choose", GUILayout.Height(26), GUILayout.Width(80)))
        {
            string selectedPath = EditorUtility.OpenFolderPanel($"Select {label} Folder", "", "");
            if (!string.IsNullOrEmpty(selectedPath))
            {
                path = selectedPath;
            }
        }

        // 選択されたフォルダのパスの表示 (helpBox サイズ調整)
        GUIStyle helpBoxStyle = new GUIStyle(EditorStyles.helpBox)
        {
            fontSize = 12, // テキストサイズを調整
            alignment = TextAnchor.MiddleLeft,
        };
        GUILayout.Label(
            !string.IsNullOrEmpty(path) ? path : "No folder selected",
            helpBoxStyle,
            GUILayout.Height(26), // 高さ調整
            GUILayout.ExpandWidth(true)
        // GUILayout.Width(180), // 幅を適宜調整
        );

        GUILayout.EndHorizontal();
    }
}
