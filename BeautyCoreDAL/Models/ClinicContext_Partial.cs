using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyCoreDAL.Models
{
    public partial class ClinicContext
    {
        public virtual DbSet<SecEmpInPosition> SecEmpInPositions { get; set; }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SecEmpInPosition>(entity =>
            {
                entity.HasKey("EmpId", "PositionId");
                entity.ToTable("sec_EmpInPosition");
                entity.Property(e => e.EmpId).HasColumnName("emp_id");
                entity.Property(e => e.PositionId).HasColumnName("position_id");
                //.HasForeignKey("position_id")
                //.HasConstraintName("FK_sec_UserInPosition_sec_Position");
            });
        }
    }
}
