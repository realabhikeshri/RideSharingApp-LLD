using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Models
{
    public class Ride
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public Rider Rider { get; }
        public Driver Driver { get; set; }
        public Location Source { get; }
        public Location Destination { get; }
        public RideStatus Status { get; set; }

        public Ride(Rider rider, Location source, Location destination)
        {
            Rider = rider;
            Source = source;
            Destination = destination;
            Status = RideStatus.Requested;
        }
    }
}
