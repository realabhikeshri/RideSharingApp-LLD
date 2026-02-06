using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Models
{
    public class Location
    {
        public double X { get; }
        public double Y { get; }

        public Location(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
