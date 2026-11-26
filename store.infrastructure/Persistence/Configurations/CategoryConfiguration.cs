using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Store.Domain.Entities;

namespace Store.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>

    {
        public void Configure(EntityTypeBuilder<Category> b)
        {
            b.ToTable("Categories");

            b.HasKey(c => c.Id);

            b.Property(c => c.Name)

                .IsRequired()

                .HasMaxLength(100);

            b.HasData(

                new Category
                {

                    Id = 1,

                    Name = "Electronics",

                    CreatedAt = new DateTime

                        (2026, 1, 1, 0, 0, 0,

                        DateTimeKind.Utc)

                });
        }
    }
}

            
