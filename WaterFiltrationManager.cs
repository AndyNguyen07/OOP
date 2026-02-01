using WaterFiltrationSystem.Models;
namespace WaterFiltrationSystem.Services
{
    public class WaterFiltrationManager
    {
        private List<WaterFilter> filters = new List<WaterFilter>();
        private double lakeVolume;

        public void InputFilters()
        {
            Console.Write("Enter number of filters (N): ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"---Filter {i + 1}---");
                Console.Write("Select type (1: Catalyst, 2: Centrifugal): ");
                int choice = int.Parse(Console.ReadLine());

                WaterFilter filter = (choice == 1) ? new CatalystFilter() : new CentrifugalFilter();
                filter.Input();
                filters.Add(filter);
            }
        }

        public void InputLakeVolume()
        {
            Console.Write("\nEnter total lake volume in m3: ");
            lakeVolume = double.Parse(Console.ReadLine());
        }

        private double CalculateTotalWater()
        {
            double total = 0;
            foreach (var f in filters)
            {
                total += f.CalculateWaterVolume();
            }
            return total;
        }

        private double CalculateTotalCost()
        {
            double total = 0;
            foreach (var f in filters)
            {
                total += f.CalculateTotalCost();
            }
            return total;
        }

        public void DisplayResults()
        {
            double totalWater = CalculateTotalWater();
            double totalCost = CalculateTotalCost();

            Console.WriteLine($"Total Water Filtered: {totalWater:N2} m3");
            Console.WriteLine($"Total Operating Cost: {totalCost:N0} VND");

            bool isSuccess = totalWater >= lakeVolume;
            Console.WriteLine($"{(isSuccess ? "Success" : "Failed")}");
        }
    }
}