using AssetsRacoon.Editor.MVVM.Core;
using AssetsRacoon.Editor.MVVM.Models;
using UnityEditor;

namespace AssetsRacoon.Editor.MVVM.ViewModels
{
    public class SetupWizardViewModel : ViewModelBase
    {
        private readonly FileSelectionModel _fileSelectionModel;
        private readonly AssetProcessingModel _assetProcessingModel;

        private string _selectedFBXPath = "";
        private string _selectedTexturePath = "";
        private bool _isProcessing = false;

        public string SelectedFBXPath
        {
            get => _selectedFBXPath;
            set
            {
                if (SetProperty(ref _selectedFBXPath, value))
                {
                    SelectFBXCommand.RaiseCanExecuteChanged();
                    ProcessCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string SelectedTexturePath
        {
            get => _selectedTexturePath;
            set
            {
                if (SetProperty(ref _selectedTexturePath, value))
                {
                    SelectTextureFolderCommand.RaiseCanExecuteChanged();
                    ProcessCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                if (SetProperty(ref _isProcessing, value))
                {
                    SelectFBXCommand.RaiseCanExecuteChanged();
                    SelectTextureFolderCommand.RaiseCanExecuteChanged();
                    ProcessCommand.RaiseCanExecuteChanged();
                    ClearCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string FBXDisplayText => string.IsNullOrEmpty(SelectedFBXPath) ? "No file selected" : SelectedFBXPath;
        public string TextureDisplayText => string.IsNullOrEmpty(SelectedTexturePath) ? "No folder selected" : SelectedTexturePath;

        public RelayCommand SelectFBXCommand { get; }
        public RelayCommand SelectTextureFolderCommand { get; }
        public RelayCommand ProcessCommand { get; }
        public RelayCommand ClearCommand { get; }

        public SetupWizardViewModel()
        {
            _fileSelectionModel = new FileSelectionModel();
            _assetProcessingModel = new AssetProcessingModel();

            SelectFBXCommand = new RelayCommand(SelectFBX, () => !IsProcessing);
            SelectTextureFolderCommand = new RelayCommand(SelectTextureFolder, () => !IsProcessing);
            ProcessCommand = new RelayCommand(Process, CanProcess);
            ClearCommand = new RelayCommand(Clear, () => !IsProcessing);
        }

        private void SelectFBX()
        {
            string selectedPath = _fileSelectionModel.SelectFBXFile();
            if (!string.IsNullOrEmpty(selectedPath))
            {
                SelectedFBXPath = selectedPath;
            }
        }

        private void SelectTextureFolder()
        {
            string selectedPath = _fileSelectionModel.SelectTextureFolder();
            if (!string.IsNullOrEmpty(selectedPath))
            {
                SelectedTexturePath = selectedPath;
            }
        }

        private bool CanProcess()
        {
            return !IsProcessing &&
                   _fileSelectionModel.IsValidFBXPath(SelectedFBXPath) &&
                   _fileSelectionModel.IsValidTextureFolderPath(SelectedTexturePath);
        }

        private void Process()
        {
            if (!CanProcess())
            {
                EditorUtility.DisplayDialog(
                    Constants.ErrorTitle,
                    Constants.ErrorInvalidFBXPath,
                    Constants.OK
                );
                return;
            }

            IsProcessing = true;

            try
            {
                var textureResult = _assetProcessingModel.ProcessTextures(SelectedTexturePath);
                if (!textureResult.Success)
                {
                    EditorUtility.DisplayDialog(Constants.ErrorTitle, textureResult.Message, Constants.OK);
                    return;
                }

                var fbxResult = _assetProcessingModel.ProcessFBX(SelectedFBXPath);
                if (!fbxResult.Success)
                {
                    EditorUtility.DisplayDialog(Constants.ErrorTitle, fbxResult.Message, Constants.OK);
                    return;
                }

                EditorUtility.DisplayDialog(
                    Constants.ApplicationName,
                    "Asset processing completed successfully!",
                    Constants.OK
                );
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private void Clear()
        {
            SelectedFBXPath = "";
            SelectedTexturePath = "";
        }
    }
}