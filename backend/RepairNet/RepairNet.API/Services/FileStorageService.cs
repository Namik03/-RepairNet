using RepairNet.API.Models;

namespace RepairNet.API.Services;

public sealed class FileStorageService
{
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = [[0xFF, 0xD8, 0xFF]],
        ["image/png"] = [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]],
        ["image/webp"] = [[0x52, 0x49, 0x46, 0x46]]
    };

    private readonly string _root;
    private readonly long _maxBytes;
    private readonly int _maxFiles;

    public FileStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var configured = configuration["FileStorage:RootPath"] ?? "App_Data/Uploads";
        _root = Path.GetFullPath(Path.IsPathRooted(configured) ? configured : Path.Combine(environment.ContentRootPath, configured));
        _maxBytes = configuration.GetValue<long?>("FileStorage:MaxFileBytes") ?? 5 * 1024 * 1024;
        _maxFiles = configuration.GetValue<int?>("FileStorage:MaxFilesPerOperation") ?? 5;
    }

    public async Task<List<Attachment>> SaveAsync(IEnumerable<IFormFile> files, int requestId, int userId, string purpose, int? commentId = null)
    {
        var input = files.Where(f => f.Length > 0).ToList();
        if (input.Count > _maxFiles) throw new InvalidDataException($"A maximum of {_maxFiles} images is allowed.");
        var savedPaths = new List<string>();
        try
        {
            Directory.CreateDirectory(_root);
            var results = new List<Attachment>();
            foreach (var file in input)
            {
                if (file.Length > _maxBytes) throw new InvalidDataException($"{file.FileName} exceeds the configured file-size limit.");
                var contentType = file.ContentType.ToLowerInvariant();
                if (!Signatures.TryGetValue(contentType, out var signatures)) throw new InvalidDataException($"{file.FileName} is not a supported image.");
                await using var source = file.OpenReadStream();
                var header = new byte[12];
                var read = await source.ReadAsync(header);
                if (!signatures.Any(signature => read >= signature.Length && header.AsSpan(0, signature.Length).SequenceEqual(signature)))
                    throw new InvalidDataException($"{file.FileName} content does not match its declared image type.");
                if (contentType == "image/webp" &&
                    (read < 12 || !header.AsSpan(8, 4).SequenceEqual(new byte[] { 0x57, 0x45, 0x42, 0x50 })))
                    throw new InvalidDataException($"{file.FileName} is not a valid WebP image.");

                var extension = contentType switch { "image/png" => ".png", "image/webp" => ".webp", _ => ".jpg" };
                var storageName = $"{Guid.NewGuid():N}{extension}";
                var originalName = Path.GetFileName(file.FileName);
                if (originalName.Length > 255) originalName = originalName[..255];
                var path = Path.Combine(_root, storageName);
                await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
                await using var copySource = file.OpenReadStream();
                await copySource.CopyToAsync(target);
                savedPaths.Add(path);
                results.Add(new Attachment
                {
                    RequestId = requestId, CommentId = commentId, UploadedById = userId, Purpose = purpose,
                    StorageName = storageName, OriginalName = originalName, ContentType = contentType,
                    SizeBytes = file.Length, CreatedAt = DateTime.UtcNow
                });
            }
            return results;
        }
        catch
        {
            foreach (var path in savedPaths) if (File.Exists(path)) File.Delete(path);
            throw;
        }
    }

    public string GetPath(string storageName)
    {
        if (storageName != Path.GetFileName(storageName)) throw new InvalidDataException("Invalid storage name.");
        var path = Path.GetFullPath(Path.Combine(_root, storageName));
        if (!path.StartsWith(_root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Invalid storage path.");
        return path;
    }

    public void Delete(IEnumerable<Attachment> attachments)
    {
        foreach (var attachment in attachments)
        {
            var path = GetPath(attachment.StorageName);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
