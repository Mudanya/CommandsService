using CommandsService.Models;

namespace CommandsService.Data;

public class CommandRepo(AppDbContext context) : ICommandRepo
{
    private readonly AppDbContext _context = context;

    public bool SaveChanges()
    {
        return _context.SaveChanges() >= 0;
    }

    // Platform
    public IEnumerable<Platform> GetAllPlatforms()
    {
        return [.. _context.Platforms];
    }

    public bool IsPlatformExist(int platformId)
    {
        return _context.Platforms.Any(p => p.Id == platformId);
    }

    public void CreatePlatform(Platform platform)
    {
        if (platform == null)
            throw new ArgumentNullException(nameof(platform));

        _context.Platforms.Add(platform);
    }

    // Command
    public IEnumerable<Command> GetCommandsForPlatform(int platformId)
    {
        return [.. _context.Commands.Where(c => c.PlatformId == platformId).OrderBy(c => c.Platform.Name)];
    }

    public Command? GetCommand(int platformId, int commandId)
    {
        return _context.Commands.FirstOrDefault(c => c.PlatformId == platformId && c.Id == commandId);
    }

    public void CreateCommand(int platformId, Command command)
    {
        if (command == null)
            throw new ArgumentNullException(nameof(command));

        command.PlatformId = platformId;
        _context.Commands.Add(command);
    }

    public bool IsExternalPlatformExist(int externalPlatformId)
    {
        return _context.Platforms.Any(p => p.ExternalId == externalPlatformId);
    }
}