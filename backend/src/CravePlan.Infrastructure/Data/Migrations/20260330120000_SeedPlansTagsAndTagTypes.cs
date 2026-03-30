using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CravePlan.Infrastructure.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260330120000_SeedPlansTagsAndTagTypes")]
public sealed class SeedPlansTagsAndTagTypes : Migration
{
    private static readonly Guid OriginPlanId = new("550e8400-e29b-41d4-a716-446655440001");
    private static readonly Guid RisingForcePlanId = new("550e8400-e29b-41d4-a716-446655440002");
    private static readonly Guid EmpireBuilderPlanId = new("550e8400-e29b-41d4-a716-446655440003");

    private static readonly Guid AmenityTagTypeId = new("660e8400-e29b-41d4-a716-446655440001");
    private static readonly Guid CuisineTagTypeId = new("660e8400-e29b-41d4-a716-446655440002");
    private static readonly Guid DescriptorTagTypeId = new("660e8400-e29b-41d4-a716-446655440003");
    private static readonly Guid DietaryTagTypeId = new("660e8400-e29b-41d4-a716-446655440004");
    private static readonly Guid OccasionTagTypeId = new("660e8400-e29b-41d4-a716-446655440005");
    private static readonly Guid PriceRangeTagTypeId = new("660e8400-e29b-41d4-a716-446655440006");
    private static readonly Guid CustomTagTypeId = new("660e8400-e29b-41d4-a716-446655440007");

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"""
            INSERT INTO "Plans" ("Id", "Name", "Description", "MaxRestaurants", "MaxMenusPerRestaurant", "Price", "ReservationEnabled", "TrialDays", "IsActive", "CreatedAt", "Features")
            SELECT '{OriginPlanId}', 'Origin', 'Getting started but need a little push? We''ll give you the momentum-the wind at your back.', 1, 2, 3000, true, 7, true, TIMESTAMPTZ '2026-03-30T00:00:00Z', jsonb_build_object('trialDays', 7)
            WHERE NOT EXISTS (SELECT 1 FROM "Plans" WHERE "Id" = '{OriginPlanId}');

            INSERT INTO "Plans" ("Id", "Name", "Description", "MaxRestaurants", "MaxMenusPerRestaurant", "Price", "ReservationEnabled", "TrialDays", "IsActive", "CreatedAt", "Features")
            SELECT '{RisingForcePlanId}', 'Rising Force', 'Experienced in business? Already well known around the town? Then this plan is for you. Giving you opportunity to add fuel to the fire and let you achive the goals you have set.', 3, 3, 6000, true, 14, true, TIMESTAMPTZ '2026-03-30T00:00:00Z', jsonb_build_object('trialDays', 14)
            WHERE NOT EXISTS (SELECT 1 FROM "Plans" WHERE "Id" = '{RisingForcePlanId}');

            INSERT INTO "Plans" ("Id", "Name", "Description", "MaxRestaurants", "MaxMenusPerRestaurant", "Price", "ReservationEnabled", "TrialDays", "IsActive", "CreatedAt", "Features")
            SELECT '{EmpireBuilderPlanId}', 'Empire Builder', 'Already looking from above? Not asking for permission? Everything is told, words are superfluous.', 7, 4, 11000, true, 30, true, TIMESTAMPTZ '2026-03-30T00:00:00Z', jsonb_build_object('trialDays', 30)
            WHERE NOT EXISTS (SELECT 1 FROM "Plans" WHERE "Id" = '{EmpireBuilderPlanId}');
            """);

        migrationBuilder.Sql($"""
            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{AmenityTagTypeId}', 'Amenity'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{AmenityTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{CuisineTagTypeId}', 'Cuisine'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{CuisineTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{DescriptorTagTypeId}', 'Descriptor'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{DescriptorTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{DietaryTagTypeId}', 'Dietary'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{DietaryTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{OccasionTagTypeId}', 'Occasion'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{OccasionTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{PriceRangeTagTypeId}', 'Price Range'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{PriceRangeTagTypeId}');

            INSERT INTO "TagTypes" ("Id", "Name")
            SELECT '{CustomTagTypeId}', 'Custom'
            WHERE NOT EXISTS (SELECT 1 FROM "TagTypes" WHERE "Id" = '{CustomTagTypeId}');
            """);

        migrationBuilder.Sql($"""
            INSERT INTO "Tags" ("Id", "TagTypeId", "Name", "Slug", "Icon", "IsActive", "CreatedAt")
            VALUES
            ('770e8400-e29b-41d4-a716-446655440001', '{AmenityTagTypeId}', 'Wifi', 'wifi', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440002', '{AmenityTagTypeId}', 'Patio', 'patio', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440003', '{AmenityTagTypeId}', 'Parking', 'parking', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440004', '{CuisineTagTypeId}', 'Serbian', 'serbian', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440005', '{CuisineTagTypeId}', 'Italian', 'italian', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440006', '{CuisineTagTypeId}', 'Mediterranean', 'mediterranean', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440007', '{CuisineTagTypeId}', 'Middle Eastern', 'middle-eastern', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440008', '{CuisineTagTypeId}', 'Japanese', 'japanese', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440009', '{CuisineTagTypeId}', 'Chinese', 'chinese', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440010', '{CuisineTagTypeId}', 'Indian', 'indian', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440011', '{CuisineTagTypeId}', 'International', 'international', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440012', '{CuisineTagTypeId}', 'Mexican', 'mexican', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440013', '{CuisineTagTypeId}', 'Greek', 'greek', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440014', '{CuisineTagTypeId}', 'Fast Food', 'fast-food', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440015', '{DescriptorTagTypeId}', 'Cozy', 'cozy', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440016', '{DescriptorTagTypeId}', 'Romantic', 'romantic', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440017', '{DescriptorTagTypeId}', 'Family-friendly', 'family-friendly', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440018', '{DescriptorTagTypeId}', 'Lively', 'lively', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440019', '{DescriptorTagTypeId}', 'Fine Dining', 'fine-dining', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440020', '{DescriptorTagTypeId}', 'Casual', 'casual', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440021', '{DescriptorTagTypeId}', 'Trendy', 'trendy', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440022', '{DietaryTagTypeId}', 'Vegan', 'vegan', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440023', '{DietaryTagTypeId}', 'Gluten-free', 'gluten-free', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440024', '{DietaryTagTypeId}', 'Meat-heavy', 'meat-heavy', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440025', '{OccasionTagTypeId}', 'Breakfast', 'breakfast', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440026', '{OccasionTagTypeId}', 'Brunch', 'brunch', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440027', '{OccasionTagTypeId}', 'Late-night', 'late-night', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440028', '{OccasionTagTypeId}', 'Lunch break', 'lunch-break', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440029', '{OccasionTagTypeId}', 'Dinner Out', 'dinner-out', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440030', '{OccasionTagTypeId}', 'Date Night', 'date-night', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440031', '{OccasionTagTypeId}', 'Anniversary', 'anniversary', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440032', '{OccasionTagTypeId}', 'Family Gathering', 'family-gathering', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440033', '{OccasionTagTypeId}', 'Birthday', 'birthday', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440034', '{OccasionTagTypeId}', 'Professional', 'professional', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440035', '{OccasionTagTypeId}', 'Food Adventure', 'food-adventure', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440036', '{OccasionTagTypeId}', 'Solo Dining', 'solo-dining', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440037', '{OccasionTagTypeId}', 'Wine & Dine', 'wine-and-dine', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440038', '{PriceRangeTagTypeId}', '$ (low)', 'price-range-low', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440039', '{PriceRangeTagTypeId}', '$$ (middle)', 'price-range-middle', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z'),
            ('770e8400-e29b-41d4-a716-446655440040', '{PriceRangeTagTypeId}', '$$$ (high)', 'price-range-high', NULL, true, TIMESTAMPTZ '2026-03-30T00:00:00Z')
            ON CONFLICT ("Id") DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"""
            DELETE FROM "Tags"
            WHERE "Id" IN (
                '770e8400-e29b-41d4-a716-446655440001', '770e8400-e29b-41d4-a716-446655440002', '770e8400-e29b-41d4-a716-446655440003',
                '770e8400-e29b-41d4-a716-446655440004', '770e8400-e29b-41d4-a716-446655440005', '770e8400-e29b-41d4-a716-446655440006',
                '770e8400-e29b-41d4-a716-446655440007', '770e8400-e29b-41d4-a716-446655440008', '770e8400-e29b-41d4-a716-446655440009',
                '770e8400-e29b-41d4-a716-446655440010', '770e8400-e29b-41d4-a716-446655440011', '770e8400-e29b-41d4-a716-446655440012',
                '770e8400-e29b-41d4-a716-446655440013', '770e8400-e29b-41d4-a716-446655440014', '770e8400-e29b-41d4-a716-446655440015',
                '770e8400-e29b-41d4-a716-446655440016', '770e8400-e29b-41d4-a716-446655440017', '770e8400-e29b-41d4-a716-446655440018',
                '770e8400-e29b-41d4-a716-446655440019', '770e8400-e29b-41d4-a716-446655440020', '770e8400-e29b-41d4-a716-446655440021',
                '770e8400-e29b-41d4-a716-446655440022', '770e8400-e29b-41d4-a716-446655440023', '770e8400-e29b-41d4-a716-446655440024',
                '770e8400-e29b-41d4-a716-446655440025', '770e8400-e29b-41d4-a716-446655440026', '770e8400-e29b-41d4-a716-446655440027',
                '770e8400-e29b-41d4-a716-446655440028', '770e8400-e29b-41d4-a716-446655440029', '770e8400-e29b-41d4-a716-446655440030',
                '770e8400-e29b-41d4-a716-446655440031', '770e8400-e29b-41d4-a716-446655440032', '770e8400-e29b-41d4-a716-446655440033',
                '770e8400-e29b-41d4-a716-446655440034', '770e8400-e29b-41d4-a716-446655440035', '770e8400-e29b-41d4-a716-446655440036',
                '770e8400-e29b-41d4-a716-446655440037', '770e8400-e29b-41d4-a716-446655440038', '770e8400-e29b-41d4-a716-446655440039',
                '770e8400-e29b-41d4-a716-446655440040'
            );

            DELETE FROM "TagTypes"
            WHERE "Id" IN ('{AmenityTagTypeId}', '{CuisineTagTypeId}', '{DescriptorTagTypeId}', '{DietaryTagTypeId}', '{OccasionTagTypeId}', '{PriceRangeTagTypeId}', '{CustomTagTypeId}');

            DELETE FROM "Plans"
            WHERE "Id" IN ('{OriginPlanId}', '{RisingForcePlanId}', '{EmpireBuilderPlanId}');
            """);
    }
}