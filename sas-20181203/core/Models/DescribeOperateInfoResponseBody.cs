// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeOperateInfoResponseBody : TeaModel {
        [NameInMap("DateArray")]
        [Validation(Required=false)]
        public List<string> DateArray { get; set; }

        [NameInMap("HealthCheckAaggregatValueArray")]
        [Validation(Required=false)]
        public List<string> HealthCheckAaggregatValueArray { get; set; }

        [NameInMap("HealthCheckDealedCount")]
        [Validation(Required=false)]
        public int? HealthCheckDealedCount { get; set; }

        [NameInMap("HealthCheckValueArray")]
        [Validation(Required=false)]
        public List<string> HealthCheckValueArray { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("SecurityEventDealedCount")]
        [Validation(Required=false)]
        public int? SecurityEventDealedCount { get; set; }

        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        [NameInMap("SuspEventAaggregatValueArray")]
        [Validation(Required=false)]
        public List<string> SuspEventAaggregatValueArray { get; set; }

        [NameInMap("SuspEventValueArray")]
        [Validation(Required=false)]
        public List<string> SuspEventValueArray { get; set; }

        [NameInMap("VulAaggregatValueArray")]
        [Validation(Required=false)]
        public List<string> VulAaggregatValueArray { get; set; }

        [NameInMap("VulValueArray")]
        [Validation(Required=false)]
        public List<string> VulValueArray { get; set; }

        [NameInMap("VulnerabilityDealedCount")]
        [Validation(Required=false)]
        public int? VulnerabilityDealedCount { get; set; }

    }

}
