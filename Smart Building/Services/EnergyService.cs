using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Services;

public class EnergyService
{
    private readonly AppDbContext _context;

    public EnergyService(AppDbContext context)
    {
        _context = context;
    }

    // إجمالي الاستهلاك لجهاز معيّن في فترة معيّنة
    public async Task<decimal> GetTotalConsumptionAsync(
        int deviceId,
        DateTime from,
        DateTime to)
    {
        return await _context.DeviceReadings
            .Where(r =>
                r.DeviceId == deviceId &&
                r.Ts >= from &&
                r.Ts <= to &&
                r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // إجمالي استهلاك مبنى معيّن في فترة معيّنة
    public async Task<decimal> GetBuildingConsumptionAsync(
        int buildingId,
        DateTime from,
        DateTime to)
    {
        return await _context.DeviceReadings
            .Where(r =>
                r.Device.Room.Floor.BuildingId == buildingId &&
                r.Ts >= from &&
                r.Ts <= to &&
                r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // آخر قراءة لجهاز معيّن
    public async Task<DeviceReading?> GetLatestReadingAsync(int deviceId)
    {
        return await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Ts)
            .FirstOrDefaultAsync();
    }
}