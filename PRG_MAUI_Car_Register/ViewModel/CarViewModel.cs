using System;
using System.Collections.Generic;
using System.Text;
using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal class CarViewModel : MainViewModel
    {
        public Vehicle AddCar(string entryRegistrationNumber, string entryManufacturer, string entryModel, string pickerType)
        {
            string RegistrationNumber = entryRegistrationNumber;
            string Model = entryModel;
            string Manufacturer = entryManufacturer;
            string VehicleType = pickerType;
            Vehicle car = new Car(RegistrationNumber, Manufacturer, Model, VehicleType);
            return car;
        }
        
    }
}
