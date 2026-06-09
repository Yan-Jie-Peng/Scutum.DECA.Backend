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
        [Display(Name = "生产订单")]
        MfgOrder = 1010,
        [Display(Name = "生产工单")]
        WorkOrder = 1020,
        [Display(Name = "完工单")]
        WorkCpltOrder = 1030,
        [Display(Name = "质检单")]
        QcOrder = 1040
    }

    public enum OrderStatus
    {
        [Display(Name = "创建")]
        Created = 100,
        [Display(Name = "审核")]
        Checked = 200,
        [Display(Name = "执行")]
        Execution = 210,
        [Display(Name = "暂停")]
        Suspended = 220,
        [Display(Name = "停止")]
        Stop = 230,
        [Display(Name = "完成")]
        Completed = 300,
        [Display(Name = "关闭")]
        Closed = 400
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

    public enum ApsFactor
    {
        [Display(Name = "交期达成", Description = "优先满足交期要求")]
        OrderDelivery = 100,

        [Display(Name = "订单优先级", Description = "高优先级订单先生产")]
        OrderPriority = 200,

        [Display(Name = "工时均衡", Description = "每日工时接近于平均值")]
        WorkloadBalance = 300,

        [Display(Name = "设备利用率", Description = "尽量提高设备负荷，可提前交期完工")]
        EqipmentUtilization = 400,

        [Display(Name = "在制品", Description = "降低在制品数量，减少工序件的等待时间")]
        Wip = 500
    }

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
        [Display(Name = "关闭")]
        Closed = 400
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
        [Display(Name = "验证")]
        Validation = 400,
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
        [Display(Name = "验证")]
        Validation = 400,
        [Display(Name = "废止")]
        Obsolete = 500
    }

    public enum RecipeStatus
    {
        [Display(Name = "设计")]
        Design = 100,
        [Display(Name = "审核")]
        Review = 200,
        [Display(Name = "发布")]
        Release = 300,
        [Display(Name = "验证")]
        Validation = 400,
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
        [Display(Name = "验证")]
        Validation = 400,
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

    public enum EquipmentStatus
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Display(Name = "Idling")]
        Idling = 3010,
        /// <summary>
        /// 运行
        /// </summary>
        [Display(Name = "Running")]
        Running = 3020,
        /// <summary>
        /// 故障
        /// </summary>
        [Display(Name = "Failed")]
        Failed = 3030,
        /// <summary>
        /// 脱机
        /// </summary>
        [Display(Name = "Offline")]
        Offline = 3040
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
        [Display(Name = "建立")]
        Created = 100,
        [Display(Name = "执行中")]
        InProcess = 200,
        [Display(Name = "已完成")]
        Completed = 300,
        [Display(Name = "已关闭")]
        Closed = 400
    }

    /// <summary>
    /// 设备保养单状态
    /// </summary>
    public enum EqMaintOrderStatus
    {
        [Display(Name = "建立")]
        Created = 100,
        [Display(Name = "执行中")]
        InProcess = 200,
        [Display(Name = "已完成")]
        Completed = 300,
        [Display(Name = "已关闭")]
        Closed = 400
    }

    /// <summary>
    /// 设备维修申请状态
    /// </summary>
    public enum EqRepairReqStatus
    {
        [Display(Name = "建立")]
        Created = 100,
        [Display(Name = "已审核")]
        Approved = 200,
        [Display(Name = "已关闭")]
        Closed = 300
    }

    /// <summary>
    /// 设备维修单状态
    /// </summary>
    public enum EqRepairOrderStatus
    {
        [Display(Name = "建立")]
        Created = 100,
        [Display(Name = "维修中")]
        InRepair = 200,
        [Display(Name = "已完成")]
        Completed = 300,
        [Display(Name = "已关闭")]
        Closed = 400
    }

    /// <summary>
    /// 设备保养/点检周期类型
    /// </summary>
    public enum EqMaintCycleType
    {
        [Display(Name = "按天")]
        Daily = 1000,
        [Display(Name = "按周")]
        Weekly = 2000,
        [Display(Name = "按月")]
        Monthly = 3000,
        [Display(Name = "按运行小时")]
        RunHour = 4000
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
        [Display(Name = "试生产")]
        PilotProduction = 1010,
        [Display(Name = "批量生产")]
        MassProduction​ = 1020
    }

    public enum WiType
    {
        [Display(Name = "文本")]
        Text = 1000,
        [Display(Name = "文件")]
        File = 2000,
        [Display(Name = "链接")]
        Link = 3000
    }

    #endregion

    #region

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
    /// 质检规程类型
    /// </summary>
    public enum SipType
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
    /// 检测项类型
    /// </summary>
    public enum InspItemType
    {
        [Display(Name = "尺寸")]
        Size = 1000,
        [Display(Name = "功能")]
        Function = 1100,
        [Display(Name = "性能")]
        Performance = 1200,
        [Display(Name = "外观")]
        Appearance = 1300,
        [Display(Name = "包装")]
        Package = 1400,
        [Display(Name = "其他")]
        Other = 9900
    }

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
        [Display(Name = "无")]
        None = 0,
        [Display(Name = "按批")]
        ByLot = 1,
        [Display(Name = "定时")]
        ByTime = 2,
        [Display(Name = "AQL")]
        Aql = 3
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
    public enum InspResult
    {
        [Display(Name = "未检")]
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
        [Display(Name = "末件检")]
        LastArticleInspection = 1200,
        [Display(Name = "全检")]
        FullInspection = 1300,
        [Display(Name = "抽样检")]
        SamplingInspection = 1400,
        [Display(Name = "免检")]
        ExemptionInspection = 1500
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
        /// 设备日志
        /// </summary>
        [Display(Name = "设备日志")]
        Device = 3,
        /// <summary>
        /// 系统日志
        /// </summary>
        [Display(Name = "系统日志")]
        System = 4
    }

    public enum SystemFunctionPermission
    {
        None = 0x0000,
        View = 0x0001,
        Edit = 0x0010,
        Audit = 0x0100
    }

    public enum CompareMethod
    {
        [Display(Name = "等于")]
        Equals = 1010,
        [Display(Name = "不等于")]
        DoesNotEqual = 1020,
        [Display(Name = "大于")]
        IsGreaterThan = 1030,
        [Display(Name = "大于等于")]
        IsGreaterThanOrEqaulTo = 1040,
        [Display(Name = "小于")]
        IsLessThan = 1050,
        [Display(Name = "小于等于")]
        IsLessThanOrEqaulTo = 1060,
    }

    public enum TriggerType
    {
        [Display(Name = "时间限制")]
        TimeLimit = 1010,
        [Display(Name = "次数限制")]
        CountLimit = 1020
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

    public enum DashboardType
    {
        /// <summary>
        /// 总览或驾驶舱
        /// </summary>
        Overview = 9210,
        /// <summary>
        /// 设备看板
        /// </summary>
        EquipmentDashboard = 9220,
        /// <summary>
        /// 生产看板
        /// </summary>
        ManufacturingDashboard = 9230,
        /// <summary>
        /// 安灯看板
        /// </summary>
        AndonDashboard = 9240,
        /// <summary>
        /// 人员看板
        /// </summary>
        StaffDashboard = 9250,
        /// <summary>
        /// 模具看板
        /// </summary>
        MoldDashboard = 9260,
        /// <summary>
        /// 质量看板
        /// </summary>
        QualityDashboard = 9270,
        /// <summary>
        /// 能源看板
        /// </summary>
        EnergyDashboard = 9280
    }

    public enum SamplingMethod
    {
        [Display(Name = "Min")]
        Min = 1410,
        [Display(Name = "Max")]
        Max = 1420,
        [Display(Name = "Avg")]
        Avg = 1430,
        [Display(Name = "First")]
        First = 1440,
        [Display(Name = "Last")]
        Last = 1450,
        [Display(Name = "Difference")]
        Diff = 1460,
        [Display(Name = "DiffExcNeg")]
        DiffExcNeg = 1461,
        [Display(Name = "Sum")]
        Sum = 1470,
        [Display(Name = "Count")]
        Count = 1480,
        [Display(Name = "Spread")]
        Spread = 1490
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
}
