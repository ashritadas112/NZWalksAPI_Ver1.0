using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalksAPI_Ver1._0.Models.Domain;
using NZWalksAPI_Ver1._0.Models.DTO;
using NZWalksAPI_Ver1._0.Repository;

namespace NZWalksAPI_Ver1._0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImageController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        [HttpPost]
        public async Task<IActionResult> UploadImage([FromForm] ImageUploadRequestDto request)
        {
            //check respnse is in correct validation
            ValidateFileUpload(request);
            if(ModelState.IsValid)
            {
                //User repository to upload image

                //convert DTO to domain model
                var ImageDomainModel = new Image
                {
                    File = request.File,
                    FileExtension=Path.GetExtension(request.File.FileName),
                    FileSizeInBytes=request.File.Length,
                    FileName=request.FileName,
                    FileDescription=request.FileDescripttion
                };

                //user repository to upload image
                await imageRepository.Upload(ImageDomainModel);
                return Ok(ImageDomainModel);

            }
            return BadRequest(ModelState);
        }

        private void ValidateFileUpload(ImageUploadRequestDto request)
        {
            var allowdedExtension = new string[]
            {
                ".jpg",
                ".jpeg",
                ".png"
            };
            if(!allowdedExtension.Contains(Path.GetExtension(request.File.FileName)))
            {
                ModelState.AddModelError("file", "Unsupported file extension");
            }
            if(request.File.Length>10485760)
            {
                ModelState.AddModelError("file", "file size more than 10MB. Please upload smaller file size.");
            }
        }
    }
}
