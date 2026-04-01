using CravePlan.Domain.Entities;
using CravePlan.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace CravePlan.Infrastructure.Data;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<DishImage> DishImages => Set<DishImage>();
    public DbSet<DishImageAssignment> DishImageAssignments => Set<DishImageAssignment>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<MenuSection> MenuSections => Set<MenuSection>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<OwnerPlan> OwnerPlans => Set<OwnerPlan>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantTag> RestaurantTags => Set<RestaurantTag>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TagType> TagTypes => Set<TagType>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<WorkScheduleEntry> WorkScheduleEntries => Set<WorkScheduleEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.FirstName)
                .IsRequired()
                .HasDefaultValue(string.Empty);
            entity.Property(user => user.LastName)
                .IsRequired()
                .HasDefaultValue(string.Empty);
            entity.Property(user => user.IsDeactivated)
                .HasDefaultValue(false);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.UserId).IsRequired();
            entity.Property(customer => customer.CreatedAt).IsRequired();
            entity.HasIndex(customer => customer.UserId).IsUnique();
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(customer => customer.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Owner>(entity =>
        {
            entity.HasKey(owner => owner.Id);
            entity.Property(owner => owner.UserId).IsRequired();
            entity.Property(owner => owner.CreatedAt).IsRequired();
            entity.HasIndex(owner => owner.UserId).IsUnique();
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(owner => owner.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Plan>(entity =>
        {
            entity.HasKey(plan => plan.Id);
            entity.Property(plan => plan.Name).IsRequired();
            entity.Property(plan => plan.Description).IsRequired();
            entity.Property(plan => plan.Price).HasColumnType("numeric(18,2)");
            entity.Property(plan => plan.Features).HasColumnType("jsonb");
        });

        builder.Entity<OwnerPlan>(entity =>
        {
            entity.HasKey(ownerPlan => ownerPlan.Id);
            entity.Property(ownerPlan => ownerPlan.FeaturesSnapshot).HasColumnType("jsonb");
            entity.Property(ownerPlan => ownerPlan.FeaturesOverrides).HasColumnType("jsonb");
            entity.HasIndex(ownerPlan => ownerPlan.OwnerId)
                .HasFilter("\"IsActive\" = true")
                .IsUnique();
            entity.HasOne<Owner>()
                .WithMany()
                .HasForeignKey(ownerPlan => ownerPlan.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Plan>()
                .WithMany()
                .HasForeignKey(ownerPlan => ownerPlan.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(restaurant => restaurant.Id);
            entity.Property(restaurant => restaurant.Name).IsRequired();
            entity.Property(restaurant => restaurant.PhoneNumber).IsRequired();
            entity.Property(restaurant => restaurant.Description).IsRequired();
            entity.Property(restaurant => restaurant.Images).HasColumnType("text[]");
            entity.Property(restaurant => restaurant.AverageRating).HasColumnType("numeric(3,2)");
            entity.Property(restaurant => restaurant.Coordinates).HasColumnType("geometry(Point,4326)");
            entity.Property(restaurant => restaurant.CreatedAt).IsRequired();
            entity.HasOne<Owner>()
                .WithMany()
                .HasForeignKey(restaurant => restaurant.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.OwnsOne(restaurant => restaurant.Address, address =>
            {
                address.Property(value => value.StreetAndNumber)
                    .HasColumnName("address_street_and_number")
                    .IsRequired();
                address.Property(value => value.City)
                    .HasColumnName("address_city")
                    .IsRequired();
                address.Property(value => value.PostalCode)
                    .HasColumnName("address_postal_code")
                    .IsRequired();
                address.Property(value => value.FormattedAddress)
                    .HasColumnName("address_formatted_address")
                    .IsRequired();
            });
            entity.Navigation(restaurant => restaurant.Address).IsRequired();
        });

        builder.Entity<WorkSchedule>(entity =>
        {
            entity.HasKey(workSchedule => workSchedule.Id);
            entity.HasIndex(workSchedule => workSchedule.RestaurantId).IsUnique();
            entity.HasOne(workSchedule => workSchedule.Restaurant)
                .WithOne(restaurant => restaurant.WorkSchedule)
                .HasForeignKey<WorkSchedule>(workSchedule => workSchedule.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(workSchedule => workSchedule.Entries).AutoInclude();
        });

        builder.Entity<WorkScheduleEntry>(entity =>
        {
            entity.HasKey(entry => entry.Id);
            entity.HasIndex(entry => new { entry.WorkScheduleId, entry.DayOfWeek }).IsUnique();
            entity.HasOne(entry => entry.WorkSchedule)
                .WithMany(schedule => schedule.Entries)
                .HasForeignKey(entry => entry.WorkScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Table>(entity =>
        {
            entity.HasKey(table => table.Id);
            entity.Property(table => table.Code).IsRequired();
            entity.HasIndex(table => new { table.RestaurantId, table.Code }).IsUnique();
            entity.HasOne(table => table.Restaurant)
                .WithMany(r => r.Tables)
                .HasForeignKey(table => table.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Menu>(entity =>
        {
            entity.HasKey(menu => menu.Id);
            entity.Property(menu => menu.Name).IsRequired();
            entity.Property(menu => menu.PhotosPriority)
                .HasDefaultValue(false);
            entity.HasOne(menu => menu.Restaurant)
                .WithMany(r => r.Menus)
                .HasForeignKey(menu => menu.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(menu => menu.DishImageAssignments).HasField("_dishImageAssignments");
        });

        builder.Entity<MenuSection>(entity =>
        {
            entity.HasKey(section => section.Id);
            entity.Property(section => section.Name).IsRequired();
            entity.Property(section => section.PriorityNumber)
                .HasDefaultValue(0);
            entity.HasOne(section => section.Menu)
                .WithMany(m => m.Sections)
                .HasForeignKey(section => section.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MenuItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).IsRequired();
            entity.Property(item => item.Price).HasColumnType("numeric(18,2)");
            entity.Property(item => item.Images).HasColumnType("text[]");
            entity.Property(item => item.DietaryFlags).HasColumnType("text[]");
            entity.HasOne(item => item.MenuSection)
                .WithMany(ms => ms.Items)
                .HasForeignKey(item => item.MenuSectionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.OwnsMany(item => item.Allergens, allergens =>
            {
                allergens.ToJson();
                allergens.Property(allergen => allergen.Name);
                allergens.Property(allergen => allergen.Ingredient);
            });
        });

        builder.Entity<DishImage>(entity =>
        {
            entity.HasKey(image => image.Id);
            entity.Property(image => image.Url).IsRequired();
            entity.Property(image => image.FileName).IsRequired();
            entity.Property(image => image.UploadedAt).IsRequired();
            entity.Navigation(image => image.Assignments).HasField("_assignments");
        });

        builder.Entity<DishImageAssignment>(entity =>
        {
            entity.HasKey(assignment => assignment.Id);
            entity.Property(assignment => assignment.Order).IsRequired();
            entity.HasIndex(assignment => new { assignment.MenuId, assignment.MenuItemId, assignment.DishImageId })
                .IsUnique();
            entity.HasOne(assignment => assignment.Menu)
                .WithMany(menu => menu.DishImageAssignments)
                .HasForeignKey(assignment => assignment.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(assignment => assignment.MenuItem)
                .WithMany()
                .HasForeignKey(assignment => assignment.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(assignment => assignment.DishImage)
                .WithMany(image => image.Assignments)
                .HasForeignKey(assignment => assignment.DishImageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TagType>(entity =>
        {
            entity.HasKey(tagType => tagType.Id);
            entity.Property(tagType => tagType.Name).IsRequired();
            entity.HasIndex(tagType => tagType.Name).IsUnique();
        });

        builder.Entity<Tag>(entity =>
        {
            entity.HasKey(tag => tag.Id);
            entity.Property(tag => tag.Name).IsRequired();
            entity.Property(tag => tag.Slug).IsRequired();
            entity.HasIndex(tag => tag.Slug).IsUnique();
            entity.HasOne(tag => tag.TagType)
                .WithMany()
                .HasForeignKey(tag => tag.TagTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RestaurantTag>(entity =>
        {
            entity.ToTable("RestaurantTags", table => table.HasCheckConstraint(
                "CK_RestaurantTags_StandardOrCustom",
                "(\"TagId\" IS NOT NULL AND \"CustomTagTypeId\" IS NULL AND \"CustomValue\" IS NULL) OR (\"TagId\" IS NULL AND \"CustomTagTypeId\" IS NOT NULL AND \"CustomValue\" IS NOT NULL)"));
            entity.HasKey(restaurantTag => restaurantTag.Id);
            entity.Property(restaurantTag => restaurantTag.Id)
                .HasDefaultValueSql("gen_random_uuid()");
            entity.Property(restaurantTag => restaurantTag.CustomValue);
            entity.HasIndex(restaurantTag => restaurantTag.RestaurantId);
            entity.HasIndex(restaurantTag => restaurantTag.TagId);
            entity.HasIndex(restaurantTag => restaurantTag.CustomTagTypeId);
            entity.HasOne(restaurantTag => restaurantTag.Restaurant)
                .WithMany(r => r.RestaurantTags)
                .HasForeignKey(restaurantTag => restaurantTag.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(restaurantTag => restaurantTag.Tag)
                .WithMany()
                .HasForeignKey(restaurantTag => restaurantTag.TagId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(restaurantTag => restaurantTag.CustomTagType)
                .WithMany()
                .HasForeignKey(restaurantTag => restaurantTag.CustomTagTypeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}