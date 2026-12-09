using Bibaket.Domain.Models.Ads;
using Bibaket.Domain.Models.Categories;
using Bibaket.Domain.Models.Permission;
using Bibaket.Domain.Models.Products;
using Bibaket.Domain.Models.Roles;
using Bibaket.Domain.Models.Slider;
using Bibaket.Domin.Models.Users;
using Microsoft.EntityFrameworkCore;
using Sofarashel.Domain.Models.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bibaket.Ifra.Data.Context
{
    public class EshopDbContext(DbContextOptions<EshopDbContext> options):
        DbContext(options)
    {
        #region Users
        public DbSet<User> Users { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        #endregion

        #region Roles
        public DbSet<Role> Role { get; set; }
        public DbSet<UserInRoles> UserInRoles { get; set; }
        #endregion

        #region Permissions
        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermissionMapping> RolePermissionMappings { get; set; }

        #endregion

        #region Category
        public DbSet<Category> Categories { get; set; }
        #endregion

        #region product
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductColor> ProductColors { get; set; }
        public DbSet<ProductFeature> ProductFeatures { get; set; }

        public DbSet<ProductGallery> ProductGalleries { get; set; }

        public DbSet<ProductTag> ProductTags { get; set; }

        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<Comment_Evaluation> Comment_Evaluations{ get; set; }
        public DbSet<Comment_Criteria> Comment_Criterias{ get; set; }
        public DbSet<Comment_Criteria_Rating> Comment_Criteria_Ratings { get; set; }
        public DbSet<CommentVote> CommentVotes { get; set; }

        #endregion

        #region Slider
        public DbSet<Slide> Sliders { get; set; }
        #endregion

        #region Ads
        public DbSet<AdsZone> AdsZones { get; set; }
        public DbSet<Ads> Ads{ get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Query Fillter
            modelBuilder.Entity<User>().HasQueryFilter(u=>!u.IsDelete);
            modelBuilder.Entity<Role>().HasQueryFilter(r => !r.IsDelete);

            #endregion
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }   
            base.OnModelCreating(modelBuilder);
        }
    }
}
