using BarkingMangement.Factory.interfaceies;
using System;

namespace BarkingMangement.Factory.Models
{
    internal class CarFactory : IcarFactory
    {
        public Icar CreateCar(string? CarType, string? CarName, int CarModel, string? CarColor, double maxspeed)
        {
            switch (CarType)
            {
                case "Sedan":
                    return new Sedan(CarName, CarModel, CarColor, maxspeed);
                case "SUV":
                    return new SUV(CarName, CarModel, CarColor, maxspeed);
                case "Truck":
                    return new Truck(CarName, CarModel, CarColor, maxspeed);
                default:
                    throw new ArgumentException("Invalid car type!");
            }
        }
    }
}
