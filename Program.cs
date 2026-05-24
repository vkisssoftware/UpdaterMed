using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Thiếu tham số URL update.");
            return;
        }

        string updateUrl = args[0]; // URL zip truyền từ app chính
        string appFolder = AppDomain.CurrentDomain.BaseDirectory;
        string tempZip = Path.Combine(Path.GetTempPath(), "update.zip");

        Console.WriteLine("Đang tải bản cập nhật...");

        using (HttpClient client = new HttpClient())
        {
            var data = await client.GetByteArrayAsync(updateUrl);
            File.WriteAllBytes(tempZip, data);
        }

        Console.WriteLine("Đang giải nén...");
        string tempExtract = Path.Combine(Path.GetTempPath(), "update_extract");
        if (Directory.Exists(tempExtract)) Directory.Delete(tempExtract, true);
        ZipFile.ExtractToDirectory(tempZip, tempExtract);

        Console.WriteLine("Đang copy file mới...");
        foreach (var file in Directory.GetFiles(tempExtract, "*", SearchOption.AllDirectories))
        {
            string relativePath = file.Substring(tempExtract.Length + 1);
            string destPath = Path.Combine(appFolder, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
            File.Copy(file, destPath, true);
        }

        Console.WriteLine("Cập nhật xong. Khởi động lại ứng dụng...");
        Process.Start(Path.Combine(".", "MedicSale.exe")); // tên app chính
    }
}
