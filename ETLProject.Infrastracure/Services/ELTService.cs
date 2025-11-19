using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using ETLProject.Core.Models.Data;
using ETLProject.Infrastracture.Data;
using System.Globalization;

namespace ETLProject.Infrastracture.Services
{
    public class ELTService(ELTProjectDbContext dbContext) : IELTService
    {

        private readonly ELTProjectDbContext _dbContext = dbContext;

        public async Task FillTableAsync(string path, CancellationToken cancellationToken = default)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(path);
            }

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                TrimOptions = TrimOptions.Trim,
                IgnoreBlankLines = true
            };

            var records = new List<ETLEntity>();

            using (var reader = new StreamReader(path))
            using (var file = new CsvReader(reader, config))
            {

                await file.ReadAsync();
                file.ReadHeader();
                while (await file.ReadAsync())
                {
                    var entity = new ETLEntity
                    {

                        Passenger_count = file.TryGetField<int>("passenger_count", out var pc) ? pc : 0,
                        Trip_distance = file.TryGetField<double>("trip_distance", out var td) ? td : 0,
                        Store_and_fwd_flag = ChangeBoolean(file.GetField("store_and_fwd_flag")),
                        PULocationID = file.TryGetField<int>("PULocationID", out var pu) ? pu : 0,
                        DOLocationID = file.TryGetField<int>("DOLocationID", out var dol) ? dol : 0,
                        Fare_amount = file.TryGetField<double>("fare_amount", out var fa) ? fa : 0,
                        Tip_amount = file.TryGetField<double>("tip_amount", out var ta) ? ta : 0,
                        Tpep_pickup_datetime = ConvertToUTC(file.GetField("tpep_pickup_datetime")),
                        Tpep_dropoff_datetime = ConvertToUTC(file.GetField("tpep_dropoff_datetime")),
                    };

                    records.Add(entity);
                }
            }

            var grouped = records.GroupBy(r => new { r.Tpep_pickup_datetime, r.Tpep_dropoff_datetime, r.Passenger_count });

            var duplicates = grouped.Where(g => g.Count() > 1)
                                    .SelectMany(g => g.Skip(1))
                                    .ToList();

            var unique = grouped.Select(g => g.First()).ToList();

            await _dbContext.BulkInsertAsync(unique, cancellationToken: cancellationToken);
        }

        private DateTime? ConvertToUTC(string dateTime)
        {
            if (!string.IsNullOrEmpty(dateTime))
            {
                var est = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

                return TimeZoneInfo.ConvertTimeToUtc(
                   DateTime.Parse(dateTime, CultureInfo.InvariantCulture),
                   est
               );
            }
            return null;
        }

        private static string ChangeBoolean(string value)
        {
            value = value?.Trim().ToUpperInvariant();
            return value switch
            {
                "N" => "No",
                "Y" => "Yes",
                _ => value ?? ""
            };
        }
    }
}
