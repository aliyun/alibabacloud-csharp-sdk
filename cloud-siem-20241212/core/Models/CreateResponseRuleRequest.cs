// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class CreateResponseRuleRequest : TeaModel {
        /// <summary>
        /// <para>The language of the response message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese.</description></item>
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
        /// <para>The maximum number of entries to return in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token that specifies the position from which to start reading data. If this parameter is left empty, the reading starts from the beginning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAUqcj6VO4E3ECWIrFczs****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region where the data management center of Threat Analysis is deployed. Select the region based on the region where your assets are deployed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are deployed in the Chinese mainland and Hong Kong (China).</description></item>
        /// <item><description>ap-southeast-1: Assets are deployed outside China.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The action configuration of the automated response rule. For the changeOwner action, the owner is the numeric user ID of the RAM user. For the addEventTag and deleteEventTag actions, the eventTag is a JSON array string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;actionType&quot;:&quot;doPlaybook&quot;,&quot;playbookName&quot;:&quot;block waf IP&quot;,&quot;playbookUuid&quot;:&quot;system_aliyun_waf_whole_process_book&quot;,&quot;disposeParam&quot;:{&quot;period&quot;:&quot;7d&quot;}}]</para>
        /// </summary>
        [NameInMap("ResponseActionConfig")]
        [Validation(Required=false)]
        public string ResponseActionConfig { get; set; }

        /// <summary>
        /// <para>The action type of the automated response rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>doPlaybook: Executes a playbook.</description></item>
        /// <item><description>changeEventStatus: Updates the event status.</description></item>
        /// <item><description>changeThreatLevel: Updates the threat level of the event.</description></item>
        /// <item><description>addEventTag: Adds an event tag.</description></item>
        /// <item><description>deleteEventTag: Deletes an event tag.</description></item>
        /// <item><description>alertWhitelist: Adds an alert to the whitelist.</description></item>
        /// <item><description>changeOwner: Changes the owner of the event.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>doPlaybook</para>
        /// </summary>
        [NameInMap("ResponseActionType")]
        [Validation(Required=false)]
        public string ResponseActionType { get; set; }

        /// <summary>
        /// <para>The trigger condition configuration of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;left&quot;:{&quot;value&quot;:&quot;threat_level&quot;},&quot;operator&quot;:&quot;equals&quot;,&quot;right&quot;:{&quot;value&quot;:&quot;suspicious&quot;}}]</para>
        /// </summary>
        [NameInMap("ResponseExecutionCondition")]
        [Validation(Required=false)]
        public string ResponseExecutionCondition { get; set; }

        /// <summary>
        /// <para>The execution mode of the response rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>EXECUTE (default): Formal execution. After the rule is enabled, the configured actions are executed when the rule is matched.</description></item>
        /// <item><description>WATCH: Observation only. Matching results are recorded, but no actions are executed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WATCH</para>
        /// </summary>
        [NameInMap("ResponseExecutionMode")]
        [Validation(Required=false)]
        public string ResponseExecutionMode { get; set; }

        /// <summary>
        /// <para>The name of the automated response rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Send Notification When Generating Urgent Incident</para>
        /// </summary>
        [NameInMap("ResponseRuleName")]
        [Validation(Required=false)]
        public string ResponseRuleName { get; set; }

        /// <summary>
        /// <para>The execution priority of the automated response rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ResponseRulePriority")]
        [Validation(Required=false)]
        public string ResponseRulePriority { get; set; }

        /// <summary>
        /// <para>The remark of the response rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Automatic notification rule for high-risk alerts</para>
        /// </summary>
        [NameInMap("ResponseRuleRemark")]
        [Validation(Required=false)]
        public string ResponseRuleRemark { get; set; }

        /// <summary>
        /// <para>The trigger type of the automated response rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>event: An event occurs.</description></item>
        /// <item><description>event_update: An event is updated.</description></item>
        /// <item><description>alert: An alert is triggered.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>event</para>
        /// </summary>
        [NameInMap("ResponseTriggerType")]
        [Validation(Required=false)]
        public string ResponseTriggerType { get; set; }

        /// <summary>
        /// <para>The ID of the user whose perspective the administrator switches to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: The view of the current Alibaba Cloud account.</description></item>
        /// <item><description>1: The view of all accounts in the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

    }

}
