using RideSharingApp_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();

        public void AddUser(User user)
        {
            _users.Add(user);
        }

        public IEnumerable<Driver> GetAvailableDrivers()
        {
            return _users.OfType<Driver>().Where(d => d.IsAvailable);
        }
    }
}
