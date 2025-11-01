namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class WalkDto
    {
        //public Guid Id { get; set; }
        public required String Name { get; set; }
        public required String Description { get; set; }
        public Double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }

        //public Guid DifficultyId { get; set; }
        //public Guid RegionId { get; set; }  

        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }
    }
}
