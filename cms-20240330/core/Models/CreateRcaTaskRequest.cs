// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateRcaTaskRequest : TeaModel {
        /// <summary>
        /// <para>alertRuleId</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("alertRuleId")]
        [Validation(Required=false)]
        public string AlertRuleId { get; set; }

        /// <summary>
        /// <para>The name of the digital employee corresponding to <c>threadId</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apsara-ops</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>incidentUuid</para>
        /// 
        /// <b>Example:</b>
        /// <para>incident-xxx</para>
        /// </summary>
        [NameInMap("incidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>The region ID of the root cause analysis task. When initiating analysis by alert, the operation queries alert rules in this region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("rcaRegionId")]
        [Validation(Required=false)]
        public string RcaRegionId { get; set; }

        /// <summary>
        /// <para>The ID of the digital employee conversation. Initiate a digital employee conversation first, and then pass the obtained conversation ID to this operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-k8m3p2-6r0sq4bv1dz9c</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

        /// <summary>
        /// <para>transId</para>
        /// 
        /// <b>Example:</b>
        /// <para>trans-xxx</para>
        /// </summary>
        [NameInMap("transId")]
        [Validation(Required=false)]
        public string TransId { get; set; }

        /// <summary>
        /// <para>The name of the CloudMonitor workspace where the event or alert rule resides.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-rca-demo</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
