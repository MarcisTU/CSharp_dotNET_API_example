using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
	public class NZWalksDbContext: DbContext
	{
		public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions): base(dbContextOptions)
		{
			
		}

		// These properties will create Database tables when running Entity Framework migrations
		public DbSet<Difficulty> Difficulties { get; set; }
		public DbSet<Region> Regions { get; set; }
		public DbSet<Walk> Walks { get; set; }
		public DbSet<Image> Images { get; set; }  // table name will be images


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Seed data for Difficulties
			// Easy, Medium, Hard
			var difficulties = new List<Difficulty>() 
			{
				new Difficulty() 
				{
					Id = Guid.Parse("05dfa5e4-d53e-43b6-b9c1-524152a3f16e"),
					Name = "Easy"
				},
				new Difficulty()
				{
					Id = Guid.Parse("1dec99ce-d2bc-4083-a9bb-e352ba75e227"),
					Name = "Medium"
				},
				new Difficulty()
				{
					Id = Guid.Parse("25b244f7-7166-4768-bcab-90e8ac8196a8"),
					Name = "Hard"
				}
			};

			modelBuilder.Entity<Difficulty>().HasData(difficulties);

			// Seed data for Regions?
			var regions = new List<Region>
			{
				new Region 
				{
					Id = Guid.Parse("bc6622ea-9746-4655-8c7f-31e25d74c893"),
					Name = "Auckland",
					Code = "AKL",
					RegionImageUrl = "auckland_img.jpg"
				},
				new Region
				{
					Id = Guid.Parse("ae806278-c386-4e9e-a7df-f5b25be561c2"),
					Name = "Northland",
					Code = "NTL",
					RegionImageUrl = null
				},
				new Region
				{
					Id = Guid.Parse("df9d7e3d-f11a-4d2a-8215-6a5bb1bcd070"),
					Name = "Bay Of Plenty",
					Code = "BOP",
					RegionImageUrl = null
				},
				new Region
				{
					Id = Guid.Parse("4258c6b4-9c88-4106-b65b-74129b491ba9"),
					Name = "Wellington",
					Code = "WGN",
					RegionImageUrl = "wellington_img.jpg"
				},
				new Region
				{
					Id = Guid.Parse("1a1a9878-31cb-4b8a-8654-dee5e2c67f66"),
					Name = "Nelson",
					Code = "NSN",
					RegionImageUrl = "nelson_img.jpg"
				},
				new Region
				{
					Id = Guid.Parse("ff554466-2a93-4d32-b85f-2f9ccf5a52b6"),
					Name = "Southland",
					Code = "STL",
					RegionImageUrl = null
				},
			};

			modelBuilder.Entity<Region>().HasData(regions);
		}
	}
}
