using BarkingMangement.Factory.interfaceies;
using System;

namespace BarkingMangement.Factory.Models
{
    internal interface IcarFactory
    {
        Icar CreateCar(string? CarType, string? CarName, int CarModel, string? CarColor, double maxspeed);
    }
}
