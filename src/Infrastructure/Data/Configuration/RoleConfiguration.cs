using System;
using CinemaBooking.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class RoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public static readonly Guid VisitorId = Guid.Parse("8d1c3f0e-6a51-4c6e-9a5e-1b0f3a7c2d01");
    public static readonly Guid WorkerId  = Guid.Parse("8d1c3f0e-6a51-4c6e-9a5e-1b0f3a7c2d02");
    public static readonly Guid AdminId   = Guid.Parse("8d1c3f0e-6a51-4c6e-9a5e-1b0f3a7c2d03");

    public void Configure(EntityTypeBuilder<AppRole> b)
    {
        // Fixed Id and ConcurrencyStamp, otherwise every new migration would contain role updates
        b.HasData(
            new AppRole { Id = VisitorId, Name = "Visitor", NormalizedName = "VISITOR", ConcurrencyStamp = "role-visitor" },
            new AppRole { Id = WorkerId,  Name = "Worker",  NormalizedName = "WORKER",  ConcurrencyStamp = "role-worker" },
            new AppRole { Id = AdminId,   Name = "Admin",   NormalizedName = "ADMIN",   ConcurrencyStamp = "role-admin" });
    }
}
