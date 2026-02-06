using RideSharingApp_LLD.Models;
using RideSharingApp_LLD.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Services
{
    public class RideService : IRideService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRideRepository _rideRepository;
        private readonly IDriverMatchingService _driverMatchingService;

        public RideService(
            IUserRepository userRepository,
            IRideRepository rideRepository,
            IDriverMatchingService driverMatchingService)
        {
            _userRepository = userRepository;
            _rideRepository = rideRepository;
            _driverMatchingService = driverMatchingService;
        }

        public Ride RequestRide(Rider rider, Location source, Location destination)
        {
            var ride = new Ride(rider, source, destination);

            var driver = _driverMatchingService.FindDriver(
                source,
                _userRepository.GetAvailableDrivers()
            );

            if (driver == null)
                throw new System.Exception("No drivers available");

            driver.IsAvailable = false;
            ride.Driver = driver;
            ride.Status = RideStatus.Accepted;

            _rideRepository.SaveRide(ride);
            return ride;
        }
    }
}
