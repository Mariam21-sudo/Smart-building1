using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.Observer;

namespace Smart_Building.Simulator;

// بيولّد قراءات وهمية لعدّادات الكهربا كل كام ثانية وبيبعتها لـ SensorHub
// BackgroundService = خدمة شغالة في الخلفية طول ما البرنامج شغال
public class DeviceSimulator : BackgroundService
{
    // اسم نوع الجهاز زي ما هو مكتوب في SeedData
    private const string MeterTypeName = "Electricity Meter";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SensorHub _hub;
    private readonly Random _random = new();

    public DeviceSimulator(IServiceScopeFactory scopeFactory, SensorHub hub)
    {
        _scopeFactory = scopeFactory;
        _hub = hub;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // عدّادات الكهربا بس، وحالتها Active أو On
                var meters = await context.Devices
                    .Where(d => d.DeviceType.Name == MeterTypeName
                                && (d.Status == "Active" || d.Status == "On"))
                    .ToListAsync(stoppingToken);

                foreach (var meter in meters)
                {
                    var reading = new DeviceReading
                    {
                        DeviceId = meter.Id,
                        Ts = DateTime.UtcNow,
                        // قيمة عشوائية بين 0.5 و 12 كيلوواط ساعة
                        Value = Math.Round((decimal)(_random.NextDouble() * 11.5 + 0.5), 2),
                        Unit = "kWh"
                    };

                    context.DeviceReadings.Add(reading);
                    await context.SaveChangesAsync(stoppingToken);

                    // نبلّغ المشتركين (الداشبورد والتنبيهات)
                    _hub.Notify(reading);
                }
            }
            catch (OperationCanceledException)
            {
                // البرنامج بيتقفل: نخرج من اللوب بهدوء
                break;
            }
            catch (Exception ex)
            {
                // لو حصل خطأ تاني، منوقفش المحاكي، نطبعه ونكمّل
                Console.WriteLine("Simulator error: " + ex.Message);
            }

            try
            {
                // نستنى 10 ثواني قبل الدورة الجاية
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}