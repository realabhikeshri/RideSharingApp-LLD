using RideSharingApp_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Repositories
{
    public interface IUserRepository
    {
        void AddUser(User user);
        IEnumerable<Driver> GetAvailableDrivers();
    }
}
