using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserHub.Web.Models;

namespace UserHub.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasIndex(user => user.NormalizedEmail)
                  .IsUnique()
                  .HasDatabaseName("EmailIndex")
                  .HasFilter("\"NormalizedEmail\" IS NOT NULL");

            entity.HasIndex(user => user.Email)
                  .IsUnique()
                  .HasDatabaseName("IX_AspNetUsers_Email_Unique")
                  .HasFilter("\"Email\" IS NOT NULL");
        });
    }
}