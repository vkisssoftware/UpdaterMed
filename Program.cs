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

        string updateUrl = args[0]; // URL zip truyền từ app chính
        if(updateUrl == null)
        {
            Console.WriteLine("Thieu tham so URL update.");
            return;
        }
        string appFolder = AppDomain.CurrentDomain.BaseDirectory;
        string tempZip = Path.Combine(appFolder, "Setup.zip");

        Console.WriteLine("Đang tai ban cap nhat...");

        using (HttpClient client = new HttpClient())
        {
            var data = await client.GetByteArrayAsync(updateUrl);
            File.WriteAllBytes(tempZip, data);
        }

        Console.WriteLine("Đang giai nen...");
        string tempExtract = Path.Combine(appFolder, "update_extract");
        if (Directory.Exists(tempExtract)) Directory.Delete(tempExtract, true);
        ZipFile.ExtractToDirectory(tempZip, tempExtract);

        Console.WriteLine("Đang copy file moi...");
        foreach (var file in Directory.GetFiles(tempExtract, "*", SearchOption.AllDirectories))
        {
            string relativePath = file.Substring(tempExtract.Length + 1);
            string destPath = Path.Combine(appFolder, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
            File.Copy(file, destPath, true);
        }

        Console.WriteLine("Cap nhat xong. Khoi dong lai ung dung...");
        if (Directory.Exists(tempExtract)) Directory.Delete(tempExtract, true);
        Process.Start(Path.Combine(".", "MedicSale.exe")); // tên app chính
    }
}
