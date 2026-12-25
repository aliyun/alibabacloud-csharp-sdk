// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ValidateResponseRuleRequest : TeaModel {
        /// <summary>
        /// <para>The sample input mode. You cannot use both modes at the same time.</para>
        /// <list type="bullet">
        /// <item><description><b>NORMALIZED</b>: Use the normalized samples in SamplesJson (default).</description></item>
        /// <item><description><b>SOURCE_IDS</b>: Read the current snapshot based on SourceType and SourceIdsJson to retrieve up to 100 samples.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMALIZED</para>
        /// </summary>
        [NameInMap("InputMode")]
        [Validation(Required=false)]
        public string InputMode { get; set; }

        /// <summary>
        /// <para>The language of the response message.</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese (default).</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region where the data management center is located.</para>
        /// <list type="bullet">
        /// <item><description><b>cn-hangzhou</b>: Assets in the Chinese mainland and Hong Kong (China).</description></item>
        /// <item><description><b>ap-southeast-1</b>: Assets outside the Chinese mainland.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The JSON array string of the action configuration. When you add an alert tag, the value of eventTag is a JSON string of the tag array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;actionType&quot;:&quot;addAlertTag&quot;,&quot;eventTag&quot;:&quot;[&quot;needs-review&quot;]&quot;}]</para>
        /// </summary>
        [NameInMap("ResponseActionConfig")]
        [Validation(Required=false)]
        public string ResponseActionConfig { get; set; }

        /// <summary>
        /// <para>The action type. Separate multiple values with commas. If no action type is specified, the simulation result is UNKNOWN.</para>
        /// <list type="bullet">
        /// <item><description><b>doPlaybook</b>: Run a playbook.</description></item>
        /// <item><description><b>changeEventStatus</b>: Change the event status.</description></item>
        /// <item><description><b>changeThreatLevel</b>: Change the event threat level.</description></item>
        /// <item><description><b>addEventTag</b>: Add an event tag.</description></item>
        /// <item><description><b>deleteEventTag</b>: Delete an event tag.</description></item>
        /// <item><description><b>alertWhitelist</b>: Add an alert to the whitelist.</description></item>
        /// <item><description><b>changeAlertStatus</b>: Change the alert status.</description></item>
        /// <item><description><b>addAlertTag</b>: Add an alert tag.</description></item>
        /// <item><description><b>deleteAlertTag</b>: Delete an alert tag.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>addAlertTag</para>
        /// </summary>
        [NameInMap("ResponseActionType")]
        [Validation(Required=false)]
        public string ResponseActionType { get; set; }

        /// <summary>
        /// <para>The JSON string of the matching condition. This parameter is required when you simulate a new rule. The maximum size is 64 KiB. The expression can contain up to 100 nodes. The depth of the root node is 0, and the maximum depth is 12.</para>
        /// <para>The logic parameter specifies how subconditions are combined.</para>
        /// <list type="bullet">
        /// <item><description><b>&amp;</b>: All conditions are met.</description></item>
        /// <item><description><b>|</b>: At least one condition is met.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;logic&quot;:&quot;&amp;&quot;,&quot;conditions&quot;:[{&quot;left&quot;:{&quot;value&quot;:&quot;alert_type&quot;},&quot;operator&quot;:&quot;equals&quot;,&quot;right&quot;:{&quot;value&quot;:&quot;malware&quot;}}]}</para>
        /// </summary>
        [NameInMap("ResponseExecutionCondition")]
        [Validation(Required=false)]
        public string ResponseExecutionCondition { get; set; }

        /// <summary>
        /// <para>The rule execution mode. In simulation, neither mode executes actions.</para>
        /// <list type="bullet">
        /// <item><description><b>EXECUTE</b>: Formal execution.</description></item>
        /// <item><description><b>WATCH</b>: Records only the evaluation results and does not execute actions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTE</para>
        /// </summary>
        [NameInMap("ResponseExecutionMode")]
        [Validation(Required=false)]
        public string ResponseExecutionMode { get; set; }

        /// <summary>
        /// <para>The ID of the saved rule. This parameter is not required when you simulate a new rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100001</para>
        /// </summary>
        [NameInMap("ResponseRuleId")]
        [Validation(Required=false)]
        public long? ResponseRuleId { get; set; }

        /// <summary>
        /// <para>The trigger type. This parameter is required when you simulate a new rule.</para>
        /// <list type="bullet">
        /// <item><description><b>alert</b>: Alert generated.</description></item>
        /// <item><description><b>event</b>: Event generated.</description></item>
        /// <item><description><b>event_update</b>: Event updated.</description></item>
        /// <item><description><b>event_modify</b>: Compatible value for event update.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>alert</para>
        /// </summary>
        [NameInMap("ResponseTriggerType")]
        [Validation(Required=false)]
        public string ResponseTriggerType { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the simulated samples.</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Returns the samples. The total size of the samples and source information does not exceed 50 KiB.</description></item>
        /// <item><description><b>false</b>: Does not return the samples (default).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReturnSamples")]
        [Validation(Required=false)]
        public bool? ReturnSamples { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts specified when an administrator views member data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type.</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Current Alibaba Cloud account.</description></item>
        /// <item><description><b>1</b>: All accounts in the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

        /// <summary>
        /// <para>The JSON array string of normalized samples. This parameter is required in NORMALIZED mode. The array must contain 1 to 100 objects, and the maximum size is 256 KiB. Samples must contain the fields referenced in the condition. For the event type, the data_type field must also be provided.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;alert_type&quot;:&quot;malware&quot;},{&quot;alert_type&quot;:&quot;other&quot;}]</para>
        /// </summary>
        [NameInMap("SamplesJson")]
        [Validation(Required=false)]
        public string SamplesJson { get; set; }

        /// <summary>
        /// <para>The JSON array string of source IDs. This parameter is required in SOURCE_IDS mode. The array must contain 1 to 20 IDs, and the maximum size is 4,096 bytes. Each ID must be 1 to 128 characters in length, start with a letter or a digit, and can contain letters, digits, underscores (_), periods (.), colons (:), and hyphens (-). If duplicate IDs exist, only the first occurrence is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;siem_0123456789abcdef0123456789abcdef&quot;]</para>
        /// </summary>
        [NameInMap("SourceIdsJson")]
        [Validation(Required=false)]
        public string SourceIdsJson { get; set; }

        /// <summary>
        /// <para>The source type. This parameter is required in SOURCE_IDS mode.</para>
        /// <list type="bullet">
        /// <item><description><b>alert</b>: Alert.</description></item>
        /// <item><description><b>incident</b>: Event.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>alert</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

    }

}
