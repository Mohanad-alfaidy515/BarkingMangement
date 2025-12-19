using BarkingMangement.Factory.interfaceies;
using System;

namespace BarkingMangement.Factory.Models
{
    internal class Truck : Icar
    {
        public string? CarName { get; set; }
        public int CarModel { get; set; }
        public string? CarColor { get; set; }
        public double MaxSpeed { get; set; }

        public Truck(string? carName, int carModel, string? carColor, double maxSpeed)
        {
            CarName = carName;
            CarModel = carModel;
            CarColor = carColor;
            MaxSpeed = maxSpeed;
        }

        public override string ToString()
        {
            return $"Truck Car => Name: {CarName}, Model: {CarModel}, Color: {CarColor}, MaxSpeed: {MaxSpeed}";
        }
    }
}
