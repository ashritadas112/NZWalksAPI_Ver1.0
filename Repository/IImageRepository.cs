using NZWalksAPI_Ver1._0.Models.Domain;

namespace NZWalksAPI_Ver1._0.Repository
{
    public interface IImageRepository
    {
        Task <Image> Upload(Image image);
    }
}
