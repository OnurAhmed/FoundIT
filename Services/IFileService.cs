using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace FoundIT_Core.Services
{
    public interface IFileService
    {
        /// <summary>
        /// Saves the provided IFormFile to wwwroot/uploads and returns the relative url (e.g. /uploads/filename).
        /// Returns null if file is null or empty.
        /// </summary>
        Task<string?> SaveFileAsync(IFormFile? file);

        /// <summary>
        /// Deletes a file at the given relative url (e.g. /uploads/filename). Returns true if deleted or not found.
        /// </summary>
        Task<bool> DeleteFileAsync(string? relativeUrl);
    }
}
