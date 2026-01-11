using System;
using System.Collections.Generic;

namespace ToolVehicleTaxSystem
{
 
    abstract class ToolVehicle
    {

        public int VehicleID { get; set; }
        public string RegNo { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public decimal BasePrice { get; set; }
        public string VehicleType { get; set; }


        public static int TotalVehicles { get; private set; }
        public static int TotalTaxPayingVehicles { get; private set; }
        public static int TotalNonTaxPayingVehicles { get; private set; }
        public static decimal TotalTaxCollected { get; private set; }


        protected ToolVehicle(int vehicleID, string regNo, string model, string brand, decimal basePrice, string vehicleType)
        {
            VehicleID = vehicleID;
            RegNo = regNo;
            Model = model;
            Brand = brand;
            BasePrice = basePrice;
            VehicleType = vehicleType;

            TotalVehicles++;
        }


        public abstract void PayTax();


        public void PassWithoutPaying()
        {
            TotalNonTaxPayingVehicles++;
            Console.WriteLine($"{VehicleType} [{RegNo}] passed without paying tax.");
        }


        protected void UpdateTax(decimal amount)
        {
            TotalTaxCollected += amount;
            TotalTaxPayingVehicles++;
            Console.WriteLine($"{VehicleType} [{RegNo}] paid tax: ${amount}");
        }
    }


    class Car : ToolVehicle
    {
        public Car(int id, string regNo, string model, string brand, decimal price)
            : base(id, regNo, model, brand, price, "Car") { }

        public override void PayTax()
        {
            UpdateTax(2);
        }
    }


    class Bike : ToolVehicle
    {
        public Bike(int id, string regNo, string model, string brand, decimal price)
            : base(id, regNo, model, brand, price, "Bike") { }

        public override void PayTax()
        {
            UpdateTax(1);
        }
    }


    class HeavyVehicle : ToolVehicle
    {
        public HeavyVehicle(int id, string regNo, string model, string brand, decimal price)
            : base(id, regNo, model, brand, price, "Heavy Vehicle") { }

        public override void PayTax()
        {
            UpdateTax(4);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<ToolVehicle> vehicles = new List<ToolVehicle>();

            vehicles.Add(new Car(1, "CAR123", "Civic", "Honda", 20000));
            vehicles.Add(new Bike(2, "BIKE456", "R15", "Yamaha", 5000));
            vehicles.Add(new HeavyVehicle(3, "HV789", "Actros", "Mercedes", 80000));

            vehicles[0].PayTax();
            vehicles[1].PassWithoutPaying();
            vehicles[2].PayTax();

            int choice;
            do
            {
                Console.WriteLine("\n--- Tool Vehicle Tax Management System ---");
                Console.WriteLine("1. Total Vehicles");
                Console.WriteLine("2. Total Tax Paying Vehicles");
                Console.WriteLine("3. Total Non-Tax Paying Vehicles");
                Console.WriteLine("4. Total Tax Collected");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"Total Vehicles: {ToolVehicle.TotalVehicles}");
                        break;
                    case 2:
                        Console.WriteLine($"Tax Paying Vehicles: {ToolVehicle.TotalTaxPayingVehicles}");
                        break;
                    case 3:
                        Console.WriteLine($"Non-Tax Paying Vehicles: {ToolVehicle.TotalNonTaxPayingVehicles}");
                        break;
                    case 4:
                        Console.WriteLine($"Total Tax Collected: ${ToolVehicle.TotalTaxCollected}");
                        break;
                    case 5:
                        Console.WriteLine("Exiting system...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 5);
        }
    }
}
