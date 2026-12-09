using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.ChainOfResponsibility;
using Smart_Building.Patterns.Behavioral.Observer;

namespace Smart_Building.Services;

// بيستقبل القراءات من SensorHub (لأنه IObserver)،
// ولو القراءة غريبة بيعمل تنبيه ويحفظه في الداتابيز
public class AlertService : IObserver
{
    // أي قراءة kWh أكبر من الرقم ده نعتبرها استهلاك غريب
    private const decimal HighConsumptionThreshold = 5m;

    // بدل ما نمسك الداتابيز طول الوقت، بنطلب نسخة جديدة كل ما نحتاجها
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AlertHandler _handlerChain;

    public AlertService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;

        // بنبني السلسلة: المشرف الأول، وبعده المدير
        var supervisor = new SupervisorHandler();
        supervisor.SetNext(new ManagerHandler());
        _handlerChain = supervisor;
    }

    // SensorHub بينادي الميثود دي مع كل قراءة جديدة
    public void Update(DeviceReading reading)
    {
        if (reading.Unit != "kWh" || reading.Value <= HighConsumptionThreshold)
        {
            return;
        }

        string severity = reading.Value > HighConsumptionThreshold * 2 ? "High" : "Medium";

        var alert = new Alert
        {
            DeviceId = reading.DeviceId,
            Severity = severity,
            Message = "High consumption detected: " + reading.Value + " kWh",
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        // نعدّي التنبيه على السلسلة (مشرف ثم مدير) عشان نعرف مين يتعامل معاه
        string handledBy = _handlerChain.Handle(alert);
        Console.WriteLine(handledBy);

        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Alerts.Add(alert);
        context.SaveChanges();
    }

    // يرجّع التنبيهات المفتوحة
    public List<Alert> GetOpenAlerts()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        return context.Alerts
            .Where(a => a.Status == "Open")
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }
}