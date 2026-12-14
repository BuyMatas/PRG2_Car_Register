using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal class MCViewModel : MainViewModel
    {
        public Vehicle AddMC(string entryRegistrationNumber, string entryManufacturer, string entryModel, string pickerType)
        {
            string RegistrationNumber = entryRegistrationNumber;
            string Model = entryModel;
            string Manufacturer = entryManufacturer;
            string VehicleType = pickerType;
            Vehicle MC = new Motorcycle(RegistrationNumber, Manufacturer, Model, VehicleType);
            return MC;
        }
    }
}
