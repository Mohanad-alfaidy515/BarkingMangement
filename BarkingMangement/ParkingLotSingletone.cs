using BarkingMangement.Factory.interfaceies;
using BarkingMangement.Factory.Models;
using BarkingMangement.Strategy.Interfaceies;
using System;
using System.Collections.Generic;

namespace BarkingMangement
{
    public sealed class ParkingLotSingleton
    {
        private int TotalCapacity;
        private int OccSlot;
        private List<Icar> cars = new List<Icar>();

        private IpricingStrategy _ipricingStrategy;
        private IparkingDiscountStrategy _iparkingDiscountStrategy;

        private static readonly Lazy<ParkingLotSingleton> _Instance =
            new Lazy<ParkingLotSingleton>(() => new ParkingLotSingleton());

        private ParkingLotSingleton()
        {
            TotalCapacity = 50;
            OccSlot = 0;
        }

        public void SetPricingStrategy(IpricingStrategy ipricingStrategy)
        {
            _ipricingStrategy = ipricingStrategy;
        }

        public void SetDicount(IparkingDiscountStrategy iparkingDiscount)
        {
            _iparkingDiscountStrategy = iparkingDiscount;
        }

        public double CalculateFess(int Hour)
        {
            if (_ipricingStrategy == null)
                throw new Exception("No Price for this");

            return _ipricingStrategy.ClaculatePrice(Hour);
        }

        public double CalculateafterDiscount(double baseprice)
        {
            if (_iparkingDiscountStrategy == null)
                return baseprice;

            return _iparkingDiscountStrategy.ApplyDicount(baseprice);
        }

        public static ParkingLotSingleton GetInstance()
        {
            return _Instance.Value;
        }

        public void ParkCar(Icar car)
        {
            if (OccSlot < TotalCapacity)
            {
                cars.Add(car);
                OccSlot++;
                Console.WriteLine("Car Parked Successfully!");
            }
            else
            {
                Console.WriteLine("Parking Full!");
            }
        }

        public void RemoveCar()
        {
            if (OccSlot > 0)
            {
                Console.Write("Enter Name of car want to remove :");
                string name=Console.ReadLine(); 
                Console.Write("Enter Model of car to remove: ");
                int model = Convert.ToInt32(Console.ReadLine());

                Icar? carToRemove = cars.Find(c => c.CarModel == model&&c.CarName==name);
                if (carToRemove != null)
                {
                    cars.Remove(carToRemove);
                    OccSlot--;
                    Console.WriteLine("Car Removed Successfully!");
                }
                else
                {
                    Console.WriteLine("Car not found!");
                }
            }
            else
            {
                Console.WriteLine("Parking is empty, cannot remove.");
            }
        }

        public void Search(string name, int model)
        {
            Icar? found = cars.Find(c => c.CarName == name && c.CarModel == model);
            if (found != null)
                Console.WriteLine($"Yes, Car Found! {found}");
            else
                Console.WriteLine("Car not found!");
        }

        public string GetStatus()
        {
            if (OccSlot == 0)
                return "Empty";
            else if (OccSlot == TotalCapacity)
                return "Full";
            else
                return "Available";
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Occupied: {OccSlot} / Total Capacity: {TotalCapacity - OccSlot} | Status: {GetStatus()}");
        }
    }
}