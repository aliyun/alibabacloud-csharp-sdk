// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GymAction : TeaModel {
        /// <summary>
        /// <para>The action type name, such as smoke.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The reason for the action failure. This field is omitted when the action is not in a failed state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No trace found for the sample</para>
        /// </summary>
        [NameInMap("failureReason")]
        [Validation(Required=false)]
        public string FailureReason { get; set; }

        /// <summary>
        /// <para>The input parameters for the action. Sensitive information is filtered out. This field is optional and is omitted in ListGyms responses or when no parameters are provided.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;force&quot;:false}</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public Dictionary<string, object> Params { get; set; }

        /// <summary>
        /// <para>The extended results related to the action, such as verifiedAt and traceVerified for smoke. This field is omitted in ListGyms responses or when no results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;verifiedAt&quot;:&quot;2026-11-30T08:45:00Z&quot;,&quot;traceVerified&quot;:true}</para>
        /// </summary>
        [NameInMap("result")]
        [Validation(Required=false)]
        public Dictionary<string, object> Result { get; set; }

        /// <summary>
        /// <para>The action status. For example, for smoke, valid values are unverified, running, passed, or failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>passed</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The trigger ID of the latest action. This field is omitted during automatic runtime promotion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke-001</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

        /// <summary>
        /// <para>The last update time of the action status in ISO 8601 format. This field is omitted if the action has not been executed or has no timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T08:45:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
