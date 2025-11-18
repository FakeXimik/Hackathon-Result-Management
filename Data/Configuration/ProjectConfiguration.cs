using HackathonApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HackathonApp.Data.Configuration
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        // Set up validation
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            //.HasKey - Set up primary key
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedNever();

            builder.Property(p => p.TeamName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.ProjectName)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.EventDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.Score)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(p => p.Members)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(p => p.Captain)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
