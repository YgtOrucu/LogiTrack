using System.Data;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using LogiTrack.Context;
using Microsoft.Data.SqlClient;

namespace LogiTrack.Services
{
    public class CsvImportService
    {
        private readonly LogiTrackContext _context;
        private const int CHUNK_SIZE = 10_000;

        public CsvImportService(LogiTrackContext context)
        {
            _context = context;
        }

        public async Task<(int ToplamEklenen, int ToplamHatali)> ImportAsync(Stream csvStream)
        {
            var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null,
            };

            int toplamEklenen = 0;
            int toplamHatali = 0;

            using var connection = (SqlConnection)_context.CreateConnection();
            await connection.OpenAsync();

            var mevcutTakipNolari = await MevcutTakipNolariniGetir(connection);

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, csvConfig);

            await csv.ReadAsync();
            csv.ReadHeader();

            var table = OlusturDataTable();

            while (true)
            {
                int satirOkundu = 0;
                table.Rows.Clear();

                while (satirOkundu < CHUNK_SIZE && await csv.ReadAsync())
                {
                    try
                    {
                        string takipNo = csv.GetField("TrackingNumber") ?? "";

                        if (mevcutTakipNolari.Contains(takipNo))
                        {
                            toplamHatali++;
                            continue;
                        }

                        table.Rows.Add(
                            csv.GetField("SenderName") ?? "",
                            csv.GetField("SenderEmail") ?? "",
                            csv.GetField("OriginCountry") ?? "",
                            csv.GetField("ReceiverName") ?? "",
                            csv.GetField("ReceiverPhone") ?? "",
                            csv.GetField("DestinationCountry") ?? "",
                            takipNo,
                            csv.GetField("TransportType") ?? "",
                            ParseDecimal(csv.GetField("Weight")),
                            csv.GetField("CargoStatus") ?? "",
                            csv.GetField("Description") ?? "",
                            ParseDateTime(csv.GetField("EstimatedDelivery")),
                            ParseDecimal(csv.GetField("InsuranceValue")),
                            ParseDateTime(csv.GetField("CreatedDate")),
                            false
                        );

                        mevcutTakipNolari.Add(takipNo);
                        satirOkundu++;
                    }
                    catch
                    {
                        toplamHatali++;
                    }
                }

                if (satirOkundu == 0) break;

                using var bulkCopy = new SqlBulkCopy(connection)
                {
                    DestinationTableName = "[dbo].[Shipments]",
                    BatchSize = 5_000,
                    BulkCopyTimeout = 120
                };

                foreach (DataColumn col in table.Columns)
                    bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

                await bulkCopy.WriteToServerAsync(table);
                toplamEklenen += satirOkundu;
            }

            return (toplamEklenen, toplamHatali);
        }

        private static async Task<HashSet<string>> MevcutTakipNolariniGetir(SqlConnection connection)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var cmd = new SqlCommand(
                "SELECT TrackingNumber FROM [dbo].[Shipments] WHERE IsDeleted = 0",
                connection
            );
            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
                set.Add(dr.GetString(0));
            return set;
        }

        private static DataTable OlusturDataTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("SenderName", typeof(string));
            dt.Columns.Add("SenderEmail", typeof(string));
            dt.Columns.Add("OriginCountry", typeof(string));
            dt.Columns.Add("ReceiverName", typeof(string));
            dt.Columns.Add("ReceiverPhone", typeof(string));
            dt.Columns.Add("DestinationCountry", typeof(string));
            dt.Columns.Add("TrackingNumber", typeof(string));
            dt.Columns.Add("TransportType", typeof(string));
            dt.Columns.Add("Weight", typeof(decimal));
            dt.Columns.Add("CargoStatus", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("EstimatedDelivery", typeof(DateTime));
            dt.Columns.Add("InsuranceValue", typeof(decimal));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("IsDeleted", typeof(bool));
            return dt;
        }

        private static decimal ParseDecimal(string? deger)
        {
            if (string.IsNullOrWhiteSpace(deger)) return 0m;
            return decimal.TryParse(deger, NumberStyles.Any,
                CultureInfo.InvariantCulture, out var s) ? s : 0m;
        }

        private static DateTime ParseDateTime(string? deger)
        {
            if (string.IsNullOrWhiteSpace(deger)) return DateTime.Now;
            return DateTime.TryParse(deger, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var s) ? s : DateTime.Now;
        }
    }
}