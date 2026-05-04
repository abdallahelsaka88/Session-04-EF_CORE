using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Session_04_EF_CORE.Models;

namespace Session_04_EF_CORE.Configurations
{
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
        {
            builder.Property(D=>D.Id).UseIdentityColumn(1, 1);


            builder.Property(D => D.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(100)
                   .HasColumnName("DeptName");

            builder.OwnsOne(D => D.Address);

            builder.HasMany(D => D.Employees)
                   .WithOne(E => E.WorkFor)
                   .HasForeignKey(E => E.DeptId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
