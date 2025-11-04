using System.Diagnostics;
using static System.Net.WebRequestMethods;

internal class Program
{
    static async Task DownloadAsync(string url)
    {
        try
        {
            Console.WriteLine("Download Started");
            HttpClient client = new HttpClient();
            var data = await client.GetByteArrayAsync(url);
            var fileName = Path.GetFileName(new Uri(url).LocalPath);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = Guid.NewGuid().ToString() + ".dat";
            var fullPath = Path.Combine(Environment.CurrentDirectory, fileName);
            await System.IO.File.WriteAllBytesAsync(fileName, data);
            Console.WriteLine($"{fileName} downloaded ({data.Length} bytes)");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message );
        }
    }
    public static async Task Main(string[] args)
    {
        List<string> urls = new List<string>
        {"https://uidai.gov.in/images/ENROLMENT-UPDATE_Form_Adult_update_V3.pdf",
        "https://github.com/asc-lab/dotnetcore-microservices-poc/blob/master/ChatService/hosting.json",
            "https://static.independent.co.uk/2023/11/15/17/15-bcd2ce2ebf3247c6947c8d69f1f0ee17.jpg",
            "https://images.thequint.com/thequint/2018-01/5d369107-8477-4216-a39d-ad806e1d3a0c/Virat-century.jpg?rect=0%2C0%2C4650%2C2616&auto=format%2Ccompress&fmt=webp"
        };
        Stopwatch sw = new Stopwatch();
        sw.Start();
        await Task.WhenAll(urls.Select(url => DownloadAsync(url)));
        sw.Stop();
        Console.WriteLine("Total Time Taken:"+sw.ElapsedMilliseconds);
    }
}