using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Runtime.Intrinsics.Arm;
using Url_Shortner.Models;

namespace Url_Shortner.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShortUrl>().HasIndex(a => a.ShortCode).IsUnique();

            //OnModelCreating() : Entity Framework ki database configuration ke liye use hota hai.
           //  HasIndex(a => a.ShortCode) : ShortCode par index create karta hai.
           //IsUnique() : Database mein duplicate ShortCode save hone se rokta hai.

        }



        public DbSet<ShortUrl> ShorterUrl { get; set; }


    }
}
