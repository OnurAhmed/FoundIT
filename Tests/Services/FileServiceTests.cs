#if RUNNING_TESTS
using FoundIT_Core.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace FoundIT_Core.Tests.Services
{
    public class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "FoundIT_Core.Tests";
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; }
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; }
    }

    public class FileServiceTests
    {
        [Fact]
        public async Task SaveFileAsync_CreatesFileAndReturnsUrl()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "FoundITTests", Path.GetRandomFileName());
            Directory.CreateDirectory(tempRoot);

            var env = new FakeWebHostEnvironment
            {
                WebRootPath = tempRoot,
                WebRootFileProvider = new PhysicalFileProvider(tempRoot)
            };

            var service = new FileService(env);

            var content = "hello world";
            var bytes = Encoding.UTF8.GetBytes(content);
            await using var ms = new MemoryStream(bytes);
            IFormFile formFile = new FormFile(ms, 0, ms.Length, "file", "hello.txt")
            {
                Headers = new HeaderDictionary(),
                ContentType = "text/plain"
            };

            var url = await service.SaveFileAsync(formFile);

            Assert.False(string.IsNullOrEmpty(url));
            Assert.StartsWith("/uploads/", url);

            var savedPath = Path.Combine(tempRoot, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            Assert.True(File.Exists(savedPath));

            // cleanup
            File.Delete(savedPath);
            Directory.Delete(Path.Combine(tempRoot, "uploads"));
            Directory.Delete(tempRoot);
        }

        [Fact]
        public async Task DeleteFileAsync_DeletesExistingFile()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "FoundITTests", Path.GetRandomFileName());
            var uploads = Path.Combine(tempRoot, "uploads");
            Directory.CreateDirectory(uploads);

            var filePath = Path.Combine(uploads, "to-delete.txt");
            await File.WriteAllTextAsync(filePath, "x");

            var env = new FakeWebHostEnvironment
            {
                WebRootPath = tempRoot,
                WebRootFileProvider = new PhysicalFileProvider(tempRoot)
            };

            var service = new FileService(env);
            var relative = "/uploads/to-delete.txt";

            var result = await service.DeleteFileAsync(relative);
            Assert.True(result);
            Assert.False(File.Exists(filePath));

            // cleanup
            Directory.Delete(uploads, true);
            Directory.Delete(tempRoot, true);
        }
    }
}
#endif
