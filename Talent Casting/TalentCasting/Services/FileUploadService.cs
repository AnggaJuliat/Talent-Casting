using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentCasting.Core;
using SixLabors.ImageSharp; // Library baru
using SixLabors.ImageSharp.Processing;

namespace TalentCasting.Services
{
    public class FileUploadService
    {
        private readonly AppDbContext _context;

        public FileUploadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, string FileName, string FilePath)>
         ValidateAndSaveFileAsync(IFormFile file, string folderPath)
        {
            if (file == null || file.Length == 0) return (false, "File kosong.", "", "");

            var ext = Path.GetExtension(file.FileName).ToLower().Replace(".", "");
            var config = _context.SysFileUploadConfig.AsEnumerable().FirstOrDefault(x =>
                    (x.FileType ?? "").Split(';').Select(e => e.Trim().ToLower()).Contains(ext));

            if (config == null) return (false, $"Ekstensi {ext} dilarang.", "", "");

            if (!await IsValidMagicBytes(file, ext))
                return (false, "Konten file tidak valid / Terdeteksi Malware!", "", "");

            string newFileName = $"{Guid.NewGuid()}.{ext}";
            string fullPath = Path.Combine(folderPath, newFileName);

            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            try
            {
                var imgExts = new[] { "jpg", "jpeg", "png", "gif" };
                if (imgExts.Contains(ext))
                {
                    using (var inputStream = file.OpenReadStream())
                    using (var image = await Image.LoadAsync(inputStream))
                    {
                        await image.SaveAsync(fullPath);
                    }
                }
                else
                {
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
                return (true, "Berhasil", newFileName, fullPath);
            }
            catch { return (false, "File korup atau berbahaya.", "", ""); }
        }

        private async Task<bool> IsValidMagicBytes(IFormFile file, string ext)
        {
            var signatures = new Dictionary<string, byte[]> {
                { "jpg",  new byte[] { 0xFF, 0xD8, 0xFF } },
                { "jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
                { "png",  new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
                { "pdf",  new byte[] { 0x25, 0x50, 0x44, 0x46 } }
            };
            if (!signatures.ContainsKey(ext)) return true;
            using (var stream = file.OpenReadStream())
            {
                var header = new byte[4];
                await stream.ReadAsync(header, 0, 4);
                return header.Take(signatures[ext].Length).SequenceEqual(signatures[ext]);
            }
        }
    }

}
