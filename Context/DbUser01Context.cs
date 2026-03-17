using System;
using System.Collections.Generic;
using AvaloniaApplication11.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApplication11.Context;

public partial class DbUser01Context : DbContext
{
    public DbUser01Context()
    {
    }

    public DbUser01Context(DbContextOptions<DbUser01Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Applicant> Applicants { get; set; }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<Employeer> Employeers { get; set; }

    public virtual DbSet<FormEducation> FormEducations { get; set; }

    public virtual DbSet<HistoryLogin> HistoryLogins { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<TypeLogin> TypeLogins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.200.10:5432; Database=db_user01; Username=user01; Password=1DixZmHr1rIXA3k6;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Applicant>(entity =>
        {
            entity.HasKey(e => e.IdCodeApplicant).HasName("applicant_pk");

            entity.ToTable("applicant");

            entity.Property(e => e.IdCodeApplicant)
                .HasDefaultValueSql("nextval('applicant_id_applicant_seq'::regclass)")
                .HasColumnName("id_code_applicant");
            entity.Property(e => e.Adress)
                .HasColumnType("character varying")
                .HasColumnName("adress");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.CodeApplicant)
                .ValueGeneratedOnAdd()
                .HasColumnName("code_applicant");
            entity.Property(e => e.Email)
                .HasColumnType("character varying")
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.PasportNumber)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasColumnName("pasport_number");
            entity.Property(e => e.PasportSeria)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("pasport_seria");
            entity.Property(e => e.Patronymic)
                .HasColumnType("character varying")
                .HasColumnName("patronymic");
            entity.Property(e => e.Phone)
                .HasColumnType("character varying")
                .HasColumnName("phone");
            entity.Property(e => e.Surname)
                .HasColumnType("character varying")
                .HasColumnName("surname");
        });

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.IdApplication).HasName("application_pk");

            entity.ToTable("application");

            entity.Property(e => e.IdApplication).HasColumnName("id_application");
            entity.Property(e => e.CodeApplicant).HasColumnName("code_applicant");
            entity.Property(e => e.EmpoyeerId).HasColumnName("empoyeer_id");
            entity.Property(e => e.OriginalDiploma).HasColumnName("original_diploma");
            entity.Property(e => e.OriginalPasport).HasColumnName("original_pasport");
            entity.Property(e => e.PersonalFileNumber)
                .HasColumnType("character varying")
                .HasColumnName("personal_file_number");
            entity.Property(e => e.Points).HasColumnName("points");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.TakeSpecialtyId).HasColumnName("take_specialty_id");
            entity.Property(e => e.TimeStart).HasColumnName("time_start");

            entity.HasOne(d => d.CodeApplicantNavigation).WithMany(p => p.Applications)
                .HasForeignKey(d => d.CodeApplicant)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("application_applicant_fk");

            entity.HasOne(d => d.Empoyeer).WithMany(p => p.Applications)
                .HasForeignKey(d => d.EmpoyeerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("application_employeer_fk");

            entity.HasOne(d => d.TakeSpecialty).WithMany(p => p.Applications)
                .HasForeignKey(d => d.TakeSpecialtyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("application_specialty_fk");
        });

        modelBuilder.Entity<Employeer>(entity =>
        {
            entity.HasKey(e => e.IdEmployeer).HasName("employeer_pk");

            entity.ToTable("employeer");

            entity.Property(e => e.IdEmployeer).HasColumnName("id_employeer");
            entity.Property(e => e.Login)
                .HasColumnType("character varying")
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.Pathronymic)
                .HasColumnType("character varying")
                .HasColumnName("pathronymic");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Surname)
                .HasColumnType("character varying")
                .HasColumnName("surname");

            entity.HasOne(d => d.Role).WithMany(p => p.Employeers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("employeer_role_fk");
        });

        modelBuilder.Entity<FormEducation>(entity =>
        {
            entity.HasKey(e => e.IdForm).HasName("form_education_pk");

            entity.ToTable("form_education");

            entity.Property(e => e.IdForm).HasColumnName("id_form");
            entity.Property(e => e.NameForm)
                .HasColumnType("character varying")
                .HasColumnName("name_form");
        });

        modelBuilder.Entity<HistoryLogin>(entity =>
        {
            entity.HasKey(e => e.IdHistoryLogin).HasName("history_login_pk");

            entity.ToTable("history_login");

            entity.Property(e => e.IdHistoryLogin).HasColumnName("id_history_login");
            entity.Property(e => e.EmployeerId).HasColumnName("employeer_id");
            entity.Property(e => e.LoginDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("login_date_time");
            entity.Property(e => e.TypeLoginId).HasColumnName("type_login_id");

            entity.HasOne(d => d.Employeer).WithMany(p => p.HistoryLogins)
                .HasForeignKey(d => d.EmployeerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("history_login_employeer_fk");

            entity.HasOne(d => d.TypeLogin).WithMany(p => p.HistoryLogins)
                .HasForeignKey(d => d.TypeLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("history_login_type_login_fk");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("role_pk");

            entity.ToTable("role");

            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.RoleName)
                .HasColumnType("character varying")
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasKey(e => e.IdSpecialty).HasName("specialty_pk");

            entity.ToTable("specialty");

            entity.Property(e => e.IdSpecialty).HasColumnName("id_specialty");
            entity.Property(e => e.Code)
                .HasColumnType("character varying")
                .HasColumnName("code");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.FormEducationId).HasColumnName("form_education_id");
            entity.Property(e => e.NameSpecialty)
                .HasColumnType("character varying")
                .HasColumnName("name_specialty");
            entity.Property(e => e.NumberSeats).HasColumnName("number_seats");

            entity.HasOne(d => d.FormEducation).WithMany(p => p.Specialties)
                .HasForeignKey(d => d.FormEducationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("specialty_form_education_fk");
        });

        modelBuilder.Entity<TypeLogin>(entity =>
        {
            entity.HasKey(e => e.IdTypeLogin).HasName("type_login_pk");

            entity.ToTable("type_login");

            entity.Property(e => e.IdTypeLogin)
                .ValueGeneratedNever()
                .HasColumnName("id_type_login");
            entity.Property(e => e.NameTypeLogin)
                .HasColumnType("character varying")
                .HasColumnName("name_type_login");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
