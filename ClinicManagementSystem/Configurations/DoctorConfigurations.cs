using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(k => k.Id);

            builder.Property(x => x.Id)
                .UseIdentityColumn();

            builder.Property(n => n.FullName)
                .IsRequired().HasMaxLength(100);

            builder.Property(n => n.Phone)
                .IsRequired().HasMaxLength(20);

            builder.HasIndex(e => e.Phone).IsUnique();


            builder.Property(n => n.Email)
                .IsRequired().HasMaxLength(100);

            builder.HasIndex(e => e.Email).IsUnique();

            builder.HasOne(c => c.DoctorClinic)
                .WithMany(d => d.ClinicDoctors)
                .HasForeignKey(i => i.ClinicID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
