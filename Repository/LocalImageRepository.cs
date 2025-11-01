using NZWalksAPI_Ver1._0.Data;
using NZWalksAPI_Ver1._0.Models.Domain;

namespace NZWalksAPI_Ver1._0.Repository
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        //private readonly IWebHostBuilder webHostBuilder;
        //private readonly HttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext dbContext;
        private readonly IWebHostEnvironment webHostEnvironment;

        public LocalImageRepository(NZWalksDbContext dbContext,IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            //this.webHostBuilder = webHostBuilder;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
            this.webHostEnvironment=webHostEnvironment;
        }
        public async Task<Image> Upload(Image image)
        {
            var localFilePath = Path.Combine(webHostEnvironment.ContentRootPath, "Images", $"{image.FileName}{image.FileExtension}");

            //upload image to local path
            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);

            //to get proper url to store the data 
            //https://localhost:1234/images/image.jpg
            //request.Scheme//Request.Host//request.filepath/images/filename
            //firt we need to inject httpContextAccessor on program.cs      --done 
            //now fetch the proper url using httpContextAccessor

            var UrlFilePath = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}{httpContextAccessor.HttpContext.Request.PathBase}/Images/{image.FileName}{image.FileExtension}";

            image.FilePath = UrlFilePath;

            //Add Images to the image table
            await dbContext.Images.AddAsync(image);
            await dbContext.SaveChangesAsync();

            return image;
        }
    }
}

