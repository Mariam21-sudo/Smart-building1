
using Smart_Building.Models;
using Smart_Building.Data;
using Smart_Building.Patterns.Behavioral.State;
using Microsoft.EntityFrameworkCore;

namespace Smart_Building.Patterns.Behavioral.Command;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class TurnOnCommand : ICommand
{
    private readonly Device _device;
    private readonly AppDbContext? _context;
    private string _previousStatus = string.Empty;

    public TurnOnCommand(Device device, AppDbContext? context = null)
    {
        _device = device;
        _context = context;
    }

    public void Execute()
    {
        _previousStatus = _device.Status;

        IDeviceState current =
            StateLookup.FromStatus(_device.Status);

        _device.Status = current.On().Name;

        SaveChanges();
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
        SaveChanges();
    }

    private void SaveChanges()
    {
        if (_context == null)
            return;

        if (_context.Entry(_device).State == EntityState.Detached)
            _context.Devices.Attach(_device);

        _context.SaveChanges();
    }
}

public class TurnOffCommand : ICommand
{
    private readonly Device _device;
    private readonly AppDbContext? _context;
    private string _previousStatus = string.Empty;

    public TurnOffCommand(Device device, AppDbContext? context = null)
    {
        _device = device;
        _context = context;
    }

    public void Execute()
    {
        _previousStatus = _device.Status;

        IDeviceState current =
            StateLookup.FromStatus(_device.Status);

        _device.Status = current.Off().Name;

        SaveChanges();
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
        SaveChanges();
    }

    private void SaveChanges()
    {
        if (_context == null)
            return;

        if (_context.Entry(_device).State == EntityState.Detached)
            _context.Devices.Attach(_device);

        _context.SaveChanges();
    }
}

internal static class StateLookup
{
    public static IDeviceState FromStatus(string status)
    {
        return status switch
        {
            "On" => new OnState(),
            "Fault" => new FaultState(),
            _ => new OffState()
        };
    }
}
