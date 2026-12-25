// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateAlertRuleRequest : TeaModel {
        /// <summary>
        /// <para>The rule annotations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;owner&quot;:&quot;integration-test&quot;}</para>
        /// </summary>
        [NameInMap("annotations")]
        [Validation(Required=false)]
        public Dictionary<string, string> Annotations { get; set; }

        /// <summary>
        /// <para>The alert condition.</para>
        /// </summary>
        [NameInMap("condition")]
        [Validation(Required=false)]
        public AlertRuleCondition Condition { get; set; }

        /// <summary>
        /// <para>The display name of the rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CrashLooping exception in cluster pod</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The alert check interval, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public long? Interval { get; set; }

        /// <summary>
        /// <para>The labels.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;integration&quot;}</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public Dictionary<string, string> Labels { get; set; }

        /// <summary>
        /// <para>The alert level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INFO</para>
        /// </summary>
        [NameInMap("level")]
        [Validation(Required=false)]
        public string Level { get; set; }

        /// <summary>
        /// <para>The notification message content of the alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The number of zombie child processes for the process {{$tags.comm}} [Username: {{$tags.user}}, PID: {{$tags.pid}}] running on instance {{$tags.instanceId}} is greater than 128. Current value: {{ printf &quot;%.0f&quot; $value }}</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The query configuration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public AlertRuleQuery Query { get; set; }

        /// <summary>
        /// <para>The alert sending configuration. If you do not specify this parameter, only alert events are generated.</para>
        /// </summary>
        [NameInMap("send")]
        [Validation(Required=false)]
        public AlertRuleSend Send { get; set; }

        /// <summary>
        /// <para>The partition key of the alert rule. When specified, it is used together with <c>alertRuleId</c> to locate the rule to be updated. Use the existing partition key of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>it-pk-20260101T093000</para>
        /// </summary>
        [NameInMap("partitionKey")]
        [Validation(Required=false)]
        public string PartitionKey { get; set; }

    }

}
