using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Models
{
    public class Driver : User
    {
        public Location CurrentLocation { get; set; }
        public bool IsAvailable { get; set; }

        public Driver(string id, string name, Location location)
            : base(id, name)
        {
            CurrentLocation = location;
            IsAvailable = true;
        }
    }
}
