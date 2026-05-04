using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Session_04_EF_CORE.Models;

namespace Session_04_EF_CORE.Configurations
{
    public class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Employee> builder)
        {
            builder.OwnsOne(E => E.Address);


            builder.Property(E => E.Id).UseIdentityColumn(1, 1);

            builder.Property(E => E.Name)
                   .HasColumnName("EmpName")
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            //builder.Property(E => E.Address)
            //       .HasColumnType("nvarchar")
            //       .HasMaxLength(200);


            builder.Property(E => E.BirthDate)
                   .HasDefaultValue(DateTime.Now);


        
        }
    }
}
