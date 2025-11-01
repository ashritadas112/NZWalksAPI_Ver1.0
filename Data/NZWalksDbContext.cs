using Microsoft.EntityFrameworkCore;
using NZWalksAPI_Ver1._0.Models.Domain;

namespace NZWalksAPI_Ver1._0.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Diffculty> Diffculties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //seed data for Diffcuilties
            //Easy, Medium, Hard
            var difficulties = new List<Diffculty>()
            {
                new Diffculty()
                {
                    Id = Guid.Parse("1d041812-34ec-4427-8ef1-9157004fed8d"),
                    Name = "Easy"
                },
                new Diffculty()
                {
                    Id = Guid.Parse("2a0ca75a-f358-475b-8472-5f6f88a9b6c3"),
                    Name = "Medium"
                },
                new Diffculty()
                {
                    Id = Guid.Parse("61248098-0891-485c-b051-0d69bef74972"),
                    Name = "Hard"
                }
            };

            //seed difficuiltes to the database
            modelBuilder.Entity<Diffculty>().HasData(difficulties);

            //Seed data for Regions
            var regions = new List<Region>
            {
                new Region
                {
                    Id=Guid.Parse("71c9e4b5-b9f4-4d97-a94e-bdda02c46380"),
                    Name="Auckland",
                    Code="Ack",
                    RegionImageUrl="Ach.png"
                },

                new Region
                {
                    Id=Guid.Parse("8a1bdab8-4eb6-4353-a15b-ee7d28bd5f59"),
                    Name="Northland",
                    Code="NTL",
                    RegionImageUrl="NTL.png"
                },

                new Region
                {
                    Id=Guid.Parse("e658139e-86f2-49a0-949a-8949d557576c"),
                    Name="Bay of Plenty",
                    Code="BOP",
                    RegionImageUrl="BOP.png"
                },

                new Region
                {
                    Id=Guid.Parse("7a469ebf-ba82-4bdd-b6d5-e4a8c1bcb3fa"),
                    Name="Nelson",
                    Code="STL",
                    RegionImageUrl="STL.png"
                },

                new Region
                {
                    Id=Guid.Parse("33696993-ecc8-492e-96ce-f3189804fce7"),
                    Name="Sountland",
                    Code="STL",
                    RegionImageUrl="STL.png"
                },

                new Region
                {
                    Id=Guid.Parse("f082b1d1-a2ad-4d5f-a167-3d430b635a63"),
                    Name="Wellington",
                    Code="WGN",
                    RegionImageUrl="WGN.png"
                }
            };

            //seed Regions to the database
            modelBuilder.Entity<Region>().HasData(regions);

        }
    }
}
