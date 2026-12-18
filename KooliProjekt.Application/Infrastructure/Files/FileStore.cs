using System;
using System.IO;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public static class FileStore
    {
        public const string Teams = "teams";

        public static string TeamFolder(int teamId)
        {
            return Path.Combine(Teams, teamId.ToString());
        }

        public static bool IsPlainFileName(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) && fileName == Path.GetFileName(fileName);
        }

        public static bool IsImageFileName(string fileName)
        {
            if (!IsPlainFileName(fileName))
            {
                return false;
            }

            var extension = Path.GetExtension(fileName);
            return extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".gif", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".webp", StringComparison.OrdinalIgnoreCase);
        }
    }
}
