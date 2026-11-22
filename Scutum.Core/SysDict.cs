using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Xml.Linq;

namespace Scutum.Core
{
    #region 通用

    /// <summary>
    /// 值类型
    /// </summary>
    public enum ValueType
    {
        [Display(Name = "布尔值")]
        Boolean = 1210,
        [Display(Name = "整型")]
        Int = 1220,
        [Display(Name = "16位整型")]
        Int16 = 1221, // uint
        [Display(Name = "无符号整型")]
        UInt = 1222, // uint
        [Display(Name = "字")]
        Word = 1223, // ushort
        [Display(Name = "双字")]
        DWord = 1224, //uint
        [Display(Name = "单精度浮点数")]
        Float = 1230,
        [Display(Name = "双精度浮点数")]
        Double = 1231,
        [Display(Name = "字符型")]
        String = 1290
    }

    /// <summary>
    /// 值类型
    /// </summary>
    public enum RwType
    {
        [Display(Name = "只读")]
        RO = 1,
        [Display(Name = "读写")]
        RW = 2,
    }

    #endregion

    #region IIOT

    /// <summary>
    /// 服务运行状态
    /// </summary>
    public enum ServiceState
    {
        [Display(Name = "等待")]
        Waiting = 1010,
        [Display(Name = "启动")]
        Starting = 1020,
        [Display(Name = "运行")]
        Running = 1030,
        [Display(Name = "停止")]
        Stopped = 1040
    }

    /// <summary>
    /// 通道类型
    /// </summary>
    public enum ChannelType
    {
        [Display(Name = "网络")]
        Tcpip = 1020,
        [Display(Name = "串口")]
        Serial = 1010
    }

    /// <summary>
    /// 奇偶校验
    /// </summary>
    public enum Parity
    {
        [Display(Name = "None无")]
        None = 0,
        [Display(Name = "ODD奇")]
        ODD = 1,
        [Display(Name = "EVEN偶")]
        EVEN = 2
    }

    /// <summary>
    /// 扫描类型
    /// </summary>
    public enum ScanType
    {
        [Display(Name = "串行")]
        Serial = 1010,
        [Display(Name = "并行")]
        Parallel = 1020
    }

    /// <summary>
    /// 通信协议
    /// </summary>
    public enum CommPortocol
    {
        [Display(Name = "OpcUa")]
        OpcUa = 1010,
        [Display(Name = "Mqtt")]
        Mqtt = 1020,
        [Display(Name = "ModbusTcp")]
        ModbusTcp = 1030,
        [Display(Name = "ModbusRtu")]
        ModbusRtu = 1040
    }

    /// <summary>
    /// 加密方式
    /// </summary>
    public enum SecurityMode
    {
        [Display(Name = "None - None")]
        None = 1010,
        [Display(Name = "Basic128Rsa15 - Sign")]
        Basic128Rsa15Sign = 1020,
        [Display(Name = "Basic128Rsa15 - Sign & Encrypt")]
        Basic128Rsa15SignEncrypt = 1021,
        [Display(Name = "Basic256Sha256 - Sign")]
        Basic256Sha256Sign = 1030,
        [Display(Name = "Basic256Sha256 - Sign & Encrypt")]
        Basic256Sha256SignEncrypt = 1031,
        [Display(Name = "Basic256 - Sign")]
        Basic256Sign = 1040,
        [Display(Name = "Basic256 - Sign & Encrypt")]
        Basic256SignEncrypt = 1041
    }

    /// <summary>
    /// 认证方式
    /// </summary>
    public enum AuthMode
    {
        [Display(Name = "Anonymous")]
        Anonymous = 1010,
        [Display(Name = "Username/Password")]
        UsernamePassword = 1020
    }

    /// <summary>
    /// 点位类型
    /// </summary>
    public enum TagType
    {
        [Display(Name = "IO")]
        IO = 1100,
        [Display(Name = "系统")]
        System = 1110,
        [Display(Name = "用户")]
        User = 1120,
        [Display(Name = "计算")]
        Calculation = 1130
        //[Display(Name = "统计点")]
        //Aggregation = 1140,
    }

    /// <summary>
    /// 计算类型
    /// </summary>
    public enum CalcMethod
    {
        [Display(Name = "实时计算")]
        RealTime = 1010,
        [Display(Name = "连续计算")]
        Continues = 1020
    }

    /// <summary>
    /// 上传类型：OnChange变化上报、OnPeriod周期上报、OnTime定时上报
    /// </summary>
    public enum UploadMethod
    {
        [Display(Name = "变化上报")]
        OnChange = 0,
        [Display(Name = "周期上报")]
        OnPeriod = 1,
        [Display(Name = "定时上报")]
        OnTime = 2,
    }

    #endregion

    #region 单据类型、状态管理

    public enum OrderType
    {
        [Display(Name = "不关联")]
        None = 0,
        [Display(Name = "生产订单")]
        MfgOrder = 1010,
        [Display(Name = "完工单")]
        ProdCpltOrder = 1011,
        [Display(Name = "生产工单")]
        WorkOrder = 1020,
        //[Display(Name = "报工单")]
        //WorkCpltOrder = 1021,
        [Display(Name = "过程检")]
        InspOrder = 1040,
        [Display(Name = "最终检")]
        FinalInspOrder = 1048,
        [Display(Name = "设备点检单")]
        EqInspOrder = 1051,
        [Display(Name = "设备保养单")]
        EqMaintOrder = 1052,
        [Display(Name = "设备维修申请单")]
        EqRepairReq = 1053,
        [Display(Name = "设备维修单")]
        EqRepairOrder = 1054
    }

    public enum ProdCpltOrderStatus
    {
        [Display(Name = "创建")]
        Create = 100,
        [Display(Name = "审核")]
        Review = 200,
    }


    /// <summary>
    /// 记录状态
    /// </summary>
    public enum RcdStatus
    {
        /// <summary>
        /// 有效
        /// </summary>
        [Display(Name = "Active")]
        Active = 1,
        /// <summary>
        /// 无效
        /// </summary>
        [Display(Name = "Inactive")]
        Inactive = 0,
        /// <summary>
        /// 删除
        /// </summary>
        [Display(Name = "Deleted")]
        Deleted = -1,
    }

    /// <summary>
    /// 人员在职状态
    /// </summary>
    public enum EmpStatus
    {
        [Display(Name = "在职")]
        Active = 1,

        [Display(Name = "试用")]
        Probation = 2,

        [Display(Name = "离职")]
        Terminated = 3,
    }

    /// <summary>
    /// 人员合同类型
    /// </summary>
    public enum EmpContractType
    {
        [Display(Name = "正式")]
        Regular = 1,

        [Display(Name = "劳务派遣")]
        Dispatched = 2,

        [Display(Name = "实习生")]
        Intern = 3,

        [Display(Name = "外包")]
        Outsourced = 4,
    }

    /// <summary>
    /// MES 制造订单内部状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭
    /// </summary>
    public enum MfgOrderStatus
    {
        [Display(Name = "创建")]
        Created = 100,

        [Display(Name = "下达")]
        Scheduled = 200,

        [Display(Name = "进行")]
        InProcess = 210,

        [Display(Name = "完工")]
        Completed = 300,

        [Display(Name = "入库")]
        Stocked = 310,

        [Display(Name = "关闭")]
        Closed = 400
    }

    /// <summary>
    /// ERP 制造订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭
    /// </summary>
    public enum ErpOrderStatus
    {
        [Display(Name = "创建")]
        Created = 1,

        [Display(Name = "发行")]
        Released = 2,

        [Display(Name = "备料")]
        Prepared = 3,

        [Display(Name = "发料")]
        Issued = 4,

        [Display(Name = "进行")]
        InProcess = 5,

        [Display(Name = "完工")]
        Completed = 6,

        [Display(Name = "入库")]
        Stocked = 7,

        [Display(Name = "关闭")]
        Closed = 8
    }

    /// <summary>
    /// 工单操作类型（WorkOrderOpRcd.OpType），写入操作记录时同步更新 WorkOrderStatus：
    /// Start/Resume → InProcess，Suspend → Suspended，Close → Closed。
    /// </summary>
    public enum WorkOrderOpType
    {
        [Display(Name = "启动")]
        Start = 1,

        [Display(Name = "挂起")]
        Suspend = 2,

        [Display(Name = "恢复")]
        Resume = 3,

        [Display(Name = "完工")]
        Complete = 4,

        [Display(Name = "关闭")]
        Close = 5
    }

    public enum LineShiftRunStatus
    {
        [Display(Name = "未开班")]
        NotStarted = 0,

        [Display(Name = "进行中")]
        InProgress = 100,

        [Display(Name = "已结班")]
        Ended = 200
    }

    /// <summary>
    /// 注塑模具类型
    /// </summary>
    public enum InjectionMoldType
    {
        [Display(Name = "单制品模")]
        Simple = 100,

        [Display(Name = "家族模")]
        Family = 200,

        [Display(Name = "多色模")]
        MultiShot = 300,

        [Display(Name = "包胶模")]
        Overmolding = 400
    }

    public enum WorkOrderStatus
    {
        [Display(Name = "创建")]
        Created = 100,
        [Display(Name = "下达")]
        Scheduled = 200,
        [Display(Name = "进行")]
        InProcess = 210,
        [Display(Name = "挂起")]
        Suspended = 220,
        [Display(Name = "完工")]
        Completed = 300,
        [Display(Name = "关闭")]
        Closed = 400
    }

    /// <summary>
    /// 工单类型（原 WorkOrderType 表，现为枚举字段）
    /// </summary>
    public enum WorkOrderType
    {
        [Display(Name = "普通")]
        Common = 100,
        [Display(Name = "返工")]
        Rework = 200,
        [Display(Name = "外协")]
        Outsource = 300
    }

    /// <summary>
    /// 线边仓流水类型（叫料/收料/耗料/退料）
    /// </summary>
    public enum LineSideFlowType
    {
        [Display(Name = "叫料")]
        Requirement = 1,

        [Display(Name = "收料")]
        Recive = 2,

        [Display(Name = "耗料")]
        Consumption = 3,

        [Display(Name = "退料")]
        Return = 4,
    }

    /// <summary>
    /// 耗料方式（MaterialConsumption.ConsumptionMode）
    /// </summary>
    public enum ConsumptionMode
    {
        [Display(Name = "手动")]
        Manual = 1,

        [Display(Name = "倒冲")]
        Backflush = 2,

        [Display(Name = "IoT计数")]
        TimedIoT = 3,

        [Display(Name = "扫码扣料")]
        ScanRealtime = 4,
    }

    public enum BomStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    /// <summary>
    /// 作业规程状态（与 Bom/Routing 生命周期一致）
    /// </summary>
    public enum SopStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    public enum RoutingStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    #endregion

    #region 物理模型类型

    public enum PhysicalModelType
    {
        [Display(Name = "工厂")]
        Site = 1000,
        [Display(Name = "区域")]
        Area = 1001,
        [Display(Name = "生产中心")]
        WorkCenter = 1002,
        [Display(Name = "生产单元")]
        WorkUnit = 1003
    }

    public enum WorkCenterType
    {
        [Display(Name = "单单元")]
        Single = 1010,
        [Display(Name = "多单元")]
        Multiple = 1020
    }

    public enum StorageType
    {
        [Display(Name = "仓库")]
        Warehouse = 1,
        [Display(Name = "货架")]
        ToolRack = 2
    }

    #endregion

    #region 设备管理

    public enum EqFuncType
    {
        [Display(Name = "主机")]
        Host = 1000,
        [Display(Name = "辅机")]
        Auxiliary = 2000,
        [Display(Name = "其他")]
        Other = 3000
    }

    /// <summary>
    /// SEMI E10 六态模型（事实权威标准）
    /// Productive 正在加工物料；
    /// Standby 设备可用但未在加工（待机/就绪）；
    /// Engineering 工程控制中（测试、实验、非生产性活动）；
    /// Scheduled Downtime 计划停机（预防性维护 PM、校准等）；
    /// Unscheduled Downtime 非计划停机（故障维修等）；
    /// Non-Scheduled Time 外部事件导致不可用（全厂停电、设施停水等）
    /// </summary>
    public enum EqStatus
    {
        /// <summary>
        /// 待机/就绪：设备可用但未在加工
        /// </summary>
        [Display(ShortName = "Standby", Name = "空闲")]
        Standby = 3010,

        /// <summary>
        /// 正在加工物料
        /// </summary>
        [Display(ShortName = "Productive", Name = "生产")]
        Productive = 3020,

        /// <summary>
        /// 非计划停机：故障维修等
        /// </summary>
        [Display(ShortName = "Unscheduled Downtime", Name = "故障")]
        UnscheduledDowntime = 3030,

        /// <summary>
        /// 外部事件导致不可用：全厂停电、设施停水等
        /// </summary>
        [Display(ShortName = "Non-Scheduled Time", Name = "计划外停机")]
        NonScheduledTime = 3040,

        /// <summary>
        /// 工程控制中：测试、实验、非生产性活动
        /// </summary>
        [Display(ShortName = "Engineering", Name = "调试")]
        Engineering = 3050,

        /// <summary>
        /// 计划停机：预防性维护 PM、校准等
        /// </summary>
        [Display(ShortName = "Scheduled Downtime", Name = "计划内停机")]
        ScheduledDowntime = 3060
    }

    /// <summary>
    /// 设备规程状态（点检/保养）
    /// </summary>
    public enum EqSpecStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    /// <summary>
    /// 设备点检单状态
    /// </summary>
    public enum EqInspOrderStatus
    {
        [Display(Name = "创建待作业")]
        Created = 100,
        [Display(Name = "作业中")]
        InProcess = 200,
        [Display(Name = "提交待审核")]
        PendingReview = 300,
        [Display(Name = "已审核")]
        Reviewed = 400
    }

    /// <summary>
    /// 设备保养单状态
    /// </summary>
    public enum EqMaintOrderStatus
    {
        [Display(Name = "创建待作业")]
        Created = 100,
        [Display(Name = "作业中")]
        InProcess = 200,
        [Display(Name = "提交待审核")]
        PendingReview = 300,
        [Display(Name = "已审核")]
        Reviewed = 400
    }

    /// <summary>
    /// 设备维修申请状态
    /// </summary>
    public enum EqRepairReqStatus
    {
        [Display(Name = "待审核")]
        Created = 100,
        [Display(Name = "已审核")]
        Approved = 200,
        [Display(Name = "维修中")]
        Working = 210,
        [Display(Name = "待确认")]
        Confirm = 220,
        [Display(Name = "已结案")]
        Closed = 300
    }

    /// <summary>
    /// 设备维修单状态。
    /// 100 待审核，150 已审核，200 维修中，300 待确认，400 已完成。
    /// </summary>
    public enum EqRepairOrderStatus
    {
        [Display(Name = "待审核")]
        PendingAudit = 100,
        [Display(Name = "已审核")]
        Approved = 150,
        [Display(Name = "维修中")]
        InRepair = 200,
        [Display(Name = "待确认")]
        PendingConfirm = 300,
        [Display(Name = "已完成")]
        Completed = 400
    }

    /// <summary>
    /// 设备保养/点检周期类型
    /// </summary>
    public enum EqMaintCycleType
    {
        [Display(Name = "无")]
        None = 0,
        [Display(Name = "每日")]
        Daily = 1000,
        [Display(Name = "每周")]
        Weekly = 2000,
        [Display(Name = "每月")]
        Monthly = 3000,
        [Display(Name = "每季")]
        Quarterly = 3200,
        [Display(Name = "每年")]
        Yearly = 3400
        //[Display(Name = "按运行小时")]
        //RunHour = 4000
    }

    /// <summary>
    /// 设备维修优先级
    /// </summary>
    public enum EqRepairPriority
    {
        [Display(Name = "低")]
        Low = 1000,
        [Display(Name = "中")]
        Medium = 2000,
        [Display(Name = "高")]
        High = 3000,
        [Display(Name = "紧急")]
        Urgent = 4000
    }

    #endregion

    #region 工艺管理

    /// <summary>
    /// 误差类型
    /// </summary>
    public enum ToleranceCtlType
    {
        [Display(Name = "无")]
        None = 0,
        [Display(Name = "固定误差")]
        Fixed = 1000,
        [Display(Name = "等比误差")]
        Ratio = 2000
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public enum ProductType
    {
        [Display(Name = "副产品")]
        Byproduct = 1000,
        [Display(Name = "联产品")]
        Coproduct = 2000
    }

    /// <summary>
    /// 程式类型
    /// </summary>
    public enum ProcedureModelType
    {
        [Display(Name = "程式")]
        Procedure = 1010,
        [Display(Name = "单元程式")]
        UnitProcedure = 1020
    }

    public enum InOutType
    {
        [Display(Name = "In")]
        In = 1010,
        [Display(Name = "Out")]
        Out = 1020
    }

    /// <summary>
    /// 配方类型
    /// </summary>
    public enum RecipeModelType
    {
        [Display(Name = "配方")]
        RecipeProcedure = 1010,
        [Display(Name = "单元配方")]
        RecipeUnitProcedure = 1020
    }

    /// <summary>
    /// 工艺路线类型
    /// </summary>
    public enum RoutingType
    {
        [Display(Name = "标准工艺路线")]
        StandardRouting = 1010,
        [Display(Name = "详细工艺路线")]
        DetailedRouting = 1020
    }

    /// <summary>
    /// 工艺路线类型
    /// </summary>
    public enum RoutingScope
    {
        //[Display(Name = "试生产")]
        //PilotProduction = 1010,
        [Display(Name = "批量生产")]
        MassProduction = 1020
    }

    public enum WiType
    {
        //[Display(Name = "文本")]
        //Text = 1000,
        [Display(Name = "文件")]
        File = 2000,
        [Display(Name = "链接")]
        Link = 3000
    }

    #endregion

    #region 原料管理
    /// <summary>
    /// 记录状态
    /// </summary>
    public enum MaterialReciveStatus
    {
        [Display(Name = "未领料")]
        NoRecived = 0,
        [Display(Name = "部分领料")]
        PartRecived = 1,
        [Display(Name = "领料完成")]
        Recived = 2,
    }
    #endregion

    #region 质量管理

    /// <summary>
    /// 质检规程状态
    /// </summary>
    public enum SipStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500,
    }

    /// <summary>
    /// 质检单状态
    /// </summary>
    public enum InspOrderStatus
    {
        [Display(Name = "待检")]
        Wait = 0,
        [Display(Name = "检验中")]
        Create = 100,
        [Display(Name = "已判定")]
        Judge = 110,
        [Display(Name = "已审核")]
        Review = 200
    }

    public enum InspOrderResult
    {
        [Display(Name = "待检")]
        NotInspected = 0,
        [Display(Name = "合格")]
        Qualified = 1,
        [Display(Name = "不合格")]
        Unqualified = -1,
        [Display(Name = "批退")]
        Return = 2,
        [Display(Name = "返工")]
        Rework = 3,
    }

    /// <summary>
    /// 质检规程类型
    /// </summary>
    public enum SipType
    {
        //[Display(Name = "来料检")]
        //IQC = 1000,
        [Display(Name = "过程检(IPQC)")]
        IPQC = 2000,
        [Display(Name = "最终检(FQC)")]
        FQC = 3000,
        //[Display(Name = "出货检")]
        //OQC = 4000
    }

    ///// <summary>
    ///// 检测项类型
    ///// </summary>
    //public enum InspItemType
    //{
    //    [Display(Name = "尺寸")]
    //    Size = 1000,
    //    [Display(Name = "功能")]
    //    Function = 1100,
    //    [Display(Name = "性能")]
    //    Performance = 1200,
    //    [Display(Name = "外观")]
    //    Appearance = 1300,
    //    [Display(Name = "包装")]
    //    Package = 1400,
    //    [Display(Name = "组装")]
    //    Assembly = 1500,
    //    [Display(Name = "测试")]
    //    Test = 1600,
    //    [Display(Name = "其他")]
    //    Other = 9900
    //}

    /// <summary>
    /// 检测项值类型
    /// </summary>
    public enum InspValueType
    {
        [Display(Name = "布尔型")]
        Boolean = 1000,
        [Display(Name = "数值型")]
        Numeric = 2000,
        [Display(Name = "字符型")]
        String = 3000
    }

    /// <summary>
    /// 控制计划类型
    /// </summary>
    public enum ControlPlanType
    {
        [Display(Name = "样件阶段控制计划")]
        Prototype = 1000,
        [Display(Name = "试生产阶段控制计划")]
        PreLaunch = 2000,
        [Display(Name = "量产阶段控制计划")]
        Production = 3000
    }

    /// <summary>
    /// 控制计划状态
    /// </summary>
    public enum ControlPlanStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    /// <summary>
    /// 抽样方案状态
    /// </summary>
    public enum SamplingPlanStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    /// <summary>
    /// 控制计划阶段（IQC/IPQC/FQC/OQC，与 SipType 取值一致）
    /// </summary>
    public enum ControlPlanStage
    {
        [Display(Name = "来料检")]
        IQC = 1000,
        [Display(Name = "过程检")]
        IPQC = 2000,
        [Display(Name = "终检")]
        FQC = 3000,
        [Display(Name = "出货检")]
        OQC = 4000
    }

    /// <summary>
    /// 控制计划特性类型
    /// </summary>
    public enum CharacteristicType
    {
        [Display(Name = "产品特性")]
        Product = 1000,
        [Display(Name = "过程特性")]
        Process = 2000
    }

    /// <summary>
    /// 抽样类型
    /// </summary>
    public enum SamplingType
    {
        //[Display(Name = "无")]
        //None = 0,
        [Display(Name = "按批")]
        ByLot = 1,
        [Display(Name = "定时")]
        ByTime = 2,
        //[Display(Name = "AQL")]
        //Aql = 3
    }

    /// <summary>
    /// 检验等级（GB/T 2828.1：S-1～S-4 特殊水平；Ⅰ～Ⅲ 一般水平，默认 Ⅱ）
    /// </summary>
    public enum InspLevel
    {
        [Display(Name = "S-1")]
        S1 = 100,
        [Display(Name = "S-2")]
        S2 = 200,
        [Display(Name = "S-3")]
        S3 = 300,
        [Display(Name = "S-4")]
        S4 = 400,
        [Display(Name = "Ⅰ")]
        General1 = 1000,
        [Display(Name = "Ⅱ")]
        General2 = 2000,
        [Display(Name = "Ⅲ")]
        General3 = 3000
    }

    /// <summary>
    /// 缺陷严重度（用于 ControlPlanDefect）
    /// </summary>
    public enum DefectSeverity
    {
        [Display(Name = "致命缺陷")]
        Fatal = 1000,
        [Display(Name = "主要缺陷")]
        Major = 2000,
        [Display(Name = "次要缺陷")]
        Minor = 3000
    }

    /// <summary>
    /// 检验明细结果
    /// </summary>
    public enum InspItemResult
    {
        [Display(Name = "待检")]
        NotInspected = 0,
        [Display(Name = "合格")]
        Qualified = 1,
        [Display(Name = "不合格")]
        Unqualified = -1
    }

    /// <summary>
    /// 质检类型
    /// </summary>
    public enum InspType
    {
        [Display(Name = "首件检")]
        FirstArticleInspection = 1000,
        [Display(Name = "巡检")]
        PatrolInspection = 1100,
        //[Display(Name = "末件检")]
        //LastArticleInspection = 1200,
        [Display(Name = "全检")]
        FullInspection = 1300,
        [Display(Name = "抽样检")]
        SamplingInspection = 1400,
        //[Display(Name = "免检")]
        //ExemptionInspection = 1500
    }

    #endregion

    /// <summary>
    /// 日志级别
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 追踪
        /// </summary>
        [Display(Name = "追踪")]
        Trace = 0,
        /// <summary>
        /// 信息
        /// </summary>
        [Display(Name = "信息")]
        Info = 2,
        /// <summary>
        /// 异常
        /// </summary>
        [Display(Name = "异常")]
        Error = 4
    }

    /// <summary>
    /// 日志类型
    /// </summary>
    public enum LogType
    {
        /// <summary>
        /// 数采日志
        /// </summary>
        [Display(Name = "数采日志")]
        DataAcq = 1,
        /// <summary>
        /// 主日志
        /// </summary>
        [Display(Name = "主日志")]
        Main = 2,
        /// <summary>
        /// 系统日志
        /// </summary>
        [Display(Name = "系统日志")]
        System = 4
    }

    public enum AlarmType
    {
        [Display(Name = "仅一次")]
        OneTime = 1010,
        [Display(Name = "连续")]
        Continuous = 1020
    }

    public enum AlarmLevel
    {
        [Display(Name = "紧急")]
        P1 = 10,
        [Display(Name = "重要")]
        P2 = 20,
        [Display(Name = "一般")]
        P3 = 30,
        [Display(Name = "提示")]
        P4 = 40
    }

    public enum AlarmHandlerType
    {
        [Display(Name = "消息触发")]
        Msg = 1010,
        [Display(Name = "IO触发")]
        IO = 1020
    }

    public enum AlarmSourceType
    {
        [Display(Name = "参数")]
        Param = 1010,
        [Display(Name = "安灯")]
        Andon = 1020,
        [Display(Name = "KPI指标")]
        KPI = 1030
    }

    public enum ParamAlarmSource
    {
        [Display(Name = "设备")]
        Equipment = 1010,
        [Display(Name = "仪表")]
        Meter = 1020,
    }

    public enum AndonAlarmSource
    {
        [Display(Name = "设备")]
        Equipment = 1010
    }

    public enum OrderNoPeriod
    {
        [Display(Name = "年")]
        Year = 0,
        [Display(Name = "月")]
        Month = 1,
        [Display(Name = "日")]
        Day = 2,
        [Display(Name = "无")]
        None = 3
    }

    #region 工装管理

    /// <summary>
    /// 工装库存业务类型（ToolingStockRecord.ToolingStockBizType）
    /// </summary>
    public enum ToolingStockBizType
    {
        [Display(Name = "初始")]
        Initial = 0,

        [Display(Name = "入库")]
        Inbound = 1,

        [Display(Name = "出库")]
        Outbound = 2,
    }

    /// <summary>
    /// 工装上下模类型（ToolingSetupRecord.ToolingSetupType）
    /// </summary>
    public enum ToolingSetupType
    {
        [Display(Name = "上模")]
        Setup = 1,

        [Display(Name = "下模")]
        Teardown = 2,
    }

    #endregion

    public enum DataScopeType
    {
        [Display(Name = "工厂")]
        Site = 0,
        [Display(Name = "区域")]
        Area = 1,
        [Display(Name = "工作中心")]
        WorkCenter = 2,
    }

    public enum DataEntityType
    {
        [Display(Name = "生产")]
        OrderMgmt = 0,
        [Display(Name = "质量")]
        QualityMgmt = 1,
    }

    #region 绩效分析

    /// <summary>
    /// 指标类别：LABOR/MACHINE/INVENTORY/ENERGY
    /// </summary>
    public enum IndicatorType
    {
        [Display(Name = "人员")]
        Labor = 1000,
        [Display(Name = "设备")]
        Machine = 2000,
        [Display(Name = "产品")]
        Inventory = 3000,
        [Display(Name = "耗能")]
        Energy = 4000
    }

    /// <summary>
    /// 时间粒度：YEAR / MONTH / WEEK / DAY / WORKSHIFT
    /// </summary>
    public enum TimeGranularity
    {
        [Display(Name = "Year")]
        Year = 10,
        [Display(Name = "Month")]
        Month = 20,
        [Display(Name = "Week")]
        Week = 30,
        [Display(Name = "Day")]
        Day = 40,
        [Display(Name = "WorkShift")]
        WorkShift = 50
    }

    /// <summary>
    /// 空间粒度：SITE/AREA/WORKCENTER（Cube 上卷最细到 WorkCenter；WorkUnit 保留枚举兼容，不再写入）
    /// </summary>
    public enum SpaceGranularity
    {
        [Display(Name = "Site")]
        Site = 10,
        [Display(Name = "Area")]
        Area = 20,
        [Display(Name = "WorkCenter")]
        WorkCenter = 30,
        [Display(Name = "WorkUnit")]
        WorkUnit = 40
    }

    #endregion
}
