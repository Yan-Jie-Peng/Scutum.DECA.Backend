using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class AclDto
    {
        public int AclId { get; set; }

        public string VisitorType { get; set; }

        public int VisitorId { get; set; }

        public int AccessRightId { get; set; }
    }

    public partial class AclSystemFunctionDto
    {
        public int AclId { get; set; }

        public string VisitorType { get; set; }

        public int VisitorId { get; set; }

        public int AccessRightId { get; set; }

        public string SystemModuleCode { get; set; }

        public string SystemFunctionCode {  get; set; }

        public string SystemRightCode { get; set; }
    }

    public class VisitorDto
    {
        public int VisitorId { get; set; }

        public string VisitorName { get; set; }

        public string VisitorType { get; set; }
    }
}
