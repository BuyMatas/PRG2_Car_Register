using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal abstract class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private string _entryManufacturer;
        public string entryManufacturer 
        {
            get
            {
                return _entryManufacturer;
            }
            set
            {
                _entryManufacturer = value;
                OnPropertyChanged(nameof(entryManufacturer));
            }
        }


        private string _entryModel;
        public string entryModel 
        {
            get
            {
                return _entryModel;
            }
            set
            {
                _entryModel = value;
                OnPropertyChanged(nameof(entryModel));
            }
        }

        private string _entryRegistrationNumber;
        public string entryRegistrationNumber 
        {
            get
            {
                return _entryRegistrationNumber;
            }
            set
            {
                _entryRegistrationNumber = value;
                OnPropertyChanged(nameof(entryRegistrationNumber));
            }
        }

        private string _pickerType;
        public string pickerType 
        {
            get
            {
                return _pickerType;
            }
            set
            {
                _pickerType = value;
                OnPropertyChanged(nameof(pickerType));
            }
        }

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
