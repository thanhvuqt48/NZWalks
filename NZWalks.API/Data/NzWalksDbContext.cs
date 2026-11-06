using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NzWalksDbContext : DbContext
    {
        public NzWalksDbContext(DbContextOptions<NzWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, Medium, Hard
            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("be4ead86-4470-405b-ab8f-903752c940e3"),
                    Name = "Easy"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("1e7d24eb-19d8-4987-804a-5633ae326a82"),
                    Name = "Medium"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("a09da99f-a9df-465c-8094-c12807c2b6e9"),
                    Name = "Hard"
                }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // Seed data for Regions
            var regions = new List<Region>()
            {
                new Region()
                {
                    Id = Guid.Parse("eeecf240-8756-43e9-9563-487f67ec6a46"),
                    Code = "AUK",
                    Name = "Auckland",
                    RegionImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTZ9KED6IcRxeV3Uhn38CLfRtpby2gObqHezA&s"
                },
                new Region()
                {
                    Id = Guid.Parse("d30f5549-45b0-40e3-8d2c-a639a9ecc47e"),
                    Code = "WGN",
                    Name = "Wellington",
                    RegionImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpAR91TQPAZ4jPJC-4uUScmcH_6jpSOYEhMA&s"
                },
                new Region()
                {
                    Id = Guid.Parse("709c9089-dd4e-4cb3-a69c-afb0d7bd91bf"),
                    Code = "CAN",
                    Name = "Canterbury",
                    RegionImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s"
                },
                new Region()
                {
                    Id = Guid.Parse("d37738a7-042a-402a-b7fb-57ae88779921"),
                    Code = "WTC",
                    Name = "West Coast",
                    RegionImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s"
                },
                new Region()
                {
                    Id = Guid.Parse("aaeab4f2-6ba5-47c7-a71e-e0324b455b57"),
                    Code = "OTG",
                    Name = "Otago",
                    RegionImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s"
                }
            };

            modelBuilder.Entity<Region>().HasData(regions);
        }

    }
}
