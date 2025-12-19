using BarkingMangement.Strategy.Interfaceies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkingMangement.Strategy.Models
{
    internal class SedanPricingStrategy : IpricingStrategy
    {
        public double ClaculatePrice(int Hour)
        {
            return Hour * 100;
        }
    }
}
