using RideSharingApp_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Services
{
    public interface IDriverMatchingService
    {
        Driver FindDriver(Location source, IEnumerable<Driver> drivers);
    }
}
