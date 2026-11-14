using System;
using System.Collections.Generic;
using System.Text;

namespace PRG_MAUI_Car_Register.Model
{
    public class Motorcycle : Vehicle
    {
        public Motorcycle(string RegistrationNumber, string Manufacturer, string Model, string VehicleType) 
            : base(VehicleType, RegistrationNumber, Model, Manufacturer)
        {
            RegistrationNumber = RegistrationNumber;
            Manufacturer = Manufacturer;
            Model = Model;
            VehicleType = VehicleType;
        }
    }
}
