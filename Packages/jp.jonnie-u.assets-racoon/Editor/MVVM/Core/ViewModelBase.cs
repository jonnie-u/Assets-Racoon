using System;
using System.Runtime.CompilerServices;

namespace AssetsRacoon.Editor.MVVM.Core
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event Action<string> PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(propertyName);
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}