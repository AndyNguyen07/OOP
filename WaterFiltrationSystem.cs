using WaterFiltrationSystem;
namespace WaterFiltrationSystem.Models
{
public abstract class WaterFilter
    {
        protected double rentalPriceRate;
        protected double operatingTime;

        public virtual double CalculateRentalCost()
        {
            return rentalPriceRate * operatingTime;
        }

        public virtual void Input()
        {
            operatingTime = ValidInput("Enter operating time (h): ");
        }

        public double ValidInput(string message)
        {
            double result;
            Console.Write(message);
            while (!double.TryParse(Console.ReadLine(), out result) || result < 0)
            {
                Console.WriteLine("Invalid input. Please enter a non-negative number.");
                Console.Write(message);
            }
            return result;
        }

        public abstract double CalculateWaterVolume();
        public abstract double CalculateTotalCost();
    }
}
    
    