using System;

namespace AssetsRacoon.Editor.MVVM.Core
{
    public interface ICommand
    {
        event Action CanExecuteChanged;
        bool CanExecute(object parameter);
        void Execute(object parameter);
    }
}