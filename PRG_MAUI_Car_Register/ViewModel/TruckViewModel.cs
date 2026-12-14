using PRG_MAUI_Car_Register.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal class TruckViewModel : MainViewModel
    {
        public Vehicle AddTruck(string entryRegistrationNumber, string entryManufacturer, string entryModel, string pickerType)
        {
            string RegistrationNumber = entryRegistrationNumber;
            string Model = entryModel;
            string Manufacturer = entryManufacturer;
            string VehicleType = pickerType;
            Vehicle Truck = new Truck(RegistrationNumber, Manufacturer, Model, VehicleType);
            return Truck;
        }
    }
}
