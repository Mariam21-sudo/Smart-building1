using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.Observer;

namespace Smart_Building.Simulator;

// بيولّد قراءات وهمية كل كام ثانية وبيبعتها لـ SensorHub
// BackgroundService = خدمة شغالة في الخلفية طول ما البرنامج شغال
public class DeviceSimulator : BackgroundService
{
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

                // بنجيب الأجهزة اللي شغالة (Status = "On")
                var devices = await context.Devices
                    .Where(d => d.Status == "On")
                    .ToListAsync(stoppingToken);

                foreach (var device in devices)
                {
                    var reading = new DeviceReading
                    {
                        DeviceId = device.Id,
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
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // لو حصل خطأ، منوقفش المحاكي، نطبعه ونكمّل
                Console.WriteLine("Simulator error: " + ex.Message);
            }

            // نستنى 10 ثواني قبل الدورة الجاية
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
}