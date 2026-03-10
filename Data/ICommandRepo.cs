using CommandsService.Models;

namespace CommandsService.Data;
public interface ICommandRepo
{
    bool SaveChanges();

    // Platform
    IEnumerable<Platform> GetAllPlatforms();
    bool IsPlatformExist(int platformId);
    bool IsExternalPlatformExist(int externalPlatformId);
    void CreatePlatform(Platform platform);

    // Command
    IEnumerable<Command> GetCommandsForPlatform(int platformId);
    Command? GetCommand(int platformId, int commandId);
    void CreateCommand(int platformId, Command command);
}