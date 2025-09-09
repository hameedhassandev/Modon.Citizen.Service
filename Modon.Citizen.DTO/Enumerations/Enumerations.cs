using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.Enumerations
{
    public enum CitizenStatus
    {
        Draft = 1,
        Suspended = 2,
        Verified = 753240000,
    }

    public enum RequestPortalStatus
    {
        [Description("Draft")]
        Draft = 753240000,

        [Description("In Progress")]
        InProgress = 753240001,

        [Description("Action Required")]
        ActionRequired = 753240002,

        [Description("Done")]
        Done = 753240003,

        [Description("Resubmitted")]
        Resubmitted = 753240005,

        [Description("Rejected")]
        Rejected = 753240004,

    }

    public enum CrmStatus
    {
        Draft = 753240000,
        AdminApproval = 753240001,
        ManagerApproval = 753240002,
        Done = 753240003,
        Rejected = 753240004,
        SendBackToCitizen = 753240005,
        InformationCompleted = 753240006,

    }


    public enum RequestType
    {
        New = 753240000,
        Renew = 753240001,
    }


    public enum DocumentType
    {
        ID = 753240000,
        Passport = 753240001,
    }

    public enum RequestHeaderStatus
    {
        Draft = 1,
        Completed = 2,
        Cancelled = 753240000,
    }

    public enum DocumentHeaderStatus
    {
        Valid = 1,
        Expired = 2,
    }

    public enum RequestLogActionType
    {
        [Description("Submitted")]
        Submitted = 753240000,

        [Description("In Progress")]
        InProgress = 753240001,

        [Description("Action Required")]
        ActionRequired = 753240002,

        [Description("Done")]
        Done = 753240003,

        [Description("Rejected")]
        Rejected = 753240004,

        [Description("Admin Approval")]
        AdminApproval = 753240005,

        [Description("Manager Approval")]
        ManagerApproval = 753240006,

        [Description("Resubmitted by Citizen")]
        ResubmittedByCitizen = 753240007
    }

    public enum RequestLogVisibility
    {
        InternalCRM = 753240000,
        ExternalPortal = 753240001,
    }


    public enum LogType
    {
        Info = 753240000,
        Warning = 753240001,
        Error = 753240002,
        Audit = 753240003,
        Action = 753240004
    }

    public enum LogVisibility
    {
        InternalCRM = 753240000,
        ExternalPortal = 753240001
    }


}

