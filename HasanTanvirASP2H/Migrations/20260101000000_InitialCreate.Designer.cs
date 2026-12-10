using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using HasanTanvirASP2H.Data;

#nullable disable

namespace HasanTanvirASP2H.Migrations
{
    [DbContext(typeof(ExhibitionDbContext))]
    [Migration("20260101000000_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("HasanTanvirASP2H.Models.Museum", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<string>("MuseumCode")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("character varying(5)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)");

                    b.HasKey("Id");

                    b.ToTable("Museums");

                    b.HasData(
                        new { Id = 1, MuseumCode = "NAT01", Name = "National Museum" },
                        new { Id = 2, MuseumCode = "ART02", Name = "Art Gallery" },
                        new { Id = 3, MuseumCode = "SCI03", Name = "Science Center" });
                });

            modelBuilder.Entity("HasanTanvirASP2H.Models.Exhibition", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<int>("DailyCapacity")
                        .HasColumnType("integer");

                    b.Property<string>("Description")
                        .HasMaxLength(750)
                        .HasColumnType("character varying(750)");

                    b.Property<int>("DurationMinutes")
                        .HasColumnType("integer");

                    b.Property<bool>("IsOpen")
                        .HasColumnType("boolean");

                    b.Property<int>("MuseumId")
                        .HasColumnType("integer");

                    b.Property<decimal>("TicketPrice")
                        .HasColumnType("numeric");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(160)
                        .HasColumnType("character varying(160)");

                    b.HasKey("Id");

                    b.HasIndex("MuseumId");

                    b.ToTable("Exhibitions");

                    b.HasData(
                        new { Id = 1, DailyCapacity = 100, Description = "History exhibition", DurationMinutes = 60, IsOpen = true, MuseumId = 1, TicketPrice = 2500m, Title = "Ancient History" },
                        new { Id = 2, DailyCapacity = 150, Description = "Free exhibition", DurationMinutes = 45, IsOpen = true, MuseumId = 1, TicketPrice = 0m, Title = "Free Entry Day" },
                        new { Id = 3, DailyCapacity = 80, Description = "Contemporary art", DurationMinutes = 90, IsOpen = true, MuseumId = 2, TicketPrice = 3500m, Title = "Modern Art" },
                        new { Id = 4, DailyCapacity = 50, Description = "Temporarily closed", DurationMinutes = 30, IsOpen = false, MuseumId = 2, TicketPrice = 2000m, Title = "Closed Exhibit" },
                        new { Id = 5, DailyCapacity = 120, Description = "Science show", DurationMinutes = 120, IsOpen = true, MuseumId = 3, TicketPrice = 4000m, Title = "Space Exploration" },
                        new { Id = 6, DailyCapacity = 60, Description = "Interactive lab", DurationMinutes = 75, IsOpen = false, MuseumId = 3, TicketPrice = 1500m, Title = "Physics Lab" });
                });

            modelBuilder.Entity("HasanTanvirASP2H.Models.Exhibition", b =>
                {
                    b.HasOne("HasanTanvirASP2H.Models.Museum", "Museum")
                        .WithMany("Exhibitions")
                        .HasForeignKey("MuseumId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Museum");
                });

            modelBuilder.Entity("HasanTanvirASP2H.Models.Museum", b =>
                {
                    b.Navigation("Exhibitions");
                });
#pragma warning restore 612, 618
        }
    }
}
