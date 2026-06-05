using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Scutum.Data.Models;

public partial class ScutumContext : DbContext
{
    private readonly string _ConnectionString;

    public ScutumContext(string connectionString)
    {
        _ConnectionString = connectionString;
    }

    public ScutumContext(DbContextOptions<ScutumContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Acl> Acl { get; set; }

    public virtual DbSet<Alarm> Alarm { get; set; }

    public virtual DbSet<AlarmIoHandler> AlarmIoHandler { get; set; }

    public virtual DbSet<AlarmMsgHandler> AlarmMsgHandler { get; set; }

    public virtual DbSet<AlarmMsgToUser> AlarmMsgToUser { get; set; }

    public virtual DbSet<AlarmPolicy> AlarmPolicy { get; set; }

    public virtual DbSet<AlarmSource> AlarmSource { get; set; }

    public virtual DbSet<AndonAlarmSetting> AndonAlarmSetting { get; set; }

    public virtual DbSet<AndonType> AndonType { get; set; }

    public virtual DbSet<ApiCfg> ApiCfg { get; set; }

    public virtual DbSet<ApsFactorItem> ApsFactorItem { get; set; }

    public virtual DbSet<Aql> Aql { get; set; }

    public virtual DbSet<AqlStandard> AqlStandard { get; set; }

    public virtual DbSet<Area> Area { get; set; }

    public virtual DbSet<AreaDayAgg> AreaDayAgg { get; set; }

    public virtual DbSet<Attachment> Attachment { get; set; }

    public virtual DbSet<Bom> Bom { get; set; }

    public virtual DbSet<BomComponent> BomComponent { get; set; }

    public virtual DbSet<BomItemSel> BomItemSel { get; set; }

    public virtual DbSet<BomItemSub> BomItemSub { get; set; }

    public virtual DbSet<BomOutput> BomOutput { get; set; }

    public virtual DbSet<BomSub> BomSub { get; set; }

    public virtual DbSet<BomTransRcd> BomTransRcd { get; set; }

    public virtual DbSet<Caliber> Caliber { get; set; }

    public virtual DbSet<Channel> Channel { get; set; }

    public virtual DbSet<CrossRptPolicy> CrossRptPolicy { get; set; }

    public virtual DbSet<Customer> Customer { get; set; }

    public virtual DbSet<Dashboard> Dashboard { get; set; }

    public virtual DbSet<DashboardCard> DashboardCard { get; set; }

    public virtual DbSet<DashboardCardCfg> DashboardCardCfg { get; set; }

    public virtual DbSet<Device> Device { get; set; }

    public virtual DbSet<DeviceTagTmpl> DeviceTagTmpl { get; set; }

    public virtual DbSet<DeviceType> DeviceType { get; set; }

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

    public virtual DbSet<Dimension> Dimension { get; set; }

    public virtual DbSet<Employee> Employee { get; set; }

    public virtual DbSet<Energy> Energy { get; set; }

    public virtual DbSet<EnergyConsRecord> EnergyConsRecord { get; set; }

    public virtual DbSet<EnergyPdConsRecord> EnergyPdConsRecord { get; set; }

    public virtual DbSet<EnergyPrice> EnergyPrice { get; set; }

    public virtual DbSet<EnergyPricePeriod> EnergyPricePeriod { get; set; }

    public virtual DbSet<EnergyPriceProp> EnergyPriceProp { get; set; }

    public virtual DbSet<EnergyStage> EnergyStage { get; set; }

    public virtual DbSet<EnergyStageMeter> EnergyStageMeter { get; set; }

    public virtual DbSet<Enterprise> Enterprise { get; set; }

    public virtual DbSet<Eq> Eq { get; set; }

    public virtual DbSet<EqClass> EqClass { get; set; }

    public virtual DbSet<EqGroup> EqGroup { get; set; }

    public virtual DbSet<EqGroupToEq> EqGroupToEq { get; set; }

    public virtual DbSet<EqHhrAgg> EqHhrAgg { get; set; }

    public virtual DbSet<EqStatusConcat> EqStatusConcat { get; set; }

    public virtual DbSet<EqUnitAsgmt> EqUnitAsgmt { get; set; }

    public virtual DbSet<Frame> Frame { get; set; }

    public virtual DbSet<Granularity> Granularity { get; set; }

    public virtual DbSet<HaltExecPolicy> HaltExecPolicy { get; set; }

    public virtual DbSet<Indicator> Indicator { get; set; }

    public virtual DbSet<IndicatorAlarmSetting> IndicatorAlarmSetting { get; set; }

    public virtual DbSet<IndicatorDim> IndicatorDim { get; set; }

    public virtual DbSet<InjectionMold> InjectionMold { get; set; }

    public virtual DbSet<InspDefect> InspDefect { get; set; }

    public virtual DbSet<InspItem> InspItem { get; set; }

    public virtual DbSet<InspItemDefect> InspItemDefect { get; set; }

    public virtual DbSet<InspOrder> InspOrder { get; set; }

    public virtual DbSet<InspOrderDefect> InspOrderDefect { get; set; }

    public virtual DbSet<InspOrderItem> InspOrderItem { get; set; }

    public virtual DbSet<InspOrderPropItem> InspOrderPropItem { get; set; }

    public virtual DbSet<InspOrderToWo> InspOrderToWo { get; set; }

    public virtual DbSet<InspOrderTransRcd> InspOrderTransRcd { get; set; }

    public virtual DbSet<Inventory> Inventory { get; set; }

    public virtual DbSet<InventoryClass> InventoryClass { get; set; }

    public virtual DbSet<InventoryGtin> InventoryGtin { get; set; }

    public virtual DbSet<InventoryPackSpec> InventoryPackSpec { get; set; }

    public virtual DbSet<InventoryPropItem> InventoryPropItem { get; set; }

    public virtual DbSet<InventoryPropTmpl> InventoryPropTmpl { get; set; }

    public virtual DbSet<InventoryType> InventoryType { get; set; }

    public virtual DbSet<LaborSchedule> LaborSchedule { get; set; }

    public virtual DbSet<LineEndRecord> LineEndRecord { get; set; }

    public virtual DbSet<LineShiftSchedule> LineShiftSchedule { get; set; }

    public virtual DbSet<LineStartRecord> LineStartRecord { get; set; }

    public virtual DbSet<MaterialConsumption> MaterialConsumption { get; set; }

    public virtual DbSet<MaterialRecive> MaterialRecive { get; set; }

    public virtual DbSet<MaterialRequirement> MaterialRequirement { get; set; }

    public virtual DbSet<MaterialReturn> MaterialReturn { get; set; }

    public virtual DbSet<Meter> Meter { get; set; }

    public virtual DbSet<MeterAreaAsgmt> MeterAreaAsgmt { get; set; }

    public virtual DbSet<MeterCenterAsgmt> MeterCenterAsgmt { get; set; }

    public virtual DbSet<MeterHhrAgg> MeterHhrAgg { get; set; }

    public virtual DbSet<MeterNode> MeterNode { get; set; }

    public virtual DbSet<MeterSiteAsgmt> MeterSiteAsgmt { get; set; }

    public virtual DbSet<MeterToSupplier> MeterToSupplier { get; set; }

    public virtual DbSet<Metric> Metric { get; set; }

    public virtual DbSet<MetricDim> MetricDim { get; set; }

    public virtual DbSet<MetricStatsData> MetricStatsData { get; set; }

    public virtual DbSet<MfgOrder> MfgOrder { get; set; }

    public virtual DbSet<MfgOrderPropItem> MfgOrderPropItem { get; set; }

    public virtual DbSet<MfgOrderPropTmpl> MfgOrderPropTmpl { get; set; }

    public virtual DbSet<MfgOrderTransRcd> MfgOrderTransRcd { get; set; }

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

    public virtual DbSet<Organization> Organization { get; set; }

    public virtual DbSet<PackingOrder> PackingOrder { get; set; }

    public virtual DbSet<PackingOrderDetail> PackingOrderDetail { get; set; }

    public virtual DbSet<Param> Param { get; set; }

    public virtual DbSet<ParamAlarmSetting> ParamAlarmSetting { get; set; }

    public virtual DbSet<ParamDict> ParamDict { get; set; }

    public virtual DbSet<ParamRange> ParamRange { get; set; }

    public virtual DbSet<PrintTemplate> PrintTemplate { get; set; }

    public virtual DbSet<Procedure> Procedure { get; set; }

    public virtual DbSet<ProcedureTag> ProcedureTag { get; set; }

    public virtual DbSet<ProdPlan> ProdPlan { get; set; }

    public virtual DbSet<ProdPlanInput> ProdPlanInput { get; set; }

    public virtual DbSet<ProdPlanOutput> ProdPlanOutput { get; set; }

    public virtual DbSet<Prop> Prop { get; set; }

    public virtual DbSet<PropDict> PropDict { get; set; }

    public virtual DbSet<PropRange> PropRange { get; set; }

    public virtual DbSet<RecipeParamItem> RecipeParamItem { get; set; }

    public virtual DbSet<RecipeProcedure> RecipeProcedure { get; set; }

    public virtual DbSet<RecipeProcedureTransRcd> RecipeProcedureTransRcd { get; set; }

    public virtual DbSet<RecipeUnitProcedure> RecipeUnitProcedure { get; set; }

    public virtual DbSet<Role> Role { get; set; }

    public virtual DbSet<RoleDataRight> RoleDataRight { get; set; }

    public virtual DbSet<Routing> Routing { get; set; }

    public virtual DbSet<RoutingCenterAsgmt> RoutingCenterAsgmt { get; set; }

    public virtual DbSet<RoutingCheckpointAsgmt> RoutingCheckpointAsgmt { get; set; }

    public virtual DbSet<RoutingInputAsgmt> RoutingInputAsgmt { get; set; }

    public virtual DbSet<RoutingOpNode> RoutingOpNode { get; set; }

    public virtual DbSet<RoutingOperation> RoutingOperation { get; set; }

    public virtual DbSet<RoutingOutputAsgmt> RoutingOutputAsgmt { get; set; }

    public virtual DbSet<RoutingParamAsgmt> RoutingParamAsgmt { get; set; }

    public virtual DbSet<RoutingToolingAsgmt> RoutingToolingAsgmt { get; set; }

    public virtual DbSet<RoutingTransRcd> RoutingTransRcd { get; set; }

    public virtual DbSet<RoutingUnitAsgmt> RoutingUnitAsgmt { get; set; }

    public virtual DbSet<Rule> Rule { get; set; }

    public virtual DbSet<SamplingPlan> SamplingPlan { get; set; }

    public virtual DbSet<SamplingPlanByDefect> SamplingPlanByDefect { get; set; }

    public virtual DbSet<SamplingPlanTransRcd> SamplingPlanTransRcd { get; set; }

    public virtual DbSet<SerialChannel> SerialChannel { get; set; }

    public virtual DbSet<ShiftSchedule> ShiftSchedule { get; set; }

    public virtual DbSet<Sip> Sip { get; set; }

    public virtual DbSet<SipInspItem> SipInspItem { get; set; }

    public virtual DbSet<SipProp> SipProp { get; set; }

    public virtual DbSet<SipToolingAsgmt> SipToolingAsgmt { get; set; }

    public virtual DbSet<SipTransRcd> SipTransRcd { get; set; }

    public virtual DbSet<Site> Site { get; set; }

    public virtual DbSet<StorageCell> StorageCell { get; set; }

    public virtual DbSet<StorageCol> StorageCol { get; set; }

    public virtual DbSet<StorageRow> StorageRow { get; set; }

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

    public virtual DbSet<Tooling> Tooling { get; set; }

    public virtual DbSet<ToolingCurrentStock> ToolingCurrentStock { get; set; }

    public virtual DbSet<ToolingLifetime> ToolingLifetime { get; set; }

    public virtual DbSet<ToolingSetupRecord> ToolingSetupRecord { get; set; }

    public virtual DbSet<ToolingSize> ToolingSize { get; set; }

    public virtual DbSet<ToolingStockRecord> ToolingStockRecord { get; set; }

    public virtual DbSet<ToolingStorageZone> ToolingStorageZone { get; set; }

    public virtual DbSet<ToolingType> ToolingType { get; set; }

    public virtual DbSet<TuningOrder> TuningOrder { get; set; }

    public virtual DbSet<TuningParamItem> TuningParamItem { get; set; }

    public virtual DbSet<TuningProduct> TuningProduct { get; set; }

    public virtual DbSet<TuningTooling> TuningTooling { get; set; }

    public virtual DbSet<UiColumn> UiColumn { get; set; }

    public virtual DbSet<UiSetting> UiSetting { get; set; }

    public virtual DbSet<UiTable> UiTable { get; set; }

    public virtual DbSet<Unit> Unit { get; set; }

    public virtual DbSet<UnitGroup> UnitGroup { get; set; }

    public virtual DbSet<UnitProcedure> UnitProcedure { get; set; }

    public virtual DbSet<User> User { get; set; }

    public virtual DbSet<UserRole> UserRole { get; set; }

    public virtual DbSet<WorkCenter> WorkCenter { get; set; }

    public virtual DbSet<WorkCpltOrder> WorkCpltOrder { get; set; }

    public virtual DbSet<WorkCpltOrderTransRcd> WorkCpltOrderTransRcd { get; set; }

    public virtual DbSet<WorkGroup> WorkGroup { get; set; }

    public virtual DbSet<WorkGroupLabor> WorkGroupLabor { get; set; }

    public virtual DbSet<WorkInstruction> WorkInstruction { get; set; }

    public virtual DbSet<WorkOrder> WorkOrder { get; set; }

    public virtual DbSet<WorkOrderCenterAsgmt> WorkOrderCenterAsgmt { get; set; }

    public virtual DbSet<WorkOrderToolingAsgmt> WorkOrderToolingAsgmt { get; set; }

    public virtual DbSet<WorkOrderTransRcd> WorkOrderTransRcd { get; set; }

    public virtual DbSet<WorkOrderType> WorkOrderType { get; set; }

    public virtual DbSet<WorkShift> WorkShift { get; set; }

    public virtual DbSet<WorkUnit> WorkUnit { get; set; }

    public virtual DbSet<WorkingCalendar> WorkingCalendar { get; set; }

    public virtual DbSet<WorkingCalendarDef> WorkingCalendarDef { get; set; }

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

        modelBuilder.Entity<Acl>(entity =>
        {
            entity.HasKey(e => e.AclId).HasName("pk_acl");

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
                .HasConstraintName("fk_acl_ref_sysfunc");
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
                .HasConstraintName("fk_almioh_ref_alm");

            entity.HasOne(d => d.Tag).WithMany(p => p.AlarmIoHandler)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_almioh_ref_tag");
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
                .HasConstraintName("fk_almmsgh_ref_alm");

            entity.HasOne(d => d.MsgBizType).WithMany(p => p.AlarmMsgHandler)
                .HasForeignKey(d => d.MsgBizTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_almmsghdl_ref_msgbt");
        });

        modelBuilder.Entity<AlarmMsgToUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_alarmmsgtouser");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"AlarmMsgToUser_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.AlarmMsgHandler).WithMany(p => p.AlarmMsgToUser)
                .HasForeignKey(d => d.AlarmMsgHandlerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_almmtu_ref_almmsgh");

            entity.HasOne(d => d.User).WithMany(p => p.AlarmMsgToUser)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_almmtu_ref_usr");
        });

        modelBuilder.Entity<AlarmPolicy>(entity =>
        {
            entity.HasKey(e => e.AlarmPolicyId).HasName("pk_alarmpolicy");

            entity.HasIndex(e => e.AlarmId, "IX_AlmPlc_Alm");

            entity.Property(e => e.AlarmPolicyId).HasDefaultValueSql("\"nextval\"('\"AlarmPolicy_AlarmPolicyId_seq\"'::\"regclass\")");
            entity.Property(e => e.TriggerType).HasComment("time limit exceeded;count limit exceeded;");

            entity.HasOne(d => d.Alarm).WithMany(p => p.AlarmPolicy)
                .HasForeignKey(d => d.AlarmId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_alarmplc_ref_alarm");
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

        modelBuilder.Entity<ApiCfg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_apicfg");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"ApiCfg_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AuthCfg)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.CircuitBreaker)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.DataTransformCfg)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RetryStrategy)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Url)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<ApsFactorItem>(entity =>
        {
            entity.HasKey(e => e.ApsFactorItemId).HasName("pk_apsfactoritem");

            entity.Property(e => e.ApsFactorItemId).HasDefaultValueSql("\"nextval\"('\"ApsFactorItem_ApsFactorItemId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.ProductionPlan).WithMany(p => p.ApsFactorItem)
                .HasForeignKey(d => d.ProductionPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_apsfi_ref_pp");
        });

        modelBuilder.Entity<Aql>(entity =>
        {
            entity.HasKey(e => e.AqlId).HasName("pk_aql");

            entity.ToTable(tb => tb.HasComment("AQL值表"));

            entity.Property(e => e.AqlId).HasDefaultValueSql("\"nextval\"('\"Aql_AqlId_seq\"'::\"regclass\")");
            entity.Property(e => e.AcceptPoint).HasComment("Ac接受限");
            entity.Property(e => e.AqlValue).HasPrecision(5, 3);
            entity.Property(e => e.InspLevel).HasComment("S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ");
            entity.Property(e => e.RejectPoint).HasComment("Re拒收限");
            entity.Property(e => e.SampleSizeCodeLetter)
                .IsRequired()
                .HasMaxLength(2);

            entity.HasOne(d => d.AqlStandard).WithMany(p => p.Aql)
                .HasForeignKey(d => d.AqlStandardId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_aql_ref_aqlstd");
        });

        modelBuilder.Entity<AqlStandard>(entity =>
        {
            entity.HasKey(e => e.AqlStandardId).HasName("pk_aqlstandard");

            entity.ToTable(tb => tb.HasComment("AQL标准"));

            entity.Property(e => e.AqlStandardId).HasDefaultValueSql("\"nextval\"('\"AqlStandard_AqlStandardId_seq\"'::\"regclass\")");
            entity.Property(e => e.AqlStandardName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("GB/T 2828.1-2012");
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.AreaId).HasName("pk_area");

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
                .HasConstraintName("fk_area_ref_site");
        });

        modelBuilder.Entity<AreaDayAgg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_areadayagg");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"AreaDayAgg_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.AttainmentRate)
                .HasPrecision(18, 6)
                .HasComment("达成率GoodQty/PlanQty");
            entity.Property(e => e.AvailabilityRate)
                .HasPrecision(18, 6)
                .HasComment("稼动率（PlanHours-FailureHours）/PlanHours");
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
            entity.Property(e => e.Oee)
                .HasPrecision(18, 6)
                .HasComment("设备综合效率AvailabilityRate*PerformanceRate?*QualityRate");
            entity.Property(e => e.Ope)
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
            entity.Property(e => e.TargetCt)
                .HasPrecision(18, 6)
                .HasComment("目标节拍分钟");
            entity.Property(e => e.TargetQty)
                .HasPrecision(18, 6)
                .HasComment("理论数量");
            entity.Property(e => e.Uph)
                .HasPrecision(18, 6)
                .HasComment("单位时产能RealQty/PlanHours");

            entity.HasOne(d => d.Area).WithMany(p => p.AreaDayAgg)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_areadaya_reference_area");
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("pk_attachment");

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
            entity.HasKey(e => e.BomId).HasName("pk_bom");

            entity.Property(e => e.BomId).HasDefaultValueSql("\"nextval\"('\"Bom_BomId_seq\"'::\"regclass\")");
            entity.Property(e => e.BomCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.BomDesignNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.BomName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.BomStatus).HasComment("设计Design-审核Review-发布Release-验证Validation-废止Obsolete");
            entity.Property(e => e.BomVersion)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.Product).WithMany(p => p.Bom)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bom_ref_inv");
        });

        modelBuilder.Entity<BomComponent>(entity =>
        {
            entity.HasKey(e => e.BomComponentId).HasName("pk_bomcomponent");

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
                .HasConstraintName("fk_bomcmpt_ref_bom");

            entity.HasOne(d => d.Material).WithMany(p => p.BomComponent)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bomcmpt_ref_inv");
        });

        modelBuilder.Entity<BomItemSel>(entity =>
        {
            entity.HasKey(e => e.BomItemSelId).HasName("pk_bomitemsel");

            entity.Property(e => e.BomItemSelId).HasDefaultValueSql("\"nextval\"('\"BomItemSel_BomItemSelId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.BomItem).WithMany(p => p.BomItemSel)
                .HasForeignKey(d => d.BomItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bisel_ref_bomcmpt");

            entity.HasOne(d => d.BomSub).WithMany(p => p.BomItemSel)
                .HasForeignKey(d => d.BomSubId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bisel_ref_bomsub");
        });

        modelBuilder.Entity<BomItemSub>(entity =>
        {
            entity.HasKey(e => e.BomItemSubId).HasName("pk_bomitemsub");

            entity.ToTable(tb => tb.HasComment("物料替代料，只参与物料需求运算和运行配方计算。"));

            entity.Property(e => e.BomItemSubId).HasDefaultValueSql("\"nextval\"('\"BomItemSub_BomItemSubId_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.LowerLimit).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);
            entity.Property(e => e.ToleranceCtl).HasComment("None,Fixed,Ratio");
            entity.Property(e => e.UpperLimit).HasPrecision(18, 6);
            entity.Property(e => e.WastageRate).HasPrecision(18, 6);

            entity.HasOne(d => d.BomSub).WithMany(p => p.BomItemSub)
                .HasForeignKey(d => d.BomSubId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bisub_ref_bomsub");

            entity.HasOne(d => d.Material).WithMany(p => p.BomItemSub)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bisub_ref_inv");
        });

        modelBuilder.Entity<BomOutput>(entity =>
        {
            entity.HasKey(e => e.BomOutputId).HasName("pk_bomoutput");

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
                .HasConstraintName("fk_bomoutput_ref_bom");

            entity.HasOne(d => d.Product).WithMany(p => p.BomOutput)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bomoutput_ref_inv");
        });

        modelBuilder.Entity<BomSub>(entity =>
        {
            entity.HasKey(e => e.BomSubId).HasName("pk_bomsub");

            entity.ToTable(tb => tb.HasComment("替代料Substitute"));

            entity.Property(e => e.BomSubId).HasDefaultValueSql("\"nextval\"('\"BomSub_BomSubId_seq\"'::\"regclass\")");
            entity.Property(e => e.BomSubMode).HasComment("Full Replace/Ratio Replace");

            entity.HasOne(d => d.Bom).WithMany(p => p.BomSub)
                .HasForeignKey(d => d.BomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bomsub_ref_bom");
        });

        modelBuilder.Entity<BomTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_bomtransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"BomTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Bom).WithMany(p => p.BomTransRcd)
                .HasForeignKey(d => d.BomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bomtr_ref_bom");
        });

        modelBuilder.Entity<Caliber>(entity =>
        {
            entity.HasKey(e => e.CaliberId).HasName("pk_caliber");

            entity.ToTable(tb => tb.HasComment("统计口径"));

            entity.Property(e => e.CaliberId).ValueGeneratedNever();
            entity.Property(e => e.CaliberName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Dimension).WithMany(p => p.Caliber)
                .HasForeignKey(d => d.DimensionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_clb_ref_dim");
        });

        modelBuilder.Entity<Channel>(entity =>
        {
            entity.HasKey(e => e.ChannelId).HasName("pk_channel");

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

        modelBuilder.Entity<CrossRptPolicy>(entity =>
        {
            entity.HasKey(e => e.CrossRptPolicyId).HasName("pk_crossrptpolicy");

            entity.HasIndex(e => e.AlarmPolicyId, "IX_CrsRptPlc_AlmPlc");

            entity.Property(e => e.CrossRptPolicyId).HasDefaultValueSql("\"nextval\"('\"CrossRptPolicy_CrossRptPolicyId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.AlarmPolicy).WithMany(p => p.CrossRptPolicy)
                .HasForeignKey(d => d.AlarmPolicyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_crplc_ref_almplc");

            entity.HasOne(d => d.User).WithMany(p => p.CrossRptPolicy)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_crplc_ref_usr");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(e => e.CustomerCode, "IX_Cus_CustomerCode").IsUnique();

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

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("pk_device");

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
            entity.HasKey(e => e.DeviceTagTmplId).HasName("pk_devicetagtmpl");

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
            entity.HasKey(e => e.DeviceTypeId).HasName("pk_devicetype");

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

        modelBuilder.Entity<DigitalEntity>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityId).HasName("pk_digitalentity");

            entity.ToTable(tb => tb.HasComment("数字孪生体\r\n"));

            entity.Property(e => e.DigitalEntityId).HasDefaultValueSql("\"nextval\"('\"DigitalEntity_DigitalEntityId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.DigitalEntityType).WithMany(p => p.DigitalEntity)
                .HasForeignKey(d => d.DigitalEntityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_de_ref_detype");
        });

        modelBuilder.Entity<DigitalEntityParamAttr>(entity =>
        {
            entity.HasKey(e => e.DigitalEntityParamAttrId).HasName("pk_digitalentityparamattr");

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
            entity.HasKey(e => e.DigitalEntityParamClassId).HasName("pk_digitalentityparamclass");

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
            entity.HasKey(e => e.DigitalEntityParamGroupId).HasName("pk_digitalentityparamgroup");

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
            entity.HasKey(e => e.DigitalEntityParamItemId).HasName("pk_digitalentityparamitem");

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
            entity.HasKey(e => e.DigitalEntityParamTmplId).HasName("pk_digitalentityparamtmpl");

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
            entity.HasKey(e => e.DigitalEntityParamTypeId).HasName("pk_digitalentityparamtype");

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
            entity.HasKey(e => e.DigitalEntityTypeId).HasName("pk_digitalentitytype");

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

        modelBuilder.Entity<Dimension>(entity =>
        {
            entity.HasKey(e => e.DimensionId).HasName("pk_dimension");

            entity.ToTable(tb => tb.HasComment("时间"));

            entity.Property(e => e.DimensionId).ValueGeneratedNever();
            entity.Property(e => e.DimensionName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmplId).HasName("PK_EMPLOYEE");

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

        modelBuilder.Entity<Energy>(entity =>
        {
            entity.ToTable(tb => tb.HasComment("能源介质：\r\n热能转换率，碳排放系数，采用硬编码，因为对于碳核算及能源管理系统，此维度不可缺少"));

            entity.Property(e => e.EnergyId).HasDefaultValueSql("\"nextval\"('\"Energy_EnergyId_seq\"'::\"regclass\")");
            entity.Property(e => e.Co2eqExchageRate).HasPrecision(18, 6);
            entity.Property(e => e.EnergyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EnergyImage)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.EnergyName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ThermalExchangeRate).HasPrecision(18, 6);

            entity.HasOne(d => d.Co2eqUnit).WithMany(p => p.EnergyCo2eqUnit)
                .HasForeignKey(d => d.Co2eqUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_coo_ref_unit");

            entity.HasOne(d => d.EnergyUnit).WithMany(p => p.EnergyEnergyUnit)
                .HasForeignKey(d => d.EnergyUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_energy_ref_unit");

            entity.HasOne(d => d.ThermalUnit).WithMany(p => p.EnergyThermalUnit)
                .HasForeignKey(d => d.ThermalUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_thermal_ref_unit");
        });

        modelBuilder.Entity<EnergyConsRecord>(entity =>
        {
            entity.HasKey(e => e.EnergyConsRecordId).HasName("pk_energyconsrecord");

            entity.ToTable(tb => tb.HasComment("多级能耗记录"));

            entity.Property(e => e.EnergyConsRecordId).HasDefaultValueSql("\"nextval\"('\"EnergyConsRecord_EnergyConsRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.DataSource)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PhysicalModelId).HasComment("Equipment Unit/Equipment Module/Control Module");
            entity.Property(e => e.PhysicalModelType).HasComment("Area/Work Center/Storage Zone/*Work Unit/*Equipment Module/Control Module");
            entity.Property(e => e.StatsDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StatsValue).HasPrecision(18, 6);

            entity.HasOne(d => d.Energy).WithMany(p => p.EnergyConsRecord)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ecr_ref_energy");
        });

        modelBuilder.Entity<EnergyPdConsRecord>(entity =>
        {
            entity.HasKey(e => e.EnergyPdConsRecordId).HasName("pk_energypdconsrecord");

            entity.ToTable(tb => tb.HasComment("产品能耗记录"));

            entity.Property(e => e.EnergyPdConsRecordId).ValueGeneratedNever();
            entity.Property(e => e.DataSource)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.PhysicalModelId).HasComment("Equipment Unit/Equipment Module/Control Module");
            entity.Property(e => e.PhysicalModelType).HasComment("Area/Work Center/Storage Zone/*Work Unit/*Equipment Module/Control Module");
            entity.Property(e => e.ProdQty).HasPrecision(18, 6);
            entity.Property(e => e.StatsDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StatsValue).HasPrecision(18, 6);

            entity.HasOne(d => d.Energy).WithMany(p => p.EnergyPdConsRecord)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_epcr_ref_energy");

            entity.HasOne(d => d.Product).WithMany(p => p.EnergyPdConsRecord)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_epcr_ref_inv");
        });

        modelBuilder.Entity<EnergyPrice>(entity =>
        {
            entity.Property(e => e.EnergyPriceId).HasDefaultValueSql("\"nextval\"('\"EnergyPrice_EnergyPriceId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Price).HasPrecision(18, 6);

            entity.HasOne(d => d.Energy).WithMany(p => p.EnergyPrice)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngP_REF_Energy");

            entity.HasOne(d => d.EnergyPriceProp).WithMany(p => p.EnergyPrice)
                .HasForeignKey(d => d.EnergyPricePropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngP_REF_EngPP");

            entity.HasOne(d => d.Supplier).WithMany(p => p.EnergyPrice)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngP_REF_Supplier");
        });

        modelBuilder.Entity<EnergyPricePeriod>(entity =>
        {
            entity.HasKey(e => e.EnergyPricePeriodId).HasName("pk_energypriceperiod");

            entity.ToTable(tb => tb.HasComment("能源计费时段"));

            entity.Property(e => e.EnergyPricePeriodId).HasDefaultValueSql("\"nextval\"('\"EnergyPricePeriod_EnergyPricePeriodId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.EnergyPriceProp).WithMany(p => p.EnergyPricePeriod)
                .HasForeignKey(d => d.EnergyPricePropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngPP_REF_EngPP");
        });

        modelBuilder.Entity<EnergyPriceProp>(entity =>
        {
            entity.ToTable(tb => tb.HasComment("电（尖峰谷平），蒸汽（一次、二次），水(自来水一次、软水二次、纯水二次)"));

            entity.Property(e => e.EnergyPricePropId).HasDefaultValueSql("\"nextval\"('\"EnergyPriceProp_EnergyPricePropId_seq\"'::\"regclass\")");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.EnergyPricePropName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Energy).WithMany(p => p.EnergyPriceProp)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EngPP_REF_Energy");
        });

        modelBuilder.Entity<EnergyStage>(entity =>
        {
            entity.HasKey(e => e.EnergyStageId).HasName("pk_energystage");

            entity.ToTable(tb => tb.HasComment("购入存储Storage\r\n加工转换Transform\r\n输送分配Delivery\r\n最终使用Using"));

            entity.Property(e => e.EnergyStageId).ValueGeneratedNever();
            entity.Property(e => e.EnergyStageCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.EnergyStageName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<EnergyStageMeter>(entity =>
        {
            entity.HasKey(e => e.EnergyStageMeterId).HasName("pk_energystagemeter");

            entity.Property(e => e.EnergyStageMeterId).HasDefaultValueSql("\"nextval\"('\"EnergyStageMeter_EnergyStageMeterId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.EnergyStage).WithMany(p => p.EnergyStageMeter)
                .HasForeignKey(d => d.EnergyStageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_esm_ref_es");

            entity.HasOne(d => d.Meter).WithMany(p => p.EnergyStageMeter)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_esm_ref_meter");
        });

        modelBuilder.Entity<Enterprise>(entity =>
        {
            entity.HasKey(e => e.EnterpriseId).HasName("pk_enterprise");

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
            entity.HasKey(e => e.EqId).HasName("pk_eq");

            entity.ToTable(tb => tb.HasComment("设备基础表\r\n\r\n\r\n"));

            entity.HasIndex(e => e.EqClassId, "IX_EQP_ClsID");

            entity.HasIndex(e => e.EqCode, "IX_EQP_Code").IsUnique();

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
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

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
            entity.HasKey(e => e.EqClassId).HasName("pk_eqclass");

            entity.HasIndex(e => e.EqClassCode, "IX_EQPC_ClsCode").IsUnique();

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

        modelBuilder.Entity<EqGroup>(entity =>
        {
            entity.HasKey(e => e.EqGroupId).HasName("pk_eqgroup");

            entity.ToTable(tb => tb.HasComment("\r\n\r\n\r\n"));

            entity.Property(e => e.EqGroupId).HasDefaultValueSql("\"nextval\"('\"EqGroup_EqGroupId_seq\"'::\"regclass\")");
            entity.Property(e => e.EqGroupCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EqGroupName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<EqGroupToEq>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_eqgrouptoeq");

            entity.ToTable(tb => tb.HasComment("\r\n\r\n\r\n"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"EqGroupToEq_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.EqGroup).WithMany(p => p.EqGroupToEq)
                .HasForeignKey(d => d.EqGroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_egteq_ref_eqgroup");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqGroupToEq)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_egteq_ref_eq");
        });

        modelBuilder.Entity<EqHhrAgg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_eqhhragg");

            entity.ToTable(tb => tb.HasComment("设备实时数据30分钟聚合"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"EqHhrAgg_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CycleTime).HasPrecision(18, 6);
            entity.Property(e => e.LastUpdateDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.OutputValue)
                .HasPrecision(18, 6)
                .HasComment("产量");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.StatsDateTime)
                .HasComment("统计时间（截止00:29:59）")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Eq).WithMany(p => p.EqHhrAgg)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ehagg_ref_eq");
        });

        modelBuilder.Entity<EqStatusConcat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_eqstatusconcat");

            entity.ToTable(tb => tb.HasComment("设备状态聚合，自然日在零点截断"));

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
            entity.HasKey(e => e.Id).HasName("pk_equnitasgmt");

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

        modelBuilder.Entity<Frame>(entity =>
        {
            entity.HasKey(e => e.FrameId).HasName("pk_frame");

            entity.Property(e => e.FrameId).HasDefaultValueSql("\"nextval\"('\"Frame_FrameId_seq\"'::\"regclass\")");
            entity.Property(e => e.FrameAddress)
                .IsRequired()
                .HasMaxLength(250);
            entity.Property(e => e.FrameName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.FrameType).HasComment("Common/Popup");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Granularity>(entity =>
        {
            entity.HasKey(e => e.GranularityId).HasName("pk_granularity");

            entity.ToTable(tb => tb.HasComment("日/周/月"));

            entity.Property(e => e.GranularityId).ValueGeneratedNever();
            entity.Property(e => e.GranularityName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Dimension).WithMany(p => p.Granularity)
                .HasForeignKey(d => d.DimensionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_gran_ref_dim");
        });

        modelBuilder.Entity<HaltExecPolicy>(entity =>
        {
            entity.HasKey(e => e.HaltExecPolicyId).HasName("pk_haltexecpolicy");

            entity.HasIndex(e => e.AlarmPolicyId, "IX_CrsRptPlc_AlmPlc2");

            entity.Property(e => e.HaltExecPolicyId).HasDefaultValueSql("\"nextval\"('\"HaltExecPolicy_HaltExecPolicyId_seq\"'::\"regclass\")");
            entity.Property(e => e.TagValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.AlarmPolicy).WithMany(p => p.HaltExecPolicy)
                .HasForeignKey(d => d.AlarmPolicyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_heplc_ref_almplc");

            entity.HasOne(d => d.Tag).WithMany(p => p.HaltExecPolicy)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_heplc_ref_tag");
        });

        modelBuilder.Entity<Indicator>(entity =>
        {
            entity.HasKey(e => e.IndicatorId).HasName("pk_indicator");

            entity.ToTable(tb => tb.HasComment("指标"));

            entity.Property(e => e.IndicatorId).HasDefaultValueSql("\"nextval\"('\"Indicator_IndicatorId_seq\"'::\"regclass\")");
            entity.Property(e => e.CalcExpression)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("计算表达式（针对Metric度量及Weight权重）");
            entity.Property(e => e.HighestThreshold)
                .HasPrecision(18, 6)
                .HasComment("高阈值");
            entity.Property(e => e.IndicatorName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.LowestThreshold)
                .HasPrecision(18, 6)
                .HasComment("低阈值");
            entity.Property(e => e.StatsDataType).HasComment("Nominal Data,Ordinal Data,Interval Data,Ratio Data");

            entity.HasOne(d => d.SystemModule).WithMany(p => p.Indicator)
                .HasForeignKey(d => d.SystemModuleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ind_ref_sysmodule");
        });

        modelBuilder.Entity<IndicatorAlarmSetting>(entity =>
        {
            entity.HasKey(e => e.IndicatorAlarmSettingId).HasName("pk_indicatoralarmsetting");

            entity.HasIndex(e => e.AlarmSourceId, "IX_IndAlmSt_AlmSrc");

            entity.HasIndex(e => e.IndicatorId, "IX_IndAlmSt_Ind");

            entity.Property(e => e.IndicatorAlarmSettingId).HasDefaultValueSql("\"nextval\"('\"IndicatorAlarmSetting_IndicatorAlarmSettingId_seq\"'::\"regclass\")");
            entity.Property(e => e.DowntrendThreshold).HasPrecision(18, 6);
            entity.Property(e => e.UptrendThreshold).HasPrecision(18, 6);

            entity.HasOne(d => d.AlarmSource).WithMany(p => p.IndicatorAlarmSetting)
                .HasForeignKey(d => d.AlarmSourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_indalmst_ref_almsrc");

            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorAlarmSetting)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_indalmst_ref_ind");
        });

        modelBuilder.Entity<IndicatorDim>(entity =>
        {
            entity.HasKey(e => e.IndicatorDimId).HasName("pk_indicatordim");

            entity.ToTable(tb => tb.HasComment("指标维度及粒度"));

            entity.Property(e => e.IndicatorDimId).HasDefaultValueSql("\"nextval\"('\"IndicatorDim_IndicatorDimId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Caliber).WithMany(p => p.IndicatorDim)
                .HasForeignKey(d => d.CaliberId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inddim_ref_clb");

            entity.HasOne(d => d.Dimension).WithMany(p => p.IndicatorDim)
                .HasForeignKey(d => d.DimensionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inddim_ref_dim");

            entity.HasOne(d => d.Granularity).WithMany(p => p.IndicatorDim)
                .HasForeignKey(d => d.GranularityId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inddim_ref_gran");

            entity.HasOne(d => d.Indicator).WithMany(p => p.IndicatorDim)
                .HasForeignKey(d => d.IndicatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inddim_ref_ind");
        });

        modelBuilder.Entity<InjectionMold>(entity =>
        {
            entity.HasKey(e => e.InjectionMoldId).HasName("pk_injectionmold");

            entity.Property(e => e.InjectionMoldId).HasDefaultValueSql("\"nextval\"('\"InjectionMold_InjectionMoldId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Tooling).WithMany(p => p.InjectionMold)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlim_ref_tl");
        });

        modelBuilder.Entity<InspDefect>(entity =>
        {
            entity.HasKey(e => e.InspDefectId).HasName("pk_inspdefect");

            entity.ToTable(tb => tb.HasComment("检验缺陷"));

            entity.Property(e => e.InspDefectId).HasDefaultValueSql("\"nextval\"('\"InspDefect_InspDefectId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspDefectCode)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("缺陷编码");
            entity.Property(e => e.InspDefectName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("缺陷名称");
            entity.Property(e => e.InspDefectSeverity).HasComment("缺陷等级：1，Critical 致命缺陷（不允许），2，Major 主要缺陷（2.5），3，Minor次要缺陷（4.0）");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注");
            entity.Property(e => e.SuggestedAction)
                .IsRequired()
                .HasComment("建议处理方式");
        });

        modelBuilder.Entity<InspItem>(entity =>
        {
            entity.HasKey(e => e.InspItemId).HasName("pk_inspitem");

            entity.ToTable(tb => tb.HasComment("检验项目"));

            entity.Property(e => e.InspItemId).HasDefaultValueSql("\"nextval\"('\"InspItem_InspItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspItemCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.InspItemName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InspItemType).HasComment("尺寸，外观，功能，性能，包装");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ValueDefault)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ValueType).HasComment("Attribute计数型 、Variable 计量型，用ValueType进行对照");
        });

        modelBuilder.Entity<InspItemDefect>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_inspitemdefect");

            entity.ToTable(tb => tb.HasComment("检验项目缺陷"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"InspItemDefect_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.InspDefect).WithMany(p => p.InspItemDefect)
                .HasForeignKey(d => d.InspDefectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspid_ref_defect");

            entity.HasOne(d => d.InspItem).WithMany(p => p.InspItemDefect)
                .HasForeignKey(d => d.InspItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspid_ref_inspitem");
        });

        modelBuilder.Entity<InspOrder>(entity =>
        {
            entity.HasKey(e => e.InspOrderId).HasName("pk_insporder");

            entity.ToTable(tb => tb.HasComment("检验单"));

            entity.Property(e => e.InspOrderId).HasDefaultValueSql("\"nextval\"('\"InspOrder_InspOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Qty).HasPrecision(18, 6);
            entity.Property(e => e.QualifiedQty).HasPrecision(18, 6);

            entity.HasOne(d => d.Inventory).WithMany(p => p.InspOrder)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QCOrder_REF_INV");

            entity.HasOne(d => d.Sip).WithMany(p => p.InspOrder)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_qcorder_ref_sip");
        });

        modelBuilder.Entity<InspOrderDefect>(entity =>
        {
            entity.HasKey(e => e.InspOrderDefectId).HasName("pk_insporderdefect");

            entity.ToTable(tb => tb.HasComment("检验项目缺陷"));

            entity.Property(e => e.InspOrderDefectId).HasDefaultValueSql("\"nextval\"('\"InspOrderDefect_InspOrderDefectId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspDefectQty).HasPrecision(18, 6);

            entity.HasOne(d => d.InspDefect).WithMany(p => p.InspOrderDefect)
                .HasForeignKey(d => d.InspDefectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspod_ref_inspd");

            entity.HasOne(d => d.InspOrderItem).WithMany(p => p.InspOrderDefect)
                .HasForeignKey(d => d.InspOrderItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspod_ref_inspoi");
        });

        modelBuilder.Entity<InspOrderItem>(entity =>
        {
            entity.HasKey(e => e.InspOrderItemId).HasName("pk_insporderitem");

            entity.Property(e => e.InspOrderItemId).HasDefaultValueSql("\"nextval\"('\"InspOrderItem_InspOrderItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspItemValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.InspResult).HasComment("0，未检，1，合格，-1不合格，默认0");

            entity.HasOne(d => d.InspItem).WithMany(p => p.InspOrderItem)
                .HasForeignKey(d => d.InspItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_qcpi_ref_param");

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderItem)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inspoi_ref_inspo");
        });

        modelBuilder.Entity<InspOrderPropItem>(entity =>
        {
            entity.HasKey(e => e.InspOrderPropItemId).HasName("pk_insporderpropitem");

            entity.Property(e => e.InspOrderPropItemId).HasDefaultValueSql("\"nextval\"('\"InspOrderPropItem_InspOrderPropItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderPropItem)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inspopi_ref_inspo");

            entity.HasOne(d => d.Prop).WithMany(p => p.InspOrderPropItem)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_qopi_ref_prop");
        });

        modelBuilder.Entity<InspOrderToWo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_qcordertowo");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"InspOrderToWo_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderToWo)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inspotw_ref_inspo");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.InspOrderToWo)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspotw_ref_wo");
        });

        modelBuilder.Entity<InspOrderTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_inspordertransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"InspOrderTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.InspOrder).WithMany(p => p.InspOrderTransRcd)
                .HasForeignKey(d => d.InspOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inspotr_ref_inspo");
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

        modelBuilder.Entity<InventoryPropItem>(entity =>
        {
            entity.HasKey(e => e.InventoryPropItemId).HasName("pk_inventorypropitem");

            entity.Property(e => e.InventoryPropItemId).HasDefaultValueSql("\"nextval\"('\"InventoryPropItem_InventoryPropItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryPropItem)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_invpropitem_ref_inv");

            entity.HasOne(d => d.Prop).WithMany(p => p.InventoryPropItem)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_invpropitem_ref_prop");
        });

        modelBuilder.Entity<InventoryPropTmpl>(entity =>
        {
            entity.HasKey(e => e.InventoryPropTmplId).HasName("pk_inventoryproptmpl");

            entity.Property(e => e.InventoryPropTmplId).ValueGeneratedNever();

            entity.HasOne(d => d.InventoryType).WithMany(p => p.InventoryPropTmpl)
                .HasForeignKey(d => d.InventoryTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_invproptmpl_ref_invtype");

            entity.HasOne(d => d.Prop).WithMany(p => p.InventoryPropTmpl)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_invproptmpl_ref_prop");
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

        modelBuilder.Entity<LaborSchedule>(entity =>
        {
            entity.HasKey(e => e.LaborScheduleId).HasName("pk_laborschedule");

            entity.Property(e => e.LaborScheduleId).HasDefaultValueSql("\"nextval\"('\"LaborSchedule_LaborScheduleId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Site).WithMany(p => p.LaborSchedule)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_laborsch_ref_site");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LaborSchedule)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_staffscd_ref_ws");

            entity.HasOne(d => d.WorkingCalendar).WithMany(p => p.LaborSchedule)
                .HasForeignKey(d => d.WorkingCalendarId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_laborscd_ref_wkcal");
        });

        modelBuilder.Entity<LineEndRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINEENDRECORD");

            entity.ToTable(tb => tb.HasComment("产线结班"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineEndRecord_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EndAt).HasColumnType("timestamp without time zone");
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
                .HasConstraintName("FK_LINEENDR_REFERENCE_AREA");

            entity.HasOne(d => d.LeaderUser).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.LeaderUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEENDR_REFERENCE_USER");

            entity.HasOne(d => d.StartRecord).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.StartRecordId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEENDR_REFERENCE_START");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineEndRecord)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINEENDR_REFERENCE_WORKSHIF");
        });

        modelBuilder.Entity<LineShiftSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINESHIFTSCHEDULE");

            entity.ToTable(tb => tb.HasComment("产线排班"));

            entity.HasIndex(e => new { e.AreaId, e.WorkShiftId, e.ScheduleDate }, "IX_LSS_Area_Shift_Date").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineShiftSchedule_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ScheduleDate).HasColumnType("date");

            entity.HasOne(d => d.Area).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESHIF_REFERENCE_AREA");

            entity.HasOne(d => d.WorkGroup).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.WorkGroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESHIF_REFERENCE_WORKGROU");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineShiftSchedule)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESHIF_REFERENCE_WORKSHIF");
        });

        modelBuilder.Entity<LineStartRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LINESTARTRECORD");

            entity.ToTable(tb => tb.HasComment("产线开班"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"LineStartRecord_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.StartAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Area).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESTAR_REFERENCE_AREA");

            entity.HasOne(d => d.LeaderUser).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.LeaderUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESTAR_REFERENCE_USER");

            entity.HasOne(d => d.Schedule).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESTAR_REFERENCE_SCHEDULE");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.LineStartRecord)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LINESTAR_REFERENCE_WORKSHIF");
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

        modelBuilder.Entity<Meter>(entity =>
        {
            entity.HasKey(e => e.MeterId).HasName("pk_meter");

            entity.ToTable(tb => tb.HasComment("仪表类型：电表、流量计"));

            entity.Property(e => e.MeterId).HasDefaultValueSql("\"nextval\"('\"Meter_MeterId_seq\"'::\"regclass\")");
            entity.Property(e => e.IsManual).HasComment("是否通过数据采集统计能耗");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MeterCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.MeterName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.DigitalEntity).WithMany(p => p.Meter)
                .HasForeignKey(d => d.DigitalEntityId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_meter_ref_de");

            entity.HasOne(d => d.Energy).WithMany(p => p.Meter)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_meter_ref_energy");
        });

        modelBuilder.Entity<MeterAreaAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_meterareaasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterAreaAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Area).WithMany(p => p.MeterAreaAsgmt)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_meteraa_ref_area");

            entity.HasOne(d => d.Meter).WithMany(p => p.MeterAreaAsgmt)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_meteraa_ref_meter");
        });

        modelBuilder.Entity<MeterCenterAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_metercenterasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterCenterAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Meter).WithMany(p => p.MeterCenterAsgmt)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_meterca_ref_meter");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.MeterCenterAsgmt)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_meterca_ref_wc");
        });

        modelBuilder.Entity<MeterHhrAgg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_meterhhragg");

            entity.ToTable(tb => tb.HasComment("仪表实时数据30分钟聚合"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterHhrAgg_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.EnergyConsValue).HasPrecision(18, 6);
            entity.Property(e => e.LastUpdateDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.StatsDate).HasComment("统计日期");
            entity.Property(e => e.StatsDateTime)
                .HasComment("统计时间（截止00:29:59）")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Energy).WithMany(p => p.MeterHhrAgg)
                .HasForeignKey(d => d.EnergyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mhagg_ref_eq");

            entity.HasOne(d => d.Meter).WithMany(p => p.MeterHhrAgg)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mhagg_ref_meter");
        });

        modelBuilder.Entity<MeterNode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_meternode");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterNode_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.CurrentMeter).WithMany(p => p.MeterNodeCurrentMeter)
                .HasForeignKey(d => d.CurrentMeterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_meternode_ref_cmeter");

            entity.HasOne(d => d.ParentMeter).WithMany(p => p.MeterNodeParentMeter)
                .HasForeignKey(d => d.ParentMeterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_meternode_ref_pmeter");
        });

        modelBuilder.Entity<MeterSiteAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_metersiteasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterSiteAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Meter).WithMany(p => p.MeterSiteAsgmt)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_metersa_ref_meter");

            entity.HasOne(d => d.Site).WithMany(p => p.MeterSiteAsgmt)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_metersa_ref_site");
        });

        modelBuilder.Entity<MeterToSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_metertosupplier");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MeterToSupplier_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Meter).WithMany(p => p.MeterToSupplier)
                .HasForeignKey(d => d.MeterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mts_ref_meter");

            entity.HasOne(d => d.Supplier).WithMany(p => p.MeterToSupplier)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mts_ref_supplier");
        });

        modelBuilder.Entity<Metric>(entity =>
        {
            entity.HasKey(e => e.MetricId).HasName("pk_metric");

            entity.ToTable(tb => tb.HasComment("Metric量度"));

            entity.Property(e => e.MetricId).ValueGeneratedNever();
            entity.Property(e => e.MetricName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.StatsDataType).HasComment("Nominal Data,Ordinal Data,Interval Data,Ratio Data");
        });

        modelBuilder.Entity<MetricDim>(entity =>
        {
            entity.HasKey(e => e.MetricDimId).HasName("pk_metricdim");

            entity.ToTable(tb => tb.HasComment("度量的维度及粒度"));

            entity.Property(e => e.MetricDimId).HasDefaultValueSql("\"nextval\"('\"MetricDim_MetricDimId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Dimension).WithMany(p => p.MetricDim)
                .HasForeignKey(d => d.DimensionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_metricdim_ref_dim");

            entity.HasOne(d => d.Granularity).WithMany(p => p.MetricDim)
                .HasForeignKey(d => d.GranularityId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_metricdim_ref_gran");

            entity.HasOne(d => d.Metric).WithMany(p => p.MetricDim)
                .HasForeignKey(d => d.MetricId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_metricdim_ref_metric");
        });

        modelBuilder.Entity<MetricStatsData>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_metricstatsdata");

            entity.ToTable(tb => tb.HasComment("度量统计数据"));

            entity.HasIndex(e => e.MetricId, "ix_msd_metric");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MetricStatsData_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DataValue).HasPrecision(18, 6);

            entity.HasOne(d => d.Metric).WithMany(p => p.MetricStatsData)
                .HasForeignKey(d => d.MetricId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_msd_ref_metric");
        });

        modelBuilder.Entity<MfgOrder>(entity =>
        {
            entity.HasKey(e => e.MfgOrderId).HasName("pk_mfgorder");

            entity.Property(e => e.MfgOrderId).HasDefaultValueSql("\"nextval\"('\"MfgOrder_MfgOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.EndDateTime)
                .HasComment("计划结束")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MfgOrderNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ProdOrderNo)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("产品订单号：来源于ERP，用于Mo关联");
            entity.Property(e => e.Qty).HasPrecision(18, 6);
            entity.Property(e => e.StartDateTime)
                .HasComment("计划开始")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Area).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_area");

            entity.HasOne(d => d.MfgOrderType).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.MfgOrderTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_motype");

            entity.HasOne(d => d.Product).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_inv");

            entity.HasOne(d => d.Site).WithMany(p => p.MfgOrder)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mo_ref_site");
        });

        modelBuilder.Entity<MfgOrderPropItem>(entity =>
        {
            entity.HasKey(e => e.MfgOrderPropItemId).HasName("pk_mfgorderpropitem");

            entity.Property(e => e.MfgOrderPropItemId).HasDefaultValueSql("\"nextval\"('\"MfgOrderPropItem_MfgOrderPropItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.PropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MfgOrderPropItem)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mopropitem_ref_mo");

            entity.HasOne(d => d.Prop).WithMany(p => p.MfgOrderPropItem)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_mopropitem_ref_prop");
        });

        modelBuilder.Entity<MfgOrderPropTmpl>(entity =>
        {
            entity.HasKey(e => e.MfgOrderPropTmplId).HasName("pk_mfgorderproptmpl");

            entity.Property(e => e.MfgOrderPropTmplId).HasDefaultValueSql("\"nextval\"('\"MfgOrderPropTmpl_MfgOrderPropTmplId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(d => d.MfgOrderType).WithMany(p => p.MfgOrderPropTmpl)
                .HasForeignKey(d => d.MfgOrderTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_moproptmpl_ref_motype");

            entity.HasOne(d => d.Prop).WithMany(p => p.MfgOrderPropTmpl)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_moproptmpl_ref_prop");
        });

        modelBuilder.Entity<MfgOrderTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_mfgordertransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"MfgOrderTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.MfgOrderTransRcd)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_motr_ref_mo");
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
            entity.HasKey(e => e.StepId).HasName("pk_operationstep");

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
                .HasConstraintName("fk_opstep_ref_prtngop");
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

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.OrgId).HasName("pk_organization");

            entity.Property(e => e.OrgId).HasDefaultValueSql("\"nextval\"('\"Organization_OrgId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OrgCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.OrgName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.OrgType).HasComment("Enum:Individual,Enterprise");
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

        modelBuilder.Entity<Procedure>(entity =>
        {
            entity.HasKey(e => e.ProcedureId).HasName("pk_procedure");

            entity.HasIndex(e => e.ProcedureId, "PK_Procedure").IsUnique();

            entity.Property(e => e.ProcedureId).HasDefaultValueSql("\"nextval\"('\"Procedure_ProcedureId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ProcedureName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.Procedure)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_procd_ref_wc");
        });

        modelBuilder.Entity<ProcedureTag>(entity =>
        {
            entity.HasKey(e => e.ProcedureTagId).HasName("pk_proceduretag");

            entity.HasIndex(e => e.ProcedureTagId, "PK_ProcedureTag").IsUnique();

            entity.Property(e => e.ProcedureTagId).HasDefaultValueSql("\"nextval\"('\"ProcedureTag_ProcedureTagId_seq\"'::\"regclass\")");
            entity.Property(e => e.ProcedureModelId).HasComment("Equipment Unit/Equipment Module/Control Module");
            entity.Property(e => e.ProcedureModelType).HasComment("Procedure/Unit Procedure/Operation/Phase");

            entity.HasOne(d => d.Param).WithMany(p => p.ProcedureTag)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_procdtag_ref_param");

            entity.HasOne(d => d.Tag).WithMany(p => p.ProcedureTag)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_procdtag_ref_tag");
        });

        modelBuilder.Entity<ProdPlan>(entity =>
        {
            entity.HasKey(e => e.ProdPlanId).HasName("pk_prodplan");

            entity.Property(e => e.ProdPlanId).HasDefaultValueSql("\"nextval\"('\"ProdPlan_ProdPlanId_seq\"'::\"regclass\")");
            entity.Property(e => e.LastUpdatedDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ProdPlanNo)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<ProdPlanInput>(entity =>
        {
            entity.HasKey(e => e.ProdPlanInputId).HasName("pk_prodplaninput");

            entity.Property(e => e.ProdPlanInputId).HasDefaultValueSql("\"nextval\"('\"ProdPlanInput_ProdPlanInputId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.ProdPlanInput)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ppi_ref_mo");

            entity.HasOne(d => d.ProdPlan).WithMany(p => p.ProdPlanInput)
                .HasForeignKey(d => d.ProdPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ppi_ref_pp");
        });

        modelBuilder.Entity<ProdPlanOutput>(entity =>
        {
            entity.HasKey(e => e.ProdPlanOutputId).HasName("pk_prodplanoutput");

            entity.Property(e => e.ProdPlanOutputId).HasDefaultValueSql("\"nextval\"('\"ProdPlanOutput_ProdPlanOutputId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.ProdPlan).WithMany(p => p.ProdPlanOutput)
                .HasForeignKey(d => d.ProdPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ppo_ref_pp");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.ProdPlanOutput)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ppd_ref_wo");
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

        modelBuilder.Entity<RecipeParamItem>(entity =>
        {
            entity.HasKey(e => e.RecipeParamItemId).HasName("pk_recipeparamitem");

            entity.HasIndex(e => e.RecipeParamItemId, "PK_RecipeParamItem").IsUnique();

            entity.Property(e => e.RecipeParamItemId).HasDefaultValueSql("\"nextval\"('\"RecipeParamItem_RecipeParamItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RecipeModelId).HasComment("Equipment Unit/Equipment Module/Control Module");
            entity.Property(e => e.RecipeModelType).HasComment("Recipe Procedure/Recipe Unit Procedure/Recipe Operation/Recipe Phase");

            entity.HasOne(d => d.Param).WithMany(p => p.RecipeParamItem)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rpi_ref_param");

            entity.HasOne(d => d.Tag).WithMany(p => p.RecipeParamItem)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rpi_ref_tag");
        });

        modelBuilder.Entity<RecipeProcedure>(entity =>
        {
            entity.HasKey(e => e.RecipeProcedureId).HasName("pk_recipeprocedure");

            entity.HasIndex(e => e.RecipeProcedureId, "PK_RecipeProcedure").IsUnique();

            entity.Property(e => e.RecipeProcedureId).HasDefaultValueSql("\"nextval\"('\"RecipeProcedure_RecipeProcedureId_seq\"'::\"regclass\")");
            entity.Property(e => e.RecipeName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RecipeStatus).HasComment("设计Design-审核Review-发布Release-验证Validation-废止Obsolete");
            entity.Property(e => e.RecipeVersion)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Procedure).WithMany(p => p.RecipeProcedure)
                .HasForeignKey(d => d.ProcedureId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rprocd_ref_procd");

            entity.HasOne(d => d.Product).WithMany(p => p.RecipeProcedure)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rp_ref_inv");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.RecipeProcedure)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rp_ref_wc");
        });

        modelBuilder.Entity<RecipeProcedureTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_recipeproceduretransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RecipeProcedureTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.RecipeProcedure).WithMany(p => p.RecipeProcedureTransRcd)
                .HasForeignKey(d => d.RecipeProcedureId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rptr_ref_rp");
        });

        modelBuilder.Entity<RecipeUnitProcedure>(entity =>
        {
            entity.HasKey(e => e.RecipeUnitProcedureId).HasName("pk_recipeunitprocedure");

            entity.HasIndex(e => e.RecipeUnitProcedureId, "PK_RecipeUnitProcedure").IsUnique();

            entity.Property(e => e.RecipeUnitProcedureId).HasDefaultValueSql("\"nextval\"('\"RecipeUnitProcedure_RecipeUnitProcedureId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.RecipeProcedure).WithMany(p => p.RecipeUnitProcedure)
                .HasForeignKey(d => d.RecipeProcedureId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rup_ref_rp");

            entity.HasOne(d => d.UnitProcedure).WithMany(p => p.RecipeUnitProcedure)
                .HasForeignKey(d => d.UnitProcedureId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ruprocd_ref_uprocd");

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.RecipeUnitProcedure)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ruprocd_ref_wu");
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
            entity.Property(e => e.DataEntityType).HasComment("WorkOrder工单");
            entity.Property(e => e.DataScopeType).HasComment("Area车间,Self仅自己");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleDataRight)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_roledright_ref_role");
        });

        modelBuilder.Entity<Routing>(entity =>
        {
            entity.HasKey(e => e.RoutingId).HasName("pk_routing");

            entity.ToTable(tb => tb.HasComment("工艺路线"));

            entity.Property(e => e.RoutingId).HasDefaultValueSql("\"nextval\"('\"Routing_RoutingId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RoutingCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.RoutingDesignNo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RoutingName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RoutingScope).HasComment("试生产Pilot Production/批量生产Mass Production?");
            entity.Property(e => e.RoutingStatus).HasComment("设计Design-审核Review-发布Release-验证Validation-废止Obsolete");
            entity.Property(e => e.RoutingType).HasComment("Standard Routing标准，详细Detailed Routing?");
            entity.Property(e => e.RoutingVersion)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Product).WithMany(p => p.Routing)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rtng_ref_inv");
        });

        modelBuilder.Entity<RoutingCenterAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingcenterasgmt");

            entity.ToTable(tb => tb.HasComment("工作中心指定，Std可以多个，Detail只可以一个"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingCenterAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Operation).WithMany(p => p.RoutingCenterAsgmt)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rwca_ref_rtngop");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.RoutingCenterAsgmt)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rwca_ref_wc");
        });

        modelBuilder.Entity<RoutingCheckpointAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingcheckpointasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingCheckpointAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Sip).WithMany(p => p.RoutingCheckpointAsgmt)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pcpa_ref_sip");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingCheckpointAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rcpa_ref_opstep");
        });

        modelBuilder.Entity<RoutingInputAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routinginputasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingInputAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);

            entity.HasOne(d => d.Material).WithMany(p => p.RoutingInputAsgmt)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rinputa_ref_inv");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingInputAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rca_ref_opstep");
        });

        modelBuilder.Entity<RoutingOpNode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingopnode");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingOpNode_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.CurrentOp).WithMany(p => p.RoutingOpNodeCurrentOp)
                .HasForeignKey(d => d.CurrentOpId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ron_ref_cprtngop");

            entity.HasOne(d => d.ParentOp).WithMany(p => p.RoutingOpNodeParentOp)
                .HasForeignKey(d => d.ParentOpId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ron_ref_prtngop");
        });

        modelBuilder.Entity<RoutingOperation>(entity =>
        {
            entity.HasKey(e => e.OperationId).HasName("pk_routingoperation");

            entity.ToTable(tb => tb.HasComment("工序"));

            entity.Property(e => e.OperationId).HasDefaultValueSql("\"nextval\"('\"RoutingOperation_OperationId_seq\"'::\"regclass\")");
            entity.Property(e => e.LaborTime).HasComment("单件人工工时（秒）");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OperationExecMode).HasComment("Sequential\\Parallel");
            entity.Property(e => e.OperationName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.RunTime).HasComment("实际单件加工时间（秒）");
            entity.Property(e => e.SetupTime).HasComment("安装时间（秒）");
            entity.Property(e => e.StandardTime).HasComment("理论单件标准工时（秒）");
            entity.Property(e => e.TeardownTime).HasComment("卸装时间（秒）");

            entity.HasOne(d => d.Routing).WithMany(p => p.RoutingOperation)
                .HasForeignKey(d => d.RoutingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rtngop_ref_rtng");
        });

        modelBuilder.Entity<RoutingOutputAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingoutputasgmt");

            entity.ToTable(tb => tb.HasComment("指定主产品BOM中的子件半成品"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingOutputAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.DQuantity).HasPrecision(18, 6);
            entity.Property(e => e.NQuantity).HasPrecision(18, 6);

            entity.HasOne(d => d.Operation).WithMany(p => p.RoutingOutputAsgmt)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_routputa_ref_rtngop");

            entity.HasOne(d => d.Product).WithMany(p => p.RoutingOutputAsgmt)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_routputa_ref_inv");
        });

        modelBuilder.Entity<RoutingParamAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingparamasgmt");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingParamAsgmt_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Operation).WithMany(p => p.RoutingParamAsgmt)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rpa_ref_rtngop");

            entity.HasOne(d => d.Param).WithMany(p => p.RoutingParamAsgmt)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ropa_ref_param");
        });

        modelBuilder.Entity<RoutingToolingAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingtoolingasgmt");

            entity.ToTable(tb => tb.HasComment("Process Tooling Assignment加工工具指定"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingToolingAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rta_ref_opstep");

            entity.HasOne(d => d.Tooling).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rta_ref_t");

            entity.HasOne(d => d.ToolingType).WithMany(p => p.RoutingToolingAsgmt)
                .HasForeignKey(d => d.ToolingTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rta_ref_ttype");
        });

        modelBuilder.Entity<RoutingTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingtransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Routing).WithMany(p => p.RoutingTransRcd)
                .HasForeignKey(d => d.RoutingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rtntr_ref_rtng");
        });

        modelBuilder.Entity<RoutingUnitAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_routingunitasgmt");

            entity.ToTable(tb => tb.HasComment("工作单元指定，Std不指定，Detail指定具体的Center下的"));

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"RoutingUnitAsgmt_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Step).WithMany(p => p.RoutingUnitAsgmt)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rua_ref_opstep");

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.RoutingUnitAsgmt)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_rua_ref_wu");
        });

        modelBuilder.Entity<Rule>(entity =>
        {
            entity.HasKey(e => e.RuleId).HasName("pk_rule");

            entity.Property(e => e.RuleId).HasDefaultValueSql("\"nextval\"('\"Rule_RuleId_seq\"'::\"regclass\")");
            entity.Property(e => e.ActionDefinition).IsRequired();
            entity.Property(e => e.ConditionExpression).IsRequired();
            entity.Property(e => e.EffectiveTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ExpireTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.RuleCode)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<SamplingPlan>(entity =>
        {
            entity.HasKey(e => e.SamplingPlanId).HasName("pk_samplingplan");

            entity.ToTable(tb => tb.HasComment("抽样方案"));

            entity.Property(e => e.SamplingPlanId).ValueGeneratedNever();
            entity.Property(e => e.InspLevel).HasComment("S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ");
            entity.Property(e => e.IsSelfDefine).HasComment("自定义方案");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SamplingInterval).HasComment("抽检间隔：Defalult 0");
            entity.Property(e => e.SamplingIntervalType).HasComment("抽样间隔类型：0，None，1，Number定量；2，Time定时；Defalult 0");
            entity.Property(e => e.SamplingMethodDesc)
                .IsRequired()
                .HasComment("抽样方法描述");
            entity.Property(e => e.SamplingPlanNo)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.SamplingSize).HasComment("样本数量");
        });

        modelBuilder.Entity<SamplingPlanByDefect>(entity =>
        {
            entity.HasKey(e => e.SamplingPlanDetailId).HasName("pk_samplingplanbydefect");

            entity.Property(e => e.SamplingPlanDetailId).ValueGeneratedNever();
            entity.Property(e => e.AcceptPoint).HasComment("Ac接受限");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("Acceptable Quality Limit");
            entity.Property(e => e.InspDefectSeverity).HasComment("缺陷等级：1，致命缺陷（不允许），2，主要缺陷（2.5），3，次要缺陷（4.0）");
            entity.Property(e => e.RejectPoint).HasComment("Re拒收限");

            entity.HasOne(d => d.SamplingPlan).WithMany(p => p.SamplingPlanByDefect)
                .HasForeignKey(d => d.SamplingPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_samppbd_ref_sampp");
        });

        modelBuilder.Entity<SamplingPlanTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_samplingplantransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"SamplingPlanTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.SamplingPlan).WithMany(p => p.SamplingPlanTransRcd)
                .HasForeignKey(d => d.SamplingPlanId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sampptr_ref_sampp");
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

        modelBuilder.Entity<ShiftSchedule>(entity =>
        {
            entity.HasKey(e => e.ShiftScheduleId).HasName("pk_shiftschedule");

            entity.Property(e => e.ShiftScheduleId).HasDefaultValueSql("\"nextval\"('\"ShiftSchedule_ShiftScheduleId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Site).WithMany(p => p.ShiftSchedule)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_shiftsch_ref_site");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.ShiftSchedule)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_shiftscd_ref_ws");

            entity.HasOne(d => d.WorkingCalendar).WithMany(p => p.ShiftSchedule)
                .HasForeignKey(d => d.WorkingCalendarId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_shiftscd_ref_wkcal");
        });

        modelBuilder.Entity<Sip>(entity =>
        {
            entity.HasKey(e => e.SipId).HasName("pk_sip");

            entity.Property(e => e.SipId).HasDefaultValueSql("\"nextval\"('\"Sip_SipId_seq\"'::\"regclass\")");
            entity.Property(e => e.InspType).HasComment("检验类型：首件First Article Inspection、巡检Patrol Inspection、末件Last Article Inspection、全检Full Inspection、抽样检Sampling Inspection、*免检Exemption Inspection");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SamplingInterval).HasComment("抽检间隔：Defalult 0");
            entity.Property(e => e.SamplingIntervalType).HasComment("抽样间隔类型：0，None，1，Number定量；2，Time定时；Defalult 0");
            entity.Property(e => e.SamplingMethodDesc)
                .IsRequired()
                .HasComment("抽样方法描述");
            entity.Property(e => e.SamplingPlanNo)
                .IsRequired()
                .HasMaxLength(25)
                .HasComment("检验方案");
            entity.Property(e => e.SamplingSize).HasComment("样本数量");
            entity.Property(e => e.SipCode)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("SIP编码");
            entity.Property(e => e.SipName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("SIP名称");
            entity.Property(e => e.SipType).HasComment("规程类型：来料检IQC、过程检IPQC、终检FQC、出货检OQC");
            entity.Property(e => e.SipVersion)
                .IsRequired()
                .HasMaxLength(10);

            entity.HasOne(d => d.Inventory).WithMany(p => p.Sip)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sip_ref_inv");
        });

        modelBuilder.Entity<SipInspItem>(entity =>
        {
            entity.HasKey(e => e.SipInspItemId).HasName("pk_sipinspitem");

            entity.ToTable(tb => tb.HasComment("Sip检验项目"));

            entity.Property(e => e.SipInspItemId).HasDefaultValueSql("\"nextval\"('\"SipInspItem_SipInspItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.AcceptPoint).HasComment("Ac接受限");
            entity.Property(e => e.AqlValue)
                .HasPrecision(5, 3)
                .HasComment("接受质量限");
            entity.Property(e => e.InspMethodDesc)
                .IsRequired()
                .HasComment("检验方法描述");
            entity.Property(e => e.IsSpcItem).HasComment("是否过程控制项目，默认False");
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
            entity.Property(e => e.RejectPoint).HasComment("Re拒收限");
            entity.Property(e => e.UslValue)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("上限USL");

            entity.HasOne(d => d.InspItem).WithMany(p => p.SipInspItem)
                .HasForeignKey(d => d.InspItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sipii_ref_inspi");

            entity.HasOne(d => d.Sip).WithMany(p => p.SipInspItem)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sipii_ref_sip");
        });

        modelBuilder.Entity<SipProp>(entity =>
        {
            entity.HasKey(e => e.SipPropId).HasName("pk_sipprop");

            entity.Property(e => e.SipPropId).HasDefaultValueSql("\"nextval\"('\"SipProp_SipPropId_seq\"'::\"regclass\")");
            entity.Property(e => e.DefaultPropValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Prop).WithMany(p => p.SipProp)
                .HasForeignKey(d => d.PropId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sipp_ref_prop");

            entity.HasOne(d => d.Sip).WithMany(p => p.SipProp)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sipp_ref_sip");
        });

        modelBuilder.Entity<SipToolingAsgmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_siptoolingasgmt");

            entity.ToTable(tb => tb.HasComment("检验工具指定"));

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.SipInspItem).WithMany(p => p.SipToolingAsgmt)
                .HasForeignKey(d => d.SipInspItemId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sipt_ref_sipii");

            entity.HasOne(d => d.Tooling).WithMany(p => p.SipToolingAsgmt)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sipt_ref_tlng");
        });

        modelBuilder.Entity<SipTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_siptransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"SipTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Sip).WithMany(p => p.SipTransRcd)
                .HasForeignKey(d => d.SipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_siptr_ref_sip");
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

        modelBuilder.Entity<StorageCol>(entity =>
        {
            entity.HasKey(e => e.StorageColId).HasName("pk_storagecol");

            entity.Property(e => e.StorageColId).HasDefaultValueSql("\"nextval\"('\"StorageCol_StorageColId_seq\"'::\"regclass\")");
            entity.Property(e => e.StorageColName)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.StorageCol)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sc_ref_su");
        });

        modelBuilder.Entity<StorageRow>(entity =>
        {
            entity.HasKey(e => e.StorageRowId).HasName("pk_storagerow");

            entity.Property(e => e.StorageRowId).HasDefaultValueSql("\"nextval\"('\"StorageRow_StorageRowId_seq\"'::\"regclass\")");
            entity.Property(e => e.StorageRowName)
                .IsRequired()
                .HasMaxLength(25);

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.StorageRow)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sr_ref_su");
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
            entity.Property(e => e.StorageUnitCode)
                .IsRequired()
                .HasMaxLength(25);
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

        modelBuilder.Entity<Tooling>(entity =>
        {
            entity.HasKey(e => e.ToolingId).HasName("pk_tooling");

            entity.HasIndex(e => e.ToolingCode, "ix_tooling_code");

            entity.Property(e => e.ToolingId).HasDefaultValueSql("\"nextval\"('\"Tooling_ToolingId_seq\"'::\"regclass\")");
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Memo).HasMaxLength(500);
            entity.Property(e => e.MfdDate).HasColumnType("timestamp without time zone");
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
            entity.HasKey(e => e.ToolingCurrentStockId).HasName("pk_toolingcurrentstock");

            entity.Property(e => e.ToolingCurrentStockId).HasDefaultValueSql("\"nextval\"('\"ToolingCurrentStock_ToolingCurrentStockId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolingc_reference_storagec");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolingc_reference_storageu");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolingc_reference_storagez");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingCurrentStock)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolingc_reference_tooling");
        });

        modelBuilder.Entity<ToolingLifetime>(entity =>
        {
            entity.HasKey(e => e.ToolingLifetimeId).HasName("pk_toolinglifetime");

            entity.Property(e => e.ToolingLifetimeId).HasDefaultValueSql("\"nextval\"('\"ToolingLifetime_ToolingLifetimeId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingLifetime)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tllt_ref_tl");
        });

        modelBuilder.Entity<ToolingSetupRecord>(entity =>
        {
            entity.HasKey(e => e.ToolingOpRecordId).HasName("pk_toolingsetuprecord");

            entity.ToTable(tb => tb.HasComment("Setup、Teardown记录"));

            entity.Property(e => e.ToolingOpRecordId).HasDefaultValueSql("\"nextval\"('\"ToolingSetupRecord_ToolingOpRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ToolingSetupType).HasComment("Setup、Teardown");

            entity.HasOne(d => d.Eq).WithMany(p => p.ToolingSetupRecord)
                .HasForeignKey(d => d.EqId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_eq");

            entity.HasOne(d => d.OpUser).WithMany(p => p.ToolingSetupRecord)
                .HasForeignKey(d => d.OpUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_user");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingSetupRecord)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_tooling");
        });

        modelBuilder.Entity<ToolingSize>(entity =>
        {
            entity.HasKey(e => e.ToolingSizeId).HasName("pk_toolingsize");

            entity.Property(e => e.ToolingSizeId).HasDefaultValueSql("\"nextval\"('\"ToolingSize_ToolingSizeId_seq\"'::\"regclass\")");
            entity.Property(e => e.Depth).HasPrecision(18, 6);
            entity.Property(e => e.Height).HasPrecision(18, 6);
            entity.Property(e => e.Width).HasPrecision(18, 6);

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingSize)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlsize_ref_tl");
        });

        modelBuilder.Entity<ToolingStockRecord>(entity =>
        {
            entity.HasKey(e => e.ToolingStockRecordId).HasName("pk_toolingstockrecord");

            entity.ToTable(tb => tb.HasComment("出入库记录"));

            entity.Property(e => e.ToolingStockRecordId).HasDefaultValueSql("\"nextval\"('\"ToolingStockRecord_ToolingStockRecordId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ToolingStockBizType).HasComment("初始、入库、出库");

            entity.HasOne(d => d.OpUser).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.OpUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_user");

            entity.HasOne(d => d.StorageCell).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageCellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_storagec");

            entity.HasOne(d => d.StorageUnit).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_storageu");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_storagez");

            entity.HasOne(d => d.Tooling).WithMany(p => p.ToolingStockRecord)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_toolings_reference_tooling");
        });

        modelBuilder.Entity<ToolingStorageZone>(entity =>
        {
            entity.HasKey(e => e.ToolingStorageZoneId).HasName("pk_toolingstoragezone");

            entity.Property(e => e.ToolingStorageZoneId).HasDefaultValueSql("\"nextval\"('\"ToolingStorageZone_ToolingStorageZoneId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.StorageZone).WithMany(p => p.ToolingStorageZone)
                .HasForeignKey(d => d.StorageZoneId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlsz_ref_sz");

            entity.HasOne(d => d.ToolingType).WithMany(p => p.ToolingStorageZone)
                .HasForeignKey(d => d.ToolingTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tlsz_ref_tltype");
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
            entity.HasKey(e => e.TuningOrderId).HasName("pk_tuningorder");

            entity.Property(e => e.TuningOrderId).HasDefaultValueSql("\"nextval\"('\"TuningOrder_TuningOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("备注");
            entity.Property(e => e.OperateDateTime)
                .HasComment("操作时间")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.TuningOrderDate).HasColumnType("timestamp without time zone");
            entity.Property(e => e.TuningOrderNo)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.TuningOrder)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_to_ref_wc");
        });

        modelBuilder.Entity<TuningParamItem>(entity =>
        {
            entity.HasKey(e => e.TuningParamItemId).HasName("pk_tuningparamitem");

            entity.Property(e => e.TuningParamItemId).HasDefaultValueSql("\"nextval\"('\"TuningParamItem_TuningParamItemId_seq\"'::\"regclass\")");
            entity.Property(e => e.ParamValue)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Param).WithMany(p => p.TuningParamItem)
                .HasForeignKey(d => d.ParamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tpi_ref_param");

            entity.HasOne(d => d.TuningOrder).WithMany(p => p.TuningParamItem)
                .HasForeignKey(d => d.TuningOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tpi_ref_ti");
        });

        modelBuilder.Entity<TuningProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_tuningproduct");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"TuningProduct_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Product).WithMany(p => p.TuningProduct)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tp_ref_inv");

            entity.HasOne(d => d.TuningOrder).WithMany(p => p.TuningProduct)
                .HasForeignKey(d => d.TuningOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tp_ref_to");
        });

        modelBuilder.Entity<TuningTooling>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_tuningtooling");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"TuningTooling_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Tooling).WithMany(p => p.TuningTooling)
                .HasForeignKey(d => d.ToolingId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tt_ref_tl");

            entity.HasOne(d => d.TuningOrder).WithMany(p => p.TuningTooling)
                .HasForeignKey(d => d.TuningOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tt_ref_to");
        });

        modelBuilder.Entity<UiColumn>(entity =>
        {
            entity.HasKey(e => e.UiColumnId).HasName("pk_uicolumn");

            entity.Property(e => e.UiColumnId).HasDefaultValueSql("\"nextval\"('\"UiColumn_UiColumnId_seq\"'::\"regclass\")");
            entity.Property(e => e.AlignMode).HasComment("1，Left、2，Center、3，Right，默认Right");
            entity.Property(e => e.ColumnDisplayName)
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

        modelBuilder.Entity<UnitProcedure>(entity =>
        {
            entity.HasKey(e => e.UnitProcedureId).HasName("pk_unitprocedure");

            entity.HasIndex(e => e.UnitProcedureId, "PK_UnitProcedure").IsUnique();

            entity.Property(e => e.UnitProcedureId).HasDefaultValueSql("\"nextval\"('\"UnitProcedure_UnitProcedureId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UnitProcedureName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.WorkUnit).WithMany(p => p.UnitProcedure)
                .HasForeignKey(d => d.WorkUnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_uprocd_ref_wu");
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

        modelBuilder.Entity<WorkCpltOrder>(entity =>
        {
            entity.HasKey(e => e.WorkCpltOrderId).HasName("pk_workcpltorder");

            entity.Property(e => e.WorkCpltOrderId).HasDefaultValueSql("\"nextval\"('\"WorkCpltOrder_WorkCpltOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.BadQty).HasPrecision(18, 6);
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Qty).HasPrecision(18, 6);

            entity.HasOne(d => d.Product).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wco_ref_inv");

            entity.HasOne(d => d.WorkCenter).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.WorkCenterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wco_ref_wc");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkCpltOrder)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wco_ref_wo");
        });

        modelBuilder.Entity<WorkCpltOrderTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workcpltordertransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkCpltOrderTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.WorkCpltOrder).WithMany(p => p.WorkCpltOrderTransRcd)
                .HasForeignKey(d => d.WorkCpltOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wcotr_ref_wco");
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

        modelBuilder.Entity<WorkGroupLabor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WORKGROUPLABOR");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkGroupLabor_Id_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Labor).WithMany(p => p.WorkGroupLabor)
                .HasForeignKey(d => d.LaborId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WGL_REF_EMP");

            entity.HasOne(d => d.WorkGroup).WithMany(p => p.WorkGroupLabor)
                .HasForeignKey(d => d.WorkGroupId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WGL_REF_WG");
        });

        modelBuilder.Entity<WorkInstruction>(entity =>
        {
            entity.HasKey(e => e.WiId).HasName("pk_workinstruction");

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

            entity.HasOne(d => d.Step).WithMany(p => p.WorkInstruction)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wi_ref_opstep");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.WorkOrderId).HasName("pk_workorder");

            entity.Property(e => e.WorkOrderId).HasDefaultValueSql("\"nextval\"('\"WorkOrder_WorkOrderId_seq\"'::\"regclass\")");
            entity.Property(e => e.EndDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.Qty)
                .HasPrecision(18, 6)
                .HasComment("计划数量");
            entity.Property(e => e.StartDateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.WorkOrderNo)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.MfgOrder).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.MfgOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_mo");

            entity.HasOne(d => d.Operation).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.OperationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_op");

            entity.HasOne(d => d.Product).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_inv");

            entity.HasOne(d => d.WorkOrderType).WithMany(p => p.WorkOrder)
                .HasForeignKey(d => d.WorkOrderTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wo_ref_wotype");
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

        modelBuilder.Entity<WorkOrderTransRcd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_workordertransrcd");

            entity.Property(e => e.Id).HasDefaultValueSql("\"nextval\"('\"WorkOrderTransRcd_Id_seq\"'::\"regclass\")");
            entity.Property(e => e.OpDateTime).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderTransRcd)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wotr_ref_wo");
        });

        modelBuilder.Entity<WorkOrderType>(entity =>
        {
            entity.HasKey(e => e.WorkOrderTypeId).HasName("pk_workordertype");

            entity.Property(e => e.WorkOrderTypeId).HasDefaultValueSql("\"nextval\"('\"WorkOrderType_WorkOrderTypeId_seq\"'::\"regclass\")");
            entity.Property(e => e.Memo)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.WorkOrderTypeCode)
                .IsRequired()
                .HasMaxLength(25);
            entity.Property(e => e.WorkOrderTypeName)
                .IsRequired()
                .HasMaxLength(50);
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
            entity.HasKey(e => e.WorkingCalendarId).HasName("pk_workingcalendar");

            entity.Property(e => e.WorkingCalendarId).HasDefaultValueSql("\"nextval\"('\"WorkingCalendar_WorkingCalendarId_seq\"'::\"regclass\")");
        });

        modelBuilder.Entity<WorkingCalendarDef>(entity =>
        {
            entity.HasKey(e => e.WorkingCalendarDefId).HasName("pk_workingcalendardef");

            entity.Property(e => e.WorkingCalendarDefId).HasDefaultValueSql("\"nextval\"('\"WorkingCalendarDef_WorkingCalendarDefId_seq\"'::\"regclass\")");

            entity.HasOne(d => d.Site).WithMany(p => p.WorkingCalendarDef)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_workingc_reference_site");

            entity.HasOne(d => d.WorkShift).WithMany(p => p.WorkingCalendarDef)
                .HasForeignKey(d => d.WorkShiftId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wkcaldef_ref_ws");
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
