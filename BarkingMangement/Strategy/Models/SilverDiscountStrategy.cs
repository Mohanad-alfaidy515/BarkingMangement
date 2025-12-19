using BarkingMangement.Strategy.Interfaceies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkingMangement.Strategy.Models
{
    internal class SilverDiscountStrategy : IparkingDiscountStrategy
    {
        public double ApplyDicount(double Price)
        {
            return Price * 0.04;
        }
    }
}
