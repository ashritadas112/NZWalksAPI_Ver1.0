namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class RegionDto
    {
        public Guid Id { get; set; }
        public required String Code { get; set; }
        public required string Name { get; set; }
        public required String RegionImageUrl { get; set; }
    }
}
