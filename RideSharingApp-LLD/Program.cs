using RideSharingApp_LLD.Models;
using RideSharingApp_LLD.Repositories;
using RideSharingApp_LLD.Services;

class Program
{
    static void Main()
    {
        var userRepo = new InMemoryUserRepository();
        var rideRepo = new InMemoryRideRepository();
        var matchingService = new NearestDriverMatchingService();
        var rideService = new RideService(userRepo, rideRepo, matchingService);

        var driver1 = new Driver("D1", "Amit", new Location(1, 1));
        var driver2 = new Driver("D2", "Rohit", new Location(5, 5));

        userRepo.AddUser(driver1);
        userRepo.AddUser(driver2);

        var rider = new Rider("R1", "Abhishek");

        var ride = rideService.RequestRide(
            rider,
            new Location(0, 0),
            new Location(10, 10)
        );

        System.Console.WriteLine(
            $"Ride Assigned → Driver: {ride.Driver.Name}, Status: {ride.Status}"
        );
    }
}
