using RideSharingApp_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Services
{
    public interface IRideService
    {
        Ride RequestRide(Rider rider, Location source, Location destination);
    }
}
