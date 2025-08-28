using System.Diagnostics;
using System.Text.Json;

namespace Reflection
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            const int iterationsQuantity = 100_000;
            Console.WriteLine($"Iterations Quantity: {iterationsQuantity}");
            
            var f1 = new F().Get();
            var serializedString = string.Empty;
            
            // Use Custom CSV Serializer
            var csvSerializer = new CsvSerializer();
            
            var stopWatch = Stopwatch.StartNew();
            for (var i = 0; i < iterationsQuantity; i++)
            {
                serializedString = csvSerializer.SerializeObjectToCsv(f1);
            }
            stopWatch.Stop();
            var timeSpan = stopWatch.Elapsed;
            double serializeTime = timeSpan.TotalMilliseconds;
            
            stopWatch.Restart();
            for (var i = 0; i < iterationsQuantity; i++)
            {
                var f2 = (F?)csvSerializer.DeserializeObjectFromCsv(serializedString);
            }
            stopWatch.Stop();
            timeSpan = stopWatch.Elapsed;
            double deserializeTime = timeSpan.TotalMilliseconds;
            
            Console.WriteLine($"Custom CSV Serializer. Serialization Time: {serializeTime} ms; Deserialization Time: {deserializeTime} ms");
            
            // Use Standard JSON Serializer
            stopWatch.Restart();
            for (var i = 0; i < iterationsQuantity; i++)
            {
                serializedString = JsonSerializer.Serialize(f1);
            }
            stopWatch.Stop();
            timeSpan = stopWatch.Elapsed;
            serializeTime = timeSpan.TotalMilliseconds;
            
            stopWatch.Restart();
            for (var i = 0; i < iterationsQuantity; i++)
            {
                var f2 = JsonSerializer.Deserialize<F>(serializedString);
            }
            stopWatch.Stop();
            timeSpan = stopWatch.Elapsed;
            deserializeTime = timeSpan.TotalMilliseconds;
            
            Console.WriteLine($"Standard JSON Serializer. Serialization Time: {serializeTime} ms; Deserialization Time: {deserializeTime} ms");
        }
    }
}