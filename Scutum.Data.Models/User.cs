using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 用户管理
/// </summary>
public partial class User
{
    public int UserId { get; set; }

    public string UserCode { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public string Telephone { get; set; }

    public string MobilePhone { get; set; }

    public string EMail { get; set; }

    public bool IsEnable { get; set; }

    public bool IsDelete { get; set; }

    public string Memo { get; set; }

    public int? DeptId { get; set; }

    public virtual ICollection<AlarmMsgToUser> AlarmMsgToUser { get; set; } = new List<AlarmMsgToUser>();

    public virtual ICollection<Answer> Answer { get; set; } = new List<Answer>();

    public virtual ICollection<Bom> BomDesignedByNavigation { get; set; } = new List<Bom>();

    public virtual ICollection<Bom> BomObsoletedByNavigation { get; set; } = new List<Bom>();

    public virtual ICollection<Bom> BomReleasedByNavigation { get; set; } = new List<Bom>();

    public virtual ICollection<Bom> BomReviewedByNavigation { get; set; } = new List<Bom>();

    public virtual ICollection<ControlPlan> ControlPlanDesignedByNavigation { get; set; } = new List<ControlPlan>();

    public virtual ICollection<ControlPlan> ControlPlanObsoletedByNavigation { get; set; } = new List<ControlPlan>();

    public virtual ICollection<ControlPlan> ControlPlanReleasedByNavigation { get; set; } = new List<ControlPlan>();

    public virtual ICollection<ControlPlan> ControlPlanReviewedByNavigation { get; set; } = new List<ControlPlan>();
    public virtual Department Dept { get; set; }
    public virtual ICollection<Employee> Employee { get; set; } = new List<Employee>();

    public virtual ICollection<EqInspOrder> EqInspOrderCreatedByNavigation { get; set; } = new List<EqInspOrder>();

    public virtual ICollection<EqInspOrder> EqInspOrderReviewedByNavigation { get; set; } = new List<EqInspOrder>();

    public virtual ICollection<EqInspOrder> EqInspOrderStartedByNavigation { get; set; } = new List<EqInspOrder>();

    public virtual ICollection<EqInspSpec> EqInspSpecDesignedByNavigation { get; set; } = new List<EqInspSpec>();

    public virtual ICollection<EqInspSpec> EqInspSpecObsoletedByNavigation { get; set; } = new List<EqInspSpec>();

    public virtual ICollection<EqInspSpec> EqInspSpecReleasedByNavigation { get; set; } = new List<EqInspSpec>();

    public virtual ICollection<EqInspSpec> EqInspSpecReviewedByNavigation { get; set; } = new List<EqInspSpec>();

    public virtual ICollection<EqMaintOrder> EqMaintOrderCreatedByNavigation { get; set; } = new List<EqMaintOrder>();

    public virtual ICollection<EqMaintOrder> EqMaintOrderReviewedByNavigation { get; set; } = new List<EqMaintOrder>();

    public virtual ICollection<EqMaintOrder> EqMaintOrderStartedByNavigation { get; set; } = new List<EqMaintOrder>();

    public virtual ICollection<EqMaintSpec> EqMaintSpecDesignedByNavigation { get; set; } = new List<EqMaintSpec>();

    public virtual ICollection<EqMaintSpec> EqMaintSpecObsoletedByNavigation { get; set; } = new List<EqMaintSpec>();

    public virtual ICollection<EqMaintSpec> EqMaintSpecReleasedByNavigation { get; set; } = new List<EqMaintSpec>();

    public virtual ICollection<EqMaintSpec> EqMaintSpecReviewedByNavigation { get; set; } = new List<EqMaintSpec>();

    public virtual ICollection<EqRepairOrder> EqRepairOrderApprovedByNavigation { get; set; } = new List<EqRepairOrder>();

    public virtual ICollection<EqRepairOrder> EqRepairOrderAssignToNavigation { get; set; } = new List<EqRepairOrder>();

    public virtual ICollection<EqRepairOrder> EqRepairOrderClosedByNavigation { get; set; } = new List<EqRepairOrder>();

    public virtual ICollection<EqRepairOrder> EqRepairOrderCreatedByNavigation { get; set; } = new List<EqRepairOrder>();

    public virtual ICollection<EqRepairReq> EqRepairReqApprovedByNavigation { get; set; } = new List<EqRepairReq>();

    public virtual ICollection<EqRepairReq> EqRepairReqCreatedByNavigation { get; set; } = new List<EqRepairReq>();

    public virtual ICollection<InspOrder> InspOrderCreatedByNavigation { get; set; } = new List<InspOrder>();

    public virtual ICollection<InspOrder> InspOrderGeneratedByNavigation { get; set; } = new List<InspOrder>();

    public virtual ICollection<InspOrder> InspOrderReviewedByNavigation { get; set; } = new List<InspOrder>();

    public virtual ICollection<InspOrder> InspOrderJudgedByNavigation { get; set; } = new List<InspOrder>();

    public virtual ICollection<LineEndRecord> LineEndRecord { get; set; } = new List<LineEndRecord>();

    public virtual ICollection<LineStartRecord> LineStartRecord { get; set; } = new List<LineStartRecord>();

    public virtual ICollection<MaterialConsumption> MaterialConsumption { get; set; } = new List<MaterialConsumption>();

    public virtual ICollection<MaterialRecive> MaterialRecive { get; set; } = new List<MaterialRecive>();

    public virtual ICollection<MaterialRequirement> MaterialRequirement { get; set; } = new List<MaterialRequirement>();

    public virtual ICollection<MaterialReturn> MaterialReturn { get; set; } = new List<MaterialReturn>();

    public virtual ICollection<MfgOrder> MfgOrderClosedByNavigation { get; set; } = new List<MfgOrder>();

    public virtual ICollection<MfgOrder> MfgOrderCreatedByNavigation { get; set; } = new List<MfgOrder>();

    public virtual ICollection<MfgOrder> MfgOrderReviewedByNavigation { get; set; } = new List<MfgOrder>();

    public virtual ICollection<PrintHistory> PrintHistory { get; set; } = new List<PrintHistory>();

    public virtual ICollection<Question> Question { get; set; } = new List<Question>();

    public virtual ICollection<QuestionAttention> QuestionAttention { get; set; } = new List<QuestionAttention>();

    public virtual ICollection<Routing> RoutingDesignedByNavigation { get; set; } = new List<Routing>();

    public virtual ICollection<Routing> RoutingObsoletedByNavigation { get; set; } = new List<Routing>();

    public virtual ICollection<Routing> RoutingReleasedByNavigation { get; set; } = new List<Routing>();

    public virtual ICollection<Routing> RoutingReviewedByNavigation { get; set; } = new List<Routing>();

    public virtual ICollection<SamplingPlan> SamplingPlanDesignedByNavigation { get; set; } = new List<SamplingPlan>();

    public virtual ICollection<SamplingPlan> SamplingPlanObsoletedByNavigation { get; set; } = new List<SamplingPlan>();

    public virtual ICollection<SamplingPlan> SamplingPlanReviewedByNavigation { get; set; } = new List<SamplingPlan>();

    public virtual ICollection<Sip> SipDesignedByNavigation { get; set; } = new List<Sip>();

    public virtual ICollection<Sip> SipObsoletedByNavigation { get; set; } = new List<Sip>();

    public virtual ICollection<Sip> SipReleasedByNavigation { get; set; } = new List<Sip>();

    public virtual ICollection<Sip> SipReviewedByNavigation { get; set; } = new List<Sip>();

    public virtual ICollection<Sop> SopDesignedByNavigation { get; set; } = new List<Sop>();

    public virtual ICollection<Sop> SopObsoletedByNavigation { get; set; } = new List<Sop>();

    public virtual ICollection<Sop> SopReleasedByNavigation { get; set; } = new List<Sop>();

    public virtual ICollection<Sop> SopReviewedByNavigation { get; set; } = new List<Sop>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecordBeginByNavigation { get; set; } = new List<ToolingSetupRecord>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecordEndByNavigation { get; set; } = new List<ToolingSetupRecord>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();

    public virtual ICollection<TuningOrder> TuningOrderCreatedByNavigation { get; set; } = new List<TuningOrder>();

    public virtual ICollection<TuningOrder> TuningOrderReviewedByNavigation { get; set; } = new List<TuningOrder>();

    public virtual ICollection<UiSetting> UiSetting { get; set; } = new List<UiSetting>();

    public virtual ICollection<UserRole> UserRole { get; set; } = new List<UserRole>();

    public virtual ICollection<WorkCenterDowntimeRcd> WorkCenterDowntimeRcdClosedByNavigation { get; set; } = new List<WorkCenterDowntimeRcd>();

    public virtual ICollection<WorkCenterDowntimeRcd> WorkCenterDowntimeRcdCreatedByNavigation { get; set; } = new List<WorkCenterDowntimeRcd>();

    public virtual ICollection<WorkOrder> WorkOrderClosedByNavigation { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrder> WorkOrderCreatedByNavigation { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrderOpRcd> WorkOrderOpRcd { get; set; } = new List<WorkOrderOpRcd>();

    public virtual ICollection<WorkOrder> WorkOrderReviewedByNavigation { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrderUserAsgmt> WorkOrderUserAsgmt { get; set; } = new List<WorkOrderUserAsgmt>();

    public virtual ICollection<WorkOrderNonFai> WorkOrderNonFai { get; set; } = new List<WorkOrderNonFai>();
}
