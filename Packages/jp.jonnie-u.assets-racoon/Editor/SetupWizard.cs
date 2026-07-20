using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor
{
    public class SetupWizard : EditorWindow
    {
        [SerializeField] private string selectedFBXPath = "";
        [SerializeField] private string selectedTexturePath = "";
        [SerializeField] private string selectedShaderName = ""; // ドメインリロードをまたいで保持する

        private string[] shaderNames;        // OnEnableで再構築される（シリアライズしない）
        private int selectedShaderIndex;     // 実行時のインデックス（シリアライズしない）

        private GUIStyle titleStyle, labelStyle, helpBoxStyle;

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

            // シリアライズされたシェーダー名からインデックスを復元する（見つからなければデフォルトへフォールバック）
            string target = string.IsNullOrEmpty(selectedShaderName) ? Constants.DefaultShaderName : selectedShaderName;
            selectedShaderIndex = System.Array.IndexOf(shaderNames, target);
            if (selectedShaderIndex < 0)
            {
                selectedShaderIndex = System.Math.Max(0, System.Array.IndexOf(shaderNames, Constants.DefaultShaderName));
            }
            selectedShaderName = shaderNames[selectedShaderIndex];
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(10, 0, 10, 10), // 上下左右の余白
            };
            labelStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                fixedWidth = 60, // ラベルの固定幅
                fixedHeight = 26,
            };
            helpBoxStyle = new GUIStyle(EditorStyles.helpBox)
            {
                fontSize = 12, // テキストサイズを調整
                alignment = TextAnchor.MiddleLeft,
            };
        }

        private void OnGUI()
        {
            EnsureStyles();

            // タイトル（左揃え）
            GUILayout.Label(Constants.Title, titleStyle);

            GUILayout.Space(12);

            // FBXファイル選択セクション
            DrawSelector("FBX", ref selectedFBXPath, "No file selected",
                () => EditorUtility.OpenFilePanel("Select FBX File", "", "fbx"));

            GUILayout.Space(10);

            // テクスチャフォルダ選択セクション
            DrawSelector("Textures", ref selectedTexturePath, "No folder selected",
                () => EditorUtility.OpenFolderPanel("Select Textures Folder", "", ""));

            GUILayout.Space(10);

            // シェーダー選択セクション
            selectedShaderIndex = EditorGUILayout.Popup("Shader", selectedShaderIndex, shaderNames);
            selectedShaderName = shaderNames[selectedShaderIndex];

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

            bool runSetup = GUILayout.Button(Constants.ButtonNext, GUILayout.Height(26), GUILayout.Width(80));
            GUILayout.EndHorizontal();

            if (runSetup)
            {
                RunSetup();
            }
        }

        private void RunSetup()
        {
            if (string.IsNullOrEmpty(selectedFBXPath) || string.IsNullOrEmpty(selectedTexturePath))
            {
                EditorUtility.DisplayDialog(Constants.ErrorTitle, Constants.ErrorInvalidFBXPath, Constants.OK);
                return;
            }
            if (!File.Exists(selectedFBXPath) || !Directory.Exists(selectedTexturePath))
            {
                EditorUtility.DisplayDialog(Constants.ErrorTitle, Constants.ErrorPathNotFound, Constants.OK);
                return;
            }

            string avatarName = AvatarPaths.SanitizeAvatarName(Path.GetFileNameWithoutExtension(selectedFBXPath));

            // 書き込みを始める前に、上書き確認をユーザーに委ねる
            // （TextureProcessor等が実行された後だと、キャンセル時に中途半端な状態が残ってしまう）
            // コピー先のファイル名は元のファイル名をそのまま使わず、アバター名＋拡張子にする
            // （元のファイル名にはOSによって使用できない文字が含まれている可能性があるため）
            string fbxFileName = avatarName + Path.GetExtension(selectedFBXPath);
            string destinationPath = PathUtility.NormalizePath(
                Path.Combine(AvatarPaths.GetFBXFolder(avatarName), fbxFileName));
            if (File.Exists(destinationPath))
            {
                bool overwrite = EditorUtility.DisplayDialog(
                    Constants.ConfirmTitle,
                    string.Format(Constants.ConfirmOverwriteFBX, fbxFileName),
                    Constants.ButtonOverwrite,
                    Constants.DialogCancel);
                if (!overwrite)
                {
                    return; // 何もコピーせずに中断（ウィザードは開いたまま）
                }
            }

            int undoGroup = Undo.GetCurrentGroup();
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Assets Racoon Setup");
            try
            {
                TextureProcessor.Process(selectedTexturePath, avatarName);

                string fbxAssetPath = FBXProcessor.Process(selectedFBXPath, avatarName, out List<string> materialPaths);

                Shader shader = Shader.Find(selectedShaderName);
                MaterialProcessor.Process(materialPaths, shader, avatarName);

                // VRChat SDK導入時はAvatarSetupBridgeがHandlerを登録している
                if (AvatarSetupHook.Handler != null)
                {
                    AvatarSetupHook.Handler(fbxAssetPath);
                }
                else
                {
                    Debug.LogWarning(Constants.WarnNoVRCSDK);
                }

                Close();
            }
            catch (System.Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
        }

        private void DrawSelector(string label, ref string path, string placeholder, System.Func<string> picker)
        {
            GUILayout.BeginHorizontal();

            // ラベル
            GUILayout.Label(label, labelStyle);

            // 「Choose」ボタン
            if (GUILayout.Button("Choose", GUILayout.Height(26), GUILayout.Width(80)))
            {
                string selected = picker();
                if (!string.IsNullOrEmpty(selected)) path = selected;
            }

            // 選択されたパスの表示 (helpBox サイズ調整)
            GUILayout.Label(string.IsNullOrEmpty(path) ? placeholder : path,
                helpBoxStyle, GUILayout.Height(26), GUILayout.ExpandWidth(true));

            GUILayout.EndHorizontal();
        }
    }
}
