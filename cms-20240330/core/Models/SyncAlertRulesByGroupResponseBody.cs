// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SyncAlertRulesByGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alert rules that are created or updated in the current synchronization.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<SyncAlertRulesByGroupResponseBodyData> Data { get; set; }
        public class SyncAlertRulesByGroupResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The unique identifier of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3b78c862-a4d9-4e68-9e05-1c6d8ef29837</para>
            /// </summary>
            [NameInMap("alertRuleId")]
            [Validation(Required=false)]
            public string AlertRuleId { get; set; }

            /// <summary>
            /// <para>The display name of the alert rule in the synchronization result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cpu-usage-high</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The enabling status of the alert rule after synchronization. A value of <c>true</c> indicates that the rule is enabled. A value of <c>false</c> indicates that the rule is disabled.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The name of the group to which the alert rule belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-cpu</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            /// <summary>
            /// <para>The severity level of the alert rule. For example, <c>WARNING</c> indicates a warning alert.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WARNING</para>
            /// </summary>
            [NameInMap("level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The status of the alert rule. The initial status of a newly created rule is <c>Ok</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ok</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>C9A183F2-8B73-4216-A6B3-5AD21F679B40</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
