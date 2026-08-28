using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentCar.Core.Entities;

namespace RentCar.Data.Configurations
{
    public class CarConfiguration: IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.Property(c => c.Plate).HasMaxLength(10).IsRequired();
            builder.Property(c => c.Brand).HasMaxLength(30).IsRequired();
            builder.Property(c=>c.Model).HasMaxLength(30).IsRequired();
            builder.Property(c => c.FuelType).HasMaxLength(30).IsRequired();
            builder.Property(c => c.TransmissionType).HasMaxLength(30).IsRequired();
            builder.Property(c=>c.DailyPrice).HasColumnType("decimal(18,2)");
        }
    }
}
