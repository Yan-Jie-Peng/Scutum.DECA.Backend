using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Scutum.Data.Models;

public partial class ScutumContext : DbContext
{
    private readonly string _ConnectionString;

    public ScutumContext(string connectionString)
    {
        _ConnectionString = connectionString;
    }

    [ActivatorUtilitiesConstructor]
    public ScutumContext(DbContextOptions<ScutumContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Acl> Acl { get; set; }

    public virtual DbSet<AdapterSyncOutbox> AdapterSyncOutbox { get; set; }

    public virtual DbSet<Alarm> Alarm { get; set; }

    public virtual DbSet<AlarmIoHandler> AlarmIoHandler { get; set; }

    public virtual DbSet<AlarmMsgHandler> AlarmMsgHandler { get; set; }

    public virtual DbSet<AlarmMsgToUser> AlarmMsgToUser { get; set; }

    public virtual DbSet<AlarmSource> AlarmSource { get; set; }

    public virtual DbSet<AndonAlarmSetting> AndonAlarmSetting { get; set; }
    public virtual DbSet<Answer> Answer { get; set; }

    public virtual DbSet<AndonType> AndonType { get; set; }

    public virtual DbSet<Area> Area { get; set; }

    public virtual DbSet<Attachment> Attachment { get; set; }

    public virtual DbSet<Bom> Bom { get; set; }

    public virtual DbSet<BomCmptSub> BomCmptSub { get; set; }

    public virtual DbSet<BomComponent> BomComponent { get; set; }

    public virtual DbSet<BomOutput> BomOutput { get; set; }

    public virtual DbSet<Channel> Channel { get; set; }

    public virtual DbSet<ControlPlan> ControlPlan { get; set; }

    public virtual DbSet<ControlPlanDefect> ControlPlanDefect { get; set; }

    public virtual DbSet<ControlPlanItem> ControlPlanItem { get; set; }

    public virtual DbSet<Customer> Customer { get; set; }

    public virtual DbSet<Dashboard> Dashboard { get; set; }

    public virtual DbSet<DashboardCard> DashboardCard { get; set; }

    public virtual DbSet<DashboardCardCfg> DashboardCardCfg { get; set; }

    public virtual DbSet<Defect> Defect { get; set; }

    public virtual DbSet<Department> Department { get; set; }

    public virtual DbSet<DeptArea> DeptArea { get; set; }

    public virtual DbSet<DeptEmp> DeptEmp { get; set; }

    public virtual DbSet<Device> Device { get; set; }

    public virtual DbSet<DeviceTagTmpl> DeviceTagTmpl { get; set; }

    public virtual DbSet<DeviceType> DeviceType { get; set; }
    public virtual DbSet<Dictionary> Dictionary { get; set; }

    public virtual DbSet<DictionaryIndex> DictionaryIndex { get; set; }

    public virtual DbSet<DigitalEntity> DigitalEntity { get; set; }

    public virtual DbSet<DigitalEntityParamAttr> DigitalEntityParamAttr { get; set; }

    public virtual DbSet<DigitalEntityParamClass> DigitalEntityParamClass { get; set; }

    public virtual DbSet<DigitalEntityParamGroup> DigitalEntityParamGroup { get; set; }

    public virtual DbSet<DigitalEntityParamItem> DigitalEntityParamItem { get; set; }

    public virtual DbSet<DigitalEntityParamTmpl> DigitalEntityParamTmpl { get; set; }

    public virtual DbSet<DigitalEntityParamType> DigitalEntityParamType { get; set; }

    public virtual DbSet<DigitalEntityPropItem> DigitalEntityPropItem { get; set; }

    public virtual DbSet<DigitalEntityPropTmpl> DigitalEntityPropTmpl { get; set; }

    public virtual DbSet<DigitalEntityType> DigitalEntityType { get; set; }

    public virtual DbSet<Employee> Employee { get; set; }

    public virtual DbSet<Enterprise> Enterprise { get; set; }

    public virtual DbSet<Eq> Eq { get; set; }

    public virtual DbSet<EqClass> EqClass { get; set; }

    public virtual DbSet<EqFailure> EqFailure { get; set; }

    public virtual DbSet<EqInspDetail> EqInspDetail { get; set; }

    public virtual DbSet<EqInspItem> EqInspItem { get; set; }

    public virtual DbSet<EqInspOrder> EqInspOrder { get; set; }

    public virtual DbSet<EqInspSpec> EqInspSpec { get; set; }

    public virtual DbSet<EqMaintItem> EqMaintItem { get; set; }

    public virtual DbSet<EqMaintOrder> EqMaintOrder { get; set; }

    public virtual DbSet<EqMaintOrderDetail> EqMaintOrderDetail { get; set; }

    public virtual DbSet<EqMaintSpec> EqMaintSpec { get; set; }

    public virtual DbSet<EqRepairOrder> EqRepairOrder { get; set; }

    public virtual DbSet<EqRepairReq> EqRepairReq { get; set; }

    public virtual DbSet<EqStatusConcat> EqStatusConcat { get; set; }

    public virtual DbSet<EqUnitAsgmt> EqUnitAsgmt { get; set; }

    public virtual DbSet<FactEq> FactEq { get; set; }

    public virtual DbSet<FactLabor> FactLabor { get; set; }

    public virtual DbSet<FactProd> FactProd { get; set; }

    public virtual DbSet<FactQuality> FactQuality { get; set; }

    public virtual DbSet<Indicator> Indicator { get; set; }

    public virtual DbSet<IndicatorArea> IndicatorArea { get; set; }

    public virtual DbSet<IndicatorCube> IndicatorCube { get; set; }

    public virtual DbSet<IndicatorDef> IndicatorDef { get; set; }

    public virtual DbSet<IndicatorTimeGranularity> IndicatorTimeGranularity { get; set; }

    public virtual DbSet<InjectionMold> InjectionMold { get; set; }

    public virtual DbSet<InjectionMoldCavity> InjectionMoldCavity { get; set; }
    public virtual DbSet<InspItemType> InspItemType { get; set; }
    public virtual DbSet<InspWhiteSetting> InspWhiteSetting { get; set; }
    public virtual DbSet<InspOrder> InspOrder { get; set; }
    public virtual DbSet<InspOrderDefectDetail> InspOrderDefectDetail { get; set; }
    public virtual DbSet<InspOrderDetail> InspOrderDetail { get; set; }

    public virtual DbSet<Inventory> Inventory { get; set; }

    public virtual DbSet<InventoryClass> InventoryClass { get; set; }

    public virtual DbSet<InventoryGtin> InventoryGtin { get; set; }

    public virtual DbSet<InventoryPackSpec> InventoryPackSpec { get; set; }

    public virtual DbSet<InventoryProp> InventoryProp { get; set; }

    public virtual DbSet<InventoryType> InventoryType { get; set; }

    public virtual DbSet<LineEndRecord> LineEndRecord { get; set; }

    public virtual DbSet<LineShiftSchedule> LineShiftSchedule { get; set; }

    public virtual DbSet<LineStartRecord> LineStartRecord { get; set; }

    public virtual DbSet<MaterialConsumption> MaterialConsumption { get; set; }

    public virtual DbSet<MaterialRecive> MaterialRecive { get; set; }

    public virtual DbSet<MaterialRequirement> MaterialRequirement { get; set; }

    public virtual DbSet<MaterialReturn> MaterialReturn { get; set; }

    public virtual DbSet<MfgOrder> MfgOrder { get; set; }

    public virtual DbSet<MfgOrderType> MfgOrderType { get; set; }

    public virtual DbSet<ModbusRtuDevice> ModbusRtuDevice { get; set; }

    public virtual DbSet<ModbusTcpDevice> ModbusTcpDevice { get; set; }

    public virtual DbSet<MqttDevice> MqttDevice { get; set; }

    public virtual DbSet<MqttServer> MqttServer { get; set; }

    public virtual DbSet<Msg> Msg { get; set; }

    public virtual DbSet<MsgBizType> MsgBizType { get; set; }

    public virtual DbSet<MsgCcRecipient> MsgCcRecipient { get; set; }

    public virtual DbSet<MsgDeleteRecord> MsgDeleteRecord { get; set; }

    public virtual DbSet<MsgReadRecord> MsgReadRecord { get; set; }

    public virtual DbSet<MsgReceiveRecord> MsgReceiveRecord { get; set; }

    public virtual DbSet<MsgRecipient> MsgRecipient { get; set; }

    public virtual DbSet<MsgReplyRecord> MsgReplyRecord { get; set; }

    public virtual DbSet<NavItem> NavItem { get; set; }

    public virtual DbSet<OnsiteCurrentStock> OnsiteCurrentStock { get; set; }

    public virtual DbSet<OnsiteStockRecord> OnsiteStockRecord { get; set; }

    public virtual DbSet<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; }

    public virtual DbSet<OnsiteStorageZone> OnsiteStorageZone { get; set; }

    public virtual DbSet<OpcUaDevice> OpcUaDevice { get; set; }

    public virtual DbSet<OpcUaServer> OpcUaServer { get; set; }

    public virtual DbSet<OperationStep> OperationStep { get; set; }

    public virtual DbSet<OrderNoCfg> OrderNoCfg { get; set; }

    public virtual DbSet<PackingOrder> PackingOrder { get; set; }

    public virtual DbSet<PackingOrderDetail> PackingOrderDetail { get; set; }

    public virtual DbSet<Param> Param { get; set; }

    public virtual DbSet<ParamAlarmSetting> ParamAlarmSetting { get; set; }

    public virtual DbSet<ParamDict> ParamDict { get; set; }

    public virtual DbSet<ParamRange> ParamRange { get; set; }

    public virtual DbSet<PrintHistory> PrintHistory { get; set; }

    public virtual DbSet<PrintTemplate> PrintTemplate { get; set; }

    public virtual DbSet<ProdCpltOrder> ProdCpltOrder { get; set; }

    public virtual DbSet<Prop> Prop { get; set; }

    public virtual DbSet<PropDict> PropDict { get; set; }

    public virtual DbSet<PropRange> PropRange { get; set; }
    public virtual DbSet<Question> Question { get; set; }

    public virtual DbSet<QuestionAttention> QuestionAttention { get; set; }

    public virtual DbSet<Role> Role { get; set; }

    public virtual DbSet<RoleDataRight> RoleDataRight { get; set; }

    public virtual DbSet<Routing> Routing { get; set; }

    public virtual DbSet<RoutingCenterAsgmt> RoutingCenterAsgmt { get; set; }

    public virtual DbSet<RoutingOpNode> RoutingOpNode { get; set; }

    public virtual DbSet<RoutingOperation> RoutingOperation { get; set; }

    public virtual DbSet<RoutingParamAsgmt> RoutingParamAsgmt { get; set; }

    public virtual DbSet<RoutingToolingAsgmt> RoutingToolingAsgmt { get; set; }

    public virtual DbSet<RoutingUnitAsgmt> RoutingUnitAsgmt { get; set; }

    public virtual DbSet<SamplingPlan> SamplingPlan { get; set; }

    public virtual DbSet<SamplingPlanDetail> SamplingPlanDetail { get; set; }

    public virtual DbSet<SerialChannel> SerialChannel { get; set; }

    public virtual DbSet<Sip> Sip { get; set; }

    public virtual DbSet<SipInspItem> SipInspItem { get; set; }

    public virtual DbSet<Site> Site { get; set; }

    public virtual DbSet<Sop> Sop { get; set; }

    public virtual DbSet<StorageCell> StorageCell { get; set; }

    public virtual DbSet<StorageUnit> StorageUnit { get; set; }

    public virtual DbSet<StorageZone> StorageZone { get; set; }

    public virtual DbSet<Subtitle> Subtitle { get; set; }

    public virtual DbSet<SubtitleType> SubtitleType { get; set; }

    public virtual DbSet<Supplier> Supplier { get; set; }

    public virtual DbSet<SystemFunction> SystemFunction { get; set; }

    public virtual DbSet<SystemModule> SystemModule { get; set; }

    public virtual DbSet<SystemRight> SystemRight { get; set; }

    public virtual DbSet<SystemSetting> SystemSetting { get; set; }

    public virtual DbSet<Tag> Tag { get; set; }

    public virtual DbSet<TcpipChannel> TcpipChannel { get; set; }

    public virtual DbSet<TemplateCustomField> TemplateCustomField { get; set; }

    public virtual DbSet<Tooling> Tooling { get; set; }

    public virtual DbSet<ToolingCurrentStock> ToolingCurrentStock { get; set; }

    public virtual DbSet<ToolingSetupRecord> ToolingSetupRecord { get; set; }

    public virtual DbSet<ToolingStockRecord> ToolingStockRecord { get; set; }

    public virtual DbSet<ToolingStorageZone> ToolingStorageZone { get; set; }

    public virtual DbSet<ToolingType> ToolingType { get; set; }

    public virtual DbSet<TuningOrder> TuningOrder { get; set; }

    public virtual DbSet<TuningParamItem> TuningParamItem { get; set; }

    public virtual DbSet<UiColumn> UiColumn { get; set; }

    public virtual DbSet<UiSetting> UiSetting { get; set; }

    public virtual DbSet<UiTable> UiTable { get; set; }

    public virtual DbSet<Unit> Unit { get; set; }

    public virtual DbSet<UnitGroup> UnitGroup { get; set; }

    public virtual DbSet<User> User { get; set; }

    public virtual DbSet<UserRole> UserRole { get; set; }

    public virtual DbSet<WorkCenter> WorkCenter { get; set; }

    public virtual DbSet<WorkCenterAgg> WorkCenterAgg { get; set; }

    public virtual DbSet<WorkCenterDowntimeRcd> WorkCenterDowntimeRcd { get; set; }

    public virtual DbSet<WorkCpltOrder> WorkCpltOrder { get; set; }

    public virtual DbSet<WorkGroup> WorkGroup { get; set; }

    public virtual DbSet<WorkInstruction> WorkInstruction { get; set; }

    public virtual DbSet<WorkOrder> WorkOrder { get; set; }

    public virtual DbSet<WorkOrderCenterAsgmt> WorkOrderCenterAsgmt { get; set; }

    public virtual DbSet<WorkOrderNonFai> WorkOrderNonFai { get; set; }

    public virtual DbSet<WorkOrderOpRcd> WorkOrderOpRcd { get; set; }

    public virtual DbSet<WorkOrderToolingAsgmt> WorkOrderToolingAsgmt { get; set; }

    public virtual DbSet<WorkOrderUserAsgmt> WorkOrderUserAsgmt { get; set; }

    public virtual DbSet<WorkShift> WorkShift { get; set; }

    public virtual DbSet<WorkUnit> WorkUnit { get; set; }

    public virtual DbSet<WorkingCalendar> WorkingCalendar { get; set; }

    public virtual DbSet<ts_alarm> ts_alarm { get; set; }

    public virtual DbSet<ts_tag_orig> ts_tag_orig { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(_ConnectionString);
            optionsBuilder.UseLazyLoadingProxies();
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        base.OnConfiguring(optionsBuilder);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("timescaledb");

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("pk_answer");

            entity.ToTable(tb => tb.HasComment("问题回答"));

            entity.Property(e => e.AnswerId).HasDefaultValueSql("\"nextval\"('\"Answer_AnswerId_seq\"'::\"regclass\")");
            entity.Property(e => e.AnswerContent)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.CreateAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsStandardAnswer).HasComment("是否标准答案");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.Answer)
                .HasForeignKey(d => d.CreateBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_a_ref_user");

            entity.HasOne(d => d.Question).WithMany(p => p.Answer)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_a_ref_q");
        });

        modelBuilder.Entity<Acl>(entity =>
        {
            entity.HasKey(e => e.AclId).HasName("Acl_pkey");

            entity.ToTable(tb => tb.HasComment("权限管理"));

            entity.HasIndex(e => e.AccessRightId, "IX_ACLAccessRight");

            entity.HasIndex(e => new { e.VisitorType, e.VisitorId }, "IX_ACLVisitory");

            entity.Property(e => e.AclId).HasDefaultValueSql("\"nextval\"('\"Acl_AclId_seq\"'::\"regclass\")");
            entity.Property(e => e.VisitorType)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("User,Role");

            entity.HasOne(d => d.AccessRight).WithMany(p => p.Acl)
                .HasForeignKey(d => d.AccessRightId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACL_REF_SYSFUNC");
        });

        modelBuilder.Entity<AdapterSyncOutbox>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AdapterSyncOutbox_pkey");

            entity.HasIndex(e => new { e.SourceType, e.SourceId }, "IX_AdapterSyncOutbox_Source");

            entity.HasIndex(e => e.SyncStatus, "IX_AdapterSyncOutbox_Status");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"AdapterSyncOutbox_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AdapterTable)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.LastError).HasMaxLength(500);
            entity.Property(e => e.NextRetryAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.RetryCount).HasDefaultValue(0);
            entity.Property(e => e.SourceType)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Alarm>(entity =>
        {
            entity.HasKey(e => e.AlarmId).HasName("pk_alarm");

            entity.Property(e => e.AlarmId).HasDefaultValueSql("\"nextval\"('\"Alarm_AlarmId_seq\"'::\"regclass\")");
            entity.Property(e => e.AlarmType).HasComment(" OneTime;Continuous;");

            entity.HasOne(d => d.AlarmSource).WithMany(p => p.Alarm)
                .HasForeignKey(d => d.AlarmSourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_alm_ref_almsrc");
        });

        modelBuilder.Entity<AlarmIoHandler>(entity =>
        {
            entity.HasKey(e => e.AlarmIoHandlerId).HasName("pk_alarmiohandler");

            entity.Property(e => e.AlarmIoHandlerId).HasDefaultValueSql("\"nextval\"('\"AlarmIoHandler_AlarmIoHandlerId_seq\"'::\"regclass\")");
            entity.Property(e => e.TagValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Alarm).WithMany(p => p.AlarmIoHandler)
                .HasForeignKey(d => d.AlarmId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ALMIOH_REF_ALM");

            entity.HasOne(d => d.Tag).WithMany(p => p.AlarmIoHandler)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ALMIOH_REF_TAG");
        });

        modelBuilder.Entity<AlarmMsgHandler>(entity =>
        {
            entity.HasKey(e => e.AlarmMsgHandlerId).HasName("pk_alarmmsghandler");

            entity.Property(e => e.AlarmMsgHandlerId).HasDefaultValueSql("\"nextval\"('\"AlarmMsgHandler_AlarmMsgHandlerId_seq\"'::\"regclass\")");
            entity.Property(e => e.MsgContentFormat)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("采用{占位符}排版");
            entity.Property(e => e.MsgGrade).HasComment("消息级别");
            entity.Property(e => e.MsgTitleFormat)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认为：{AlarmSourceName}报警");
            entity.Property(e => e.MsgType).HasComment("默认Alarm");

            entity.HasOne(d => d.Alarm).WithMany(p => p.AlarmMsgHandler)
                .HasForeignKey(d => d.AlarmId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ALMMSGH_REF_ALM");

            entity.HasOne(d => d.MsgBizType).WithMany(p => p.AlarmMsgHandler)
                .HasForeignKey(d => d.MsgBizTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ALMMSGHDL_REF_MSGBT");
        });

        modelBuilder.Entity<AlarmMsgToUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_alarmmsgtouser");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"AlarmMsgToUser_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.AlarmMsgHandler).WithMany(p => p.AlarmMsgToUser)
                .HasForeignKey(d => d.AlarmMsgHandlerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ALMMTU_REF_ALMMSGH");

            entity.HasOne(d => d.User).WithMany(p => p.AlarmMsgToUser)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ALMMTU_REF_USR");
        });

        modelBuilder.Entity<AlarmSource>(entity =>
        {
            entity.HasKey(e => e.AlarmSourceId).HasName("pk_alarmsource");

            entity.Property(e => e.AlarmSourceId).HasDefaultValueSql("\"nextval\"('\"AlarmSource_AlarmSourceId_seq\"'::\"regclass\")");
            entity.Property(e => e.AlarmSourceName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.AlarmSourceType).HasComment("Param\\KPI\\Andon");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注/说明");
        });

        modelBuilder.Entity<AndonAlarmSetting>(entity =>
        {
            entity.HasKey(e => e.AndonAlarmSettingId).HasName("pk_andonalarmsetting");

            entity.HasIndex(e => e.AndonTypeId, "IX_AdnAlmSt_AdnTyp");

            entity.HasIndex(e => e.AlarmSourceId, "IX_AdnAlmSt_AlmSrc");

            entity.HasIndex(e => e.ParamId, "IX_AdnAlmSt_Prm");

            entity.Property(e => e.AndonAlarmSettingId).HasDefaultValueSql("\"nextval\"('\"AndonAlarmSetting_AndonAlarmSettingId_seq\"'::\"regclass\")");
            entity.Property(e => e.Threshold)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.AlarmSource).WithMany(p => p.AndonAlarmSetting)
                .HasForeignKey(d => d.AlarmSourceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_adnalmst_ref_almsrc");

            entity.HasOne(d => d.AndonType).WithMany(p => p.AndonAlarmSetting)
                .HasForeignKey(d => d.AndonTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_adnalmst_ref_andtype");

            entity.HasOne(d => d.Param).WithMany(p => p.AndonAlarmSetting)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_adnalmst_ref_param");
        });

        modelBuilder.Entity<AndonType>(entity =>
        {
            entity.HasKey(e => e.AndonTypeId).HasName("pk_andontype");

            entity.Property(e => e.AndonTypeId).HasDefaultValueSql("\"nextval\"('\"AndonType_AndonTypeId_seq\"'::\"regclass\")");
            entity.Property(e => e.AndonTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.AndonTypeName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.AreaId).HasName("Area_pkey");

            entity.ToTable(tb => tb.HasComment("区域"));

            entity.Property(e => e.AreaId).HasDefaultValueSql("\"nextval\"('\"Area_AreaId_seq\"'::\"regclass\")");
            entity.Property(e => e.AreaCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.AreaName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.Site).WithMany(p => p.Area)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AREA_REF_SITE");
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("Attachment_pkey");

            entity.ToTable(tb => tb.HasComment("附件档案"));

            entity.HasIndex(e => new { e.SourceType, e.SourceId }, "IX_AttachmentSource");

            entity.Property(e => e.AttachmentId).HasDefaultValueSql("\"nextval\"('\"Attachment_AttachmentId_seq\"'::\"regclass\")");
            entity.Property(e => e.FileMD5)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.FileType)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ServerFileName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("文件路径固定写死，文件名不允许重复");
            entity.Property(e => e.ServerPath)
                .IsRequired()
                .HasMaxLength(250);
            entity.Property(e => e.SourceType)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.UploadDateTime).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<Bom>(entity =>
        {
            entity.HasKey(e => e.BomId).HasName("Bom_pkey");

            entity.Property(e => e.BomId).HasDefaultValueSql("\"nextval\"('\"Bom_BomId_seq\"'::\"regclass\")");
            entity.Property(e => e.BomDesignNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.BomName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.BomStatus).HasComment("设计Design-审核Review-发布Release-废止Obsolete");
            entity.Property(e => e.BomVersion)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.BomDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOM_REF_DUSER");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.BomObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOM_REF_OUSER");

            entity.HasOne(d => d.Product).WithMany(p => p.Bom)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOM_REF_INV");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.BomReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOM_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.BomReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOM_REF_RVUSER");
        });

        modelBuilder.Entity<BomCmptSub>(entity =>
        {
            entity.HasKey(e => e.BomCmptSubId).HasName("PK_BOMCMPTSUB");

            entity.ToTable(tb => tb.HasComment("物料替代料，只参与物料需求运算和运行配方计算。"));

            entity.Property(e => e.BomCmptSubId).HasDefaultValueSql("\"nextval\"('\"BomCmptSub_BomCmptSubId_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.LowerLimit).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);
            entity.Property(e => e.ToleranceCtl).HasComment("None,Fixed,Ratio");
            entity.Property(e => e.UpperLimit).HasPrecision(18, 6);
            entity.Property(e => e.WastageRate).HasPrecision(18, 6);

            entity.HasOne(d => d.BomComponent).WithMany(p => p.BomCmptSub)
                .HasForeignKey(d => d.BomComponentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BCMPTSUB_REF_BCMPT");

            entity.HasOne(d => d.Material).WithMany(p => p.BomCmptSub)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BCMPTSUB_REF_INV");
        });

        modelBuilder.Entity<BomComponent>(entity =>
        {
            entity.HasKey(e => e.BomComponentId).HasName("BomComponent_pkey");

            entity.Property(e => e.BomComponentId).HasDefaultValueSql("\"nextval\"('\"BomComponent_BomComponentId_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.LowerLimit).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);
            entity.Property(e => e.ToleranceCtl).HasComment("None,Fixed,Ratio");
            entity.Property(e => e.UpperLimit).HasPrecision(18, 6);
            entity.Property(e => e.WastageRate).HasPrecision(18, 6);

            entity.HasOne(d => d.Bom).WithMany(p => p.BomComponent)
                .HasForeignKey(d => d.BomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOMCMPT_REF_BOM");

            entity.HasOne(d => d.Material).WithMany(p => p.BomComponent)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOMCMPT_REF_INV");
        });

        modelBuilder.Entity<BomOutput>(entity =>
        {
            entity.HasKey(e => e.BomOutputId).HasName("BomOutput_pkey");

            entity.Property(e => e.BomOutputId).HasDefaultValueSql("\"nextval\"('\"BomOutput_BomOutputId_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);
            entity.Property(e => e.ProductType).HasComment("Byproduct副产品/Coproduct联产品");

            entity.HasOne(d => d.Bom).WithMany(p => p.BomOutput)
                .HasForeignKey(d => d.BomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOMOUTPUT_REF_BOM");

            entity.HasOne(d => d.Product).WithMany(p => p.BomOutput)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BOMOUTPUT_REF_INV");
        });

        modelBuilder.Entity<Channel>(entity =>
        {
            entity.HasKey(e => e.ChannelId).HasName("Channel_pkey");

            entity.Property(e => e.ChannelId)
                .HasDefaultValueSql("\"nextval\"('\"Channel_ChannelId_seq\"'::\"regclass\")")
                .HasComment("通道Id");
            entity.Property(e => e.AutoRecoveryInterval).HasComment("自动恢复间隔（默认10000ms）");
            entity.Property(e => e.ChannelName)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("通道名称");
            entity.Property(e => e.ChannelType).HasComment("通道类型（Serial,TCP/IP）");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注");
            entity.Property(e => e.RetryTimes).HasComment("重试次数（默认3次）");
            entity.Property(e => e.ScanInterval).HasComment("扫描间隔（默认1000ms）");
            entity.Property(e => e.ScanType).HasComment("扫描类型（Serial/Parallel）");
            entity.Property(e => e.TimeoutInterval).HasComment("超时间隔（默认3000ms）");
        });

        modelBuilder.Entity<ControlPlan>(entity =>
        {
            entity.HasKey(e => e.ControlPlanId).HasName("ControlPlan_pkey");

            entity.Property(e => e.ControlPlanId).HasDefaultValueSql("\"nextval\"('\"ControlPlan_ControlPlanId_seq\"'::\"regclass\")");
            entity.Property(e => e.ControlPlanName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("控制计划名称");
            entity.Property(e => e.ControlPlanStatus).HasComment("控制计划状态：设计Design-审核Review-发布Release-废止Obsolete");
            entity.Property(e => e.ControlPlanType).HasComment("样件阶段控制计划（Prototype Control Plan）试生产阶段控制计划（Pre-launch Control Plan）量产阶段控制计划（Production Control Plan）");
            entity.Property(e => e.ControlPlanVersion)
                .IsRequired()
                .HasMaxLength(10)
                .HasComment("控制计划版本");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.ControlPlanDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CP_REF_DUSER");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.ControlPlanObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CP_REF_OUSER");

            entity.HasOne(d => d.Product).WithMany(p => p.ControlPlan)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CP_REF_INV");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.ControlPlanReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CP_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.ControlPlanReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CP_REF_RVUSER");
        });

        modelBuilder.Entity<ControlPlanDefect>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CONTROLPLANDEFECT");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"ControlPlanDefect_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DefectSeverity).HasComment("缺陷等级：1，致命缺陷（不允许），2，主要缺陷（2.5），3，次要缺陷（4.0）");

            entity.HasOne(d => d.ControlPlanItem).WithMany(p => p.ControlPlanDefect)
                .HasForeignKey(d => d.ControlPlanItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CPDEFECT_REF_CPI");

            entity.HasOne(d => d.Defect).WithMany(p => p.ControlPlanDefect)
                .HasForeignKey(d => d.DefectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CPDEFECT_REF_DEFECT");
        });

        modelBuilder.Entity<ControlPlanItem>(entity =>
        {
            entity.HasKey(e => e.ControlPlanItemId).HasName("ControlPlanItem_pkey");

            entity.Property(e => e.ControlPlanItemId).HasDefaultValueSql("\"nextval\"('\"ControlPlanItem_ControlPlanItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("Acceptable Quality Limit");
            entity.Property(e => e.CharacteristicName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("特性名称");
            entity.Property(e => e.CharacteristicType).HasComment("特性类型（Product/Process）");
            entity.Property(e => e.ControlMethod)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("管制方法");
            entity.Property(e => e.ControlPlanStage).HasComment("IQC, IPQC, FQC, OQC​");
            entity.Property(e => e.InspLevel).HasComment("检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ");
            entity.Property(e => e.MeasurementDevice)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("测量设备");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OperationId).HasComment("工序Id：IPQC必填");
            entity.Property(e => e.ReactionPlan)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("反应计划");
            entity.Property(e => e.RoutingId).HasComment("工艺路线Id：IPQC必填");
            entity.Property(e => e.SampleSize).HasComment("样本数量");
            entity.Property(e => e.SamplingInterval).HasComment("抽检间隔：Defalult 0");
            entity.Property(e => e.SamplingType).HasComment("抽样类型：0，None，1，ByLot按批；2，ByTime定时；3，AQL可接受质量限");
            entity.Property(e => e.Specification)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("规格说明");

            entity.HasOne(d => d.ControlPlan).WithMany(p => p.ControlPlanItem)
                .HasForeignKey(d => d.ControlPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CPITEM_REF_CP");

            entity.HasOne(d => d.Operation).WithMany(p => p.ControlPlanItem)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CPI_REF_OPERATION");

            entity.HasOne(d => d.Routing).WithMany(p => p.ControlPlanItem)
                .HasForeignKey(d => d.RoutingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CPI_REF_ROUTING");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("Customer_pkey");

            entity.Property(e => e.CustomerId).HasDefaultValueSql("\"nextval\"('\"Customer_CustomerId_seq\"'::\"regclass\")");
            entity.Property(e => e.CustomerCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.CustomerName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CustomerShortName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Dashboard>(entity =>
        {
            entity.HasKey(e => e.DashboardId).HasName("pk_dashboard");

            entity.Property(e => e.DashboardId).HasDefaultValueSql("\"nextval\"('\"Dashboard_DashboardId_seq\"'::\"regclass\")");
            entity.Property(e => e.BackgroundImage)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("看板背景");
            entity.Property(e => e.DashboardName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("看板名称");
            entity.Property(e => e.DashboardType).HasComment("看板类型，预留");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<DashboardCard>(entity =>
        {
            entity.Property(e => e.DashboardCardId).HasDefaultValueSql("\"nextval\"('\"DashboardCard_DashboardCardId_seq\"'::\"regclass\")");
            entity.Property(e => e.CardAddress)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CardImage)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CardName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("卡片名称");
            entity.Property(e => e.CardSN).HasComment("卡片序号");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SystemEdition).HasComment("ESS\\STD\\PRO");
        });

        modelBuilder.Entity<DashboardCardCfg>(entity =>
        {
            entity.HasKey(e => e.DashboardCardCfgId).HasName("pk_dashboardcardcfg");

            entity.Property(e => e.DashboardCardCfgId).HasDefaultValueSql("\"nextval\"('\"DashboardCardCfg_DashboardCardCfgId_seq\"'::\"regclass\")");
            entity.Property(e => e.Height).HasComment("右下角坐标");
            entity.Property(e => e.Width).HasComment("左下角坐标");
            entity.Property(e => e.XPoint).HasComment("左上角坐标");
            entity.Property(e => e.YPoint).HasComment("右上角坐标");

            entity.HasOne(d => d.DashboardCard).WithMany(p => p.DashboardCardCfg)
                .HasForeignKey(d => d.DashboardCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_dbccfg_ref_dc");

            entity.HasOne(d => d.Dashboard).WithMany(p => p.DashboardCardCfg)
                .HasForeignKey(d => d.DashboardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Configuration_REF_Dashboard");
        });

        modelBuilder.Entity<Defect>(entity =>
        {
            entity.HasKey(e => e.DefectId).HasName("Defect_pkey");

            entity.ToTable(tb => tb.HasComment("检验缺陷"));

            entity.Property(e => e.DefectId).HasDefaultValueSql("\"nextval\"('\"Defect_DefectId_seq\"'::\"regclass\")");

            entity.Property(e => e.DefectClass)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("缺陷分类");

            entity.Property(e => e.DefectCode)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("缺陷编码");
            entity.Property(e => e.DefectName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("缺陷名称");
            entity.Property(e => e.Memo)
                .HasMaxLength(500)
                .HasComment("备注");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("Department_pkey");

            entity.Property(e => e.DeptId).HasDefaultValueSql("\"nextval\"('\"Department_DeptId_seq\"'::\"regclass\")");
            entity.Property(e => e.DeptCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DeptName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ErpInnerUser)
    .IsRequired()
    .HasMaxLength(25);
        });

        modelBuilder.Entity<DeptArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("DeptArea_pkey");

            entity.ToTable(tb => tb.HasComment("部门车间对应关系表"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"DeptArea_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.IsDefault).HasComment("默认管理车间");

            entity.HasOne(d => d.Area).WithMany(p => p.DeptArea)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_DEPTAREA_REF_AREA");

            entity.HasOne(d => d.Dept).WithMany(p => p.DeptArea)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_DEPTAREA_REF_DEPT");
        });

        modelBuilder.Entity<DeptEmp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("DeptEmp_pkey");

            entity.ToTable(tb => tb.HasComment("部门员工表"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"DeptEmp_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.IsSupervisor).HasComment("是否主管");

            entity.HasOne(d => d.Dept).WithMany(p => p.DeptEmp)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_DEPTEMP_REF_DEPT");

            entity.HasOne(d => d.Empl).WithMany(p => p.DeptEmp)
                .HasForeignKey(d => d.EmplId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_DEPTEMP_REF_EMP");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("Device_pkey");

            entity.Property(e => e.DeviceId).HasDefaultValueSql("\"nextval\"('\"Device_DeviceId_seq\"'::\"regclass\")");
            entity.Property(e => e.DeviceModel)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DeviceName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("设备名称");
            entity.Property(e => e.DeviceSn)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.IsEnable).HasComment("是否启用，默认True");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.Channel).WithMany(p => p.Device)
                .HasForeignKey(d => d.ChannelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_device_ref_ch");

            entity.HasOne(d => d.DeviceType).WithMany(p => p.Device)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_device_ref_devicetype");
        });

        modelBuilder.Entity<DeviceTagTmpl>(entity =>
        {
            entity.HasKey(e => e.DeviceTagTmplId).HasName("DeviceTagTmpl_pkey");

            entity.Property(e => e.DeviceTagTmplId).HasDefaultValueSql("\"nextval\"('\"DeviceTagTmpl_DeviceTagTmplId_seq\"'::\"regclass\")");
            entity.Property(e => e.CalcExpression)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("计算点表达式");
            entity.Property(e => e.CalcMethod).HasComment("RealTime实时计算/Continues连续计算");
            entity.Property(e => e.DefaultValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RwType).HasComment("读写类型");
            entity.Property(e => e.TagAddress)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("标记地址");
            entity.Property(e => e.TagName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("标记名称");
            entity.Property(e => e.TagTopic)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("标记标题");
            entity.Property(e => e.TagType).HasComment("IO\\User\\Calculate\\Statistics\\System");
            entity.Property(e => e.UploadMethod).HasComment("OnChange变化上报、OnPeriod周期上报、OnTime定时上报");
            entity.Property(e => e.ValueType).HasComment("值类型（浮点型，默认保留两位有效数字）");

            entity.HasOne(d => d.DeviceType).WithMany(p => p.DeviceTagTmpl)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_dttmpl_ref_devicetype");
        });

        modelBuilder.Entity<DeviceType>(entity =>
        {
            entity.HasKey(e => e.DeviceTypeId).HasName("DeviceType_pkey");

            entity.Property(e => e.DeviceTypeId).ValueGeneratedNever();
            entity.Property(e => e.ChannelType).HasComment("通道类型（Serial,TCP/IP）");
            entity.Property(e => e.CommPortocol).HasComment("通信协议OpcUa\\Mqtt\\ModbusRtu");
            entity.Property(e => e.DeviceTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DeviceTypeName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Manufacturer)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });
        modelBuilder.Entity<Dictionary>(entity =>
        {
            entity.HasKey(e => e.DictionaryId).HasName("pk_dictionary");

            entity.ToTable(tb => tb.HasComment("用户字典"));

            entity.Property(e => e.DictionaryId).HasDefaultValueSql("\"nextval\"('\"Dictionary_DictionaryId_seq\"'::\"regclass\")");
            entity.Property(e => e.DictionaryCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DictionaryName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("前景色");

            entity.HasOne(d => d.DictionaryIndex).WithMany(p => p.Dictionary)
                .HasForeignKey(d => d.DictionaryIndexId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_dic_ref_dicindex");
        });

        modelBuilder.Entity<DictionaryIndex>(entity =>
        {
            entity.HasKey(e => e.DictionaryIndexId).HasName("pk_dictionaryindex");

            entity.ToTable(tb => tb.HasComment("用户字典"));

            entity.Property(e => e.DictionaryIndexId).HasDefaultValueSql("\"nextval\"('\"DictionaryIndex_DictionaryIndexId_seq\"'::\"regclass\")");
            entity.Property(e => e.DictionaryIndexCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DictionaryIndexName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("前景色");
        });
        modelBuilder.Entity<DigitalEntity>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityId).HasName("DigitalEntity_pkey");

            entity.ToTable(tb => tb.HasComment("数字孪生体\r\n"));

            entity.Property(e => e.DigitalEntityId).HasDefaultValueSql("\"nextval\"('\"DigitalEntity_DigitalEntityId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.DigitalEntityType).WithMany(p => p.DigitalEntity)
                .HasForeignKey(d => d.DigitalEntityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_de_ref_detype");
        });

        modelBuilder.Entity<DigitalEntityParamAttr>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamAttrId).HasName("DigitalEntityParamAttr_pkey");

            entity.ToTable(tb => tb.HasComment("参数性质：温度、压力、级别"));

            entity.Property(e => e.DigitalEntityParamAttrId).ValueGeneratedNever();
            entity.Property(e => e.DigitalEntityParamAttrCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DigitalEntityParamAttrIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.DigitalEntityParamAttrName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DigitalEntityParamClass).WithMany(p => p.DigitalEntityParamAttr)
                .HasForeignKey(d => d.DigitalEntityParamClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_depa_ref_depc");
        });

        modelBuilder.Entity<DigitalEntityParamClass>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamClassId).HasName("DigitalEntityParamClass_pkey");

            entity.ToTable(tb => tb.HasComment("参数类别、报警类别"));

            entity.Property(e => e.DigitalEntityParamClassId).ValueGeneratedNever();
            entity.Property(e => e.DigitalEntityParamClassCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DigitalEntityParamClassIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.DigitalEntityParamClassName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DigitalEntityParamType).WithMany(p => p.DigitalEntityParamClass)
                .HasForeignKey(d => d.DigitalEntityParamTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deparamcls_ref_deparamtype");
        });

        modelBuilder.Entity<DigitalEntityParamGroup>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamGroupId).HasName("DigitalEntityParamGroup_pkey");

            entity.ToTable(tb => tb.HasComment("参数分组"));

            entity.Property(e => e.DigitalEntityParamGroupId).ValueGeneratedNever();
            entity.Property(e => e.DigitalEntityParamGroupCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DigitalEntityParamGroupIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.DigitalEntityParamGroupName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DigitalEntityParamClass).WithMany(p => p.DigitalEntityParamGroup)
                .HasForeignKey(d => d.DigitalEntityParamClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_depg_ref_depc");
        });

        modelBuilder.Entity<DigitalEntityParamItem>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamItemId).HasName("DigitalEntityParamItem_pkey");

            entity.HasIndex(e => e.DigitalEntityId, "ix_digitalentityparamitem_digitalentityid");

            entity.Property(e => e.DigitalEntityParamItemId).HasDefaultValueSql("\"nextval\"('\"DigitalEntityParamItem_DigitalEntityParamItemId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.DigitalEntity).WithMany(p => p.DigitalEntityParamItem)
                .HasForeignKey(d => d.DigitalEntityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deparamitem_ref_de");

            entity.HasOne(d => d.Param).WithMany(p => p.DigitalEntityParamItem)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_deparamitem_ref_param");

            entity.HasOne(d => d.Tag).WithMany(p => p.DigitalEntityParamItem)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_deparamitem_ref_tag");
        });

        modelBuilder.Entity<DigitalEntityParamTmpl>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamTmplId).HasName("DigitalEntityParamTmpl_pkey");

            entity.Property(e => e.DigitalEntityParamTmplId).ValueGeneratedNever();

            entity.HasOne(d => d.DigitalEntityParamAttr).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.DigitalEntityParamAttrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deptmpl_ref_depattr");

            entity.HasOne(d => d.DigitalEntityParamClass).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.DigitalEntityParamClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deparamtmpl_ref_deparamclass");

            entity.HasOne(d => d.DigitalEntityParamGroup).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.DigitalEntityParamGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deparamtmpl_ref_deparamgroup");

            entity.HasOne(d => d.DigitalEntityParamType).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.DigitalEntityParamTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deparamtmpl_ref_deparamtype");

            entity.HasOne(d => d.DigitalEntityType).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.DigitalEntityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EParamTmpl_REF_EType");

            entity.HasOne(d => d.Param).WithMany(p => p.DigitalEntityParamTmpl)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_deparamtmpl_ref_param");
        });

        modelBuilder.Entity<DigitalEntityParamType>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamTypeId).HasName("DigitalEntityParamType_pkey");

            entity.ToTable(tb => tb.HasComment("设定、运行、报警等"));

            entity.Property(e => e.DigitalEntityParamTypeId).ValueGeneratedNever();
            entity.Property(e => e.DigitalEntityParamTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DigitalEntityParamTypeIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.DigitalEntityParamTypeName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<DigitalEntityPropItem>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityPropItemId).HasName("pk_digitalentitypropitem");

            entity.Property(e => e.DigitalEntityPropItemId).HasDefaultValueSql("\"nextval\"('\"DigitalEntityPropItem_DigitalEntityPropItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DigitalEntity).WithMany(p => p.DigitalEntityPropItem)
                .HasForeignKey(d => d.DigitalEntityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_depropitem_ref_de");

            entity.HasOne(d => d.Prop).WithMany(p => p.DigitalEntityPropItem)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_depropitem_ref_prop");
        });

        modelBuilder.Entity<DigitalEntityPropTmpl>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityPropTmplId).HasName("pk_digitalentityproptmpl");

            entity.Property(e => e.DigitalEntityPropTmplId).ValueGeneratedNever();

            entity.HasOne(d => d.DigitalEntityType).WithMany(p => p.DigitalEntityPropTmpl)
                .HasForeignKey(d => d.DigitalEntityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deproptmpl_ref_detype");

            entity.HasOne(d => d.Prop).WithMany(p => p.DigitalEntityPropTmpl)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_deproptmpl_ref_prop");
        });

        modelBuilder.Entity<DigitalEntityType>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityTypeId).HasName("DigitalEntityType_pkey");

            entity.ToTable(tb => tb.HasComment("注塑机，CNC，模温机，EnergyMeter等"));

            entity.Property(e => e.DigitalEntityTypeId).ValueGeneratedNever();
            entity.Property(e => e.DigitalEntityBizType).HasComment("0,Other;1,Equipment;2,Meter;3,Mold,");
            entity.Property(e => e.DigitalEntityTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.DigitalEntityTypeIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.DigitalEntityTypeName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmplId).HasName("Employee_pkey");

            entity.Property(e => e.EmplId).HasDefaultValueSql("\"nextval\"('\"Employee_EmplId_seq\"'::\"regclass\")");
            entity.Property(e => e.EmpContractType).HasComment("正式​Regular​；劳务派遣​Dispatched；实习生​Intern；外包​Outsourced​；");
            entity.Property(e => e.EmpStatus).HasComment("在职Active​；试用Probation​；离职Terminated");
            entity.Property(e => e.EmplCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.EmplName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.TerminatedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.EmpUser).WithMany(p => p.Employee)
                .HasForeignKey(d => d.EmpUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_REF_USER");
        });

        modelBuilder.Entity<Enterprise>(entity =>
        {
            entity.HasKey(e => e.EnterpriseId).HasName("Enterprise_pkey");

            entity.ToTable(tb => tb.HasComment("企业，EnterpriseID为CID"));

            entity.Property(e => e.EnterpriseId).ValueGeneratedNever();
            entity.Property(e => e.EnterpriseCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.EnterpriseLogo)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.EnterpriseName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EnterpriseShortName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EnterpriseSlogan)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Eq>(entity =>
        {
            entity.HasKey(e => e.EqId).HasName("Eq_pkey");

            entity.ToTable(tb => tb.HasComment("设备基础表\r\n\r\n\r\n"));

            entity.HasIndex(e => e.EqClassId, "IX_EQP_ClsID");

            entity.HasIndex(e => e.IsEnable, "ix_eq_isenable").HasFilter("(\"IsEnable\" = true)");

            entity.Property(e => e.EqId).HasDefaultValueSql("\"nextval\"('\"Eq_EqId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqBrand)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqSpec)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqStatus).HasDefaultValue(0);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.Dept).WithMany(p => p.Eq)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQ_REF_DEPT");

            entity.HasOne(d => d.DigitalEntity).WithMany(p => p.Eq)
                .HasForeignKey(d => d.DigitalEntityId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eq_ref_de");

            entity.HasOne(d => d.EqClass).WithMany(p => p.Eq)
                .HasForeignKey(d => d.EqClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_eq_ref_eqcls");
        });

        modelBuilder.Entity<EqClass>(entity =>
        {
            entity.HasKey(e => e.EqClassId).HasName("EqClass_pkey");

            entity.HasIndex(e => e.ParentId, "IX_EQPC_ParentID");

            entity.Property(e => e.EqClassId).HasDefaultValueSql("\"nextval\"('\"EqClass_EqClassId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqClassCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.EqClassName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<EqFailure>(entity =>
        {
            entity.HasKey(e => e.EqFailureId).HasName("PK_EQFAILURE");

            entity.ToTable(tb => tb.HasComment("设备故障"));

            entity.Property(e => e.EqFailureId).HasDefaultValueSql("\"nextval\"('\"EqFailure_EqFailureId_seq1\"'::\"regclass\")");
            entity.Property(e => e.EqFailureCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.EqFailureName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqFailureSeverity).HasComment("等级");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.EqClass).WithMany(p => p.EqFailure)
                .HasForeignKey(d => d.EqClassId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQFAIL_REF_EQCLS");
        });

        modelBuilder.Entity<EqInspDetail>(entity =>
        {
            entity.HasKey(e => e.EqInspDetailId).HasName("PK_EQINSPDETAIL");

            entity.Property(e => e.EqInspDetailId).HasDefaultValueSql("\"nextval\"('\"EqInspDetail_EqInspDetailId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqInspValue)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Remark)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.EqInspItem).WithMany(p => p.EqInspDetail)
                .HasForeignKey(d => d.EqInspItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQINSPDE_REFERENCE_EQINSPIT");

            entity.HasOne(d => d.EqInspOrder).WithMany(p => p.EqInspDetail)
                .HasForeignKey(d => d.EqInspOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ECOPI_REF_ECO");
        });

        modelBuilder.Entity<EqInspItem>(entity =>
        {
            entity.HasKey(e => e.EqInspItemId).HasName("PK_EQINSPITEM");

            entity.Property(e => e.EqInspItemId).HasDefaultValueSql("\"nextval\"('\"EqInspItem_EqInspItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqInspItemName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InspMethodDesc)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.IsRequired)
                .HasDefaultValue(true)
                .HasComment("必须检查项默认为true");
            entity.Property(e => e.LslValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("下限LSL");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NominalValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("目标值");
            entity.Property(e => e.UslValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("上限USL");
            entity.Property(e => e.ValuePrecision).HasComment("值精度");
            entity.Property(e => e.ValueType).HasComment("值类型");

            entity.HasOne(d => d.EqInspSpec).WithMany(p => p.EqInspItem)
                .HasForeignKey(d => d.EqInspSpecId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQII_REF_EQIS");
        });

        modelBuilder.Entity<EqInspOrder>(entity =>
        {
            entity.HasKey(e => e.EqInspOrderId).HasName("PK_EQINSPORDER");

            entity.ToTable(tb => tb.HasComment("设备点检单"));

            entity.Property(e => e.EqInspOrderId).HasDefaultValueSql("\"nextval\"('\"EqInspOrder_EqInspOrderId_seq1\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OrderNO)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.ReviewedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("审核时间");
            entity.Property(e => e.ReviewedBy).HasComment("审核员");
            entity.Property(e => e.StartedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StartedBy).HasComment("点检员");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EqInspOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIO_REF_CUSER");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqInspOrder)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQINSPOR_REFERENCE_EQ");

            entity.HasOne(d => d.EqInspSpec).WithMany(p => p.EqInspOrder)
                .HasForeignKey(d => d.EqInspSpecId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIO_REF_EQIS");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.EqInspOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIO_REF_RVUSER");

            entity.HasOne(d => d.StartedByNavigation).WithMany(p => p.EqInspOrderStartedByNavigation)
                .HasForeignKey(d => d.StartedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIO_REF_SUSER");
        });

        modelBuilder.Entity<EqInspSpec>(entity =>
        {
            entity.HasKey(e => e.EqInspSpecId).HasName("PK_EQINSPSPEC");

            entity.ToTable(tb => tb.HasComment("设备点检规程"));

            entity.Property(e => e.EqInspSpecId).HasDefaultValueSql("\"nextval\"('\"EqInspSpec_EqInspSpecId_seq1\"'::\"regclass\")");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EqInspSpecCode)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.CycleValue)
    .IsRequired()
    .HasMaxLength(200);
            entity.Property(e => e.EqInspSpecName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqInspSpecVersion)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.EqInspSpecDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIS_REF_DUSER");

            entity.HasOne(d => d.EqClass).WithMany(p => p.EqInspSpec)
                .HasForeignKey(d => d.EqClassId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIS_REF_EQCLS");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.EqInspSpecObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIS_REF_OUSER");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.EqInspSpecReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIS_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.EqInspSpecReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQIS_REF_RVUSER");
        });

        modelBuilder.Entity<EqMaintItem>(entity =>
        {
            entity.HasKey(e => e.EqMaintItemId).HasName("PK_EQMAINTITEM");

            entity.ToTable(tb => tb.HasComment("设备保养项目"));

            entity.Property(e => e.EqMaintItemId).HasDefaultValueSql("\"nextval\"('\"EqMaintItem_EqMaintItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqMaintItemName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EstHours)
                .HasPrecision(18, 6)
                .HasComment("预估时间");
            entity.Property(e => e.MaintStandard)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("维护标准");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ToolMaterialDesc)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("工具物料描述");

            entity.HasOne(d => d.EqMaintSpec).WithMany(p => p.EqMaintItem)
                .HasForeignKey(d => d.EqMaintSpecId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EQMI_REF_EQMS");
        });

        modelBuilder.Entity<EqMaintOrder>(entity =>
        {
            entity.HasKey(e => e.EqMaintOrderId).HasName("PK_EQMAINTORDER");

            entity.HasIndex(e => e.EqId, "IX_EqMaintOrder_EqId");

            entity.HasIndex(e => e.EqMaintSpecId, "IX_EqMaintOrder_EqMaintSpecId");

            entity.Property(e => e.EqMaintOrderId).HasDefaultValueSql("\"nextval\"('\"EqMaintOrder_EqMaintOrderId_seq1\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OrderNO)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.ReviewedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("审核时间");
            entity.Property(e => e.ReviewedBy).HasComment("审核员");
            entity.Property(e => e.StartedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StartedBy).HasComment("保养员");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EqMaintOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMO_REF_CUSER");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqMaintOrder)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMO_REF_EQ");

            entity.HasOne(d => d.EqMaintSpec).WithMany(p => p.EqMaintOrder)
                .HasForeignKey(d => d.EqMaintSpecId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMO_REF_EQMS");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.EqMaintOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMO_REF_RVUSER");

            entity.HasOne(d => d.StartedByNavigation).WithMany(p => p.EqMaintOrderStartedByNavigation)
                .HasForeignKey(d => d.StartedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMO_REF_SUSER");
        });

        modelBuilder.Entity<EqMaintOrderDetail>(entity =>
        {
            entity.HasKey(e => e.EqMaintOrderDetailId).HasName("PK_EQMAINTORDERDETAIL");

            entity.Property(e => e.EqMaintOrderDetailId).HasDefaultValueSql("\"nextval\"('\"EqMaintOrderDetail_EqMaintOrderDetailId_seq1\"'::\"regclass\")");
            entity.Property(e => e.IsDone).HasComment("是否完成");
            entity.Property(e => e.Remark)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.EqMaintItem).WithMany(p => p.EqMaintOrderDetail)
                .HasForeignKey(d => d.EqMaintItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMOD_REF_EQMI");

            entity.HasOne(d => d.EqMaintOrder).WithMany(p => p.EqMaintOrderDetail)
                .HasForeignKey(d => d.EqMaintOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EQMOD_REF_EQMO");
        });

        modelBuilder.Entity<EqMaintSpec>(entity =>
        {
            entity.HasKey(e => e.EqMaintSpecId).HasName("PK_EQMAINTSPEC");

            entity.ToTable(tb => tb.HasComment("设备保养规程"));

            entity.Property(e => e.EqMaintSpecId).HasDefaultValueSql("\"nextval\"('\"EqMaintSpec_EqMaintSpecId_seq1\"'::\"regclass\")");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EqMaintSpecCode)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.EqMaintSpecName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CycleValue)
.IsRequired()
.HasMaxLength(200);
            entity.Property(e => e.EqMaintSpecVersion)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.EqMaintSpecDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMS_REF_DUSER");

            entity.HasOne(d => d.EqClass).WithMany(p => p.EqMaintSpec)
                .HasForeignKey(d => d.EqClassId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMS_REF_EQCLS");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.EqMaintSpecObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMS_REF_OUSER");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.EqMaintSpecReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMS_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.EqMaintSpecReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQMS_REF_RVUSER");
        });

        modelBuilder.Entity<EqRepairOrder>(entity =>
        {
            entity.HasKey(e => e.EqRepairOrderId).HasName("PK_EQREPAIRORDER");

            entity.Property(e => e.EqRepairOrderId).HasDefaultValueSql("\"nextval\"('\"EqRepairOrder_EqRepairOrderId_seq1\"'::\"regclass\")");
            entity.Property(e => e.ApprovedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ClosedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CompletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EqRepairOrderNO)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RootCause)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Solution)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StartedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.EqRepairOrderApprovedByNavigation)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRO_REF_APUSER");

            entity.HasOne(d => d.AssignToNavigation).WithMany(p => p.EqRepairOrderAssignToNavigation)
                .HasForeignKey(d => d.AssignTo)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRO_REF_ASUSER");

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.EqRepairOrderClosedByNavigation)
                .HasForeignKey(d => d.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRO_REF_CLUSER");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EqRepairOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRO_REF_CUSER");

            entity.HasOne(d => d.EqRepairReq).WithMany(p => p.EqRepairOrder)
                .HasForeignKey(d => d.EqRepairReqId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EQRO_REF_EQRR");
        });

        modelBuilder.Entity<EqRepairReq>(entity =>
        {
            entity.HasKey(e => e.EqRepairReqId).HasName("PK_EQREPAIRREQ");

            entity.ToTable(tb => tb.HasComment("设备维修申请"));

            entity.Property(e => e.EqRepairReqId).HasDefaultValueSql("\"nextval\"('\"EqRepairReq_EqRepairReqId_seq1\"'::\"regclass\")");
            entity.Property(e => e.ApprovedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EqFailureDesc)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.EqRepairReqNO)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.EqRepairReqApprovedByNavigation)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRR_REF_AUSER");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EqRepairReqCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQRR_REF_CUSER");

            entity.HasOne(d => d.EqFailure).WithMany(p => p.EqRepairReq)
                .HasForeignKey(d => d.EqFailureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EQRR_REF_EQF");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqRepairReq)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EQREPAIR_REFERENCE_EQ");
        });

        modelBuilder.Entity<EqStatusConcat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("EqStatusConcat_pkey");

            entity.ToTable(tb => tb.HasComment("设备状态聚合，自然日在零点截断"));

            entity.HasIndex(e => new { e.EqId, e.Id }, "ix_eqstatusconcat_eqid_id").IsDescending(false, true);

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"EqStatusConcat_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.PeriodBeginDt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PeriodEndDt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StatsDate).HasComment("统计日期");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqStatusConcat)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_esconcat_ref_eq");
        });

        modelBuilder.Entity<EqUnitAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("EqUnitAsgmt_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"EqUnitAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqUnitAsgmt)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_equa_ref_eq");

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.EqUnitAsgmt)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_equa_ref_workunit");
        });

        modelBuilder.Entity<FactEq>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FACTEQ");

            entity.ToTable(tb => tb.HasComment("设备事实表"));

            entity.HasIndex(e => e.EqId, "IX_FactEq_Eq");

            entity.HasIndex(e => new { e.SiteId, e.AreaId, e.WorkCenterId, e.WorkUnitId }, "IX_FactEq_SpaceGran");

            entity.HasIndex(e => new { e.StatsDate, e.WorkShiftId }, "IX_FactEq_TimeGran");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"FactEq_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AreaId).HasComment("车间");
            entity.Property(e => e.EngineeringHours)
                .HasPrecision(18, 6)
                .HasComment("工程/调试时长（EqStatus.Engineering）");
            entity.Property(e => e.EqId).HasComment("设备");
            entity.Property(e => e.NonScheduledTimeHours)
                .HasPrecision(18, 6)
                .HasComment("其它停机时长");
            entity.Property(e => e.ProductiveHours)
                .HasPrecision(18, 6)
                .HasComment("运行时长");
            entity.Property(e => e.ScheduledDowntimeHours)
                .HasPrecision(18, 6)
                .HasComment("计划停机时长");
            entity.Property(e => e.SiteId).HasComment("工厂");
            entity.Property(e => e.StandbyHours)
                .HasPrecision(18, 6)
                .HasComment("空闲时长");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.TotalHours)
                .HasPrecision(18, 6)
                .HasComment("统计总时长");
            entity.Property(e => e.UnscheduledDowntimeHours)
                .HasPrecision(18, 6)
                .HasComment("非计划停机时长（故障）");
            entity.Property(e => e.FailureCount).HasComment("班次内故障次数（EqRepairReq）");
            entity.Property(e => e.RepairCount).HasComment("班次内完成维修次数（EqRepairOrder.CompletedAt）");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");
            entity.Property(e => e.WorkShiftId).HasComment("班次");
            entity.Property(e => e.WorkUnitId).HasComment("工作单元");
        });

        modelBuilder.Entity<FactLabor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FACTLABOR");

            entity.ToTable(tb => tb.HasComment("劳动力事实表"));

            entity.HasIndex(e => new { e.SiteId, e.AreaId, e.WorkCenterId, e.WorkUnitId }, "IX_FactLabor_SpaceGran");

            entity.HasIndex(e => new { e.StatsDate, e.WorkShiftId }, "IX_FactLabor_TimeGran");

            entity.HasIndex(e => e.WorkGroupId, "IX_FactLabor_WorkGroup");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"FactLabor_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.ActualHeadCount).HasComment("实际人员数");
            entity.Property(e => e.ActualManHours)
                .HasPrecision(18, 6)
                .HasComment("时机工时");
            entity.Property(e => e.AreaId).HasComment("车间");
            entity.Property(e => e.OvertimeHours)
                .HasPrecision(18, 6)
                .HasComment("加班工时");
            entity.Property(e => e.PlanHeadCount).HasComment("计划人员数");
            entity.Property(e => e.PlanManHours)
                .HasPrecision(18, 6)
                .HasComment("计划工时");
            entity.Property(e => e.SiteId).HasComment("工厂");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");
            entity.Property(e => e.WorkGroupId).HasComment("班组");
            entity.Property(e => e.WorkShiftId).HasComment("班次");
            entity.Property(e => e.WorkUnitId).HasComment("工作单元");
        });

        modelBuilder.Entity<FactProd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FACTPROD");

            entity.ToTable(tb => tb.HasComment("生产事实表"));

            entity.HasIndex(e => new { e.SiteId, e.AreaId, e.WorkCenterId, e.WorkUnitId }, "IX_FactProd_SpaceGran");

            entity.HasIndex(e => new { e.StatsDate, e.WorkShiftId }, "IX_FactProd_TimeGran");

            entity.HasIndex(e => e.WorkOrderId, "IX_FactProd_Wo");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"FactProd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AreaId).HasComment("车间");
            entity.Property(e => e.EqId).HasComment("设备");
            entity.Property(e => e.OutputQty)
                .HasPrecision(18, 6)
                .HasComment("报工数量");
            entity.Property(e => e.PlanHours)
                .HasPrecision(18, 6)
                .HasComment("计划工作小时");
            entity.Property(e => e.PlanQty)
                .HasPrecision(18, 6)
                .HasComment("计划数量");
            entity.Property(e => e.QualifiedQty)
                .HasPrecision(18, 6)
                .HasComment("合格数量");
            entity.Property(e => e.RealQty)
                .HasPrecision(18, 6)
                .HasComment("实际数量（设备采集数量）");
            entity.Property(e => e.ReworkQty)
                .HasPrecision(18, 6)
                .HasComment("返工数量");
            entity.Property(e => e.RunHours)
                .HasPrecision(18, 6)
                .HasComment("实际工作小时");
            entity.Property(e => e.ScrapQty)
                .HasPrecision(18, 6)
                .HasComment("报废数量");
            entity.Property(e => e.SiteId).HasComment("工厂");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.StdQty)
                .HasPrecision(18, 6)
                .HasComment("理论数量");
            entity.Property(e => e.UnqualifiedQty)
                .HasPrecision(18, 6)
                .HasComment("不合格数量");
            entity.Property(e => e.StdWorkHours)
                .HasPrecision(18, 6)
                .HasComment("标准作业小时 Qty*StandardTime/3600");
            entity.Property(e => e.ClosedOrderCount)
                .HasPrecision(18, 6)
                .HasComment("班次内结案工单笔数");
            entity.Property(e => e.OrderCount)
                .HasPrecision(18, 6)
                .HasComment("统计日工单笔数（挂在当日第一班）");
            entity.Property(e => e.PlanWindowHours)
                .HasPrecision(18, 6)
                .HasComment("计划期间与班次窗交集工时");
            entity.Property(e => e.OnTimeRunHours)
                .HasPrecision(18, 6)
                .HasComment("计划期间内实际工时");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");
            entity.Property(e => e.WorkOrderId).HasComment("工单");
            entity.Property(e => e.WorkShiftId).HasComment("班次");
            entity.Property(e => e.WorkUnitId).HasComment("工作单元");
        });

        modelBuilder.Entity<FactQuality>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FACTQUALITY");

            entity.ToTable(tb => tb.HasComment("质量事实表"));

            entity.HasIndex(e => new { e.SiteId, e.AreaId, e.WorkCenterId }, "IX_FactQuality_SpaceGran");

            entity.HasIndex(e => new { e.StatsDate, e.WorkShiftId }, "IX_FactQuality_TimeGran");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"FactQuality_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AreaId).HasComment("车间");
            entity.Property(e => e.FaiQualifiedCount)
                .HasPrecision(18, 6)
                .HasComment("首件检查合格笔数");
            entity.Property(e => e.FaiTotalCount)
                .HasPrecision(18, 6)
                .HasComment("首件检查总笔数");
            entity.Property(e => e.ProcessQualifiedCount)
                .HasPrecision(18, 6)
                .HasComment("过程检查合格笔数");
            entity.Property(e => e.ProcessTotalCount)
                .HasPrecision(18, 6)
                .HasComment("过程检查总笔数");

            entity.Property(e => e.FinalTotalQty)
                .HasPrecision(18, 6)
                .HasComment("终检总数量（FQC/全检 InspOrder.Qty）");
            entity.Property(e => e.FinalQualifiedQty)
                .HasPrecision(18, 6)
                .HasComment("终检合格数量（FQC/全检 InspOrder.QualifiedQty）");
            entity.Property(e => e.FinalDefectQty)
                .HasPrecision(18, 6)
                .HasComment("终检缺陷数量（FQC/全检 InspOrderDefectDetail.Quantity 合计）");

            entity.Property(e => e.SiteId).HasComment("工厂");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");
            entity.Property(e => e.WorkShiftId).HasComment("班次");
        });

        modelBuilder.Entity<Indicator>(entity =>
        {
            entity.HasKey(e => e.IndicatorId).HasName("PK_INDICATOR");

            entity.ToTable(tb => tb.HasComment("指标定义"));

            entity.Property(e => e.IndicatorId).HasDefaultValueSql("\"nextval\"('\"Indicator_IndicatorId_seq\"'::\"regclass\")");
            entity.Property(e => e.IndicatorCode)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("指标编码");
            entity.Property(e => e.IndicatorName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("指标名称");
            entity.Property(e => e.IndicatorType).HasComment("指标类别：LABOR/MACHINE/INVENTORY/ENERGY");
            entity.Property(e => e.IsKpi).HasComment("是否关键绩效指标");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<IndicatorCube>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_INDICATORCUBE");

            entity.ToTable(tb => tb.HasComment("指标矩阵"));

            entity.HasIndex(e => e.IndicatorId, "IX_INDCUBE_IND");

            entity.HasIndex(e => e.DimMachine, "IX_INDCUBE_MACHINE");

            entity.HasIndex(e => new { e.SpaceGranularity, e.DimSite, e.DimArea, e.DimWorkCenter, e.DimWorkUnit }, "IX_INDCUBE_SPACE");

            entity.HasIndex(e => new { e.TimeGranularity, e.DimYear, e.DimMonth, e.DimWeek, e.DimDay, e.DimWorkShift }, "IX_INDCUBE_TIME");

            entity.HasIndex(e => e.DimWorkGroup, "IX_INDCUBE_WORKGROUP");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"IndicatorCube_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CalcAt)
                .HasComment("计算时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.DimArea).HasComment("区域");
            entity.Property(e => e.DimDay).HasComment("日");
            entity.Property(e => e.DimMachine).HasComment("机器");
            entity.Property(e => e.DimMonth).HasComment("月");
            entity.Property(e => e.DimSite).HasComment("工厂");
            entity.Property(e => e.DimWeek).HasComment("周");
            entity.Property(e => e.DimWorkCenter).HasComment("中心");
            entity.Property(e => e.DimWorkGroup).HasComment("班组");
            entity.Property(e => e.DimWorkShift).HasComment("班");
            entity.Property(e => e.DimWorkUnit).HasComment("单元");
            entity.Property(e => e.DimYear).HasComment("年");
            entity.Property(e => e.IndicatorId).HasComment("指标ID");
            entity.Property(e => e.IndicatorValue)
                .HasPrecision(18, 6)
                .HasComment("指标值");
            entity.Property(e => e.IndicatorVersion)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("版本");
            entity.Property(e => e.SpaceGranularity).HasComment("空间粒度：SITE/AREA/WORKCENTER/WORKUNIT");
            entity.Property(e => e.TimeGranularity).HasComment("时间粒度：YEAR / MONTH / WEEK / DAY / WORKSHIFT ");

            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorCube)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INDCUBE_REF_IND");
        });

        modelBuilder.Entity<IndicatorDef>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_INDICATORDEF");

            entity.ToTable(tb => tb.HasComment("指标定义"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"IndicatorDef_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CriticalValue)
                .HasPrecision(18, 6)
                .HasComment("严重值");
            entity.Property(e => e.EffectiveFrom)
                .HasComment("生效开始时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EffectiveTo)
                .HasComment("生效结束时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IndicatorCaliber)
                .IsRequired()
                .HasComment("统计口径");
            entity.Property(e => e.IndicatorExpr)
                .IsRequired()
                .HasComment("表达式");
            entity.Property(e => e.IndicatorVersion)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("版本");
            entity.Property(e => e.NormalizeRule)
                .IsRequired()
                .HasComment("归一化规则");
            entity.Property(e => e.TargetValue)
                .HasPrecision(18, 6)
                .HasComment("目标值");
            entity.Property(e => e.WarringValue)
                .HasPrecision(18, 6)
                .HasComment("报警值");
            entity.Property(e => e.Memo)
    .IsRequired()
    .HasMaxLength(500)
    .HasComment("");
            entity.Property(e => e.Description)
.IsRequired()
.HasMaxLength(500)
.HasComment("");
            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorDef)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INDDEF_REF_IND");
        });

        modelBuilder.Entity<IndicatorTimeGranularity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_INDICATORTIMEGRAN");

            entity.ToTable(tb => tb.HasComment("指标启用的时间粒度"));

            entity.HasIndex(e => e.IndicatorId, "IX_INDTIMEGRAN_IND");

            entity.HasIndex(e => new { e.IndicatorId, e.TimeGranularity }, "UX_INDTIMEGRAN_IND_TG").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"IndicatorTimeGranularity_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.TimeGranularity).HasComment("时间粒度：YEAR / MONTH / WEEK / DAY / WORKSHIFT");

            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorTimeGranularity)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_INDTIMEGRAN_REF_IND");
        });

        modelBuilder.Entity<IndicatorArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_INDICATORAREA");

            entity.ToTable(tb => tb.HasComment("指标适用区域"));

            entity.HasIndex(e => e.AreaId, "IX_INDAREA_AREA");

            entity.HasIndex(e => e.IndicatorId, "IX_INDAREA_IND");

            entity.HasIndex(e => new { e.IndicatorId, e.AreaId }, "UX_INDAREA_IND_AREA").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"IndicatorArea_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Area).WithMany(p => p.IndicatorArea)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INDAREA_REF_AREA");

            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorArea)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_INDAREA_REF_IND");
        });

        modelBuilder.Entity<InjectionMold>(entity =>
        {
            entity.HasKey(e => e.InjectionMoldId).HasName("InjectionMold_pkey");

            entity.ToTable(tb => tb.HasComment("注塑模具"));

            entity.Property(e => e.InjectionMoldId).HasDefaultValueSql("\"nextval\"('\"InjectionMold_InjectionMoldId_seq\"'::\"regclass\")");
            entity.Property(e => e.CavityQty)
                .HasPrecision(18, 4)
                .HasComment("穴数");
            entity.Property(e => e.CurrentWorkTimes).HasComment("当前使用次数");
            entity.Property(e => e.Depth)
                .HasPrecision(18, 6)
                .HasComment("长（mm）");
            entity.Property(e => e.Height)
                .HasPrecision(18, 6)
                .HasComment("高（mm）");
            entity.Property(e => e.InjectionMoldType).HasComment("单制品模具Simply Mold（单产品）；家族模Family Mold（A件+B件）；多色模具Multi-Shot Mold（先A色再B色）；包胶模Overmolding（分次执行）；");
            entity.Property(e => e.IsCavityMgtByProduct).HasComment("按产品管理穴数");
            entity.Property(e => e.StandardWorkTimes).HasComment("标准使用次数");
            entity.Property(e => e.UsefulCavityQty)
                .HasPrecision(18, 4)
                .HasComment("可用穴数");
            entity.Property(e => e.Weight)
                .HasPrecision(18, 6)
                .HasComment("重量（Kg）");
            entity.Property(e => e.Width)
                .HasPrecision(18, 6)
                .HasComment("宽（mm）");

            entity.HasOne(d => d.Tooling).WithMany(p => p.InjectionMold)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLIM_REF_TL");
        });

        modelBuilder.Entity<InjectionMoldCavity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_INJECTIONMOLDCAVITY");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"InjectionMoldCavity_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CavityQty)
                .HasPrecision(18, 4)
                .HasComment("穴数");
            entity.Property(e => e.UsefulCavityQty)
                .HasPrecision(18, 4)
                .HasComment("可用穴数");

            entity.HasOne(d => d.InjectionMold).WithMany(p => p.InjectionMoldCavity)
                .HasForeignKey(d => d.InjectionMoldId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLIMC_REF_TLIM");

            entity.HasOne(d => d.Inventory).WithMany(p => p.InjectionMoldCavity)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLIMC_REF_INV");
        });

        modelBuilder.Entity<InspOrder>(entity =>
        {
            entity.HasKey(e => e.InspOrderId).HasName("InspOrder_pkey");

            entity.ToTable(tb => tb.HasComment("检验单"));

            entity.Property(e => e.InspOrderId).HasDefaultValueSql("\"nextval\"('\"InspOrder_InspOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("产品批次");
            entity.Property(e => e.ErpInspOrderNo)
    .IsRequired()
    .HasMaxLength(50)
    .HasComment("");
            entity.Property(e => e.ControlPlanStage).HasComment("IQC, IPQC, FQC, OQC​");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.GeneratedAt)
                .HasComment("生成时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.GeneratedBy).HasComment("生成人");
            entity.Property(e => e.InspOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InspOrderStatus).HasComment("生成Generate、制单Create、审核Review");
            entity.Property(e => e.InventoryId).HasComment("检测产品");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MachineNo)
                .HasMaxLength(50);
            entity.Property(e => e.Technician)
    .HasMaxLength(50);
            entity.Property(e => e.Qty)
                .HasPrecision(18, 6)
                .HasComment("检测数量");
            entity.Property(e => e.QualifiedQty)
                .HasPrecision(18, 6)
                .HasComment("合格数量");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.JudgedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.SourceType)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InspOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INSPORDER_REF_CUSER");

            entity.HasOne(d => d.GeneratedByNavigation).WithMany(p => p.InspOrderGeneratedByNavigation)
                .HasForeignKey(d => d.GeneratedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INSPORDER_REF_GUSER");

            entity.HasOne(d => d.Inventory).WithMany(p => p.InspOrder)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QCOrder_REF_INV");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.InspOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INSPORDER_REF_RUSER");

            entity.HasOne(d => d.JudgedByNavigation).WithMany(p => p.InspOrderJudgedByNavigation)
    .HasForeignKey(d => d.JudgedBy)
    .OnDelete(DeleteBehavior.Restrict)
    .HasConstraintName("FK_INSPORDER_REF_JUSER");

            entity.HasOne(d => d.Sip).WithMany(p => p.InspOrder)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_QCORDER_REF_SIP");
        });
        modelBuilder.Entity<InspOrderDefectDetail>(entity =>
        {
            entity.HasKey(e => e.InspOrderDefectDetailId).HasName("pk_insporderdefectdetail");

            entity.Property(e => e.InspOrderDefectDetailId).HasDefaultValueSql("\"nextval\"('\"InspOrderDefectDetail_InspOrderDefectDetailId_seq\"'::\"regclass\")");
            entity.Property(e => e.Quantity).HasPrecision(18, 6);

            entity.HasOne(d => d.Defect).WithMany(p => p.InspOrderDefectDetail)
                .HasForeignKey(d => d.DefectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_iodd_ref_detect");

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderDefectDetail)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_iodd_ref_insporder");
        });

        modelBuilder.Entity<InspWhiteSetting>(entity =>
        {
            entity.HasKey(e => e.InspWhiteSettingId).HasName("pk_inspwhitesetting");

            entity.Property(e => e.InspWhiteSettingId).HasDefaultValueSql("\"nextval\"('\"InspWhiteSetting_InspWhiteSettingId_seq\"'::\"regclass\")");
            entity.Property(e => e.MinQty).HasPrecision(18, 6);
            entity.Property(e => e.ProductStartWith)
    .IsRequired()
    .HasMaxLength(50)
    .HasComment("");
            entity.Property(e => e.Memo)
    .IsRequired()
    .HasMaxLength(200)
    .HasComment("");
        });

        modelBuilder.Entity<InspItemType>(entity =>
        {
            entity.HasKey(e => e.InspItemTypeId).HasName("pk_inspitemtype");

            entity.Property(e => e.InspItemTypeId).HasDefaultValueSql("\"nextval\"('\"InspItemType_InspItemTypeId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspItemTypeName)
    .IsRequired()
    .HasMaxLength(50)
    .HasComment("");
        });

        modelBuilder.Entity<InspOrderDetail>(entity =>
        {
            entity.HasKey(e => e.InspOrderDetailId).HasName("InspOrderDetail_pkey");

            entity.Property(e => e.InspOrderDetailId).HasDefaultValueSql("\"nextval\"('\"InspOrderDetail_InspOrderDetailId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspItemValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InspResult).HasComment("0，未检，1，合格，-1不合格，默认0");
            entity.Property(e => e.InspSn).HasComment("检测序号");
            entity.Property(e => e.InventorySn)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("序列���");

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderDetail)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_INSPOI_REF_INSPO");

            entity.HasOne(d => d.SipInspItem).WithMany(p => p.InspOrderDetail)
                .HasForeignKey(d => d.SipInspItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QCPI_REF_PARAM");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasIndex(e => e.InventoryClassId, "IX_INV_InvClassID");

            entity.HasIndex(e => e.InventoryCode, "IX_INV_InvCode").IsUnique();

            entity.HasIndex(e => e.InventoryExtCode, "IX_INV_InvExtCode");

            entity.Property(e => e.InventoryId).HasDefaultValueSql("\"nextval\"('\"Inventory_InventoryId_seq\"'::\"regclass\")");
            entity.Property(e => e.EndDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.InventoryBrand)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InventoryCode)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.InventoryExtCode)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.InventoryModelNo)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.InventoryName)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.InventoryOrigin)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StartDate).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.InventoryClass).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.InventoryClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inv_ref_invcls");

            entity.HasOne(d => d.InventoryType).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.InventoryTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inv_ref_invtype");

            entity.HasOne(d => d.MainUnit).WithMany(p => p.InventoryMainUnit)
                .HasForeignKey(d => d.MainUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inv_ref_mainunit");

            entity.HasOne(d => d.StockUnit).WithMany(p => p.InventoryStockUnit)
                .HasForeignKey(d => d.StockUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inv_ref_stockunit");

            entity.HasOne(d => d.UnitGroup).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.UnitGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_REF_UnitGroup");
        });

        modelBuilder.Entity<InventoryClass>(entity =>
        {
            entity.HasIndex(e => e.InventoryClassCode, "IX_INVCLS_Code").IsUnique();

            entity.Property(e => e.InventoryClassId).HasDefaultValueSql("\"nextval\"('\"InventoryClass_InventoryClassId_seq\"'::\"regclass\")");
            entity.Property(e => e.InventoryClassCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.InventoryClassName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<InventoryGtin>(entity =>
        {
            entity.HasKey(e => e.InventoryGtinId).HasName("pk_inventorygtin");

            entity.Property(e => e.InventoryGtinId).HasDefaultValueSql("\"nextval\"('\"InventoryGtin_InventoryGtinId_seq\"'::\"regclass\")");
            entity.Property(e => e.GtinCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.GtinType).HasComment("EAN,UPC");

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryGtin)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_invgtin_ref_inv");
        });

        modelBuilder.Entity<InventoryPackSpec>(entity =>
        {
            entity.HasKey(e => e.InventoryPackSpecId).HasName("pk_inventorypackspec");

            entity.Property(e => e.InventoryPackSpecId).HasDefaultValueSql("\"nextval\"('\"InventoryPackSpec_InventoryPackSpecId_seq\"'::\"regclass\")");
            entity.Property(e => e.Depth).HasPrecision(18, 6);
            entity.Property(e => e.GrossQty).HasPrecision(18, 6);
            entity.Property(e => e.Height).HasPrecision(18, 6);
            entity.Property(e => e.NetQty).HasPrecision(18, 6);
            entity.Property(e => e.Width).HasPrecision(18, 6);

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryPackSpec)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_invpack_ref_inv");
        });

        modelBuilder.Entity<InventoryProp>(entity =>
        {
            entity.HasKey(e => e.InventoryPropId).HasName("PK_InventoryProp");

            entity.Property(e => e.InventoryPropId).HasDefaultValueSql("\"nextval\"('\"InventoryProp_InventoryPropId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryProp)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_invprop_ref_inv");

            entity.HasOne(d => d.Prop).WithMany(p => p.InventoryProp)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_invprop_ref_prop");
        });

        modelBuilder.Entity<InventoryType>(entity =>
        {
            entity.HasKey(e => e.InventoryTypeId).HasName("pk_inventorytype");

            entity.ToTable(tb => tb.HasComment("保留：行业特点，可建立模板"));

            entity.Property(e => e.InventoryTypeId).ValueGeneratedNever();
            entity.Property(e => e.InventoryTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.InventoryTypeIcon)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.InventoryTypeName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<LineEndRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINEENDRECORD");

            entity.ToTable(tb => tb.HasComment("产线结班"));

            entity.HasIndex(e => e.AreaId, "IX_LINEER_AREA");

            entity.HasIndex(e => e.StartRecordId, "IX_LINEER_LINESR");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineEndRecord_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EndAt)
                .HasComment("结班时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IssueNotes)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("问题记录");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ShiftSummary)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("班次总结\n");

            entity.HasOne(d => d.Area).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEER_REF_AREA");

            entity.HasOne(d => d.LeaderUser).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.LeaderUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEER_REF_USER");

            entity.HasOne(d => d.StartRecord).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.StartRecordId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEER_REF_LINESR");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEER_REF_WORKSHIFT");
        });

        modelBuilder.Entity<LineShiftSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINESHIFTSCHEDULE");

            entity.ToTable(tb => tb.HasComment("产线排班"));

            entity.HasIndex(e => e.AreaId, "IX_LINESS_AREA");

            entity.HasIndex(e => e.ScheduleDate, "IX_LINESS_DATE");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineShiftSchedule_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.LaborCount).HasComment("人员数量");

            entity.HasOne(d => d.Area).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESS_REF_AREA");

            entity.HasOne(d => d.WorkGroup).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.WorkGroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESS_REF_WORKGROU");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESS_REF_WORKSHIF");
        });

        modelBuilder.Entity<LineStartRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINESTARTRECORD");

            entity.ToTable(tb => tb.HasComment("产线开班"));

            entity.HasIndex(e => e.AreaId, "IX_LINESR_AREA");

            entity.HasIndex(e => e.ScheduleId, "IX_LINESR_SCH");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineStartRecord_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsEquipmentOk).HasComment("设备确认");
            entity.Property(e => e.IsMaterialReady).HasComment("物料确认");
            entity.Property(e => e.IsStaffConfirmed).HasComment("人员确认");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StartAt)
                .HasComment("开班时间")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Area).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESR_REF_AREA");

            entity.HasOne(d => d.LeaderUser).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.LeaderUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESR_REF_USER");

            entity.HasOne(d => d.Schedule).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESR_REF_LINESS");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESR_REF_WORKSHIFT");
        });

        modelBuilder.Entity<MaterialConsumption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MATERIALCONSUMPTION");

            entity.ToTable(tb => tb.HasComment("耗料"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MaterialConsumption_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ConsumedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ConsumedQty).HasPrecision(18, 6);
            entity.Property(e => e.ConsumptionMode).HasComment("Manual手动/倒冲Backflush /IoT计数TimedIoT / 扫码扣料ScanRealtime");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.ConsumedByNavigation).WithMany(p => p.MaterialConsumption)
                .HasForeignKey(d => d.ConsumedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_USER");

            entity.HasOne(d => d.Inventory).WithMany(p => p.MaterialConsumption)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MConsumption_REF_INV");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MaterialConsumption)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_MFGORDER");
        });

        modelBuilder.Entity<MaterialRecive>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MATERIALRECIVE");

            entity.ToTable(tb => tb.HasComment("收料"));

            entity.HasIndex(e => e.InventoryId, "ix_materialrecive_inventoryid");

            entity.HasIndex(e => e.MfgOrderId, "ix_materialrecive_mfgorderid");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MaterialRecive_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ReceivedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReceivedQty).HasPrecision(18, 6);

            entity.HasOne(d => d.Inventory).WithMany(p => p.MaterialRecive)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MRECIVE_REF_INV");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MaterialRecive)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_MFGORDER");

            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.MaterialRecive)
                .HasForeignKey(d => d.ReceivedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_USER");
        });

        modelBuilder.Entity<MaterialRequirement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MATERIALREQUIREMENT");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MaterialRequirement_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RequestNo)
    .IsRequired()
    .HasMaxLength(50);
            entity.Property(e => e.RequestBiz)
    .IsRequired()
    .HasMaxLength(25);
            entity.Property(e => e.RequestAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.RequestQty).HasPrecision(18, 6);

            entity.HasOne(d => d.Inventory).WithMany(p => p.MaterialRequirement)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MRD_REF_INV");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MaterialRequirement)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MR_REF_MO");

            entity.HasOne(d => d.RequestByNavigation).WithMany(p => p.MaterialRequirement)
                .HasForeignKey(d => d.RequestBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_USER");
        });

        modelBuilder.Entity<MaterialReturn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MATERIALRETURN");

            entity.ToTable(tb => tb.HasComment("退料"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MaterialReturn_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ReturnQty).HasPrecision(18, 6);
            entity.Property(e => e.ReturnReason)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ReturnedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Inventory).WithMany(p => p.MaterialReturn)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MRETURN_REF_INV");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MaterialReturn)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_MFGORDER");

            entity.HasOne(d => d.ReturnedByNavigation).WithMany(p => p.MaterialReturn)
                .HasForeignKey(d => d.ReturnedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MATERIAL_REFERENCE_USER");
        });

        modelBuilder.Entity<MfgOrder>(entity =>
        {
            entity.HasKey(e => e.MfgOrderId).HasName("pk_mfgorder");

            entity.HasIndex(e => e.AreaId, "ix_mfgorder_areaid");

            entity.HasIndex(e => e.DeptId, "ix_mfgorder_deptid");

            entity.HasIndex(e => e.MfgOrderTypeId, "ix_mfgorder_mfgordertypeid");

            entity.HasIndex(e => e.ProductId, "ix_mfgorder_productid");

            entity.Property(e => e.MfgOrderId).HasDefaultValueSql("\"nextval\"('\"MfgOrder_MfgOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.ClosedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ErpStatus)
                .HasDefaultValue(0)
                .HasComment("ERP订单状态：1创建、2发行、3备料、4发料、5进行、6完工、7入库、8关闭");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MfgOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.MfgOrderStatus).HasComment("MES内部订单状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭");
            entity.Property(e => e.PlanEndAt)
                .HasComment("计划结束")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.PlanStartAt)
                .HasComment("计划开始")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.ProdOrderNo)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("产品订单号：来源于ERP，用于Mo关联");
            entity.Property(e => e.Qty).HasPrecision(18, 6);
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Area).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_area");

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.MfgOrderClosedByNavigation)
                .HasForeignKey(d => d.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MO_REF_CLSUSER");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MfgOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MO_REF_CUSER");

            entity.HasOne(d => d.Dept).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MO_REF_DEPT");

            entity.HasOne(d => d.MfgOrderType).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.MfgOrderTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_motype");

            entity.HasOne(d => d.Product).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_inv");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.MfgOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_MO_REF_RUSER");

            entity.HasOne(d => d.Site).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_site");
        });

        modelBuilder.Entity<MfgOrderType>(entity =>
        {
            entity.HasKey(e => e.MfgOrderTypeId).HasName("pk_mfgordertype");

            entity.Property(e => e.MfgOrderTypeId).HasDefaultValueSql("\"nextval\"('\"MfgOrderType_MfgOrderTypeId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MfgOrderTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.MfgOrderTypeName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<ModbusRtuDevice>(entity =>
        {
            entity.HasKey(e => e.ModbusRtuDeviceId).HasName("pk_modbusrtudevice");

            entity.Property(e => e.ModbusRtuDeviceId).HasDefaultValueSql("\"nextval\"('\"ModbusRtuDevice_ModbusRtuDeviceId_seq\"'::\"regclass\")");
            entity.Property(e => e.DtuId)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Device).WithMany(p => p.ModbusRtuDevice)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mrd_ref_device");
        });

        modelBuilder.Entity<ModbusTcpDevice>(entity =>
        {
            entity.HasKey(e => e.ModbusTcpDeviceId).HasName("pk_modbustcpdevice");

            entity.Property(e => e.ModbusTcpDeviceId).HasDefaultValueSql("\"nextval\"('\"ModbusTcpDevice_ModbusTcpDeviceId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Device).WithMany(p => p.ModbusTcpDevice)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mtd_ref_device");
        });

        modelBuilder.Entity<MqttDevice>(entity =>
        {
            entity.HasKey(e => e.MqttDeviceId).HasName("pk_mqttdevice");

            entity.Property(e => e.MqttDeviceId).HasDefaultValueSql("\"nextval\"('\"MqttDevice_MqttDeviceId_seq\"'::\"regclass\")");
            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.Device).WithMany(p => p.MqttDevice)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mqd_ref_device");
        });

        modelBuilder.Entity<MqttServer>(entity =>
        {
            entity.HasKey(e => e.MqttServerId).HasName("pk_mqttserver");

            entity.Property(e => e.MqttServerId).HasDefaultValueSql("\"nextval\"('\"MqttServer_MqttServerId_seq\"'::\"regclass\")");
            entity.Property(e => e.EnableSSL).HasComment("启用SSL");
            entity.Property(e => e.HostName)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("主机名");
            entity.Property(e => e.IsEnable).HasComment("是否启用");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注");
            entity.Property(e => e.MqttVersion).HasComment("MQTT版本");
            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("密码");
            entity.Property(e => e.Port).HasComment("端口号");
            entity.Property(e => e.RetryInternal).HasComment("重连间隔");
            entity.Property(e => e.TimeoutInterval).HasComment("超时间隔");
            entity.Property(e => e.TslVersion).HasComment("传输层安全协议版本");
            entity.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("用户");
        });

        modelBuilder.Entity<Msg>(entity =>
        {
            entity.HasKey(e => e.MsgId).HasName("pk_msg");

            entity.ToTable(tb => tb.HasComment("消息"));

            entity.Property(e => e.MsgId).HasDefaultValueSql("\"nextval\"('\"Msg_MsgId_seq\"'::\"regclass\")");
            entity.Property(e => e.MsgContent)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MsgRsType).HasComment("收发类型");
            entity.Property(e => e.MsgTitle)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.MsgType).HasComment("消息类型：广播、点对点、*报警");
            entity.Property(e => e.SenderDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.MsgBizType).WithMany(p => p.Msg)
                .HasForeignKey(d => d.MsgBizTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msg_ref_msgbiztype");
        });

        modelBuilder.Entity<MsgBizType>(entity =>
        {
            entity.HasKey(e => e.MsgBizTypeId).HasName("pk_msgbiztype");

            entity.ToTable(tb => tb.HasComment("业务类型，质量、设备、安灯"));

            entity.Property(e => e.MsgBizTypeId).ValueGeneratedNever();
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MsgBizTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.MsgBizTypeName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<MsgCcRecipient>(entity =>
        {
            entity.HasKey(e => e.MsgCcRecipientId).HasName("pk_msgccrecipient");

            entity.Property(e => e.MsgCcRecipientId).HasDefaultValueSql("\"nextval\"('\"MsgCcRecipient_MsgCcRecipientId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgCcRecipient)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgccrcp_ref_msg");
        });

        modelBuilder.Entity<MsgDeleteRecord>(entity =>
        {
            entity.HasKey(e => e.MsgDeleteRecordId).HasName("pk_msgdeleterecord");

            entity.Property(e => e.MsgDeleteRecordId).HasDefaultValueSql("\"nextval\"('\"MsgDeleteRecord_MsgDeleteRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.DeleteDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgDeleteRecord)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgdltrcd_ref_msg");
        });

        modelBuilder.Entity<MsgReadRecord>(entity =>
        {
            entity.HasKey(e => e.MsgReadRecordId).HasName("pk_msgreadrecord");

            entity.Property(e => e.MsgReadRecordId).HasDefaultValueSql("\"nextval\"('\"MsgReadRecord_MsgReadRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.ReadDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgReadRecord)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgredrcd_ref_msg");
        });

        modelBuilder.Entity<MsgReceiveRecord>(entity =>
        {
            entity.HasKey(e => e.MsgReceiveRecordId).HasName("pk_msgreceiverecord");

            entity.Property(e => e.MsgReceiveRecordId).HasDefaultValueSql("\"nextval\"('\"MsgReceiveRecord_MsgReceiveRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.ReceiveDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgReceiveRecord)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgrcvrcd_ref_msg");
        });

        modelBuilder.Entity<MsgRecipient>(entity =>
        {
            entity.HasKey(e => e.MsgRecipientId).HasName("pk_msgrecipient");

            entity.Property(e => e.MsgRecipientId).HasDefaultValueSql("\"nextval\"('\"MsgRecipient_MsgRecipientId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgRecipient)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgrcp_ref_msg");
        });

        modelBuilder.Entity<MsgReplyRecord>(entity =>
        {
            entity.HasKey(e => e.MsgReplyRecordId).HasName("pk_msgreplyrecord");

            entity.Property(e => e.MsgReplyRecordId).HasDefaultValueSql("\"nextval\"('\"MsgReplyRecord_MsgReplyRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.ReplyDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Msg).WithMany(p => p.MsgReplyRecordMsg)
                .HasForeignKey(d => d.MsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgrplrcd_ref_msg");

            entity.HasOne(d => d.OriginalMsg).WithMany(p => p.MsgReplyRecordOriginalMsg)
                .HasForeignKey(d => d.OriginalMsgId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_msgrplrcd_ref_orgmsg");
        });

        modelBuilder.Entity<NavItem>(entity =>
        {
            entity.HasKey(e => e.NavItemId).HasName("pk_navitem");

            entity.ToTable(tb => tb.HasComment("导航，包括App的功能，Web的菜单"));

            entity.Property(e => e.NavItemId).HasDefaultValueSql("\"nextval\"('\"NavItem_NavItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.NavItemAddress)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.NavItemIcon)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NavItemName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.NavItemParams)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.NavItemType).HasComment("Folder,Function");
            entity.Property(e => e.SystemClient)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("Web,App,Hmi,TV");
            entity.Property(e => e.SystemEdition).HasComment("ESS\\STD\\PRO");

            entity.HasOne(d => d.SystemFunction).WithMany(p => p.NavItem)
                .HasForeignKey(d => d.SystemFunctionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_navitem_ref_sysmof");

            entity.HasOne(d => d.SystemModule).WithMany(p => p.NavItem)
                .HasForeignKey(d => d.SystemModuleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_navitem_ref_sysmod");
        });

        modelBuilder.Entity<OnsiteCurrentStock>(entity =>
        {
            entity.HasKey(e => e.OnsiteCurrentStockId).HasName("pk_onsitecurrentstock");

            entity.Property(e => e.OnsiteCurrentStockId).HasDefaultValueSql("\"nextval\"('\"OnsiteCurrentStock_OnsiteCurrentStockId_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Material).WithMany(p => p.OnsiteCurrentStock)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ocs_ref_inv");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.OnsiteCurrentStock)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ocs_ref_sc");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.OnsiteCurrentStock)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ocs_ref_su");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.OnsiteCurrentStock)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ocs_ref_sz");
        });

        modelBuilder.Entity<OnsiteStockRecord>(entity =>
        {
            entity.HasKey(e => e.OnsiteStockRecordId).HasName("pk_onsitestockrecord");

            entity.ToTable(tb => tb.HasComment("出入库记录"));

            entity.Property(e => e.OnsiteStockRecordId).HasDefaultValueSql("\"nextval\"('\"OnsiteStockRecord_OnsiteStockRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Qty).HasPrecision(18, 6);

            entity.HasOne(d => d.Material).WithMany(p => p.OnsiteStockRecord)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osr_ref_inv");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.OnsiteStockRecord)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osr_ref_sc");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.OnsiteStockRecord)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osr_ref_su");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.OnsiteStockRecord)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osr_ref_sz");
        });

        modelBuilder.Entity<OnsiteStorageMateriaDef>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_onsitestoragemateriadef");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"OnsiteStorageMateriaDef_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.MaxQty).HasPrecision(18, 6);

            entity.HasOne(d => d.Material).WithMany(p => p.OnsiteStorageMateriaDef)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osmd_ref_inv");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.OnsiteStorageMateriaDef)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osmd_ref_sc");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.OnsiteStorageMateriaDef)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osmd_ref_su");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.OnsiteStorageMateriaDef)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osmd_ref_sz");
        });

        modelBuilder.Entity<OnsiteStorageZone>(entity =>
        {
            entity.HasKey(e => e.OnsiteStorageZoneId).HasName("pk_onsitestoragezone");

            entity.Property(e => e.OnsiteStorageZoneId).HasDefaultValueSql("\"nextval\"('\"OnsiteStorageZone_OnsiteStorageZoneId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.OnsiteStorageZone)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osz_ref_sz");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.OnsiteStorageZone)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_osz_ref_wc");
        });

        modelBuilder.Entity<OpcUaDevice>(entity =>
        {
            entity.HasKey(e => e.OpcUaDeviceId).HasName("pk_opcuadevice");

            entity.Property(e => e.OpcUaDeviceId).HasDefaultValueSql("\"nextval\"('\"OpcUaDevice_OpcUaDeviceId_seq\"'::\"regclass\")");
            entity.Property(e => e.AuthMode).HasComment("认证方式");
            entity.Property(e => e.CertificateFile)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("证书文件");
            entity.Property(e => e.EnableSubscription).HasComment("启用订阅");
            entity.Property(e => e.EndpointUrl)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("端点URL");
            entity.Property(e => e.MaxNodesPerRead).HasComment("每次读取最大节点数");
            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.PrivateKeyFile)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("私钥文件");
            entity.Property(e => e.PublishingInterval).HasComment("发布间隔");
            entity.Property(e => e.SecurityMode).HasComment("消息加密方式");
            entity.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.Device).WithMany(p => p.OpcUaDevice)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_oud_ref_device");
        });

        modelBuilder.Entity<OpcUaServer>(entity =>
        {
            entity.HasKey(e => e.OpcUaServerId).HasName("pk_opcuaserver");

            entity.Property(e => e.OpcUaServerId).HasDefaultValueSql("\"nextval\"('\"OpcUaServer_OpcUaServerId_seq\"'::\"regclass\")");
            entity.Property(e => e.MaxConnections).HasComment("最大连接数");
            entity.Property(e => e.NodeNamespace).HasComment("节点命名空间");
            entity.Property(e => e.Port).HasComment("端口号");
        });

        modelBuilder.Entity<OperationStep>(entity =>
        {
            entity.HasKey(e => e.StepId).HasName("PK_OPERATIONSTEP");

            entity.ToTable(tb => tb.HasComment("工步"));

            entity.Property(e => e.StepId).HasDefaultValueSql("\"nextval\"('\"OperationStep_StepId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StepName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Operation).WithMany(p => p.OperationStep)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OPSTEP_REF_PRTNGOP");
        });

        modelBuilder.Entity<OrderNoCfg>(entity =>
        {
            entity.HasKey(e => e.OrderNoCfgId).HasName("pk_ordernocfg");

            entity.HasIndex(e => e.OrderType, "IX_OrderType").IsUnique();

            entity.Property(e => e.OrderNoCfgId).HasDefaultValueSql("\"nextval\"('\"OrderNoCfg_OrderNoCfgId_seq\"'::\"regclass\")");
            entity.Property(e => e.CurrentDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OrderNoPeriod)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.PrefixFormat)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.SuffixFormat)
                .IsRequired()
                .HasMaxLength(20);
        });

        modelBuilder.Entity<PackingOrder>(entity =>
        {
            entity.HasKey(e => e.PackingOrderId).HasName("pk_packingorder");

            entity.Property(e => e.PackingOrderId).ValueGeneratedNever();
            entity.Property(e => e.PackingOrderDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PackingOrderNo)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<PackingOrderDetail>(entity =>
        {
            entity.HasKey(e => e.PackingOrderDetailId).HasName("pk_packingorderdetail");

            entity.Property(e => e.PackingOrderDetailId).ValueGeneratedNever();
            entity.Property(e => e.Qty).HasPrecision(18, 6);

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.PackingOrderDetail)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pkgod_ref_mo");

            entity.HasOne(d => d.PackingOrder).WithMany(p => p.PackingOrderDetail)
                .HasForeignKey(d => d.PackingOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pkgod_ref_pkgo");
        });

        modelBuilder.Entity<Param>(entity =>
        {
            entity.HasKey(e => e.ParamId).HasName("pk_param");

            entity.ToTable(tb => tb.HasComment("Parameter参数（Param动态）\r\n"));

            entity.HasIndex(e => e.ParamCode, "ix_param_paramcode");

            entity.Property(e => e.ParamId).HasDefaultValueSql("\"nextval\"('\"Param_ParamId_seq\"'::\"regclass\")");
            entity.Property(e => e.DataMeasure)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认为空、预留作为定类、定序、定距、定比用途；它决定计算方法；");
            entity.Property(e => e.DataSrcType)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("Input输入、Enum枚举、Range范围");
            entity.Property(e => e.DataType).HasComment("默认为空，预留作为连续与离散数据用途；它决定了分析方法；");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ParamBizType)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("业务类型：Equipment设备、Meter仪表、Inspection检验");
            entity.Property(e => e.ParamCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ParamName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ParamType)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认为空、预留；");
            entity.Property(e => e.ValueDefault)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<ParamAlarmSetting>(entity =>
        {
            entity.HasKey(e => e.ParamAlarmSettingId).HasName("pk_paramalarmsetting");

            entity.HasIndex(e => e.AlarmSourceId, "IX_PrmAlmSt_AlmSrc");

            entity.HasIndex(e => e.ParamId, "IX_PrmAlmSt_Prm");

            entity.Property(e => e.ParamAlarmSettingId).HasDefaultValueSql("\"nextval\"('\"ParamAlarmSetting_ParamAlarmSettingId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamSource).HasComment("枚举型：None、Equipment、Meter");
            entity.Property(e => e.Threshold)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.AlarmSource).WithMany(p => p.ParamAlarmSetting)
                .HasForeignKey(d => d.AlarmSourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_prmalmst_ref_almsrc");

            entity.HasOne(d => d.Param).WithMany(p => p.ParamAlarmSetting)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prmalmst_ref_param");
        });

        modelBuilder.Entity<ParamDict>(entity =>
        {
            entity.HasKey(e => e.ParamDictId).HasName("pk_paramdict");

            entity.Property(e => e.ParamDictId).HasDefaultValueSql("\"nextval\"('\"ParamDict_ParamDictId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamKey)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Param).WithMany(p => p.ParamDict)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_paramdict_ref_param");
        });

        modelBuilder.Entity<ParamRange>(entity =>
        {
            entity.HasKey(e => e.ParamRangeId).HasName("pk_paramrange");

            entity.Property(e => e.ParamRangeId).HasDefaultValueSql("\"nextval\"('\"ParamRange_ParamRangeId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamKey)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ParamMaxValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ParamMinValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ParamStdValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Param).WithMany(p => p.ParamRange)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_paramrange_ref_param");
        });

        modelBuilder.Entity<PrintHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRINTHISTORY");

            entity.ToTable(tb => tb.HasComment("打印历史"));

            entity.HasIndex(e => new { e.OrderType, e.OrderId }, "IX_PrtHis_Order");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"PrintHistory_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DynamicFields)
                .HasMaxLength(500)
                .HasComment("动态字段快照（JSON对象）");
            entity.Property(e => e.OrderId).HasComment("单据Id");
            entity.Property(e => e.OrderType).HasComment("单据来源");
            entity.Property(e => e.PageCount).HasComment("页数");
            entity.Property(e => e.PrintTemplateId).HasComment("打印模板");
            entity.Property(e => e.PrintedAt)
                .HasComment("打印时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.PrintedBy).HasComment("打印人");

            entity.HasOne(d => d.PrintTemplate).WithMany(p => p.PrintHistory)
                .HasForeignKey(d => d.PrintTemplateId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRTHIS_REF_PRTTMPL");

            entity.HasOne(d => d.PrintedByNavigation).WithMany(p => p.PrintHistory)
                .HasForeignKey(d => d.PrintedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRTHIS_REF_PUSER");
        });

        modelBuilder.Entity<PrintTemplate>(entity =>
        {
            entity.HasKey(e => e.PrintTemplateId).HasName("pk_printtemplate");

            entity.Property(e => e.PrintTemplateId).HasDefaultValueSql("\"nextval\"('\"PrintTemplate_PrintTemplateId_seq\"'::\"regclass\")");
            entity.Property(e => e.DataSourceName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PrintTemplateName)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<ProdCpltOrder>(entity =>
        {
            entity.HasKey(e => e.ProdCpltOrderId).HasName("pk_prodcpltorder");

            entity.ToTable(tb => tb.HasComment("成品完工单"));

            entity.Property(e => e.ProdCpltOrderId).HasDefaultValueSql("\"nextval\"('\"ProdCpltOrder_ProdCpltOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt)
                .HasComment("创建时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedBy).HasComment("创建者");
            entity.Property(e => e.ErpStockInOrderNo)
.IsRequired()
.HasMaxLength(50)
.HasComment("");
            entity.Property(e => e.BatchNo)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("产品批次");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OrderNo)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.Qty).HasPrecision(18, 6);
            entity.Property(e => e.ReviewedAt)
                .HasComment("审核时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedBy).HasComment("审核人");
            entity.Property(e => e.StorageCellId).HasComment("网格Id");
            entity.Property(e => e.StorageZoneId).HasComment("成品存储区");

            entity.HasOne(d => d.Area).WithMany(p => p.ProdCpltOrder)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pco_ref_area");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.ProdCpltOrder)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pco_ref_mo");

            entity.HasOne(d => d.Product).WithMany(p => p.ProdCpltOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pco_ref_inv");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.ProdCpltOrder)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pco_ref_cell");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ProdCpltOrder)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pco_ref_whs");
        });

        modelBuilder.Entity<Prop>(entity =>
        {
            entity.HasKey(e => e.PropId).HasName("pk_prop");

            entity.ToTable(tb => tb.HasComment("Property特性（Prop 外属性）"));

            entity.Property(e => e.PropId).HasDefaultValueSql("\"nextval\"('\"Prop_PropId_seq\"'::\"regclass\")");
            entity.Property(e => e.DataMeasure).HasComment("默认为空、预留作为定类、定序、定距、定比用途；它决定计算方法；");
            entity.Property(e => e.DataSrcType).HasComment("Input输入、Enum枚举、Range范围");
            entity.Property(e => e.DataType).HasComment("默认为空，预留作为连续与离散数据用途；它决定了分析方法；");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.PropBizType).HasComment("业务类型：Equipment设备、Meter仪表、Inventory存货");
            entity.Property(e => e.PropCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.PropName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PropType).HasComment("默认为空、预留；它决定了业务行为；例如Attribute、Property；");
            entity.Property(e => e.ValueDefault)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<PropDict>(entity =>
        {
            entity.HasKey(e => e.PropDictId).HasName("pk_propdict");

            entity.ToTable(tb => tb.HasComment("字典取值"));

            entity.Property(e => e.PropDictId).HasDefaultValueSql("\"nextval\"('\"PropDict_PropDictId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropKey)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Prop).WithMany(p => p.PropDict)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_propdict_ref_prop");
        });

        modelBuilder.Entity<PropRange>(entity =>
        {
            entity.HasKey(e => e.PropRangeId).HasName("pk_proprange");

            entity.ToTable(tb => tb.HasComment("范围取值"));

            entity.Property(e => e.PropRangeId).HasDefaultValueSql("\"nextval\"('\"PropRange_PropRangeId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropKey)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.PropMaxValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PropMinValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PropStdValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Prop).WithMany(p => p.PropRange)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_proprange_ref_prop");
        });
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("pk_question");

            entity.ToTable(tb => tb.HasComment("问题管理（知识库）"));

            entity.Property(e => e.QuestionId).HasDefaultValueSql("\"nextval\"('\"Question_QuestionId_seq\"'::\"regclass\")");
            entity.Property(e => e.CreateAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.QuestionDescription)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("前景色");
            entity.Property(e => e.TitleName)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.Question)
                .HasForeignKey(d => d.CreateBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_q_ref_user");
        });

        modelBuilder.Entity<QuestionAttention>(entity =>
        {
            entity.HasKey(e => e.QuestionAttentionId).HasName("pk_questionattention");

            entity.ToTable(tb => tb.HasComment("用户关注"));

            entity.Property(e => e.QuestionAttentionId).HasDefaultValueSql("\"nextval\"('\"QuestionAttention_QuestionAttentionId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionAttention)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qa_ref_q");

            entity.HasOne(d => d.User).WithMany(p => p.QuestionAttention)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qa_ref_user");
        });
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("pk_role");

            entity.ToTable(tb => tb.HasComment("角色管理"));

            entity.Property(e => e.RoleId).HasDefaultValueSql("\"nextval\"('\"Role_RoleId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RoleName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<RoleDataRight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_roledataright");

            entity.ToTable(tb => tb.HasComment("数据权限规则表"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoleDataRight_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DataEntityType).HasComment("WorkOrder、IPQCOrder");
            entity.Property(e => e.DataScopeType).HasComment("Area车间,Self仅自己");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleDataRight)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_roledright_ref_role");
        });

        modelBuilder.Entity<Routing>(entity =>
        {
            entity.HasKey(e => e.RoutingId).HasName("PK_ROUTING");

            entity.ToTable(tb => tb.HasComment("工艺路线"));

            entity.Property(e => e.RoutingId).HasDefaultValueSql("\"nextval\"('\"Routing_RoutingId_seq\"'::\"regclass\")");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.RoutingDesignNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RoutingName)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.RoutingScope).HasComment("试生产Pilot Production/批量生产Mass Production​");
            entity.Property(e => e.RoutingStatus).HasComment("设计Design-审核Review-发布Release-废止Obsolete");
            entity.Property(e => e.RoutingType).HasComment("Standard Routing标准，详细Detailed Routing​");
            entity.Property(e => e.RoutingVersion)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.RoutingDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTING_REF_DUSER");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.RoutingObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTING_REF_OUSER");

            entity.HasOne(d => d.Product).WithMany(p => p.Routing)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTNG_REF_INV");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.RoutingReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTING_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.RoutingReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTING_REF_RVUSER");
        });

        modelBuilder.Entity<RoutingCenterAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROUTINGCENTERASGMT");

            entity.ToTable(tb => tb.HasComment("工作中心指定，Std可以多个，Detail只可以一个"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingCenterAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Operation).WithMany(p => p.RoutingCenterAsgmt)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RWCA_REF_RTNGOP");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.RoutingCenterAsgmt)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RWCA_REF_WC");
        });

        modelBuilder.Entity<RoutingOpNode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROUTINGOPNODE");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingOpNode_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.CurrentOp).WithMany(p => p.RoutingOpNodeCurrentOp)
                .HasForeignKey(d => d.CurrentOpId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RON_REF_CPRTNGOP");

            entity.HasOne(d => d.ParentOp).WithMany(p => p.RoutingOpNodeParentOp)
                .HasForeignKey(d => d.ParentOpId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RON_REF_PRTNGOP");
        });

        modelBuilder.Entity<RoutingOperation>(entity =>
        {
            entity.HasKey(e => e.OperationId).HasName("PK_ROUTINGOPERATION");

            entity.ToTable(tb => tb.HasComment("工序"));

            entity.Property(e => e.OperationId).HasDefaultValueSql("\"nextval\"('\"RoutingOperation_OperationId_seq\"'::\"regclass\")");
            entity.Property(e => e.LaborTime)
                .HasPrecision(18, 6)
                .HasComment("单件人工工时（秒）");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OperationExecMode).HasComment("Sequential\\Parallel");
            entity.Property(e => e.OperationName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RunTime)
                .HasPrecision(18, 6)
                .HasComment("实际单件加工时间（秒）");
            entity.Property(e => e.SetupTime)
                .HasPrecision(18, 6)
                .HasComment("安装时间（秒）");
            entity.Property(e => e.StandardTime)
                .HasPrecision(18, 6)
                .HasComment("理论单件标准工时（秒）");
            entity.Property(e => e.TeardownTime)
                .HasPrecision(18, 6)
                .HasComment("卸装时间（秒）");

            entity.HasOne(d => d.Routing).WithMany(p => p.RoutingOperation)
                .HasForeignKey(d => d.RoutingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTNGOP_REF_RTNG");
        });

        modelBuilder.Entity<RoutingParamAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROUTINGPARAMASGMT");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingParamAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Operation).WithMany(p => p.RoutingParamAsgmt)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RPA_REF_RTNGOP");

            entity.HasOne(d => d.Param).WithMany(p => p.RoutingParamAsgmt)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROPA_REF_PARAM");
        });

        modelBuilder.Entity<RoutingToolingAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROUTINGTOOLINGASGMT");

            entity.ToTable(tb => tb.HasComment("Process Tooling Assignment加工工具指定"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingToolingAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTA_REF_OPSTEP");

            entity.HasOne(d => d.Tooling).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTA_REF_T");

            entity.HasOne(d => d.ToolingType).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.ToolingTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RTA_REF_TTYPE");
        });

        modelBuilder.Entity<RoutingUnitAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROUTINGUNITASGMT");

            entity.ToTable(tb => tb.HasComment("工作单元指定，Std不指定，Detail指定具体的Center下的"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingUnitAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingUnitAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RUA_REF_OPSTEP");

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.RoutingUnitAsgmt)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RUA_REF_WU");
        });

        modelBuilder.Entity<SamplingPlan>(entity =>
        {
            entity.HasKey(e => e.SamplingPlanId).HasName("PK_SAMPLINGPLAN");

            entity.ToTable(tb => tb.HasComment("抽样方案"));

            entity.Property(e => e.SamplingPlanId).HasDefaultValueSql("\"nextval\"('\"SamplingPlan_SamplingPlanId_seq\"'::\"regclass\")");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.SamplingPlanNo)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SamplingPlanStatus).HasComment("设计Design-审核Review-废止Obsolete");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.SamplingPlanDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SAMPP_REF_DUSER");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.SamplingPlanObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SAMPP_REF_OUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.SamplingPlanReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SAMPP_REF_RUSER");
        });

        modelBuilder.Entity<SamplingPlanDetail>(entity =>
        {
            entity.HasKey(e => e.SamplingPlanDetailId).HasName("PK_SAMPLINGPLANDETAIL");

            entity.Property(e => e.SamplingPlanDetailId).HasDefaultValueSql("\"nextval\"('\"SamplingPlanDetail_SamplingPlanDetailId_seq\"'::\"regclass\")");
            entity.Property(e => e.AcceptPoint).HasComment("Ac接受限");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("Acceptable Quality Limit");
            entity.Property(e => e.InspLevel).HasComment("检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ");
            entity.Property(e => e.LotSizeMax).HasComment("批量上限");
            entity.Property(e => e.LotSizeMin).HasComment("批量下限");
            entity.Property(e => e.RejectPoint).HasComment("Re拒收限");
            entity.Property(e => e.SampleSize).HasComment("样本数量");

            entity.HasOne(d => d.SamplingPlan).WithMany(p => p.SamplingPlanDetail)
                .HasForeignKey(d => d.SamplingPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SAMPPD_REF_SAMPP");
        });

        modelBuilder.Entity<SerialChannel>(entity =>
        {
            entity.HasKey(e => e.SerialChannelId).HasName("pk_serialchannel");

            entity.Property(e => e.SerialChannelId).HasDefaultValueSql("\"nextval\"('\"SerialChannel_SerialChannelId_seq\"'::\"regclass\")");
            entity.Property(e => e.BaudRate).HasComment("波特率");
            entity.Property(e => e.ChannelId).HasComment("通道Id");
            entity.Property(e => e.DataBits).HasComment("数据位");
            entity.Property(e => e.Handshake).HasComment("握手协议");
            entity.Property(e => e.Parity).HasComment("奇偶校验");
            entity.Property(e => e.PortName)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("端口");
            entity.Property(e => e.StopBits).HasComment("停止位");

            entity.HasOne(d => d.Channel).WithMany(p => p.SerialChannel)
                .HasForeignKey(d => d.ChannelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_serialch_ref_ch");
        });

        modelBuilder.Entity<Sip>(entity =>
        {
            entity.HasKey(e => e.SipId).HasName("PK_SIP");

            entity.Property(e => e.SipId).HasDefaultValueSql("\"nextval\"('\"Sip_SipId_seq\"'::\"regclass\")");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("Acceptable Quality Limit");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.InspLevel).HasComment("检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ");
            entity.Property(e => e.InspType).HasComment("检验类型：首件First Article Inspection、巡检Patrol Inspection、末件Last Article Inspection、全检Full Inspection、抽样检Sampling Inspection、*免检Exemption Inspection");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.SampleSize).HasComment("样本数量");
            entity.Property(e => e.SamplingInterval).HasComment("抽检间隔：Defalult 0");
            entity.Property(e => e.SamplingPlanNo)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("检验方案");
            entity.Property(e => e.SamplingType).HasComment("抽样类型：0，None，1，ByLot按批；2，ByTime定时；3，AQL可接受质量限");
            entity.Property(e => e.SipName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("SIP名称");
            entity.Property(e => e.SipStatus).HasComment("设计Design-审核Review-发布Release-废止Obsolete");
            entity.Property(e => e.SipType).HasComment("规程类型：来料检IQC、过程检IPQC、终检FQC、出货检OQC");
            entity.Property(e => e.SipVersion)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.DrawingVersion)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("图纸版本");

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.SipDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SIP_REF_DUSER");

            entity.HasOne(d => d.Inventory).WithMany(p => p.Sip)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SIP_REF_INV");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.SipObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SIP_REF_OUSER");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.SipReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SIP_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.SipReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SIP_REF_RVUSER");
        });

        modelBuilder.Entity<SipInspItem>(entity =>
        {
            entity.HasKey(e => e.SipInspItemId).HasName("PK_SIPINSPITEM");

            entity.ToTable(tb => tb.HasComment("Sip检验项目"));

            entity.Property(e => e.SipInspItemId).HasDefaultValueSql("\"nextval\"('\"SipInspItem_SipInspItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.AcceptPoint).HasComment("Ac接受限");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("接受质量限");
            entity.Property(e => e.InspItemName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("检测项目名称");
            entity.Property(e => e.InspItemSn).HasComment("检测项目序号");
            entity.Property(e => e.InspItemType).HasComment("尺寸，外观，功能，性能，包装");
            entity.Property(e => e.InspMethodDesc)
                .IsRequired()
                .HasComment("检验方法描述");
            entity.Property(e => e.IsSpcItem).HasComment("是否过程控制项目，默认False");
            entity.Property(e => e.LslValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("下限LSL");
            entity.Property(e => e.MeasurementDevice)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("测量设备");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NominalValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("目标值");
            entity.Property(e => e.UnitSymbol)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("单位符号");
            entity.Property(e => e.RejectPoint).HasComment("Re拒收限");
            entity.Property(e => e.Specification)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("规格要求");
            entity.Property(e => e.UslValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("上限USL");
            entity.Property(e => e.ValueDefault)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认值");
            entity.Property(e => e.ValuePrecision).HasComment("值精度");
            entity.Property(e => e.ValueType).HasComment("值类型");

            entity.HasOne(d => d.Sip).WithMany(p => p.SipInspItem)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIPII_REF_SIP");
        });

        modelBuilder.Entity<Site>(entity =>
        {
            entity.HasKey(e => e.SiteId).HasName("pk_site");

            entity.ToTable(tb => tb.HasComment("工厂"));

            entity.Property(e => e.SiteId).HasDefaultValueSql("\"nextval\"('\"Site_SiteId_seq\"'::\"regclass\")");
            entity.Property(e => e.Latitude)
                .HasPrecision(18, 6)
                .HasComment("纬度");
            entity.Property(e => e.Longitude)
                .HasPrecision(18, 6)
                .HasComment("经度");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SiteCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SiteName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Enterprise).WithMany(p => p.Site)
                .HasForeignKey(d => d.EnterpriseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_site_ref_enterprise");
        });

        modelBuilder.Entity<Sop>(entity =>
        {
            entity.HasKey(e => e.SopId).HasName("PK_SOP");

            entity.ToTable(tb => tb.HasComment("作业规程"));

            entity.Property(e => e.SopId).HasDefaultValueSql("\"nextval\"('\"Sop_SopId_seq\"'::\"regclass\")");
            entity.Property(e => e.DesignedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ObsoletedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReleasedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.SopName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.SopStatus).HasComment("设计Design-审核Review-发布Release-废止Obsolete");
            entity.Property(e => e.SopVersion)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DesignedByNavigation).WithMany(p => p.SopDesignedByNavigation)
                .HasForeignKey(d => d.DesignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SOP_REF_DUSER");

            entity.HasOne(d => d.ObsoletedByNavigation).WithMany(p => p.SopObsoletedByNavigation)
                .HasForeignKey(d => d.ObsoletedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SOP_REF_OUSER");

            entity.HasOne(d => d.Product).WithMany(p => p.Sop)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SOP_REFERENCE_INVENTOR");

            entity.HasOne(d => d.ReleasedByNavigation).WithMany(p => p.SopReleasedByNavigation)
                .HasForeignKey(d => d.ReleasedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SOP_REF_RLUSER");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.SopReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SOP_REF_RVUSER");
        });

        modelBuilder.Entity<StorageCell>(entity =>
        {
            entity.HasKey(e => e.StorageCellId).HasName("pk_storagecell");

            entity.Property(e => e.StorageCellId).HasDefaultValueSql("\"nextval\"('\"StorageCell_StorageCellId_seq\"'::\"regclass\")");
            entity.Property(e => e.StorageCellName)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.StorageCell)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_scell_ref_su");
        });

        modelBuilder.Entity<StorageUnit>(entity =>
        {
            entity.HasKey(e => e.StorageUnitId).HasName("pk_storageunit");

            entity.Property(e => e.StorageUnitId).HasDefaultValueSql("\"nextval\"('\"StorageUnit_StorageUnitId_seq\"'::\"regclass\")");
            entity.Property(e => e.Depth).HasPrecision(18, 6);
            entity.Property(e => e.Height).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StorageUnitName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Width).HasPrecision(18, 6);

            entity.HasOne(d => d.StorageZone).WithMany(p => p.StorageUnit)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_su_ref_sz");
        });

        modelBuilder.Entity<StorageZone>(entity =>
        {
            entity.HasKey(e => e.StorageZoneId).HasName("pk_storagezone");

            entity.Property(e => e.StorageZoneId).HasDefaultValueSql("\"nextval\"('\"StorageZone_StorageZoneId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StorageZoneCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.StorageZoneName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Area).WithMany(p => p.StorageZone)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sz_ref_area");
        });

        modelBuilder.Entity<Subtitle>(entity =>
        {
            entity.HasKey(e => e.SubtitleId).HasName("pk_subtitle");

            entity.ToTable(tb => tb.HasComment("系统广播-滚动字幕"));

            entity.Property(e => e.SubtitleId).HasDefaultValueSql("\"nextval\"('\"Subtitle_SubtitleId_seq\"'::\"regclass\")");
            entity.Property(e => e.IsEnable).HasComment("是否启用");
            entity.Property(e => e.SubtitleContext)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("内容");
            entity.Property(e => e.SubtitleSN).HasComment("序号");

            entity.HasOne(d => d.SubtitleType).WithMany(p => p.Subtitle)
                .HasForeignKey(d => d.SubtitleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_subtitle_ref_subtitletype");
        });

        modelBuilder.Entity<SubtitleType>(entity =>
        {
            entity.HasKey(e => e.SubtitleTypeId).HasName("pk_subtitletype");

            entity.Property(e => e.SubtitleTypeId).HasDefaultValueSql("\"nextval\"('\"SubtitleType_SubtitleTypeId_seq\"'::\"regclass\")");
            entity.Property(e => e.BackColor)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("背景色");
            entity.Property(e => e.ForeColor)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("前景色");
            entity.Property(e => e.Frequency).HasComment("循环频率");
            entity.Property(e => e.SubtitleTypeName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasIndex(e => e.SupplierCode, "IX_Sup_SupplierCode").IsUnique();

            entity.Property(e => e.SupplierId).HasDefaultValueSql("\"nextval\"('\"Supplier_SupplierId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SupplierCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SupplierName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.SupplierShortName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.SupplierType).HasComment("0,Other;1,Common;2,Energy");
        });

        modelBuilder.Entity<SystemFunction>(entity =>
        {
            entity.HasKey(e => e.SystemFunctionId).HasName("pk_systemfunction");

            entity.Property(e => e.SystemFunctionId).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SystemFunctionCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SystemFunctionName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.SystemModule).WithMany(p => p.SystemFunction)
                .HasForeignKey(d => d.SystemModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SysFunc_REF_SysModule");
        });

        modelBuilder.Entity<SystemModule>(entity =>
        {
            entity.HasKey(e => e.SystemModuleId).HasName("pk_systemmodule");

            entity.Property(e => e.SystemModuleId).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SystemModuleCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SystemModuleName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<SystemRight>(entity =>
        {
            entity.HasKey(e => e.SystemRightId).HasName("pk_systemright");

            entity.Property(e => e.SystemRightId).HasDefaultValueSql("\"nextval\"('\"SystemRight_SystemRightId_seq\"'::\"regclass\")");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SystemRightCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SystemRightName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.SystemFunction).WithMany(p => p.SystemRight)
                .HasForeignKey(d => d.SystemFunctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sysright_ref_sysfunc");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.KeyId);

            entity.ToTable(tb => tb.HasComment("DbBackupPolicy,SmtpServer,etc"));

            entity.HasIndex(e => e.KeyName, "IX_KeyName");

            entity.HasIndex(e => e.KeyType, "IX_KeyType");

            entity.Property(e => e.KeyId).HasDefaultValueSql("\"nextval\"('\"SystemSetting_KeyId_seq\"'::\"regclass\")");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.FormatString)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.KeyName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.KeyType)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.KeyValue)
                .IsRequired()
                .HasMaxLength(250);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.TagId).HasName("pk_tag");

            entity.Property(e => e.TagId).HasDefaultValueSql("\"nextval\"('\"Tag_TagId_seq\"'::\"regclass\")");
            entity.Property(e => e.CalcExpression)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("计算点表达式");
            entity.Property(e => e.CalcMethod).HasComment("RealTime实时计算/Continues连续计算");
            entity.Property(e => e.DefaultValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认值");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RwType).HasComment("读写类型");
            entity.Property(e => e.TagAddress)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("标记地址");
            entity.Property(e => e.TagName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("标记名称");
            entity.Property(e => e.TagTopic)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("标记标题");
            entity.Property(e => e.TagType).HasComment("IO\\User\\Calculation\\Aggregation\\System");
            entity.Property(e => e.UploadMethod).HasComment("OnChange变化上报、OnPeriod周期上报、OnTime定时上报");
            entity.Property(e => e.ValueType).HasComment("值类型（浮点型，默认保留两位有效数字）");

            entity.HasOne(d => d.Device).WithMany(p => p.Tag)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tag_ref_device");
        });

        modelBuilder.Entity<TcpipChannel>(entity =>
        {
            entity.HasKey(e => e.TcpipChannelId).HasName("pk_tcpipchannel");

            entity.Property(e => e.TcpipChannelId).HasDefaultValueSql("\"nextval\"('\"TcpipChannel_TcpipChannelId_seq\"'::\"regclass\")");
            entity.Property(e => e.ChannelId).HasComment("通道Id");
            entity.Property(e => e.IPAddress)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("IP地址");
            entity.Property(e => e.Port).HasComment("端口号");

            entity.HasOne(d => d.Channel).WithMany(p => p.TcpipChannel)
                .HasForeignKey(d => d.ChannelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tcpipch_ref_ch");
        });

        modelBuilder.Entity<TemplateCustomField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_templatecustomfield");

            entity.ToTable(tb => tb.HasComment("模板自定义字段"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"TemplateCustomField_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DefaultValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("默认值");
            entity.Property(e => e.FieldName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("字段名");
            entity.Property(e => e.PrintTemplateId).HasComment("打印模板");

            entity.HasOne(d => d.PrintTemplate).WithMany(p => p.TemplateCustomField)
                .HasForeignKey(d => d.PrintTemplateId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prtcf_ref_prttmpl");
        });

        modelBuilder.Entity<Tooling>(entity =>
        {
            entity.HasKey(e => e.ToolingId).HasName("pk_tooling");

            entity.HasIndex(e => e.ToolingCode, "ix_tooling_code");

            entity.Property(e => e.ToolingId).HasDefaultValueSql("\"nextval\"('\"Tooling_ToolingId_seq\"'::\"regclass\")");
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Memo).HasMaxLength(500);
            entity.Property(e => e.ToolingCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ToolingName).HasMaxLength(200);

            entity.HasOne(d => d.ToolingType).WithMany(p => p.Tooling)
                .HasForeignKey(d => d.ToolingTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tl_ref_tltype");
        });

        modelBuilder.Entity<ToolingCurrentStock>(entity =>
        {
            entity.HasKey(e => e.ToolingCurrentStockId).HasName("PK_TOOLINGCURRENTSTOCK");

            entity.Property(e => e.ToolingCurrentStockId).HasDefaultValueSql("\"nextval\"('\"ToolingCurrentStock_ToolingCurrentStockId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLCS_REF_SC");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLCS_REF_SU");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLCS_REF_SZ");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLCS_REF_TL");
        });

        modelBuilder.Entity<ToolingSetupRecord>(entity =>
        {
            entity.HasKey(e => e.ToolingOpRecordId).HasName("pk_toolingsetuprecord");

            entity.ToTable(tb => tb.HasComment("Setup、Teardown记录"));

            entity.Property(e => e.ToolingOpRecordId).HasDefaultValueSql("\"nextval\"('\"ToolingSetupRecord_ToolingOpRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.BeginAt)
                .HasComment("开始时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EndAt)
                .HasComment("结束时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ToolingSetupType).HasComment("Setup、Teardown");

            entity.HasOne(d => d.BeginByNavigation).WithMany(p => p.ToolingSetupRecordBeginByNavigation)
                .HasForeignKey(d => d.BeginBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tsrstart_ref_user");

            entity.HasOne(d => d.EndByNavigation).WithMany(p => p.ToolingSetupRecordEndByNavigation)
                .HasForeignKey(d => d.EndBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tsrend_ref_user");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingSetupRecord)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlstprcd_ref_tl");

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.ToolingSetupRecord)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlstprcd_ref_workunit");
        });

        modelBuilder.Entity<ToolingStockRecord>(entity =>
        {
            entity.HasKey(e => e.ToolingStockRecordId).HasName("PK_TOOLINGSTOCKRECORD");

            entity.ToTable(tb => tb.HasComment("出入库记���"));

            entity.Property(e => e.ToolingStockRecordId).HasDefaultValueSql("\"nextval\"('\"ToolingStockRecord_ToolingStockRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OperatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ToolingStockBizType).HasComment("初始、入库、出库");

            entity.HasOne(d => d.OperatedByNavigation).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.OperatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSTKRCD_REF_USER");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSTKRCD_REF_SC");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSTKRCD_REF_SU");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSTKRCD_REF_SZ");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSTKRCD_REF_TL");
        });

        modelBuilder.Entity<ToolingStorageZone>(entity =>
        {
            entity.HasKey(e => e.ToolingStorageZoneId).HasName("PK_TOOLINGSTORAGEZONE");

            entity.Property(e => e.ToolingStorageZoneId).HasDefaultValueSql("\"nextval\"('\"ToolingStorageZone_ToolingStorageZoneId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingStorageZone)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSZ_REF_SZ");

            entity.HasOne(d => d.ToolingType).WithMany(p => p.ToolingStorageZone)
                .HasForeignKey(d => d.ToolingTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLSZ_REF_TLTYPE");
        });

        modelBuilder.Entity<ToolingType>(entity =>
        {
            entity.HasKey(e => e.ToolingTypeId).HasName("pk_toolingtype");

            entity.ToTable(tb => tb.HasComment("工装Fixture；夹具Jig；量检具Measuring Instrument?；刀具Cutting Tool；注塑模具Injection Mold；冲压模具Stamping Die；限度样品Limit Sample；"));

            entity.Property(e => e.ToolingTypeId).ValueGeneratedNever();
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ToolingTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ToolingTypeName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<TuningOrder>(entity =>
        {
            entity.HasKey(e => e.TuningOrderId).HasName("PK_TUNINGORDER");

            entity.Property(e => e.TuningOrderId).HasDefaultValueSql("\"nextval\"('\"TuningOrder_TuningOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt)
                .HasComment("操作时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.TuningOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.TuningOrderStatus).HasComment("创建Create，审核Review");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TuningOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TO_REF_CUSER");

            entity.HasOne(d => d.Product).WithMany(p => p.TuningOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TO_REF_INV");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.TuningOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TO_REF_RUSER");

            entity.HasOne(d => d.Tooling).WithMany(p => p.TuningOrder)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TO_REF_TLNG");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.TuningOrder)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TO_REF_WC");
        });

        modelBuilder.Entity<TuningParamItem>(entity =>
        {
            entity.HasKey(e => e.TuningParamItemId).HasName("PK_TUNINGPARAMITEM");

            entity.Property(e => e.TuningParamItemId).HasDefaultValueSql("\"nextval\"('\"TuningParamItem_TuningParamItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Param).WithMany(p => p.TuningParamItem)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TPI_REF_PARAM");

            entity.HasOne(d => d.TuningOrder).WithMany(p => p.TuningParamItem)
                .HasForeignKey(d => d.TuningOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TPI_REF_TI");
        });

        modelBuilder.Entity<UiColumn>(entity =>
        {
            entity.HasKey(e => e.UiColumnId).HasName("pk_uicolumn");

            entity.Property(e => e.UiColumnId).HasDefaultValueSql("\"nextval\"('\"UiColumn_UiColumnId_seq\"'::\"regclass\")");
            entity.Property(e => e.AlignMode).HasComment("1，Left、2，Center、3，Right，默认Right");
            entity.Property(e => e.ColumnDisplayName)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.ColumnCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.FormatString)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.FreezeMode).HasComment("0，None，1，Left、2，Right，默认None");
            entity.Property(e => e.IsVisible).HasComment("默认True");

            entity.HasOne(d => d.UiTable).WithMany(p => p.UiColumn)
                .HasForeignKey(d => d.UiTableId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_uicol_ref_uit");
        });

        modelBuilder.Entity<UiSetting>(entity =>
        {
            entity.HasKey(e => e.UiSettingId).HasName("pk_uisetting");

            entity.Property(e => e.UiSettingId).HasDefaultValueSql("\"nextval\"('\"UiSetting_UiSettingId_seq\"'::\"regclass\")");
            entity.Property(e => e.IsPublic).HasComment("Admin可以设定默认的风格，默认False");
            entity.Property(e => e.SystemClient)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("Web,App,Hmi,TV");

            entity.HasOne(d => d.User).WithMany(p => p.UiSetting)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_uist_ref_user");
        });

        modelBuilder.Entity<UiTable>(entity =>
        {
            entity.HasKey(e => e.UiTableId).HasName("pk_uitable");

            entity.Property(e => e.UiTableId).HasDefaultValueSql("\"nextval\"('\"UiTable_UiTableId_seq\"'::\"regclass\")");
            entity.Property(e => e.UiTableCode)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.UiSetting).WithMany(p => p.UiTable)
                .HasForeignKey(d => d.UiSettingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_uit_ref_uist");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasIndex(e => e.UnitCode, "IX_Unit_UnitCode").IsUnique();

            entity.Property(e => e.UnitId).HasDefaultValueSql("\"nextval\"('\"Unit_UnitId_seq\"'::\"regclass\")");
            entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UnitCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.UnitName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.UnitGroup).WithMany(p => p.Unit)
                .HasForeignKey(d => d.UnitGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Unit_REF_UnitGroup");
        });

        modelBuilder.Entity<UnitGroup>(entity =>
        {
            entity.HasIndex(e => e.UnitGroupCode, "IX_UG_UnitGroupCode").IsUnique();

            entity.Property(e => e.UnitGroupId).HasDefaultValueSql("\"nextval\"('\"UnitGroup_UnitGroupId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UnitGroupCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.UnitGroupName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("pk_user");

            entity.ToTable(tb => tb.HasComment("用户管理"));

            entity.HasIndex(e => e.UserCode, "IX_UserCode").IsUnique();

            entity.Property(e => e.UserId).HasDefaultValueSql("\"nextval\"('\"User_UserId_seq\"'::\"regclass\")");
            entity.Property(e => e.EMail)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MobilePhone)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Telephone)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.UserCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(50);
            entity.HasOne(d => d.Dept).WithMany(p => p.User)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_user_ref_dept");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.Property(e => e.UserRoleId).HasDefaultValueSql("\"nextval\"('\"UserRole_UserRoleId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRole)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRole_REF_Role");

            entity.HasOne(d => d.User).WithMany(p => p.UserRole)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRole_REF_User");
        });

        modelBuilder.Entity<WorkCenter>(entity =>
        {
            entity.Property(e => e.WorkCenterId).HasDefaultValueSql("\"nextval\"('\"WorkCenter_WorkCenterId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WorkCenterCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.WorkCenterName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.WorkCenterType).HasComment("工作中心类别，单工作单元SingleUnit，多工作单元MultipleUnit");

            entity.HasOne(d => d.Area).WithMany(p => p.WorkCenter)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wc_ref_area");
        });

        modelBuilder.Entity<WorkCenterAgg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WORKCENTERAGG");

            entity.ToTable(tb => tb.HasComment("工作中心聚合，班次截断，归属统计日"));

            entity.HasIndex(e => e.StatsDate, "IX_WCAGG_DATE");

            entity.HasIndex(e => e.WorkCenterId, "IX_WCAGG_WC");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkCenterAgg_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AttainmentRate)
                .HasPrecision(18, 6)
                .HasComment("达成率GoodQty/PlanQty");
            entity.Property(e => e.AvailabilityRate)
                .HasPrecision(18, 6)
                .HasComment("时间开动率（PlanHours-FailureHours）/PlanHours");
            entity.Property(e => e.FailureHours)
                .HasPrecision(18, 6)
                .HasComment("故障停机小时");
            entity.Property(e => e.GoodQty)
                .HasPrecision(18, 6)
                .HasComment("合格数量");
            entity.Property(e => e.Mtbf)
                .HasPrecision(18, 6)
                .HasComment("平均故障间隔时间小时");
            entity.Property(e => e.Mttr)
                .HasPrecision(18, 6)
                .HasComment("平均修复时间分钟");
            entity.Property(e => e.OEE)
                .HasPrecision(18, 6)
                .HasComment("稼动率AvailabilityRate*PerformanceRate​*QualityRate");
            entity.Property(e => e.OPE)
                .HasPrecision(18, 6)
                .HasComment("综合生产效率RealQty/TargetQty");
            entity.Property(e => e.PerformanceRate)
                .HasPrecision(18, 6)
                .HasComment("性能开动率RealCt/TargetCt");
            entity.Property(e => e.PlanHours)
                .HasPrecision(18, 6)
                .HasComment("计划工作小时");
            entity.Property(e => e.PlanQty)
                .HasPrecision(18, 6)
                .HasComment("计划数量");
            entity.Property(e => e.QualityRate)
                .HasPrecision(18, 6)
                .HasComment("良品率GoodQty/RealQty");
            entity.Property(e => e.RealCt)
                .HasPrecision(18, 6)
                .HasComment("（PlanHours-FailureHours）/RealQty");
            entity.Property(e => e.RealQty)
                .HasPrecision(18, 6)
                .HasComment("生产数量");
            entity.Property(e => e.StandardQty)
                .HasPrecision(18, 6)
                .HasComment("理论数量");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.TargetCt)
                .HasPrecision(18, 6)
                .HasComment("目标节拍分钟");
            entity.Property(e => e.Uph)
                .HasPrecision(18, 6)
                .HasComment("单位时产能RealQty/PlanHours");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkCenterAgg)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WCAGG_REF_WC");
        });
        modelBuilder.Entity<WorkCenterDowntimeRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workcenterdowntimercd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkCenterDowntimeRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.BeginAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.DowntimeReason)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.EndAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.WorkCenterDowntimeRcdClosedByNavigation)
                .HasForeignKey(d => d.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wcdtrcd_ref_clsusr");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.WorkCenterDowntimeRcdCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wcdtrcd_ref_crtusr");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkCenterDowntimeRcd)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wcdtrcd_ref_wc");
        });
        modelBuilder.Entity<WorkCpltOrder>(entity =>
        {
            entity.HasKey(e => e.WorkCpltOrderId).HasName("PK_WORKCPLTORDER");

            entity.Property(e => e.WorkCpltOrderId).HasDefaultValueSql("\"nextval\"('\"WorkCpltOrder_WorkCpltOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.BadQty).HasPrecision(18, 6);
            entity.Property(e => e.CreatedAt)
                .HasComment("创建时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedBy).HasComment("创建者");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Qty).HasPrecision(18, 6);
            entity.Property(e => e.ReviewedAt)
                .HasComment("审核时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.ReviewedBy).HasComment("审核人");

            entity.HasOne(d => d.Product).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WCO_REF_INV");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WCO_REF_WC");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WCO_REF_WO");
        });

        modelBuilder.Entity<WorkGroup>(entity =>
        {
            entity.HasIndex(e => e.WorkGroupCode, "IX_WG_WGCode").IsUnique();

            entity.Property(e => e.WorkGroupId).HasDefaultValueSql("\"nextval\"('\"WorkGroup_WorkGroupId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WorkGroupCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.WorkGroupName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<WorkInstruction>(entity =>
        {
            entity.HasKey(e => e.WiId).HasName("PK_WORKINSTRUCTION");

            entity.ToTable(tb => tb.HasComment("作业指导Work Instruction"));

            entity.Property(e => e.WiId).HasDefaultValueSql("\"nextval\"('\"WorkInstruction_WiId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WiCode)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("作业指导书编码（WI的唯一标识）");
            entity.Property(e => e.WiContent)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("作业指导书内容");
            entity.Property(e => e.WiFilePath)
                .IsRequired()
                .HasMaxLength(250)
                .HasComment("作业指导书文件路径");
            entity.Property(e => e.WiFileUrl)
                .IsRequired()
                .HasMaxLength(250)
                .HasComment("作业指导书文件路径（访问外部）");
            entity.Property(e => e.WiSn).HasComment("显示顺序");
            entity.Property(e => e.WiTitle)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("作业指导书标题");
            entity.Property(e => e.WiType).HasComment("Text/File/Url/Image/Video");

            entity.HasOne(d => d.Sop).WithMany(p => p.WorkInstruction)
                .HasForeignKey(d => d.SopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WORKINST_REFERENCE_SOP");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.WorkOrderId).HasName("pk_workorder");

            entity.Property(e => e.WorkOrderId).HasDefaultValueSql("\"nextval\"('\"WorkOrder_WorkOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.ClosedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.PlanEndAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PlanStartAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Qty)
                .HasPrecision(18, 6)
                .HasComment("计划数量");
            entity.Property(e => e.ReviewedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.WorkOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.WorkOrderStatus).HasComment("工单状态：创建Created、下达Scheduled、进行InProcess、挂起Suspended 、关闭Closed ");
            entity.Property(e => e.WorkOrderType).HasDefaultValue(100);

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.WorkOrderClosedByNavigation)
                .HasForeignKey(d => d.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WO_REF_CLSUSER");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.WorkOrderCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WO_REF_CUSER");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_mo");

            entity.HasOne(d => d.Operation).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WO_REF_OP");

            entity.HasOne(d => d.Product).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_inv");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.WorkOrderReviewedByNavigation)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WO_REF_RUSER");
        });

        modelBuilder.Entity<WorkOrderCenterAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workordercenterasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderCenterAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.RcdStatus).HasComment("1Active有效，0Inactive失效，-1Deleted删除");
            entity.Property(e => e.RcdTimestamp).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkOrderCenterAsgmt)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_woca_ref_wc");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderCenterAsgmt)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_woca_ref_wo");
        });

        modelBuilder.Entity<WorkOrderNonFai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workordernonfai");

            entity.ToTable(tb => tb.HasComment("首件免检工单"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderNonFai_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreateAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.WorkOrderNonFai)
                .HasForeignKey(d => d.CreateBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_nonfai_ref_user");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderNonFai)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_nonfai_ref_wo");
        });

        modelBuilder.Entity<WorkOrderOpRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WORKORDEROPRCD");

            entity.ToTable(tb => tb.HasComment("工单操作记录：启动、挂起、恢复执行"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderOpRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.OpType).HasComment("启动1=Start，挂起2=Suspend，恢复3=Resume，关闭4=Close");

            entity.HasOne(d => d.OpUser).WithMany(p => p.WorkOrderOpRcd)
                .HasForeignKey(d => d.OpUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WOOPRCD_REF_USER");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderOpRcd)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WOOPRCD_REF_WO");
        });

        modelBuilder.Entity<WorkOrderToolingAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workordertoolingasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderToolingAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.RcdStatus).HasComment("1Active有效，0Inactive失效，-1Deleted删除");
            entity.Property(e => e.RcdTimestamp).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Tooling).WithMany(p => p.WorkOrderToolingAsgmt)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wota_ref_t");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderToolingAsgmt)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wota_ref_wo");
        });

        modelBuilder.Entity<WorkOrderUserAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WORKORDERUSERASGMT");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderUserAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.RcdStatus).HasComment("1Active有效，0Inactive失效，-1Deleted删除");
            entity.Property(e => e.RcdTimestamp).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.User).WithMany(p => p.WorkOrderUserAsgmt)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WOUA_REF_USER");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderUserAsgmt)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WOUA_REF_WO");
        });

        modelBuilder.Entity<WorkShift>(entity =>
        {
            entity.HasIndex(e => e.WorkShiftCode, "IX_WS_WorkShiftCode").IsUnique();

            entity.Property(e => e.WorkShiftId).HasDefaultValueSql("\"nextval\"('\"WorkShift_WorkShiftId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WorkShiftCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.WorkShiftName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<WorkUnit>(entity =>
        {
            entity.HasKey(e => e.WorkUnitId).HasName("pk_workunit");

            entity.Property(e => e.WorkUnitId).HasDefaultValueSql("\"nextval\"('\"WorkUnit_WorkUnitId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WorkUnitCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.WorkUnitName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkUnit)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_workunit_ref_wc");
        });

        modelBuilder.Entity<WorkingCalendar>(entity =>
        {
            entity.HasKey(e => e.WorkingCalendarId).HasName("PK_WORKINGCALENDAR");

            entity.Property(e => e.WorkingCalendarId).HasDefaultValueSql("\"nextval\"('\"WorkingCalendar_WorkingCalendarId_seq\"'::\"regclass\")");
            entity.Property(e => e.IsLegalHoliday).HasComment("是否法定节假日");
            entity.Property(e => e.IsWorkDay).HasComment("是否工作日");

            entity.HasIndex(e => new { e.SiteId, e.DeptId, e.TargetDate }, "UX_WKCALD_SITE_DEPT_DATE").IsUnique();

            entity.HasOne(d => d.Dept).WithMany(p => p.WorkingCalendar)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WKCALD_REF_DEPT");

            entity.HasOne(d => d.Site).WithMany(p => p.WorkingCalendar)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WKCALD_REF_SITE");
        });

        modelBuilder.Entity<ts_alarm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable(tb => tb.HasComment("报警记录"));

            entity.HasIndex(e => e.timestamp, "ts_alarm_timestamp_idx").IsDescending();
        });

        modelBuilder.Entity<ts_tag_orig>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable(tb => tb.HasComment("原始数据"));

            entity.HasIndex(e => new { e.tagid, e.timestamp }, "idx_ts_tag_orig_tagid_timestamp_desc").IsDescending(false, true);

            entity.HasIndex(e => e.timestamp, "ts_tag_orig_timestamp_idx").IsDescending();

            entity.Property(e => e.tagvalue)
                .IsRequired()
                .HasMaxLength(50);
        });
        modelBuilder.HasSequence("EqFailure_EqFailureId_seq");
        modelBuilder.HasSequence("EqInspOrder_EqInspOrderId_seq");
        modelBuilder.HasSequence("EqInspOrderDetail_EqInspOrderDetailId_seq");
        modelBuilder.HasSequence("EqInspSpec_EqInspSpecId_seq");
        modelBuilder.HasSequence("EqInspSpecItem_EqInspSpecItemId_seq");
        modelBuilder.HasSequence("EqMaintOrder_EqMaintOrderId_seq");
        modelBuilder.HasSequence("EqMaintOrderDetail_EqMaintOrderDetailId_seq");
        modelBuilder.HasSequence("EqMaintSpec_EqMaintSpecId_seq");
        modelBuilder.HasSequence("EqMaintSpecItem_EqMaintSpecItemId_seq");
        modelBuilder.HasSequence("EqRepairOrder_EqRepairOrderId_seq");
        modelBuilder.HasSequence("EqRepairReq_EqRepairReqId_seq");
        modelBuilder.HasSequence("TemplateCustomField_Id_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public void NoLock()
    {
        base.Database.ExecuteSqlRaw("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
    }

    public void WithLock()
    {
        base.Database.ExecuteSqlRaw("SET TRANSACTION ISOLATION LEVEL READ COMMITTED;");
    }
}
