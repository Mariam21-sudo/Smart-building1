using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.Strategies;

namespace Smart_Building.Services
{
    public class PredictionService
    {
        private readonly AppDbContext _context;

        public PredictionService(AppDbContext context)
        {
            _context = context;
        }

        // ÌÃ„⁄ ﬁ—«¡«  ⁄œ«œ«  «·ﬂÂ—»«¡ ÊÌÕ”» ≈Ã„«·Ì ﬂ· ‘Â—
        public async Task<List<DeviceReading>> GetMonthlyConsumptionAsync(int buildingId)
        {
            var readings = await _context.DeviceReadings
                .Where(r => r.Device.DeviceType.Name == "Electricity Meter"
                         && r.Device.Room.Floor.BuildingId == buildingId)
                .Select(r => new { r.Ts, r.Value })
                .ToListAsync();

            return readings
                .GroupBy(r => new DateTime(r.Ts.Year, r.Ts.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new DeviceReading
                {
                    Ts = g.Key,
                    Value = g.Sum(x => x.Value)
                })
                .ToList();
        }

        // Ì Êﬁ⁄ «” Â·«ﬂ «·‘Â— «·Ã«Ì ÊÌÕ›ŸÂ
        // method: "average" √Ê "trend"
        public async Task<Prediction?> PredictAsync(int buildingId, string method)
        {
            IPredictionStrategy strategy = method.ToLowerInvariant() switch
            {
                "average" => new AverageStrategy(),
                "trend" => new TrendStrategy(),
                _ => throw new ArgumentException("Method must be 'average' or 'trend'.")
            };

            var monthly = await GetMonthlyConsumptionAsync(buildingId);

            if (monthly.Count == 0)
                return null;

            var predictedKwh = strategy.Predict(monthly);

            var now = DateTime.UtcNow;
            var nextMonth = new DateTime(now.Year, now.Month, 1).AddMonths(1);
            var methodName = method.ToLowerInvariant();

            var existing = await _context.Predictions.FirstOrDefaultAsync(p =>
                p.BuildingId == buildingId &&
                p.Period == nextMonth &&
                p.Method == methodName);

            if (existing != null)
            {
                existing.PredictedKwh = predictedKwh;
                existing.CreatedAt = now;
                await _context.SaveChangesAsync();
                return existing;
            }

            var prediction = new Prediction
            {
                BuildingId = buildingId,
                Period = nextMonth,
                PredictedKwh = predictedKwh,
                Method = methodName,
                CreatedAt = now
            };

            _context.Predictions.Add(prediction);
            await _context.SaveChangesAsync();

            return prediction;
        }
    }
}