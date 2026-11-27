using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BeautyCoreDAL.Models;

public partial class ClinicContext : DbContext
{
    public ClinicContext()
    {
    }

    public ClinicContext(DbContextOptions<ClinicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Empp010> Empp010s { get; set; }

    public virtual DbSet<HealDetail> HealDetails { get; set; }

    public virtual DbSet<HealItem> HealItems { get; set; }

    public virtual DbSet<HealMaster> HealMasters { get; set; }

    public virtual DbSet<SecApp> SecApps { get; set; }

    public virtual DbSet<SecPosition> SecPositions { get; set; }

    public virtual DbSet<SecPositionsApp> SecPositionsApps { get; set; }

    public virtual DbSet<SecPriorityLevel> SecPriorityLevels { get; set; }

    public virtual DbSet<SecUsersApp> SecUsersApps { get; set; }

    public virtual DbSet<SysBloodType> SysBloodTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:defaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Chinese_Taiwan_Stroke_CI_AS");

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustId);

            entity.ToTable("customer", tb => tb.HasComment("客戶基本資料"));

            entity.Property(e => e.CustId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("客戶代碼")
                .HasColumnName("cust_id");
            entity.Property(e => e.AccountDisabled).HasColumnName("account_disabled");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasComment("地址")
                .HasColumnName("address");
            entity.Property(e => e.AllergicMedicines)
                .HasMaxLength(250)
                .HasComment("過敏的藥物種類?")
                .HasColumnName("allergic_medicines");
            entity.Property(e => e.Birthday)
                .HasComment("生日")
                .HasColumnName("birthday");
            entity.Property(e => e.BloodType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("血型")
                .HasColumnName("blood_type");
            entity.Property(e => e.BowelMovement)
                .HasMaxLength(50)
                .HasColumnName("bowel_movement");
            entity.Property(e => e.CatCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cat_code");
            entity.Property(e => e.ChildrenBoy)
                .HasComment("小孩數(男)")
                .HasColumnName("children_boy");
            entity.Property(e => e.ChildrenGirl)
                .HasComment("小孩數(女)")
                .HasColumnName("children_girl");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CreateId)
                .HasMaxLength(30)
                .HasColumnName("create_id");
            entity.Property(e => e.CustAlias)
                .HasMaxLength(50)
                .HasColumnName("cust_alias");
            entity.Property(e => e.CustCatName)
                .HasMaxLength(20)
                .HasComment("客戶分類")
                .HasColumnName("cust_cat_name");
            entity.Property(e => e.CustName)
                .HasMaxLength(20)
                .HasComment("客戶姓名")
                .HasColumnName("cust_name");
            entity.Property(e => e.DocDisposed)
                .HasDefaultValue(false)
                .HasColumnName("doc_disposed");
            entity.Property(e => e.DocRetained)
                .HasDefaultValue(false)
                .HasColumnName("doc_retained");
            entity.Property(e => e.DocRetainedDate)
                .HasColumnType("datetime")
                .HasColumnName("doc_retained_date");
            entity.Property(e => e.DocRetainedReason)
                .HasMaxLength(100)
                .HasColumnName("doc_retained_reason");
            entity.Property(e => e.DocRetainedUser)
                .HasMaxLength(60)
                .HasColumnName("doc_retained_user");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstOrderNum)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("first_order_num");
            entity.Property(e => e.FrequenterDate).HasColumnName("frequenter_date");
            entity.Property(e => e.FromEditorName).HasMaxLength(20);
            entity.Property(e => e.HealthDisease1).HasColumnName("health_disease1");
            entity.Property(e => e.HealthDisease2).HasColumnName("health_disease2");
            entity.Property(e => e.HealthDisease3).HasColumnName("health_disease3");
            entity.Property(e => e.HealthDisease4).HasColumnName("health_disease4");
            entity.Property(e => e.HealthDisease5).HasColumnName("health_disease5");
            entity.Property(e => e.HealthDisease6).HasColumnName("health_disease6");
            entity.Property(e => e.HealthStatusOther)
                .HasMaxLength(50)
                .HasColumnName("health_status_other");
            entity.Property(e => e.Height)
                .HasComment("身高")
                .HasColumnType("decimal(5, 1)")
                .HasColumnName("height");
            entity.Property(e => e.ImgId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("img_id");
            entity.Property(e => e.ImproveAcne).HasColumnName("improve_acne");
            entity.Property(e => e.ImproveAllergy).HasColumnName("improve_allergy");
            entity.Property(e => e.ImproveDarkskin).HasColumnName("improve_darkskin");
            entity.Property(e => e.ImproveDehydrate).HasColumnName("improve_dehydrate");
            entity.Property(e => e.ImproveNevus).HasColumnName("improve_nevus");
            entity.Property(e => e.ImproveOthers)
                .HasMaxLength(100)
                .HasColumnName("improve_others");
            entity.Property(e => e.ImprovePock).HasColumnName("improve_pock");
            entity.Property(e => e.ImprovePore).HasColumnName("improve_pore");
            entity.Property(e => e.ImproveSpot).HasColumnName("improve_spot");
            entity.Property(e => e.ImproveWrinkle).HasColumnName("improve_wrinkle");
            entity.Property(e => e.InitTreatmentDate)
                .HasComment("初診日期")
                .HasColumnName("init_treatment_date");
            entity.Property(e => e.InsuranceType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("insurance_type");
            entity.Property(e => e.IsFrequenter).HasColumnName("is_frequenter");
            entity.Property(e => e.IsSms).HasColumnName("is_sms");
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(50)
                .HasComment("婚姻狀況")
                .HasColumnName("marital_status");
            entity.Property(e => e.McDays).HasColumnName("mc_days");
            entity.Property(e => e.McLastDate).HasColumnName("mc_last_date");
            entity.Property(e => e.MedAllergic)
                .HasComment("藥物過敏?")
                .HasColumnName("med_allergic");
            entity.Property(e => e.NationalId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("身份證")
                .HasColumnName("national_id");
            entity.Property(e => e.PhoneHome)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("家裡電話")
                .HasColumnName("phone_home");
            entity.Property(e => e.PhoneMobile)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("手機")
                .HasColumnName("phone_mobile");
            entity.Property(e => e.PhoneWork)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("公司電話")
                .HasColumnName("phone_work");
            entity.Property(e => e.PkeyNonorderCat).HasColumnName("pkey_nonorder_cat");
            entity.Property(e => e.PortraitContractDescription).HasMaxLength(1000);
            entity.Property(e => e.PortraitOperationName).HasMaxLength(50);
            entity.Property(e => e.PpDisability).HasColumnName("pp_disability");
            entity.Property(e => e.PpDisabilityExpire).HasColumnName("pp_disability_expire");
            entity.Property(e => e.PpFuInsurance).HasColumnName("pp_fu_insurance");
            entity.Property(e => e.PpVeteran).HasColumnName("pp_veteran");
            entity.Property(e => e.ReasonAbsent)
                .HasMaxLength(50)
                .HasColumnName("reason_absent");
            entity.Property(e => e.ReferCustomerId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ReferCustomerID");
            entity.Property(e => e.ReferCustomerName).HasMaxLength(20);
            entity.Property(e => e.Referee)
                .HasMaxLength(50)
                .HasComment("介紹人")
                .HasColumnName("referee");
            entity.Property(e => e.RefereeCustId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("介紹人客戶代碼")
                .HasColumnName("referee_cust_id");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .HasColumnName("remark");
            entity.Property(e => e.ServeAnxiousMed)
                .HasComment("有無服用抗焦慮藥物")
                .HasColumnName("serve_anxious_med");
            entity.Property(e => e.Sex)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("性別")
                .HasColumnName("sex");
            entity.Property(e => e.SkinDisease1).HasColumnName("skin_disease1");
            entity.Property(e => e.SkinDisease2).HasColumnName("skin_disease2");
            entity.Property(e => e.SkinDisease3).HasColumnName("skin_disease3");
            entity.Property(e => e.SkinDisease4).HasColumnName("skin_disease4");
            entity.Property(e => e.SkinDisease5).HasColumnName("skin_disease5");
            entity.Property(e => e.SleepHour).HasColumnName("sleep_hour");
            entity.Property(e => e.SleepStatus)
                .HasMaxLength(50)
                .HasColumnName("sleep_status");
            entity.Property(e => e.SourceFrom)
                .HasMaxLength(50)
                .HasColumnName("source_from");
            entity.Property(e => e.SourceFromOther)
                .HasMaxLength(500)
                .HasColumnName("source_from_other");
            entity.Property(e => e.SpecialGuest).HasColumnName("special_guest");
            entity.Property(e => e.SpecialSaleRate).HasColumnName("special_sale_rate");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("update_date");
            entity.Property(e => e.UpdateId)
                .HasMaxLength(30)
                .HasColumnName("update_id");
            entity.Property(e => e.Urinate)
                .HasMaxLength(50)
                .HasColumnName("urinate");
            entity.Property(e => e.Weight)
                .HasComment("體重")
                .HasColumnType("decimal(5, 1)")
                .HasColumnName("weight");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("郵遞區號")
                .HasColumnName("zip_code");

            entity.HasOne(d => d.BloodTypeNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.BloodType)
                .HasConstraintName("FK_customer_blood_type");
        });

        modelBuilder.Entity<Empp010>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK_users");

            entity.ToTable("empp010");

            entity.Property(e => e.EmpId)
                .HasMaxLength(30)
                .HasComment("使用者帳號")
                .HasColumnName("emp_id");
            entity.Property(e => e.AccountDisabled).HasColumnName("account_disabled");
            entity.Property(e => e.AddressCurrent)
                .HasMaxLength(100)
                .HasColumnName("address_current");
            entity.Property(e => e.AddressPermanent)
                .HasMaxLength(100)
                .HasColumnName("address_permanent");
            entity.Property(e => e.AreacodeContact)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("areacode_contact");
            entity.Property(e => e.AreacodeHome)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("areacode_home");
            entity.Property(e => e.AreacodeMobile)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("areacode_mobile");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.BonusRatio).HasDefaultValue(100.0);
            entity.Property(e => e.BossId)
                .HasMaxLength(30)
                .HasColumnName("boss_id");
            entity.Property(e => e.CompanyName).HasMaxLength(30);
            entity.Property(e => e.ContactEmergent)
                .HasMaxLength(30)
                .HasColumnName("contact_emergent");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CreateId)
                .HasMaxLength(30)
                .HasColumnName("create_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("電子信箱")
                .HasColumnName("email");
            entity.Property(e => e.EmpCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("emp_code");
            entity.Property(e => e.EmpName)
                .HasMaxLength(30)
                .HasComment("使用者姓名")
                .HasColumnName("emp_name");
            entity.Property(e => e.ExcludeGroupPerformance).HasColumnName("exclude_group_performance");
            entity.Property(e => e.ImgId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("img_id");
            entity.Property(e => e.IncomeTaxType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Memo)
                .HasMaxLength(1000)
                .HasColumnName("memo");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("密碼")
                .HasColumnName("password");
            entity.Property(e => e.PhoneContactEmergent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_contact_emergent");
            entity.Property(e => e.PhoneHome)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_home");
            entity.Property(e => e.PhoneMobile)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_mobile");
            entity.Property(e => e.PremiumType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PriorityId)
                .HasComment("權限等級")
                .HasColumnName("priority_id");
            entity.Property(e => e.Salary).HasColumnName("salary");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("update_date");
            entity.Property(e => e.UpdateId)
                .HasMaxLength(30)
                .HasColumnName("update_id");
            entity.Property(e => e.ZipCodeCurrent)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("zip_code_current");
            entity.Property(e => e.ZipCodePermanent)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("zip_code_permanent");
        });

        modelBuilder.Entity<HealDetail>(entity =>
        {
            entity.HasKey(e => e.HealDetailNo);

            entity.ToTable("heal_detail");

            entity.Property(e => e.HealDetailNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_detail_no");
            entity.Property(e => e.BasePackPrice).HasColumnName("base_pack_price");
            entity.Property(e => e.BaseUnitPrice).HasColumnName("base_unit_price");
            entity.Property(e => e.Bonus).HasColumnName("bonus");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.DetailName)
                .HasMaxLength(50)
                .HasColumnName("detail_name");
            entity.Property(e => e.Fee).HasColumnName("fee");
            entity.Property(e => e.FullName)
                .HasMaxLength(250)
                .HasColumnName("full_name");
            entity.Property(e => e.HealItemNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_item_no");
            entity.Property(e => e.HealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_no");
            entity.Property(e => e.HealPartNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_part_no");
            entity.Property(e => e.ImgId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("img_id");
            entity.Property(e => e.Instruction)
                .HasMaxLength(1000)
                .HasColumnName("instruction");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.PackPrice).HasColumnName("pack_price");
            entity.Property(e => e.PackQty).HasColumnName("pack_qty");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.StandardCost).HasColumnName("standard_cost");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasColumnName("unit");
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price");
            entity.Property(e => e.UseQty).HasColumnName("use_qty");
            entity.Property(e => e.UseUnit)
                .HasMaxLength(20)
                .HasColumnName("use_unit");
            entity.Property(e => e.Volume).HasColumnName("volume");
            entity.Property(e => e.VolumeUnit)
                .HasMaxLength(10)
                .HasColumnName("volume_unit");

            entity.HasOne(d => d.HealItemNoNavigation).WithMany(p => p.HealDetails)
                .HasForeignKey(d => d.HealItemNo)
                .HasConstraintName("FK_heal_detail_heal_item");
        });

        modelBuilder.Entity<HealItem>(entity =>
        {
            entity.HasKey(e => e.HealItemNo);

            entity.ToTable("heal_item");

            entity.Property(e => e.HealItemNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_item_no");
            entity.Property(e => e.AnesthesiaCost).HasColumnName("anesthesia_cost");
            entity.Property(e => e.CommCost).HasColumnName("comm_cost");
            entity.Property(e => e.CommTsfFirst).HasColumnName("comm_tsf_first");
            entity.Property(e => e.CommTsfNext).HasColumnName("comm_tsf_next");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.HealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_no");
            entity.Property(e => e.ImgId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("img_id");
            entity.Property(e => e.Instruction)
                .HasMaxLength(1000)
                .HasColumnName("instruction");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.ItemName)
                .HasMaxLength(50)
                .HasColumnName("item_name");
            entity.Property(e => e.TherapyClass)
                .HasMaxLength(50)
                .HasColumnName("therapy_class");

            entity.HasOne(d => d.HealNoNavigation).WithMany(p => p.HealItems)
                .HasForeignKey(d => d.HealNo)
                .HasConstraintName("FK_heal_item_heal_master");
        });

        modelBuilder.Entity<HealMaster>(entity =>
        {
            entity.HasKey(e => e.HealNo);

            entity.ToTable("heal_master");

            entity.Property(e => e.HealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_no");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.EventCombo)
                .HasComment("活動套組")
                .HasColumnName("event_combo");
            entity.Property(e => e.ImgId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("img_id");
            entity.Property(e => e.Instruction)
                .HasMaxLength(1000)
                .HasColumnName("instruction");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.ItemName)
                .HasMaxLength(50)
                .HasColumnName("item_name");
            entity.Property(e => e.LogType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("log_type");
            entity.Property(e => e.PkeyRoot).HasColumnName("pkey_root");
            entity.Property(e => e.RootName)
                .HasMaxLength(10)
                .HasColumnName("root_name");
        });

        modelBuilder.Entity<SecApp>(entity =>
        {
            entity.HasKey(e => e.AppCode).HasName("PK_sys_app");

            entity.ToTable("sec_app");

            entity.HasIndex(e => new { e.Item, e.AppGroup, e.AppCode, e.AppName }, "IX_sec_app").IsUnique();

            entity.Property(e => e.AppCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("app_code");
            entity.Property(e => e.AppGroup)
                .HasMaxLength(20)
                .HasColumnName("app_group");
            entity.Property(e => e.AppName)
                .HasMaxLength(20)
                .HasColumnName("app_name");
            entity.Property(e => e.Disabled).HasColumnName("disabled");
            entity.Property(e => e.IsMenu).HasColumnName("is_menu");
            entity.Property(e => e.Item).HasColumnName("item");
            entity.Property(e => e.Lvl)
                .HasDefaultValue(1)
                .HasColumnName("lvl");
            entity.Property(e => e.ParentCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("parent_code");
            entity.Property(e => e.SubItem).HasColumnName("subItem");
            entity.Property(e => e.SubSort)
                .HasDefaultValue(1)
                .HasColumnName("sub_sort");
        });

        modelBuilder.Entity<SecPosition>(entity =>
        {
            entity.HasKey(e => e.PositionId).HasName("PK_sec_position");

            entity.ToTable("sec_Position");

            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .HasColumnName("position");
        });

        modelBuilder.Entity<SecPositionsApp>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("PK_sys_positions_app");

            entity.ToTable("sec_positions_app");

            entity.Property(e => e.Pkey)
                .ValueGeneratedNever()
                .HasColumnName("pkey");
            entity.Property(e => e.AppCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("app_code");
            entity.Property(e => e.EnableAccess).HasColumnName("enable_access");
            entity.Property(e => e.EnableDelete).HasColumnName("enable_delete");
            entity.Property(e => e.EnableInsert).HasColumnName("enable_insert");
            entity.Property(e => e.EnableModify).HasColumnName("enable_modify");
            entity.Property(e => e.EnablePrint).HasColumnName("enable_print");
            entity.Property(e => e.EnableViewall).HasColumnName("enable_viewall");
            entity.Property(e => e.PositionId).HasColumnName("position_id");

            entity.HasOne(d => d.AppCodeNavigation).WithMany(p => p.SecPositionsApps)
                .HasForeignKey(d => d.AppCode)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_sec_positions_app_sec_app");

            entity.HasOne(d => d.Position).WithMany(p => p.SecPositionsApps)
                .HasForeignKey(d => d.PositionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_sec_positions_app_sec_Position");
        });

        modelBuilder.Entity<SecPriorityLevel>(entity =>
        {
            entity.HasKey(e => e.PriorityId);

            entity.ToTable("sec_PriorityLevel");

            entity.Property(e => e.PriorityId)
                .ValueGeneratedNever()
                .HasColumnName("priority_id");
            entity.Property(e => e.AllowAccessAdmin).HasColumnName("allow_access_admin");
            entity.Property(e => e.AllowRead).HasColumnName("allow_read");
            entity.Property(e => e.AllowWrite).HasColumnName("allow_write");
            entity.Property(e => e.PriorityName)
                .HasMaxLength(50)
                .HasColumnName("priority_name");
        });

        modelBuilder.Entity<SecUsersApp>(entity =>
        {
            entity.HasKey(e => e.Pkey);

            entity.ToTable("sec_users_app");

            entity.Property(e => e.Pkey)
                .ValueGeneratedNever()
                .HasColumnName("pkey");
            entity.Property(e => e.AppCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("app_code");
            entity.Property(e => e.EmpId)
                .HasMaxLength(30)
                .HasColumnName("emp_id");
            entity.Property(e => e.EnableAccess)
                .HasDefaultValue(true)
                .HasColumnName("enable_access");
            entity.Property(e => e.EnableDelete)
                .HasDefaultValue(true)
                .HasColumnName("enable_delete");
            entity.Property(e => e.EnableInsert)
                .HasDefaultValue(true)
                .HasColumnName("enable_insert");
            entity.Property(e => e.EnableModify)
                .HasDefaultValue(true)
                .HasColumnName("enable_modify");
            entity.Property(e => e.EnablePrint)
                .HasDefaultValue(true)
                .HasColumnName("enable_print");
            entity.Property(e => e.EnableViewall).HasColumnName("enable_viewall");

            entity.HasOne(d => d.AppCodeNavigation).WithMany(p => p.SecUsersApps)
                .HasForeignKey(d => d.AppCode)
                .HasConstraintName("FK_sec_users_app_sec_app");

            entity.HasOne(d => d.Emp).WithMany(p => p.SecUsersApps)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK_sec_users_app_empp010");
        });

        modelBuilder.Entity<SysBloodType>(entity =>
        {
            entity.HasKey(e => e.BloodType).HasName("PK_blood_types");

            entity.ToTable("sys_blood_type");

            entity.HasIndex(e => e.Item, "IX_blood_type");

            entity.Property(e => e.BloodType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("blood_type");
            entity.Property(e => e.Item).HasColumnName("item");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
