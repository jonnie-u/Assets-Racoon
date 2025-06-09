using AssetsRacoon.Editor.MVVM.ViewModels;
using UnityEditor;
using UnityEngine;

namespace AssetsRacoon.Editor.MVVM.Views
{
    public class SetupWizardView : EditorWindow
    {
        private SetupWizardViewModel _viewModel;

        [MenuItem("Tools/Setup Wizard")]
        public static void Open()
        {
            var window = GetWindow<SetupWizardView>(Constants.ApplicationName);
            window.minSize = new Vector2(400, 300);
            window.position = new Rect(
                (Screen.currentResolution.width - 400) / 2,
                (Screen.currentResolution.height - 300) / 2,
                400,
                300
            );
        }

        private void OnEnable()
        {
            _viewModel = new SetupWizardViewModel();
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        private void OnDisable()
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            }
        }

        private void OnViewModelPropertyChanged(string propertyName)
        {
            Repaint();
        }

        private void OnGUI()
        {
            if (_viewModel == null)
                return;

            DrawTitle();
            GUILayout.Space(12);

            DrawFileSelector("FBX", _viewModel.FBXDisplayText, _viewModel.SelectFBXCommand);
            GUILayout.Space(10);

            DrawFolderSelector("Textures", _viewModel.TextureDisplayText, _viewModel.SelectTextureFolderCommand);
            GUILayout.Space(20);

            DrawButtons();
        }

        private void DrawTitle()
        {
            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(10, 0, 10, 10),
            };
            GUILayout.Label(Constants.Title, titleStyle);
        }

        private void DrawFileSelector(string label, string displayText, AssetsRacoon.Editor.MVVM.Core.RelayCommand command)
        {
            GUILayout.BeginHorizontal();

            GUIStyle labelStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                fixedWidth = 60,
                fixedHeight = 26,
            };

            GUILayout.Label(label, labelStyle);

            EditorGUI.BeginDisabledGroup(!command.CanExecute(null));
            if (GUILayout.Button("Choose", GUILayout.Height(26), GUILayout.Width(80)))
            {
                command.Execute(null);
            }
            EditorGUI.EndDisabledGroup();

            GUIStyle helpBoxStyle = new GUIStyle(EditorStyles.helpBox)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
            };
            GUILayout.Label(
                displayText,
                helpBoxStyle,
                GUILayout.Height(26),
                GUILayout.ExpandWidth(true)
            );

            GUILayout.EndHorizontal();
        }

        private void DrawFolderSelector(string label, string displayText, AssetsRacoon.Editor.MVVM.Core.RelayCommand command)
        {
            DrawFileSelector(label, displayText, command);
        }

        private void DrawButtons()
        {
            GUILayout.BeginHorizontal();

            EditorGUI.BeginDisabledGroup(!_viewModel.ClearCommand.CanExecute(null));
            if (GUILayout.Button("Clear", GUILayout.Height(26), GUILayout.Width(80)))
            {
                _viewModel.ClearCommand.Execute(null);
            }
            EditorGUI.EndDisabledGroup();

            GUILayout.FlexibleSpace();

            if (GUILayout.Button(Constants.ButtonCancel, GUILayout.Height(26), GUILayout.Width(80)))
            {
                Close();
            }

            EditorGUI.BeginDisabledGroup(!_viewModel.ProcessCommand.CanExecute(null));
            if (GUILayout.Button(Constants.ButtonNext, GUILayout.Height(26), GUILayout.Width(80)))
            {
                _viewModel.ProcessCommand.Execute(null);
                if (!_viewModel.IsProcessing)
                {
                    Close();
                }
            }
            EditorGUI.EndDisabledGroup();

            GUILayout.EndHorizontal();

            if (_viewModel.IsProcessing)
            {
                GUILayout.Space(10);
                EditorGUILayout.HelpBox("Processing assets...", MessageType.Info);
            }
        }
    }
}