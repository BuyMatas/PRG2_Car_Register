using PRG_MAUI_Car_Register.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal class ICViewModel : MainViewModel
    {
        public ObservableCollection<Vehicle> Vehicles { get; set; } = new ObservableCollection<Vehicle>();
        public ICommand buttonRegister { get; set; }


        public ICViewModel() 
        {
            buttonRegister = new Command(() => AddVehicle());
        }

        public async Task AddVehicle()
        {
            try
            {
                if (pickerType == "Bil")
                {
                    CarViewModel CarVM = new CarViewModel();
                    Vehicle car = CarVM.AddCar(entryRegistrationNumber, entryManufacturer, entryModel, pickerType);
                    Vehicles.Add(car);
                }
                if (pickerType == "Lastbil")
                {
                    TruckViewModel TruckVM = new TruckViewModel();
                    Vehicle Truck = TruckVM.AddTruck(entryRegistrationNumber, entryManufacturer, entryModel, pickerType);
                    Vehicles.Add(Truck);
                }
                if (pickerType == "MC")
                {
                    MCViewModel MCVM = new MCViewModel();
                    Vehicle Motorcycle = MCVM.AddMC(entryRegistrationNumber, entryManufacturer, entryModel, pickerType);
                    Vehicles.Add(Motorcycle);
                }
            }
            catch (ArgumentException ex)
            {
                await Shell.Current.DisplayAlertAsync("Fel", ex.Message, "OK");
            }
        }
    }
}
