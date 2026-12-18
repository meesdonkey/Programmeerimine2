using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public interface IFileClient
    {
        Task<string> Save(Stream stream, string fileName, string folder);
        Task<Stream> Get(string fileName, string folder);
        Task Delete(string fileName, string folder);
        Task<IList<string>> List(string folder);
    }
}
