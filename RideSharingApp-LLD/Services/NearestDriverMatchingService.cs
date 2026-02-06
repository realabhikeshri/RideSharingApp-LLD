using RideSharingApp_LLD.Models;
using RideSharingApp_LLD.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Services
{
    public class NearestDriverMatchingService : IDriverMatchingService
    {
        public Driver FindDriver(Location source, IEnumerable<Driver> drivers)
        {
            return drivers
                .OrderBy(d => DistanceCalculator.Calculate(source, d.CurrentLocation))
                .FirstOrDefault();
        }
    }
}
