namespace IPhoneRental.Services;

public class ImageStorage
{
    public const long MaxBytes = 5 * 1024 * 1024;
    private readonly IWebHostEnvironment _env;
    public ImageStorage(IWebHostEnvironment env) => _env = env;

    // Gambar barang boleh publik, foto KTP disimpan di luar wwwroot
    private string DeviceDir => Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "devices");
    private string KtpDir => Path.Combine(_env.ContentRootPath, "App_Data", "ktp");

    public async Task<string> SaveDeviceImageAsync(IFormFile file) =>
        "/uploads/devices/" + await SaveAsync(file, DeviceDir);

    public Task<string> SaveKtpAsync(IFormFile file) => SaveAsync(file, KtpDir);

    public void DeleteDeviceImage(string url) => Delete(DeviceDir, url);
    public void DeleteKtp(string name) => Delete(KtpDir, name);

    public string KtpPath(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        var path = Path.Combine(KtpDir, Path.GetFileName(name));
        return File.Exists(path) ? path : null;
    }

    public static string ContentType(string name) => Path.GetExtension(name) switch
    {
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "image/jpeg"
    };

    // Mengembalikan pesan error, atau null jika file valid.
    // Jenis file dicek dari isinya, bukan dari nama/ekstensi.
    public static string Validate(IFormFile file)
    {
        if (file == null || file.Length == 0) return "Pilih file gambar terlebih dahulu";
        if (file.Length > MaxBytes) return "Ukuran gambar maksimal 5 MB";
        return DetectExtension(file) == null ? "Format gambar harus JPG, PNG, atau WEBP" : null;
    }

    private static string DetectExtension(IFormFile file)
    {
        var h = new byte[12];
        using var s = file.OpenReadStream();
        if (s.ReadAtLeast(h, h.Length, false) < h.Length) return null;
        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h[0] == 0x89 && h[1] == 'P' && h[2] == 'N' && h[3] == 'G') return ".png";
        if (h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F' &&
            h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P') return ".webp";
        return null;
    }

    private static async Task<string> SaveAsync(IFormFile file, string dir)
    {
        Directory.CreateDirectory(dir);
        var name = Guid.NewGuid().ToString("N") + DetectExtension(file);
        await using var target = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(target);
        return name;
    }

    private static void Delete(string dir, string nameOrUrl)
    {
        if (string.IsNullOrEmpty(nameOrUrl)) return;
        var path = Path.Combine(dir, Path.GetFileName(nameOrUrl));
        if (File.Exists(path)) File.Delete(path);
    }
}
