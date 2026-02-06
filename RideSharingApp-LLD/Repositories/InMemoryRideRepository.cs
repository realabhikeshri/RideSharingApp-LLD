using RideSharingApp_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Repositories
{
    public class InMemoryRideRepository : IRideRepository
    {
        private readonly List<Ride> _rides = new();

        public void SaveRide(Ride ride)
        {
            _rides.Add(ride);
        }
    }
}
