using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _rootPath;

        public LocalFileClient(IConfiguration configuration)
        {
            _rootPath = configuration["FilesRoot"];
        }

        public async Task<string> Save(Stream stream, string fileName, string folder)
        {
            var path = Path.Combine(_rootPath, folder);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var filePath = Path.Combine(path, fileName);
            using (var fileStream = File.Create(filePath))
            {
                await stream.CopyToAsync(fileStream);
            }

            return fileName;
        }

        public Task<Stream> Get(string fileName, string folder)
        {
            var filePath = Path.Combine(_rootPath, folder, fileName);
            Stream stream = null;
            if (File.Exists(filePath))
            {
                stream = File.OpenRead(filePath);
            }

            return Task.FromResult(stream);
        }

        public Task Delete(string fileName, string folder)
        {
            var filePath = Path.Combine(_rootPath, folder, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public Task<IList<string>> List(string folder)
        {
            var path = Path.Combine(_rootPath, folder);
            IList<string> files = new List<string>();
            if (Directory.Exists(path))
            {
                files = Directory.GetFiles(path)
                    .Select(Path.GetFileName)
                    .ToList();
            }

            return Task.FromResult(files);
        }
    }
}
