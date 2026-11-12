using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Aswaqnaa.Help
{
    public class ClientDocumentStorage
    {
        private readonly string root;
        public ClientDocumentStorage(IWebHostEnvironment environment, IConfiguration configuration)
        {
            root = Path.GetFullPath(configuration["ClientDocuments:StoragePath"] ?? Path.Combine(environment.ContentRootPath, "App_Data", "ClientDocuments"));
            var webRoot = Path.GetFullPath(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"));
            if (root.Equals(webRoot, StringComparison.OrdinalIgnoreCase) || root.StartsWith(webRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Private document storage must be outside wwwroot.");
        }
        public string PathFor(string name)
        {
            if (name == null || !Regex.IsMatch(name, @"\A[a-f0-9]{32}\.bin\z")) throw new InvalidOperationException("Invalid storage key.");
            return Path.Combine(root, name);
        }
        public void Delete(IEnumerable<ClientDocumentFile> files)
        { foreach(var file in files) { var path = PathFor(file.StorageName); if (File.Exists(path)) File.Delete(path); } }
        public async Task<List<ClientDocumentFile>> Save(List<IFormFile> files, ClientTypeDocument rule, CancellationToken cancellationToken)
        {
            if (files == null || files.Count < rule.MinFiles || files.Count > rule.MaxFiles)
                throw new ValidationException(string.Format(ValidationMessages.DocumentFileCount, rule.MinFiles, rule.MaxFiles));
            if (files.Sum(f => f.Length) > 100L * 1024 * 1024) throw new ValidationException(ValidationMessages.DocumentTotalSize);
            var stored = new List<ClientDocumentFile>(); long total = 0;
            try
            {
                foreach(var file in files)
                {
                    if(file.Length <= 0 || file.Length > rule.MaxFileSizeMB * 1024L * 1024)
                        throw new ValidationException(string.Format(ValidationMessages.DocumentFileSize, rule.MaxFileSizeMB));
                    var original = Path.GetFileName(file.FileName.Replace('\\', '/'));
                    var ext = Path.GetExtension(original).ToLowerInvariant();
                    var image = ext == ".jpg" || ext == ".jpeg" || ext == ".png";
                    if ((!image && ext != ".pdf") || (image && !rule.AllowImages) || (ext == ".pdf" && !rule.AllowPdf))
                        throw new ValidationException(ValidationMessages.DocumentFileFormat);
                    using var input = file.OpenReadStream();
                    var header = new byte[8]; int received = 0;
                    while(received < header.Length) { var n = await input.ReadAsync(header, received, header.Length - received, cancellationToken); if(n == 0) break; received += n; }
                    var png = received == 8 && header.SequenceEqual(new byte[] {137,80,78,71,13,10,26,10});
                    var jpg = received >= 3 && header[0] == 255 && header[1] == 216 && header[2] == 255;
                    var pdf = received == 8 && System.Text.Encoding.ASCII.GetString(header).StartsWith("%PDF-") && (header[5] == 49 || header[5] == 50) && header[6] == 46;
                    if((ext == ".png" && !png) || ((ext == ".jpg" || ext == ".jpeg") && !jpg) || (ext == ".pdf" && !pdf))
                        throw new ValidationException(ValidationMessages.DocumentFileFormat);
                    original = new string(original.Where(c => !char.IsControl(c) && c != '"').ToArray());
                    if(original.Length > 150) original = original.Substring(0, 140) + ext;
                    var item = new ClientDocumentFile { StorageName = Guid.NewGuid().ToString("N") + ".bin", OriginalName = original,
                        ContentType = ext == ".pdf" ? "application/pdf" : ext == ".png" ? "image/png" : "image/jpeg" };
                    Directory.CreateDirectory(root); stored.Add(item);
                    using var output = new FileStream(PathFor(item.StorageName), FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
                    using var hash = SHA256.Create();
                    hash.TransformBlock(header, 0, received, null, 0); await output.WriteAsync(header, 0, received, cancellationToken);
                    long length = received; total += received;
                    var buffer = new byte[81920]; int count;
                    while((count = await input.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                    {
                        length += count; total += count;
                        if(length > rule.MaxFileSizeMB * 1024L * 1024) throw new ValidationException(string.Format(ValidationMessages.DocumentFileSize, rule.MaxFileSizeMB));
                        if(total > 100L * 1024 * 1024) throw new ValidationException(ValidationMessages.DocumentTotalSize);
                        hash.TransformBlock(buffer, 0, count, null, 0); await output.WriteAsync(buffer, 0, count, cancellationToken);
                    }
                    hash.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                    if(length != file.Length) throw new ValidationException(ValidationMessages.DocumentFileFormat);
                    item.Length = length; item.FileHash = BitConverter.ToString(hash.Hash).Replace("-", "").ToLowerInvariant();
                }
                return stored;
            }
            catch { Delete(stored); throw; }
        }
    }
}
