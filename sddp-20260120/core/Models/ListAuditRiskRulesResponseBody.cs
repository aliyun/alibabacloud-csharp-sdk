// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class ListAuditRiskRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number of the returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The list of audit risk rule records on the current page.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<ListAuditRiskRulesResponseBodyItems> Items { get; set; }
        public class ListAuditRiskRulesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The number of unhandled alerts in the risk record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AlarmCount")]
            [Validation(Required=false)]
            public long? AlarmCount { get; set; }

            /// <summary>
            /// <para>The source of the alert. Valid values: <c>DSC</c> (audit alerts) and <c>DSC_SLOW_SQL</c> (slow query logs).</para>
            /// 
            /// <b>Example:</b>
            /// <para>DSC</para>
            /// </summary>
            [NameInMap("AlarmSource")]
            [Validation(Required=false)]
            public string AlarmSource { get; set; }

            /// <summary>
            /// <para>The alert frequency calculated over a 24-hour period, expressed as the number of alerts per day, such as <c>1 alert/day</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1 alert/day</para>
            /// </summary>
            [NameInMap("AlertFrequency")]
            [Validation(Required=false)]
            public string AlertFrequency { get; set; }

            /// <summary>
            /// <para>The number of client IP addresses involved in unhandled alerts. The IP addresses are deduplicated by client IP address (<c>ClientIp</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ClientIpCount")]
            [Validation(Required=false)]
            public long? ClientIpCount { get; set; }

            /// <summary>
            /// <para>The time when the first alert was triggered for the risk record. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1792482468000</para>
            /// </summary>
            [NameInMap("FirstAlarmTime")]
            [Validation(Required=false)]
            public long? FirstAlarmTime { get; set; }

            /// <summary>
            /// <para>The time when the risk handling status was marked. The value is a UNIX timestamp in milliseconds. If the risk is unhandled, <c>0</c> is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794382155179</para>
            /// </summary>
            [NameInMap("HandleMarkTime")]
            [Validation(Required=false)]
            public long? HandleMarkTime { get; set; }

            /// <summary>
            /// <para>The risk handling status. Valid values: <c>UNPROCESSED</c> (unhandled), <c>PROCESSING</c> (processing), <c>PROCESSED</c> (handled), <c>PART_PROCESSED</c> (partially handled), and <c>FAIL_PROCESSED</c> (handling failed).</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROCESSED</para>
            /// </summary>
            [NameInMap("HandleStatus")]
            [Validation(Required=false)]
            public string HandleStatus { get; set; }

            /// <summary>
            /// <para>The number of asset instances involved in unhandled alerts. The instances are deduplicated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("InstanceCount")]
            [Validation(Required=false)]
            public long? InstanceCount { get; set; }

            /// <summary>
            /// <para>The time when the last alert was triggered for the risk record. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794363206000</para>
            /// </summary>
            [NameInMap("LastAlarmTime")]
            [Validation(Required=false)]
            public long? LastAlarmTime { get; set; }

            /// <summary>
            /// <para>The IDs of the sensitive data detection models associated with the rule. Multiple IDs are separated by commas (<c>,</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2535,2591</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The names of the sensitive data detection models associated with the rule. Multiple names are separated by commas (<c>,</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Mobile phone number (Chinese mainland), ID card number (Chinese mainland)</para>
            /// </summary>
            [NameInMap("ModelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The code of the cloud service associated with the risk record. Valid values: <c>ODPS</c>, <c>OSS</c>, <c>ADS</c>, <c>OTS</c>, <c>RDS</c>, <c>SelfDB</c>, <c>DRDS</c>, <c>POLARDB</c>, <c>GPDB</c>, <c>OB</c>, <c>MongoDB</c>, <c>PPAS</c>, <c>DataHub</c>, <c>CDP</c>, <c>DbAudit</c>, <c>DataWorks</c>, <c>Redis</c>, <c>Dataphin</c>, <c>PolarDBX2</c>, <c>SLS</c>, <c>CPFS</c>, <c>Lindorm</c>, <c>AiAgent</c>, and <c>NAS</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ODPS</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The ID of the risk handling record. This parameter is empty if the risk is unhandled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10092</para>
            /// </summary>
            [NameInMap("RiskHandleId")]
            [Validation(Required=false)]
            public long? RiskHandleId { get; set; }

            /// <summary>
            /// <para>The ID of the risk record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000123456</para>
            /// </summary>
            [NameInMap("RiskId")]
            [Validation(Required=false)]
            public long? RiskId { get; set; }

            /// <summary>
            /// <para>The ID of the category to which the rule belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RuleCategoryId")]
            [Validation(Required=false)]
            public long? RuleCategoryId { get; set; }

            /// <summary>
            /// <para>The name of the category to which the rule belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SQL injection bypass attempt</para>
            /// </summary>
            [NameInMap("RuleCategoryName")]
            [Validation(Required=false)]
            public string RuleCategoryName { get; set; }

            /// <summary>
            /// <para>The ID of the audit risk rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("RuleId")]
            [Validation(Required=false)]
            public long? RuleId { get; set; }

            /// <summary>
            /// <para>The name of the audit risk rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Abnormal database operation audit</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>Specifies whether AI-based analysis is supported. Valid values: <c>true</c> (supported) and <c>false</c> (not supported).</para>
            /// </summary>
            [NameInMap("SupportAi")]
            [Validation(Required=false)]
            public bool? SupportAi { get; set; }

            /// <summary>
            /// <para>The total number of historical alerts for the risk record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("TotalAlarmCount")]
            [Validation(Required=false)]
            public long? TotalAlarmCount { get; set; }

            /// <summary>
            /// <para>The total number of client IP addresses involved in historical alerts. The IP addresses are deduplicated by client IP address (<c>ClientIp</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("TotalClientIpCount")]
            [Validation(Required=false)]
            public long? TotalClientIpCount { get; set; }

            /// <summary>
            /// <para>The total number of asset instances involved in historical alerts. The instances are deduplicated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TotalInstanceCount")]
            [Validation(Required=false)]
            public long? TotalInstanceCount { get; set; }

            /// <summary>
            /// <para>The total number of accounts involved in historical alerts. The accounts are deduplicated by username (<c>userName</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalUserNameCount")]
            [Validation(Required=false)]
            public long? TotalUserNameCount { get; set; }

            /// <summary>
            /// <para>The number of accounts involved in unhandled alerts. The accounts are deduplicated by username (<c>userName</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("UserNameCount")]
            [Validation(Required=false)]
            public long? UserNameCount { get; set; }

            /// <summary>
            /// <para>The code of the risk level. Valid values: <c>1</c> (low risk), <c>2</c> (medium risk), and <c>3</c> (high risk).</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("WarnLevel")]
            [Validation(Required=false)]
            public int? WarnLevel { get; set; }

            /// <summary>
            /// <para>The name of the risk level. Valid values: <c>Low risk</c>, <c>Medium risk</c>, and <c>High risk</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>High risk</para>
            /// </summary>
            [NameInMap("WarnLevelName")]
            [Validation(Required=false)]
            public string WarnLevelName { get; set; }

        }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B0A9109F-3413-4C7C-8E56-16C3EF8159A2</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of rule records that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>65</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
