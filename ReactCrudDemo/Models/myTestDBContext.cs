using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ReactCrudDemo.Models
{
    public partial class myTestDBContext : IdentityDbContext<ApplicationUser>
    {
    
        public virtual DbSet<TblProduct> TblProduct { get; set; }


        public myTestDBContext(DbContextOptions<myTestDBContext> options) : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer(@"Data Source=DESKTOP-E9DIF1O\\SQLEXPRESS;Integrated Security=true;Initial Catalog=ReactDb;TrustServerCertificate=True;MultipleActiveResultSets=true;");
        //    }
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<IdentityUserLogin<string>>()
      .HasKey(ul => new { ul.UserId, ul.LoginProvider, ul.ProviderKey });

            modelBuilder.Entity<IdentityUserRole<string>>()
         .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<IdentityUserToken<string>>()
    .HasKey(t => new { t.UserId, t.LoginProvider, t.Name });



          

            modelBuilder.Entity<TblProduct>(entity =>
            {
                entity.HasKey(e => e.ProductId);

                entity.ToTable("TblProduct");

                entity.Property(e => e.ProductId).HasColumnName("ProductId");

            

                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });
        }
    }

    public class ApplicationUser : IdentityUser
    {
        // You can add additional properties to the user model here
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; }
    }
}
