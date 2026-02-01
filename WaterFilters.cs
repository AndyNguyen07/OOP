using WaterFiltrationSystem;
namespace WaterFiltrationSystem.Models
{
    public class CatalystFilter : WaterFilter
    {
        private double chemicalAmount;
        private double filterCapacity;
        public const int CHEMICAL_PRICE_UNIT = 10000;

        public CatalystFilter()
        {
            // Preset value as per requirements
            this.rentalPriceRate = 80000;
        }

        public override void Input()
        {
            base.Input();
            chemicalAmount = ValidInput("Enter chemical amount (g): ");
            filterCapacity = ValidInput("Enter filter capacity (m3/h): ");
        }

        public override double CalculateWaterVolume()
        {
            double actualCapacity;
            if (operatingTime < 10)
            {
                actualCapacity = filterCapacity * (chemicalAmount / 100.0);
            }
            else
            {
                actualCapacity = (filterCapacity * (chemicalAmount / 100.0)) / (operatingTime / 10.0);
            }
            return actualCapacity * operatingTime;
        }

        public override double CalculateTotalCost()
        {
            return CalculateRentalCost() + (chemicalAmount * CHEMICAL_PRICE_UNIT);
        }
    }

    public class CentrifugalFilter : WaterFilter
    {
        private double fuelConsumption;
        private const int FIXED_CAPACITY = 50;
        private const int FUEL_PRICE_UNIT = 20000;

        public CentrifugalFilter()
        {
            this.rentalPriceRate = 50000;
        }

        public override void Input()
        {
            base.Input();
            fuelConsumption = ValidInput("Enter fuel consumption (liters): ");
        }

        public override double CalculateWaterVolume()
        {
            return operatingTime * FIXED_CAPACITY;
        }

        public override double CalculateTotalCost()
        {
            return CalculateRentalCost() + (fuelConsumption * FUEL_PRICE_UNIT);
        }
    }
}