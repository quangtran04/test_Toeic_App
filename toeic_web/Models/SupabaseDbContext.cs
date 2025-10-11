using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace toeic_web.Models;

public partial class SupabaseDbContext : DbContext
{
    public SupabaseDbContext()
    {
    }

    public SupabaseDbContext(DbContextOptions<SupabaseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLogEntry> AuditLogEntries { get; set; }

    public virtual DbSet<BaiDoc> BaiDocs { get; set; }

    public virtual DbSet<BaiHoc> BaiHocs { get; set; }

    public virtual DbSet<BaiNghe> BaiNghes { get; set; }

    public virtual DbSet<BaiViet> BaiViets { get; set; }

    public virtual DbSet<BaiVietHocVien> BaiVietHocViens { get; set; }

    public virtual DbSet<Bucket> Buckets { get; set; }

    public virtual DbSet<BucketsAnalytic> BucketsAnalytics { get; set; }

    public virtual DbSet<CauHoiDoc> CauHoiDocs { get; set; }

    public virtual DbSet<CauHoiNghe> CauHoiNghes { get; set; }

    public virtual DbSet<ChuDeBaiHoc> ChuDeBaiHocs { get; set; }

    public virtual DbSet<DangKyLoTrinh> DangKyLoTrinhs { get; set; }

    public virtual DbSet<DanhGiaAi> DanhGiaAis { get; set; }

    public virtual DbSet<DapAnDoc> DapAnDocs { get; set; }

    public virtual DbSet<DapAnNghe> DapAnNghes { get; set; }

    public virtual DbSet<FlowState> FlowStates { get; set; }

    public virtual DbSet<Identity> Identities { get; set; }

    public virtual DbSet<Instance> Instances { get; set; }

    public virtual DbSet<KetQuaBaiDoc> KetQuaBaiDocs { get; set; }

    public virtual DbSet<KetQuaBaiNghe> KetQuaBaiNghes { get; set; }

    public virtual DbSet<KtTienDo> KtTienDos { get; set; }

    public virtual DbSet<KyNangTrongTam> KyNangTrongTams { get; set; }

    public virtual DbSet<LichHocTap> LichHocTaps { get; set; }

    public virtual DbSet<LoTrinhCoSan> LoTrinhCoSans { get; set; }

    public virtual DbSet<LogHoatDong> LogHoatDongs { get; set; }

    public virtual DbSet<MfaAmrClaim> MfaAmrClaims { get; set; }

    public virtual DbSet<MfaChallenge> MfaChallenges { get; set; }

    public virtual DbSet<MfaFactor> MfaFactors { get; set; }

    public virtual DbSet<Migration> Migrations { get; set; }

    public virtual DbSet<MucTieuTheoNgay> MucTieuTheoNgays { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<OauthClient> OauthClients { get; set; }

    public virtual DbSet<Object> Objects { get; set; }

    public virtual DbSet<OneTimeToken> OneTimeTokens { get; set; }

    public virtual DbSet<Prefix> Prefixes { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<S3MultipartUpload> S3MultipartUploads { get; set; }

    public virtual DbSet<S3MultipartUploadsPart> S3MultipartUploadsParts { get; set; }

    public virtual DbSet<SamlProvider> SamlProviders { get; set; }

    public virtual DbSet<SamlRelayState> SamlRelayStates { get; set; }

    public virtual DbSet<SchemaMigration> SchemaMigrations { get; set; }

    public virtual DbSet<SchemaMigration1> SchemaMigrations1 { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<SsoDomain> SsoDomains { get; set; }

    public virtual DbSet<SsoProvider> SsoProviders { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<TienDoHocTap> TienDoHocTaps { get; set; }

    public virtual DbSet<TraLoiHocVienDoc> TraLoiHocVienDocs { get; set; }

    public virtual DbSet<TraLoiHocVienNghe> TraLoiHocVienNghes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VLichHocHomNay> VLichHocHomNays { get; set; }

    public virtual DbSet<VMucTieuHomNay> VMucTieuHomNays { get; set; }

    public virtual DbSet<VTongQuanTienDo> VTongQuanTienDos { get; set; }

    public virtual DbSet<VideoBaiHoc> VideoBaiHocs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=aws-1-ap-southeast-1.pooler.supabase.com;Port=6543;Username=postgres.cvjcqrqmehfmqwmzwise;Password=passwordAA123@+_;Database=postgres;SSL Mode=Require;Trust Server Certificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in" })
            .HasPostgresEnum("storage", "buckettype", new[] { "STANDARD", "ANALYTICS" })
            .HasPostgresExtension("extensions", "pg_stat_statements")
            .HasPostgresExtension("extensions", "pgcrypto")
            .HasPostgresExtension("extensions", "uuid-ossp")
            .HasPostgresExtension("graphql", "pg_graphql")
            .HasPostgresExtension("vault", "supabase_vault");

        modelBuilder.Entity<AuditLogEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_log_entries_pkey");

            entity.ToTable("audit_log_entries", "auth", tb => tb.HasComment("Auth: Audit trail for user actions."));

            entity.HasIndex(e => e.InstanceId, "audit_logs_instance_id_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.InstanceId).HasColumnName("instance_id");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(64)
                .HasDefaultValueSql("''::character varying")
                .HasColumnName("ip_address");
            entity.Property(e => e.Payload)
                .HasColumnType("json")
                .HasColumnName("payload");
        });

        modelBuilder.Entity<BaiDoc>(entity =>
        {
            entity.HasKey(e => e.MaBaiDoc).HasName("bai_doc_pkey");

            entity.ToTable("bai_doc");

            entity.Property(e => e.MaBaiDoc)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_doc");
            entity.Property(e => e.DoKho)
                .HasMaxLength(20)
                .HasColumnName("do_kho");
            entity.Property(e => e.DuongDanFileTxt)
                .HasMaxLength(500)
                .HasColumnName("duong_dan_file_txt");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NoiDung).HasColumnName("noi_dung");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(200)
                .HasColumnName("tieu_de");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.BaiDocs)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("bai_doc_ma_bai_fkey");
        });

        modelBuilder.Entity<BaiHoc>(entity =>
        {
            entity.HasKey(e => e.MaBai).HasName("bai_hoc_pkey");

            entity.ToTable("bai_hoc");

            entity.HasIndex(e => e.MaLoTrinh, "idx_bai_hoc_lo_trinh");

            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.MaLoTrinh)
                .HasMaxLength(10)
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.SoThuTu).HasColumnName("so_thu_tu");
            entity.Property(e => e.TenBai)
                .HasMaxLength(200)
                .HasColumnName("ten_bai");
            entity.Property(e => e.ThoiLuongPhut).HasColumnName("thoi_luong_phut");

            entity.HasOne(d => d.MaLoTrinhNavigation).WithMany(p => p.BaiHocs)
                .HasForeignKey(d => d.MaLoTrinh)
                .HasConstraintName("bai_hoc_ma_lo_trinh_fkey");
        });

        modelBuilder.Entity<BaiNghe>(entity =>
        {
            entity.HasKey(e => e.MaBaiNghe).HasName("bai_nghe_pkey");

            entity.ToTable("bai_nghe");

            entity.Property(e => e.MaBaiNghe)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_nghe");
            entity.Property(e => e.BanGhiAm).HasColumnName("ban_ghi_am");
            entity.Property(e => e.DoKho)
                .HasMaxLength(20)
                .HasColumnName("do_kho");
            entity.Property(e => e.DuongDanAudio)
                .HasMaxLength(500)
                .HasColumnName("duong_dan_audio");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(200)
                .HasColumnName("tieu_de");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.BaiNghes)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("bai_nghe_ma_bai_fkey");
        });

        modelBuilder.Entity<BaiViet>(entity =>
        {
            entity.HasKey(e => e.MaBaiViet).HasName("bai_viet_pkey");

            entity.ToTable("bai_viet");

            entity.Property(e => e.MaBaiViet)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_viet");
            entity.Property(e => e.BaiMau).HasColumnName("bai_mau");
            entity.Property(e => e.DeBai).HasColumnName("de_bai");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.SoTuToiDa).HasColumnName("so_tu_toi_da");
            entity.Property(e => e.SoTuToiThieu).HasColumnName("so_tu_toi_thieu");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(200)
                .HasColumnName("tieu_de");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.BaiViets)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("bai_viet_ma_bai_fkey");
        });

        modelBuilder.Entity<BaiVietHocVien>(entity =>
        {
            entity.HasKey(e => e.MaBaiVietHv).HasName("bai_viet_hoc_vien_pkey");

            entity.ToTable("bai_viet_hoc_vien");

            entity.Property(e => e.MaBaiVietHv).HasColumnName("ma_bai_viet_hv");
            entity.Property(e => e.Diem).HasColumnName("diem");
            entity.Property(e => e.MaBaiViet)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_viet");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayNop)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_nop");
            entity.Property(e => e.NhanXet).HasColumnName("nhan_xet");
            entity.Property(e => e.NoiDung).HasColumnName("noi_dung");
            entity.Property(e => e.SoTu).HasColumnName("so_tu");

            entity.HasOne(d => d.MaBaiVietNavigation).WithMany(p => p.BaiVietHocViens)
                .HasForeignKey(d => d.MaBaiViet)
                .HasConstraintName("bai_viet_hoc_vien_ma_bai_viet_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.BaiVietHocViens)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("bai_viet_hoc_vien_ma_nd_fkey");
        });

        modelBuilder.Entity<Bucket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("buckets_pkey");

            entity.ToTable("buckets", "storage");

            entity.HasIndex(e => e.Name, "bname").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllowedMimeTypes).HasColumnName("allowed_mime_types");
            entity.Property(e => e.AvifAutodetection)
                .HasDefaultValue(false)
                .HasColumnName("avif_autodetection");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FileSizeLimit).HasColumnName("file_size_limit");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Owner)
                .HasComment("Field is deprecated, use owner_id instead")
                .HasColumnName("owner");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.Public)
                .HasDefaultValue(false)
                .HasColumnName("public");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<BucketsAnalytic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("buckets_analytics_pkey");

            entity.ToTable("buckets_analytics", "storage");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Format)
                .HasDefaultValueSql("'ICEBERG'::text")
                .HasColumnName("format");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<CauHoiDoc>(entity =>
        {
            entity.HasKey(e => e.MaCauHoi).HasName("cau_hoi_doc_pkey");

            entity.ToTable("cau_hoi_doc");

            entity.HasIndex(e => e.MaBaiDoc, "idx_cau_hoi_doc");

            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.Diem)
                .HasDefaultValue(1)
                .HasColumnName("diem");
            entity.Property(e => e.GiaiThich).HasColumnName("giai_thich");
            entity.Property(e => e.MaBaiDoc)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_doc");
            entity.Property(e => e.NoiDungCauHoi).HasColumnName("noi_dung_cau_hoi");
            entity.Property(e => e.ThuTuHienThi).HasColumnName("thu_tu_hien_thi");

            entity.HasOne(d => d.MaBaiDocNavigation).WithMany(p => p.CauHoiDocs)
                .HasForeignKey(d => d.MaBaiDoc)
                .HasConstraintName("cau_hoi_doc_ma_bai_doc_fkey");
        });

        modelBuilder.Entity<CauHoiNghe>(entity =>
        {
            entity.HasKey(e => e.MaCauHoi).HasName("cau_hoi_nghe_pkey");

            entity.ToTable("cau_hoi_nghe");

            entity.HasIndex(e => e.MaBaiNghe, "idx_cau_hoi_nghe");

            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.Diem)
                .HasDefaultValue(1)
                .HasColumnName("diem");
            entity.Property(e => e.GiaiThich).HasColumnName("giai_thich");
            entity.Property(e => e.MaBaiNghe)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_nghe");
            entity.Property(e => e.NoiDungCauHoi).HasColumnName("noi_dung_cau_hoi");
            entity.Property(e => e.ThuTuHienThi).HasColumnName("thu_tu_hien_thi");

            entity.HasOne(d => d.MaBaiNgheNavigation).WithMany(p => p.CauHoiNghes)
                .HasForeignKey(d => d.MaBaiNghe)
                .HasConstraintName("cau_hoi_nghe_ma_bai_nghe_fkey");
        });

        modelBuilder.Entity<ChuDeBaiHoc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("chu_de_bai_hoc_pkey");

            entity.ToTable("chu_de_bai_hoc");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MaLoTrinh)
                .HasColumnType("character varying")
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.TenChuDe)
                .HasColumnType("character varying")
                .HasColumnName("ten_chu_de");

            entity.HasOne(d => d.MaLoTrinhNavigation).WithMany(p => p.ChuDeBaiHocs)
                .HasForeignKey(d => d.MaLoTrinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("chu_de_bai_hoc_ma_lo_trinh_fkey");
        });

        modelBuilder.Entity<DangKyLoTrinh>(entity =>
        {
            entity.HasKey(e => e.MaDangKy).HasName("dang_ky_lo_trinh_pkey");

            entity.ToTable("dang_ky_lo_trinh");

            entity.HasIndex(e => new { e.MaNd, e.MaLoTrinh }, "dang_ky_lo_trinh_ma_nd_ma_lo_trinh_key").IsUnique();

            entity.Property(e => e.MaDangKy).HasColumnName("ma_dang_ky");
            entity.Property(e => e.MaLoTrinh)
                .HasMaxLength(10)
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayDangKy)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_dang_ky");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Đang học'::character varying")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.MaLoTrinhNavigation).WithMany(p => p.DangKyLoTrinhs)
                .HasForeignKey(d => d.MaLoTrinh)
                .HasConstraintName("dang_ky_lo_trinh_ma_lo_trinh_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.DangKyLoTrinhs)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("dang_ky_lo_trinh_ma_nd_fkey");
        });

        modelBuilder.Entity<DanhGiaAi>(entity =>
        {
            entity.HasKey(e => e.MaDgai).HasName("danh_gia_ai_pkey");

            entity.ToTable("danh_gia_ai");

            entity.Property(e => e.MaDgai)
                .HasMaxLength(20)
                .HasColumnName("ma_dgai");
            entity.Property(e => e.DiemManh)
                .HasMaxLength(255)
                .HasColumnName("diem_manh");
            entity.Property(e => e.DiemSo).HasColumnName("diem_so");
            entity.Property(e => e.DiemYeu)
                .HasMaxLength(255)
                .HasColumnName("diem_yeu");
            entity.Property(e => e.DuDoanDiem).HasColumnName("du_doan_diem");
            entity.Property(e => e.GoiYCaiThien)
                .HasMaxLength(500)
                .HasColumnName("goi_y_cai_thien");
            entity.Property(e => e.MaBkt)
                .HasMaxLength(20)
                .HasColumnName("ma_bkt");
            entity.Property(e => e.MaNd)
                .HasMaxLength(50)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_danh_gia");
            entity.Property(e => e.SoCauDung).HasColumnName("so_cau_dung");
            entity.Property(e => e.TongCauHoi).HasColumnName("tong_cau_hoi");
            entity.Property(e => e.XepHangPhanTram).HasColumnName("xep_hang_phan_tram");

            entity.HasOne(d => d.MaBktNavigation).WithMany(p => p.DanhGiaAis)
                .HasForeignKey(d => d.MaBkt)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("danh_gia_ai_ma_bkt_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.DanhGiaAis)
                .HasForeignKey(d => d.MaNd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("danh_gia_ai_ma_nd_fkey");
        });

        modelBuilder.Entity<DapAnDoc>(entity =>
        {
            entity.HasKey(e => e.MaDapAn).HasName("dap_an_doc_pkey");

            entity.ToTable("dap_an_doc");

            entity.Property(e => e.MaDapAn).HasColumnName("ma_dap_an");
            entity.Property(e => e.LaDapAnDung)
                .HasDefaultValue(false)
                .HasColumnName("la_dap_an_dung");
            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.NhanDapAn)
                .HasMaxLength(1)
                .HasColumnName("nhan_dap_an");
            entity.Property(e => e.NoiDungDapAn).HasColumnName("noi_dung_dap_an");
            entity.Property(e => e.ThuTuHienThi).HasColumnName("thu_tu_hien_thi");

            entity.HasOne(d => d.MaCauHoiNavigation).WithMany(p => p.DapAnDocs)
                .HasForeignKey(d => d.MaCauHoi)
                .HasConstraintName("dap_an_doc_ma_cau_hoi_fkey");
        });

        modelBuilder.Entity<DapAnNghe>(entity =>
        {
            entity.HasKey(e => e.MaDapAn).HasName("dap_an_nghe_pkey");

            entity.ToTable("dap_an_nghe");

            entity.Property(e => e.MaDapAn).HasColumnName("ma_dap_an");
            entity.Property(e => e.LaDapAnDung)
                .HasDefaultValue(false)
                .HasColumnName("la_dap_an_dung");
            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.NhanDapAn)
                .HasMaxLength(1)
                .HasColumnName("nhan_dap_an");
            entity.Property(e => e.NoiDungDapAn).HasColumnName("noi_dung_dap_an");
            entity.Property(e => e.ThuTuHienThi).HasColumnName("thu_tu_hien_thi");

            entity.HasOne(d => d.MaCauHoiNavigation).WithMany(p => p.DapAnNghes)
                .HasForeignKey(d => d.MaCauHoi)
                .HasConstraintName("dap_an_nghe_ma_cau_hoi_fkey");
        });

        modelBuilder.Entity<FlowState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("flow_state_pkey");

            entity.ToTable("flow_state", "auth", tb => tb.HasComment("stores metadata for pkce logins"));

            entity.HasIndex(e => e.CreatedAt, "flow_state_created_at_idx").IsDescending();

            entity.HasIndex(e => e.AuthCode, "idx_auth_code");

            entity.HasIndex(e => new { e.UserId, e.AuthenticationMethod }, "idx_user_id_auth_method");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AuthCode).HasColumnName("auth_code");
            entity.Property(e => e.AuthCodeIssuedAt).HasColumnName("auth_code_issued_at");
            entity.Property(e => e.AuthenticationMethod).HasColumnName("authentication_method");
            entity.Property(e => e.CodeChallenge).HasColumnName("code_challenge");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.ProviderAccessToken).HasColumnName("provider_access_token");
            entity.Property(e => e.ProviderRefreshToken).HasColumnName("provider_refresh_token");
            entity.Property(e => e.ProviderType).HasColumnName("provider_type");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<Identity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("identities_pkey");

            entity.ToTable("identities", "auth", tb => tb.HasComment("Auth: Stores identities associated to a user."));

            entity.HasIndex(e => e.Email, "identities_email_idx").HasOperators(new[] { "text_pattern_ops" });

            entity.HasIndex(e => new { e.ProviderId, e.Provider }, "identities_provider_id_provider_unique").IsUnique();

            entity.HasIndex(e => e.UserId, "identities_user_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasComputedColumnSql("lower((identity_data ->> 'email'::text))", true)
                .HasComment("Auth: Email is a generated column that references the optional email property in the identity_data")
                .HasColumnName("email");
            entity.Property(e => e.IdentityData)
                .HasColumnType("jsonb")
                .HasColumnName("identity_data");
            entity.Property(e => e.LastSignInAt).HasColumnName("last_sign_in_at");
            entity.Property(e => e.Provider).HasColumnName("provider");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Identities)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("identities_user_id_fkey");
        });

        modelBuilder.Entity<Instance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("instances_pkey");

            entity.ToTable("instances", "auth", tb => tb.HasComment("Auth: Manages users across multiple sites."));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.RawBaseConfig).HasColumnName("raw_base_config");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.Uuid).HasColumnName("uuid");
        });

        modelBuilder.Entity<KetQuaBaiDoc>(entity =>
        {
            entity.HasKey(e => e.MaKetQua).HasName("ket_qua_bai_doc_pkey");

            entity.ToTable("ket_qua_bai_doc");

            entity.Property(e => e.MaKetQua).HasColumnName("ma_ket_qua");
            entity.Property(e => e.Diem).HasColumnName("diem");
            entity.Property(e => e.DiemToiDa).HasColumnName("diem_toi_da");
            entity.Property(e => e.LanLamThu)
                .HasDefaultValue(1)
                .HasColumnName("lan_lam_thu");
            entity.Property(e => e.MaBaiDoc)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_doc");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayNop)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_nop");
            entity.Property(e => e.PhanTram)
                .HasPrecision(5, 2)
                .HasColumnName("phan_tram");
            entity.Property(e => e.ThoiGianLamGiay).HasColumnName("thoi_gian_lam_giay");

            entity.HasOne(d => d.MaBaiDocNavigation).WithMany(p => p.KetQuaBaiDocs)
                .HasForeignKey(d => d.MaBaiDoc)
                .HasConstraintName("ket_qua_bai_doc_ma_bai_doc_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.KetQuaBaiDocs)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("ket_qua_bai_doc_ma_nd_fkey");
        });

        modelBuilder.Entity<KetQuaBaiNghe>(entity =>
        {
            entity.HasKey(e => e.MaKetQua).HasName("ket_qua_bai_nghe_pkey");

            entity.ToTable("ket_qua_bai_nghe");

            entity.Property(e => e.MaKetQua).HasColumnName("ma_ket_qua");
            entity.Property(e => e.Diem).HasColumnName("diem");
            entity.Property(e => e.DiemToiDa).HasColumnName("diem_toi_da");
            entity.Property(e => e.LanLamThu)
                .HasDefaultValue(1)
                .HasColumnName("lan_lam_thu");
            entity.Property(e => e.MaBaiNghe)
                .HasMaxLength(10)
                .HasColumnName("ma_bai_nghe");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayNop)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_nop");
            entity.Property(e => e.PhanTram)
                .HasPrecision(5, 2)
                .HasColumnName("phan_tram");
            entity.Property(e => e.ThoiGianLamGiay).HasColumnName("thoi_gian_lam_giay");

            entity.HasOne(d => d.MaBaiNgheNavigation).WithMany(p => p.KetQuaBaiNghes)
                .HasForeignKey(d => d.MaBaiNghe)
                .HasConstraintName("ket_qua_bai_nghe_ma_bai_nghe_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.KetQuaBaiNghes)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("ket_qua_bai_nghe_ma_nd_fkey");
        });

        modelBuilder.Entity<KtTienDo>(entity =>
        {
            entity.HasKey(e => e.MaBkt).HasName("kt_tien_do_pkey");

            entity.ToTable("kt_tien_do");

            entity.Property(e => e.MaBkt)
                .HasMaxLength(20)
                .HasColumnName("ma_bkt");
            entity.Property(e => e.DapAnPdf)
                .HasMaxLength(255)
                .HasColumnName("dap_an_pdf");
            entity.Property(e => e.DiemSo).HasColumnName("diem_so");
            entity.Property(e => e.FileDePdf)
                .HasMaxLength(255)
                .HasColumnName("file_de_pdf");
            entity.Property(e => e.MaNd)
                .HasMaxLength(50)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayLam)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_lam");
            entity.Property(e => e.TenBaiKt)
                .HasMaxLength(255)
                .HasColumnName("ten_bai_kt");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Chưa làm'::character varying")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.KtTienDos)
                .HasForeignKey(d => d.MaNd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kt_tien_do_ma_nd_fkey");
        });

        modelBuilder.Entity<KyNangTrongTam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ky_nang_trong_tam_pkey");

            entity.ToTable("ky_nang_trong_tam");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MaLoTrinh)
                .HasColumnType("character varying")
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.MucDoQuanTrong)
                .HasColumnType("character varying")
                .HasColumnName("muc_do_quan_trong");
            entity.Property(e => e.TenKyNang)
                .HasColumnType("character varying")
                .HasColumnName("ten_ky_nang");

            entity.HasOne(d => d.MaLoTrinhNavigation).WithMany(p => p.KyNangTrongTams)
                .HasForeignKey(d => d.MaLoTrinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ky_nang_trong_tam_ma_lo_trinh_fkey");
        });

        modelBuilder.Entity<LichHocTap>(entity =>
        {
            entity.HasKey(e => e.MaLich).HasName("lich_hoc_tap_pkey");

            entity.ToTable("lich_hoc_tap");

            entity.HasIndex(e => e.MaNd, "idx_lich_hoc_nguoi_dung");

            entity.Property(e => e.MaLich)
                .HasMaxLength(10)
                .HasColumnName("ma_lich");
            entity.Property(e => e.DaHoanThanh)
                .HasDefaultValue(false)
                .HasColumnName("da_hoan_thanh");
            entity.Property(e => e.LoaiNoiDung)
                .HasMaxLength(50)
                .HasColumnName("loai_noi_dung");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.MaLoTrinh)
                .HasMaxLength(10)
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.NgayHoanThanh)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_hoan_thanh");
            entity.Property(e => e.NgayHoc).HasColumnName("ngay_hoc");
            entity.Property(e => e.ThuTuNgay).HasColumnName("thu_tu_ngay");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(200)
                .HasColumnName("tieu_de");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Chưa mở khóa'::character varying")
                .HasColumnName("trang_thai");
            entity.Property(e => e.TuanHoc).HasColumnName("tuan_hoc");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.LichHocTaps)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("lich_hoc_tap_ma_bai_fkey");

            entity.HasOne(d => d.MaLoTrinhNavigation).WithMany(p => p.LichHocTaps)
                .HasForeignKey(d => d.MaLoTrinh)
                .HasConstraintName("lich_hoc_tap_ma_lo_trinh_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.LichHocTaps)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("lich_hoc_tap_ma_nd_fkey");
        });

        modelBuilder.Entity<LoTrinhCoSan>(entity =>
        {
            entity.HasKey(e => e.MaLoTrinh).HasName("lo_trinh_co_san_pkey");

            entity.ToTable("lo_trinh_co_san");

            entity.Property(e => e.MaLoTrinh)
                .HasMaxLength(10)
                .HasColumnName("ma_lo_trinh");
            entity.Property(e => e.CapDo)
                .HasMaxLength(20)
                .HasColumnName("cap_do");
            entity.Property(e => e.LoaiLoTrinh)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Chung'::character varying")
                .HasColumnName("loai_lo_trinh");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.MucTieuDiem).HasColumnName("muc_tieu_diem");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.TenLoTrinh)
                .HasMaxLength(100)
                .HasColumnName("ten_lo_trinh");
            entity.Property(e => e.ThoiGianDuKien)
                .HasMaxLength(50)
                .HasColumnName("thoi_gian_du_kien");
            entity.Property(e => e.TongSoBai).HasColumnName("tong_so_bai");
        });

        modelBuilder.Entity<LogHoatDong>(entity =>
        {
            entity.HasKey(e => e.MaLog).HasName("log_hoat_dong_pkey");

            entity.ToTable("log_hoat_dong");

            entity.Property(e => e.MaLog).HasColumnName("ma_log");
            entity.Property(e => e.DuLieuCu)
                .HasColumnType("jsonb")
                .HasColumnName("du_lieu_cu");
            entity.Property(e => e.DuLieuMoi)
                .HasColumnType("jsonb")
                .HasColumnName("du_lieu_moi");
            entity.Property(e => e.LoaiHoatDong)
                .HasMaxLength(50)
                .HasColumnName("loai_hoat_dong");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("thoi_gian");
        });

        modelBuilder.Entity<MfaAmrClaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("amr_id_pk");

            entity.ToTable("mfa_amr_claims", "auth", tb => tb.HasComment("auth: stores authenticator method reference claims for multi factor authentication"));

            entity.HasIndex(e => new { e.SessionId, e.AuthenticationMethod }, "mfa_amr_claims_session_id_authentication_method_pkey").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AuthenticationMethod).HasColumnName("authentication_method");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.Session).WithMany(p => p.MfaAmrClaims)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("mfa_amr_claims_session_id_fkey");
        });

        modelBuilder.Entity<MfaChallenge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mfa_challenges_pkey");

            entity.ToTable("mfa_challenges", "auth", tb => tb.HasComment("auth: stores metadata about challenge requests made"));

            entity.HasIndex(e => e.CreatedAt, "mfa_challenge_created_at_idx").IsDescending();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.FactorId).HasColumnName("factor_id");
            entity.Property(e => e.IpAddress).HasColumnName("ip_address");
            entity.Property(e => e.OtpCode).HasColumnName("otp_code");
            entity.Property(e => e.VerifiedAt).HasColumnName("verified_at");
            entity.Property(e => e.WebAuthnSessionData)
                .HasColumnType("jsonb")
                .HasColumnName("web_authn_session_data");

            entity.HasOne(d => d.Factor).WithMany(p => p.MfaChallenges)
                .HasForeignKey(d => d.FactorId)
                .HasConstraintName("mfa_challenges_auth_factor_id_fkey");
        });

        modelBuilder.Entity<MfaFactor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mfa_factors_pkey");

            entity.ToTable("mfa_factors", "auth", tb => tb.HasComment("auth: stores metadata about factors"));

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "factor_id_created_at_idx");

            entity.HasIndex(e => e.LastChallengedAt, "mfa_factors_last_challenged_at_key").IsUnique();

            entity.HasIndex(e => new { e.FriendlyName, e.UserId }, "mfa_factors_user_friendly_name_unique")
                .IsUnique()
                .HasFilter("(TRIM(BOTH FROM friendly_name) <> ''::text)");

            entity.HasIndex(e => e.UserId, "mfa_factors_user_id_idx");

            entity.HasIndex(e => new { e.UserId, e.Phone }, "unique_phone_factor_per_user").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.FriendlyName).HasColumnName("friendly_name");
            entity.Property(e => e.LastChallengedAt).HasColumnName("last_challenged_at");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Secret).HasColumnName("secret");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WebAuthnAaguid).HasColumnName("web_authn_aaguid");
            entity.Property(e => e.WebAuthnCredential)
                .HasColumnType("jsonb")
                .HasColumnName("web_authn_credential");

            entity.HasOne(d => d.User).WithMany(p => p.MfaFactors)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("mfa_factors_user_id_fkey");
        });

        modelBuilder.Entity<Migration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("migrations_pkey");

            entity.ToTable("migrations", "storage");

            entity.HasIndex(e => e.Name, "migrations_name_key").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ExecutedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("executed_at");
            entity.Property(e => e.Hash)
                .HasMaxLength(40)
                .HasColumnName("hash");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<MucTieuTheoNgay>(entity =>
        {
            entity.HasKey(e => e.MaMucTieu).HasName("muc_tieu_theo_ngay_pkey");

            entity.ToTable("muc_tieu_theo_ngay");

            entity.HasIndex(e => new { e.MaNd, e.NgayMucTieu }, "idx_muc_tieu_nguoi_dung_ngay");

            entity.HasIndex(e => new { e.MaNd, e.NgayMucTieu, e.LoaiMucTieu }, "muc_tieu_theo_ngay_ma_nd_ngay_muc_tieu_loai_muc_tieu_key").IsUnique();

            entity.Property(e => e.MaMucTieu).HasColumnName("ma_muc_tieu");
            entity.Property(e => e.DaHoanThanh)
                .HasDefaultValue(false)
                .HasColumnName("da_hoan_thanh");
            entity.Property(e => e.DonVi)
                .HasMaxLength(20)
                .HasColumnName("don_vi");
            entity.Property(e => e.GiaTriHienTai)
                .HasDefaultValue(0)
                .HasColumnName("gia_tri_hien_tai");
            entity.Property(e => e.GiaTriMucTieu).HasColumnName("gia_tri_muc_tieu");
            entity.Property(e => e.LoaiMucTieu)
                .HasMaxLength(50)
                .HasColumnName("loai_muc_tieu");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayMucTieu).HasColumnName("ngay_muc_tieu");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.MucTieuTheoNgays)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("muc_tieu_theo_ngay_ma_nd_fkey");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNd).HasName("nguoi_dung_pkey");

            entity.ToTable("nguoi_dung");

            entity.HasIndex(e => e.Email, "nguoi_dung_email_key").IsUnique();

            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.AnhDaiDien)
                .HasMaxLength(255)
                .HasColumnName("anh_dai_dien");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.LanDangNhapCuoi)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lan_dang_nhap_cuoi");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .HasColumnName("mat_khau");
            entity.Property(e => e.NgayDangKy)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_dang_ky");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasDefaultValueSql("'User'::character varying")
                .HasColumnName("vai_tro");
        });

        modelBuilder.Entity<OauthClient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("oauth_clients_pkey");

            entity.ToTable("oauth_clients", "auth");

            entity.HasIndex(e => e.ClientId, "oauth_clients_client_id_idx");

            entity.HasIndex(e => e.ClientId, "oauth_clients_client_id_key").IsUnique();

            entity.HasIndex(e => e.DeletedAt, "oauth_clients_deleted_at_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.ClientName).HasColumnName("client_name");
            entity.Property(e => e.ClientSecretHash).HasColumnName("client_secret_hash");
            entity.Property(e => e.ClientUri).HasColumnName("client_uri");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.GrantTypes).HasColumnName("grant_types");
            entity.Property(e => e.LogoUri).HasColumnName("logo_uri");
            entity.Property(e => e.RedirectUris).HasColumnName("redirect_uris");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Object>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("objects_pkey");

            entity.ToTable("objects", "storage");

            entity.HasIndex(e => new { e.BucketId, e.Name }, "bucketid_objname").IsUnique();

            entity.HasIndex(e => new { e.Name, e.BucketId, e.Level }, "idx_name_bucket_level_unique")
                .IsUnique()
                .UseCollation(new[] { "C", null, null });

            entity.HasIndex(e => new { e.BucketId, e.Name }, "idx_objects_bucket_id_name").UseCollation(new[] { null, "C" });

            entity.HasIndex(e => e.Name, "name_prefix_search").HasOperators(new[] { "text_pattern_ops" });

            entity.HasIndex(e => new { e.BucketId, e.Level, e.Name }, "objects_bucket_id_level_idx")
                .IsUnique()
                .UseCollation(new[] { null, null, "C" });

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BucketId).HasColumnName("bucket_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.LastAccessedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("last_accessed_at");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.Metadata)
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Owner)
                .HasComment("Field is deprecated, use owner_id instead")
                .HasColumnName("owner");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.PathTokens)
                .HasComputedColumnSql("string_to_array(name, '/'::text)", true)
                .HasColumnName("path_tokens");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserMetadata)
                .HasColumnType("jsonb")
                .HasColumnName("user_metadata");
            entity.Property(e => e.Version).HasColumnName("version");

            entity.HasOne(d => d.Bucket).WithMany(p => p.Objects)
                .HasForeignKey(d => d.BucketId)
                .HasConstraintName("objects_bucketId_fkey");
        });

        modelBuilder.Entity<OneTimeToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("one_time_tokens_pkey");

            entity.ToTable("one_time_tokens", "auth");

            entity.HasIndex(e => e.RelatesTo, "one_time_tokens_relates_to_hash_idx").HasMethod("hash");

            entity.HasIndex(e => e.TokenHash, "one_time_tokens_token_hash_hash_idx").HasMethod("hash");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.RelatesTo).HasColumnName("relates_to");
            entity.Property(e => e.TokenHash).HasColumnName("token_hash");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.OneTimeTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("one_time_tokens_user_id_fkey");
        });

        modelBuilder.Entity<Prefix>(entity =>
        {
            entity.HasKey(e => new { e.BucketId, e.Level, e.Name }).HasName("prefixes_pkey");

            entity.ToTable("prefixes", "storage");

            entity.Property(e => e.BucketId).HasColumnName("bucket_id");
            entity.Property(e => e.Level)
                .HasComputedColumnSql("storage.get_level(name)", true)
                .HasColumnName("level");
            entity.Property(e => e.Name)
                .UseCollation("C")
                .HasColumnName("name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Bucket).WithMany(p => p.Prefixes)
                .HasForeignKey(d => d.BucketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("prefixes_bucketId_fkey");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refresh_tokens_pkey");

            entity.ToTable("refresh_tokens", "auth", tb => tb.HasComment("Auth: Store of tokens used to refresh JWT tokens once they expire."));

            entity.HasIndex(e => e.InstanceId, "refresh_tokens_instance_id_idx");

            entity.HasIndex(e => new { e.InstanceId, e.UserId }, "refresh_tokens_instance_id_user_id_idx");

            entity.HasIndex(e => e.Parent, "refresh_tokens_parent_idx");

            entity.HasIndex(e => new { e.SessionId, e.Revoked }, "refresh_tokens_session_id_revoked_idx");

            entity.HasIndex(e => e.Token, "refresh_tokens_token_unique").IsUnique();

            entity.HasIndex(e => e.UpdatedAt, "refresh_tokens_updated_at_idx").IsDescending();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.InstanceId).HasColumnName("instance_id");
            entity.Property(e => e.Parent)
                .HasMaxLength(255)
                .HasColumnName("parent");
            entity.Property(e => e.Revoked).HasColumnName("revoked");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.Token)
                .HasMaxLength(255)
                .HasColumnName("token");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("user_id");

            entity.HasOne(d => d.Session).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("refresh_tokens_session_id_fkey");
        });

        modelBuilder.Entity<S3MultipartUpload>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("s3_multipart_uploads_pkey");

            entity.ToTable("s3_multipart_uploads", "storage");

            entity.HasIndex(e => new { e.BucketId, e.Key, e.CreatedAt }, "idx_multipart_uploads_list").UseCollation(new[] { null, "C", null });

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BucketId).HasColumnName("bucket_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.InProgressSize)
                .HasDefaultValue(0L)
                .HasColumnName("in_progress_size");
            entity.Property(e => e.Key)
                .UseCollation("C")
                .HasColumnName("key");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.UploadSignature).HasColumnName("upload_signature");
            entity.Property(e => e.UserMetadata)
                .HasColumnType("jsonb")
                .HasColumnName("user_metadata");
            entity.Property(e => e.Version).HasColumnName("version");

            entity.HasOne(d => d.Bucket).WithMany(p => p.S3MultipartUploads)
                .HasForeignKey(d => d.BucketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("s3_multipart_uploads_bucket_id_fkey");
        });

        modelBuilder.Entity<S3MultipartUploadsPart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("s3_multipart_uploads_parts_pkey");

            entity.ToTable("s3_multipart_uploads_parts", "storage");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.BucketId).HasColumnName("bucket_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Etag).HasColumnName("etag");
            entity.Property(e => e.Key)
                .UseCollation("C")
                .HasColumnName("key");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.PartNumber).HasColumnName("part_number");
            entity.Property(e => e.Size)
                .HasDefaultValue(0L)
                .HasColumnName("size");
            entity.Property(e => e.UploadId).HasColumnName("upload_id");
            entity.Property(e => e.Version).HasColumnName("version");

            entity.HasOne(d => d.Bucket).WithMany(p => p.S3MultipartUploadsParts)
                .HasForeignKey(d => d.BucketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("s3_multipart_uploads_parts_bucket_id_fkey");

            entity.HasOne(d => d.Upload).WithMany(p => p.S3MultipartUploadsParts)
                .HasForeignKey(d => d.UploadId)
                .HasConstraintName("s3_multipart_uploads_parts_upload_id_fkey");
        });

        modelBuilder.Entity<SamlProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("saml_providers_pkey");

            entity.ToTable("saml_providers", "auth", tb => tb.HasComment("Auth: Manages SAML Identity Provider connections."));

            entity.HasIndex(e => e.EntityId, "saml_providers_entity_id_key").IsUnique();

            entity.HasIndex(e => e.SsoProviderId, "saml_providers_sso_provider_id_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AttributeMapping)
                .HasColumnType("jsonb")
                .HasColumnName("attribute_mapping");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.MetadataUrl).HasColumnName("metadata_url");
            entity.Property(e => e.MetadataXml).HasColumnName("metadata_xml");
            entity.Property(e => e.NameIdFormat).HasColumnName("name_id_format");
            entity.Property(e => e.SsoProviderId).HasColumnName("sso_provider_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.SsoProvider).WithMany(p => p.SamlProviders)
                .HasForeignKey(d => d.SsoProviderId)
                .HasConstraintName("saml_providers_sso_provider_id_fkey");
        });

        modelBuilder.Entity<SamlRelayState>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("saml_relay_states_pkey");

            entity.ToTable("saml_relay_states", "auth", tb => tb.HasComment("Auth: Contains SAML Relay State information for each Service Provider initiated login."));

            entity.HasIndex(e => e.CreatedAt, "saml_relay_states_created_at_idx").IsDescending();

            entity.HasIndex(e => e.ForEmail, "saml_relay_states_for_email_idx");

            entity.HasIndex(e => e.SsoProviderId, "saml_relay_states_sso_provider_id_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.FlowStateId).HasColumnName("flow_state_id");
            entity.Property(e => e.ForEmail).HasColumnName("for_email");
            entity.Property(e => e.RedirectTo).HasColumnName("redirect_to");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.SsoProviderId).HasColumnName("sso_provider_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.FlowState).WithMany(p => p.SamlRelayStates)
                .HasForeignKey(d => d.FlowStateId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("saml_relay_states_flow_state_id_fkey");

            entity.HasOne(d => d.SsoProvider).WithMany(p => p.SamlRelayStates)
                .HasForeignKey(d => d.SsoProviderId)
                .HasConstraintName("saml_relay_states_sso_provider_id_fkey");
        });

        modelBuilder.Entity<SchemaMigration>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("schema_migrations_pkey");

            entity.ToTable("schema_migrations", "auth", tb => tb.HasComment("Auth: Manages updates to the auth system."));

            entity.Property(e => e.Version)
                .HasMaxLength(255)
                .HasColumnName("version");
        });

        modelBuilder.Entity<SchemaMigration1>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("schema_migrations_pkey");

            entity.ToTable("schema_migrations", "realtime");

            entity.Property(e => e.Version)
                .ValueGeneratedNever()
                .HasColumnName("version");
            entity.Property(e => e.InsertedAt)
                .HasColumnType("timestamp(0) without time zone")
                .HasColumnName("inserted_at");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sessions_pkey");

            entity.ToTable("sessions", "auth", tb => tb.HasComment("Auth: Stores session data associated to a user."));

            entity.HasIndex(e => e.NotAfter, "sessions_not_after_idx").IsDescending();

            entity.HasIndex(e => e.UserId, "sessions_user_id_idx");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "user_id_created_at_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.FactorId).HasColumnName("factor_id");
            entity.Property(e => e.Ip).HasColumnName("ip");
            entity.Property(e => e.NotAfter)
                .HasComment("Auth: Not after is a nullable column that contains a timestamp after which the session should be regarded as expired.")
                .HasColumnName("not_after");
            entity.Property(e => e.RefreshedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("refreshed_at");
            entity.Property(e => e.Tag).HasColumnName("tag");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Sessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("sessions_user_id_fkey");
        });

        modelBuilder.Entity<SsoDomain>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sso_domains_pkey");

            entity.ToTable("sso_domains", "auth", tb => tb.HasComment("Auth: Manages SSO email address domain mapping to an SSO Identity Provider."));

            entity.HasIndex(e => e.SsoProviderId, "sso_domains_sso_provider_id_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Domain).HasColumnName("domain");
            entity.Property(e => e.SsoProviderId).HasColumnName("sso_provider_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.SsoProvider).WithMany(p => p.SsoDomains)
                .HasForeignKey(d => d.SsoProviderId)
                .HasConstraintName("sso_domains_sso_provider_id_fkey");
        });

        modelBuilder.Entity<SsoProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sso_providers_pkey");

            entity.ToTable("sso_providers", "auth", tb => tb.HasComment("Auth: Manages SSO identity provider information; see saml_providers for SAML."));

            entity.HasIndex(e => e.ResourceId, "sso_providers_resource_id_pattern_idx").HasOperators(new[] { "text_pattern_ops" });

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Disabled).HasColumnName("disabled");
            entity.Property(e => e.ResourceId)
                .HasComment("Auth: Uniquely identifies a SSO provider according to a user-chosen resource ID (case insensitive), useful in infrastructure as code.")
                .HasColumnName("resource_id");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_subscription");

            entity.ToTable("subscription", "realtime");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Claims)
                .HasColumnType("jsonb")
                .HasColumnName("claims");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("timezone('utc'::text, now())")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
        });

        modelBuilder.Entity<TienDoHocTap>(entity =>
        {
            entity.HasKey(e => e.MaTienDo).HasName("tien_do_hoc_tap_pkey");

            entity.ToTable("tien_do_hoc_tap");

            entity.HasIndex(e => e.MaBai, "idx_tien_do_bai_hoc");

            entity.HasIndex(e => e.MaNd, "idx_tien_do_nguoi_dung");

            entity.HasIndex(e => new { e.MaNd, e.MaBai }, "tien_do_hoc_tap_ma_nd_ma_bai_key").IsUnique();

            entity.Property(e => e.MaTienDo).HasColumnName("ma_tien_do");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_cap_nhat");
            entity.Property(e => e.NgayHoanThanh)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_hoan_thanh");
            entity.Property(e => e.PhanTramHoanThanh)
                .HasDefaultValue(0)
                .HasColumnName("phan_tram_hoan_thanh");
            entity.Property(e => e.ThoiGianHocPhut)
                .HasDefaultValue(0)
                .HasColumnName("thoi_gian_hoc_phut");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Chưa bắt đầu'::character varying")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.TienDoHocTaps)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("tien_do_hoc_tap_ma_bai_fkey");

            entity.HasOne(d => d.MaNdNavigation).WithMany(p => p.TienDoHocTaps)
                .HasForeignKey(d => d.MaNd)
                .HasConstraintName("tien_do_hoc_tap_ma_nd_fkey");
        });

        modelBuilder.Entity<TraLoiHocVienDoc>(entity =>
        {
            entity.HasKey(e => e.MaTraLoi).HasName("tra_loi_hoc_vien_doc_pkey");

            entity.ToTable("tra_loi_hoc_vien_doc");

            entity.Property(e => e.MaTraLoi).HasColumnName("ma_tra_loi");
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.MaDapAnChon).HasColumnName("ma_dap_an_chon");
            entity.Property(e => e.MaKetQua).HasColumnName("ma_ket_qua");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");

            entity.HasOne(d => d.MaCauHoiNavigation).WithMany(p => p.TraLoiHocVienDocs)
                .HasForeignKey(d => d.MaCauHoi)
                .HasConstraintName("tra_loi_hoc_vien_doc_ma_cau_hoi_fkey");

            entity.HasOne(d => d.MaDapAnChonNavigation).WithMany(p => p.TraLoiHocVienDocs)
                .HasForeignKey(d => d.MaDapAnChon)
                .HasConstraintName("tra_loi_hoc_vien_doc_ma_dap_an_chon_fkey");

            entity.HasOne(d => d.MaKetQuaNavigation).WithMany(p => p.TraLoiHocVienDocs)
                .HasForeignKey(d => d.MaKetQua)
                .HasConstraintName("tra_loi_hoc_vien_doc_ma_ket_qua_fkey");
        });

        modelBuilder.Entity<TraLoiHocVienNghe>(entity =>
        {
            entity.HasKey(e => e.MaTraLoi).HasName("tra_loi_hoc_vien_nghe_pkey");

            entity.ToTable("tra_loi_hoc_vien_nghe");

            entity.Property(e => e.MaTraLoi).HasColumnName("ma_tra_loi");
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.MaCauHoi)
                .HasMaxLength(10)
                .HasColumnName("ma_cau_hoi");
            entity.Property(e => e.MaDapAnChon).HasColumnName("ma_dap_an_chon");
            entity.Property(e => e.MaKetQua).HasColumnName("ma_ket_qua");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");

            entity.HasOne(d => d.MaCauHoiNavigation).WithMany(p => p.TraLoiHocVienNghes)
                .HasForeignKey(d => d.MaCauHoi)
                .HasConstraintName("tra_loi_hoc_vien_nghe_ma_cau_hoi_fkey");

            entity.HasOne(d => d.MaDapAnChonNavigation).WithMany(p => p.TraLoiHocVienNghes)
                .HasForeignKey(d => d.MaDapAnChon)
                .HasConstraintName("tra_loi_hoc_vien_nghe_ma_dap_an_chon_fkey");

            entity.HasOne(d => d.MaKetQuaNavigation).WithMany(p => p.TraLoiHocVienNghes)
                .HasForeignKey(d => d.MaKetQua)
                .HasConstraintName("tra_loi_hoc_vien_nghe_ma_ket_qua_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users", "auth", tb => tb.HasComment("Auth: Stores user login data within a secure schema."));

            entity.HasIndex(e => e.ConfirmationToken, "confirmation_token_idx")
                .IsUnique()
                .HasFilter("((confirmation_token)::text !~ '^[0-9 ]*$'::text)");

            entity.HasIndex(e => e.EmailChangeTokenCurrent, "email_change_token_current_idx")
                .IsUnique()
                .HasFilter("((email_change_token_current)::text !~ '^[0-9 ]*$'::text)");

            entity.HasIndex(e => e.EmailChangeTokenNew, "email_change_token_new_idx")
                .IsUnique()
                .HasFilter("((email_change_token_new)::text !~ '^[0-9 ]*$'::text)");

            entity.HasIndex(e => e.ReauthenticationToken, "reauthentication_token_idx")
                .IsUnique()
                .HasFilter("((reauthentication_token)::text !~ '^[0-9 ]*$'::text)");

            entity.HasIndex(e => e.RecoveryToken, "recovery_token_idx")
                .IsUnique()
                .HasFilter("((recovery_token)::text !~ '^[0-9 ]*$'::text)");

            entity.HasIndex(e => e.Email, "users_email_partial_key")
                .IsUnique()
                .HasFilter("(is_sso_user = false)");

            entity.HasIndex(e => e.InstanceId, "users_instance_id_idx");

            entity.HasIndex(e => e.IsAnonymous, "users_is_anonymous_idx");

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Aud)
                .HasMaxLength(255)
                .HasColumnName("aud");
            entity.Property(e => e.BannedUntil).HasColumnName("banned_until");
            entity.Property(e => e.ConfirmationSentAt).HasColumnName("confirmation_sent_at");
            entity.Property(e => e.ConfirmationToken)
                .HasMaxLength(255)
                .HasColumnName("confirmation_token");
            entity.Property(e => e.ConfirmedAt)
                .HasComputedColumnSql("LEAST(email_confirmed_at, phone_confirmed_at)", true)
                .HasColumnName("confirmed_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.EmailChange)
                .HasMaxLength(255)
                .HasColumnName("email_change");
            entity.Property(e => e.EmailChangeConfirmStatus)
                .HasDefaultValue((short)0)
                .HasColumnName("email_change_confirm_status");
            entity.Property(e => e.EmailChangeSentAt).HasColumnName("email_change_sent_at");
            entity.Property(e => e.EmailChangeTokenCurrent)
                .HasMaxLength(255)
                .HasDefaultValueSql("''::character varying")
                .HasColumnName("email_change_token_current");
            entity.Property(e => e.EmailChangeTokenNew)
                .HasMaxLength(255)
                .HasColumnName("email_change_token_new");
            entity.Property(e => e.EmailConfirmedAt).HasColumnName("email_confirmed_at");
            entity.Property(e => e.EncryptedPassword)
                .HasMaxLength(255)
                .HasColumnName("encrypted_password");
            entity.Property(e => e.InstanceId).HasColumnName("instance_id");
            entity.Property(e => e.InvitedAt).HasColumnName("invited_at");
            entity.Property(e => e.IsAnonymous)
                .HasDefaultValue(false)
                .HasColumnName("is_anonymous");
            entity.Property(e => e.IsSsoUser)
                .HasDefaultValue(false)
                .HasComment("Auth: Set this column to true when the account comes from SSO. These accounts can have duplicate emails.")
                .HasColumnName("is_sso_user");
            entity.Property(e => e.IsSuperAdmin).HasColumnName("is_super_admin");
            entity.Property(e => e.LastSignInAt).HasColumnName("last_sign_in_at");
            entity.Property(e => e.Phone)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("phone");
            entity.Property(e => e.PhoneChange)
                .HasDefaultValueSql("''::character varying")
                .HasColumnName("phone_change");
            entity.Property(e => e.PhoneChangeSentAt).HasColumnName("phone_change_sent_at");
            entity.Property(e => e.PhoneChangeToken)
                .HasMaxLength(255)
                .HasDefaultValueSql("''::character varying")
                .HasColumnName("phone_change_token");
            entity.Property(e => e.PhoneConfirmedAt).HasColumnName("phone_confirmed_at");
            entity.Property(e => e.RawAppMetaData)
                .HasColumnType("jsonb")
                .HasColumnName("raw_app_meta_data");
            entity.Property(e => e.RawUserMetaData)
                .HasColumnType("jsonb")
                .HasColumnName("raw_user_meta_data");
            entity.Property(e => e.ReauthenticationSentAt).HasColumnName("reauthentication_sent_at");
            entity.Property(e => e.ReauthenticationToken)
                .HasMaxLength(255)
                .HasDefaultValueSql("''::character varying")
                .HasColumnName("reauthentication_token");
            entity.Property(e => e.RecoverySentAt).HasColumnName("recovery_sent_at");
            entity.Property(e => e.RecoveryToken)
                .HasMaxLength(255)
                .HasColumnName("recovery_token");
            entity.Property(e => e.Role)
                .HasMaxLength(255)
                .HasColumnName("role");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<VLichHocHomNay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_lich_hoc_hom_nay");

            entity.Property(e => e.DaHoanThanh).HasColumnName("da_hoan_thanh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.LoaiNoiDung)
                .HasMaxLength(50)
                .HasColumnName("loai_noi_dung");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.TenBai)
                .HasMaxLength(200)
                .HasColumnName("ten_bai");
            entity.Property(e => e.TenLoTrinh)
                .HasMaxLength(100)
                .HasColumnName("ten_lo_trinh");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(200)
                .HasColumnName("tieu_de");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("trang_thai");
        });

        modelBuilder.Entity<VMucTieuHomNay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_muc_tieu_hom_nay");

            entity.Property(e => e.DaHoanThanh).HasColumnName("da_hoan_thanh");
            entity.Property(e => e.DonVi)
                .HasMaxLength(20)
                .HasColumnName("don_vi");
            entity.Property(e => e.GiaTriHienTai).HasColumnName("gia_tri_hien_tai");
            entity.Property(e => e.GiaTriMucTieu).HasColumnName("gia_tri_muc_tieu");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.LoaiMucTieu)
                .HasMaxLength(50)
                .HasColumnName("loai_muc_tieu");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.PhanTramHoanThanh).HasColumnName("phan_tram_hoan_thanh");
        });

        modelBuilder.Entity<VTongQuanTienDo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_tong_quan_tien_do");

            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.MaNd)
                .HasMaxLength(10)
                .HasColumnName("ma_nd");
            entity.Property(e => e.PhanTramHoanThanh).HasColumnName("phan_tram_hoan_thanh");
            entity.Property(e => e.SoBaiHoanThanh).HasColumnName("so_bai_hoan_thanh");
            entity.Property(e => e.TenLoTrinh)
                .HasMaxLength(100)
                .HasColumnName("ten_lo_trinh");
            entity.Property(e => e.TongSoBai).HasColumnName("tong_so_bai");
            entity.Property(e => e.TongThoiGianHoc).HasColumnName("tong_thoi_gian_hoc");
        });

        modelBuilder.Entity<VideoBaiHoc>(entity =>
        {
            entity.HasKey(e => e.MaVideo).HasName("video_bai_hoc_pkey");

            entity.ToTable("video_bai_hoc");

            entity.Property(e => e.MaVideo)
                .HasMaxLength(10)
                .HasColumnName("ma_video");
            entity.Property(e => e.DuongDanVideo)
                .HasMaxLength(500)
                .HasColumnName("duong_dan_video");
            entity.Property(e => e.MaBai)
                .HasMaxLength(10)
                .HasColumnName("ma_bai");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.ThoiLuongGiay).HasColumnName("thoi_luong_giay");
            entity.Property(e => e.TieuDeVideo)
                .HasMaxLength(200)
                .HasColumnName("tieu_de_video");

            entity.HasOne(d => d.MaBaiNavigation).WithMany(p => p.VideoBaiHocs)
                .HasForeignKey(d => d.MaBai)
                .HasConstraintName("video_bai_hoc_ma_bai_fkey");
        });
        modelBuilder.HasSequence<int>("seq_schema_version", "graphql").IsCyclic();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
