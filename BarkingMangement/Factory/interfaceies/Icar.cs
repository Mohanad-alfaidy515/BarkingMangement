using System;

namespace BarkingMangement.Factory.interfaceies
{
    public interface Icar
    {
        public string? CarName { get; set; }
        public int CarModel { get; set; }
        public string? CarColor { get; set; }
        public double MaxSpeed { get; set; }
    }
}
