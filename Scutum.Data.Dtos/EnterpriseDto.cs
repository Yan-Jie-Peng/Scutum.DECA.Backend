using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class EnterpriseDto
    {
        public int EnterpriseId { get; set; }

        public string EnterpriseCode { get; set; }

        public string EnterpriseName { get; set; }

        public string EnterpriseShortName { get; set; }

        public string EnterpriseLogo { get; set; }

        public string EnterpriseSlogan { get; set; }

        public string Memo { get; set; }
    }
}
