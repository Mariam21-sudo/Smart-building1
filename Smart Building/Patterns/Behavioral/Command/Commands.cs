using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.State;

namespace Smart_Building.Patterns.Behavioral.Command;

// أي أمر لازم يعرف يتنفذ ويتراجع عنه
public interface ICommand
{
    void Execute();
    void Undo();
}

// أمر: شغّل الجهاز
public class TurnOnCommand : ICommand
{
    private readonly Device _device;
    private string _previousStatus = string.Empty;

    public TurnOnCommand(Device device)
    {
        _device = device;
    }

    public void Execute()
    {
        // نحفظ الحالة القديمة عشان نقدر نرجعلها
        _previousStatus = _device.Status;
        IDeviceState current = StateLookup.FromStatus(_device.Status);
        _device.Status = current.On().Name;
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
    }
}

// أمر: اطفي الجهاز
public class TurnOffCommand : ICommand
{
    private readonly Device _device;
    private string _previousStatus = string.Empty;

    public TurnOffCommand(Device device)
    {
        _device = device;
    }

    public void Execute()
    {
        _previousStatus = _device.Status;
        IDeviceState current = StateLookup.FromStatus(_device.Status);
        _device.Status = current.Off().Name;
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
    }
}

// بيحوّل الكلمة المكتوبة في الداتابيز ("On" مثلًا) لحالة (State) جاهزة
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