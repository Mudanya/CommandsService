using CommandsService.Models;
using CommandsService.SyncDataServices.Grpc;

namespace CommandsService.Data;


public static class PrepDb
{
    public static void PrePopulation(IApplicationBuilder app)
    {
        using (var serviceScope = app.ApplicationServices.CreateScope())
        {
            var grpcCient = serviceScope.ServiceProvider.GetService<IPlatformDataClient>();
            var platforms = grpcCient.ReturnAllPlatforms();
            Console.WriteLine($"--> Platforms found on GRPC: {platforms.Any()}");
            SeedData(serviceScope.ServiceProvider.GetService<ICommandRepo>(), platforms);
        }
    }

    private static void SeedData(ICommandRepo repo, IEnumerable<Platform> platforms)
    {
        Console.WriteLine("--> Seeding new platforms...");
        foreach (var plat in platforms)
        {
            if (!repo.IsExternalPlatformExist(plat.ExternalId))
            {
                repo.CreatePlatform(plat);
            }
            repo.SaveChanges();
        }
    }
}