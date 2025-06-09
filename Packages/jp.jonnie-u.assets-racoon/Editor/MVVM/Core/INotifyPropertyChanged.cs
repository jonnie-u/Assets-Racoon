using System;

namespace AssetsRacoon.Editor.MVVM.Core
{
    public interface INotifyPropertyChanged
    {
        event Action<string> PropertyChanged;
    }
}