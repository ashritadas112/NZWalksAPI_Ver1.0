namespace NZWalksAPI_Ver1._0.Models.Domain
{
    public class Region
    {
        public Guid Id { get; set; }


        public required String Code { get; set; }
        public required string Name { get; set; }
        public required String RegionImageUrl { get; set; }
    }
}
