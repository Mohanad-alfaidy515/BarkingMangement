using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkingMangement.Strategy.Interfaceies
{
    public interface IpricingStrategy
    {
        public double ClaculatePrice(int Hour);
    }
}
