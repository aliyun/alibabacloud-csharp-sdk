// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20220616.Models
{
    public class PostCustomizeRuleRequest : TeaModel {
        /// <summary>
        /// <para>The type of the threat.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WEBSHELL</para>
        /// </summary>
        [NameInMap("AlertType")]
        [Validation(Required=false)]
        public string AlertType { get; set; }

        /// <summary>
        /// <para>The Medusa code for the threat type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>${siem_rule_type_process_abnormal_command}</para>
        /// </summary>
        [NameInMap("AlertTypeMds")]
        [Validation(Required=false)]
        public string AlertTypeMds { get; set; }

        /// <summary>
        /// <para>The MITRE ATT&amp;CK attack techniques associated with the custom rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>T1595.002 Vulnerability Scanning</para>
        /// </summary>
        [NameInMap("AttCk")]
        [Validation(Required=false)]
        public string AttCk { get; set; }

        /// <summary>
        /// <para>The extended information for event generation. This field has a value only when EventTransferType is set to allToSingle. It specifies the cycle length and cycle unit of the alert aggregation window.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;time&quot;:&quot;1&quot;,&quot;unit&quot;:&quot;MINUTE&quot;}</para>
        /// </summary>
        [NameInMap("EventTransferExt")]
        [Validation(Required=false)]
        public string EventTransferExt { get; set; }

        /// <summary>
        /// <para>Specifies whether to convert alerts into events. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Do not convert.</description></item>
        /// <item><description>1: Convert.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EventTransferSwitch")]
        [Validation(Required=false)]
        public int? EventTransferSwitch { get; set; }

        /// <summary>
        /// <para>The method used to generate events. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>default: Default built-in method.</description></item>
        /// <item><description>singleToSingle: Generate one event for each alert.</description></item>
        /// <item><description>allToSingle: Generate one event for all alerts within a cycle.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>allToSingle</para>
        /// </summary>
        [NameInMap("EventTransferType")]
        [Validation(Required=false)]
        public string EventTransferType { get; set; }

        /// <summary>
        /// <para>The ID of the custom rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The log source corresponding to the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_siem_aegis_sas_alert</para>
        /// </summary>
        [NameInMap("LogSource")]
        [Validation(Required=false)]
        public string LogSource { get; set; }

        /// <summary>
        /// <para>The Medusa code for the log source corresponding to the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>${sas.cloudsiem.prod.cloud_siem_aegis_sas_alert}</para>
        /// </summary>
        [NameInMap("LogSourceMds")]
        [Validation(Required=false)]
        public string LogSourceMds { get; set; }

        /// <summary>
        /// <para>The log type corresponding to the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALERT_ACTIVITY</para>
        /// </summary>
        [NameInMap("LogType")]
        [Validation(Required=false)]
        public string LogType { get; set; }

        /// <summary>
        /// <para>The Medusa code for the log type corresponding to the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>${security_event_config.event_name.webshellName_clientav}</para>
        /// </summary>
        [NameInMap("LogTypeMds")]
        [Validation(Required=false)]
        public string LogTypeMds { get; set; }

        /// <summary>
        /// <para>The length of the rule window.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;time&quot;:&quot;1&quot;,&quot;unit&quot;:&quot;HOUR&quot;}</para>
        /// </summary>
        [NameInMap("QueryCycle")]
        [Validation(Required=false)]
        public string QueryCycle { get; set; }

        /// <summary>
        /// <para>The region of the data management center for Threat Analysis. You must select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland and Hong Kong (China).</description></item>
        /// <item><description>ap-southeast-1: Assets are located outside China.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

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
        /// <item><description>0: Current Alibaba Cloud account view.</description></item>
        /// <item><description>1: View of all accounts under the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

        /// <summary>
        /// <para>The JSON string of the query conditions for the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[[{&quot;not&quot;:false,&quot;left&quot;:&quot;alert_name&quot;,&quot;operator&quot;:&quot;=&quot;,&quot;right&quot;:&quot;WEBSHELL&quot;}]]</para>
        /// </summary>
        [NameInMap("RuleCondition")]
        [Validation(Required=false)]
        public string RuleCondition { get; set; }

        /// <summary>
        /// <para>The description of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>this rule is for waf scan</para>
        /// </summary>
        [NameInMap("RuleDesc")]
        [Validation(Required=false)]
        public string RuleDesc { get; set; }

        /// <summary>
        /// <para>The log aggregation fields in JSON array format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;asset_id&quot;]</para>
        /// </summary>
        [NameInMap("RuleGroup")]
        [Validation(Required=false)]
        public string RuleGroup { get; set; }

        /// <summary>
        /// <para>The name of the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_scan</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The JSON string of the threshold configuration for the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;aggregateFunction&quot;:&quot;count&quot;,&quot;aggregateFunctionName&quot;:&quot;count&quot;,&quot;field&quot;:&quot;activity_name&quot;,&quot;operator&quot;:&quot;&lt;=&quot;,&quot;value&quot;:1}</para>
        /// </summary>
        [NameInMap("RuleThreshold")]
        [Validation(Required=false)]
        public string RuleThreshold { get; set; }

        /// <summary>
        /// <para>The threat level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>serious: High-risk.</description></item>
        /// <item><description>suspicious: Medium-risk.</description></item>
        /// <item><description>remind: Low-risk.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>remind</para>
        /// </summary>
        [NameInMap("ThreatLevel")]
        [Validation(Required=false)]
        public string ThreatLevel { get; set; }

    }

}
