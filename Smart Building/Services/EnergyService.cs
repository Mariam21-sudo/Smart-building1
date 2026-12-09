using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Services;

// مسؤول عن حساب استهلاك الكهربا من قراءات العدادات
public class EnergyService
{
    private readonly AppDbContext _context;

    // AppDbContext = الجسر اللي بيوصلنا بالداتابيز (P2 سجّله في Program.cs)
    public EnergyService(AppDbContext context)
    {
        _context = context;
    }

    // إجمالي الاستهلاك (kWh) لجهاز معيّن في فترة معيّنة
    public async Task<decimal> GetTotalConsumptionAsync(int deviceId, DateTime from, DateTime to)
    {
        return await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId
                        && r.Ts >= from
                        && r.Ts <= to
                        && r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // إجمالي الاستهلاك (kWh) للمبنى كله في فترة معيّنة
    public async Task<decimal> GetBuildingConsumptionAsync(DateTime from, DateTime to)
    {
        return await _context.DeviceReadings
            .Where(r => r.Ts >= from
                        && r.Ts <= to
                        && r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // آخر قراءة اتسجلت لجهاز معيّن (ممكن ترجع null لو مفيش قراءات)
    public async Task<DeviceReading?> GetLatestReadingAsync(int deviceId)
    {
        return await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Ts)
            .FirstOrDefaultAsync();
    }
}