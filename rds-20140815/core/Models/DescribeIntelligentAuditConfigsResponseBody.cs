// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeIntelligentAuditConfigsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of instances for which SQL analysis is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EnabledCount")]
        [Validation(Required=false)]
        public int? EnabledCount { get; set; }

        /// <summary>
        /// <para>The number of instances that failed to be queried or configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("FailedCount")]
        [Validation(Required=false)]
        public int? FailedCount { get; set; }

        /// <summary>
        /// <para>The list of SQL analysis configurations for instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;AuditEnabled&quot;:false,&quot;AuditRetentionDays&quot;:7,&quot;AuditStatus&quot;:&quot;ACTIVE&quot;,&quot;ConfigUpdatedAt&quot;:1796083200000,&quot;DBInstanceName&quot;:&quot;rm-example&quot;,&quot;DeliveryMode&quot;:&quot;delivery-mode-from-response&quot;,&quot;Engine&quot;:&quot;mysql&quot;,&quot;ErrorCode&quot;:&quot;example&quot;,&quot;ErrorMessage&quot;:&quot;example&quot;,&quot;KeepOldAudit&quot;:false,&quot;LastTaskId&quot;:1,&quot;PendingReason&quot;:&quot;example&quot;,&quot;RegionId&quot;:&quot;cn-beijing&quot;,&quot;RetentionCleanupEnabled&quot;:false}]</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeIntelligentAuditConfigsResponseBodyItems> Items { get; set; }
        public class DescribeIntelligentAuditConfigsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The SQL analysis switch flag. This field is read separately from AuditStatus. Do not infer that SQL analysis is enabled based solely on a successful request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("AuditEnabled")]
            [Validation(Required=false)]
            public bool? AuditEnabled { get; set; }

            /// <summary>
            /// <para>The retention period of SQL analysis details for the instance, in days. Valid values: 7, 30, 90, 180, and 365. If this parameter is omitted, the existing configuration is retained. The default value for the first configuration is 7.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("AuditRetentionDays")]
            [Validation(Required=false)]
            public int? AuditRetentionDays { get; set; }

            /// <summary>
            /// <para>The current status of SQL analysis. Valid values: DISABLED, PENDING, ACTIVE, FAILED, UNKNOWN, and UNSUPPORTED. PENDING indicates that the configuration is not complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVE</para>
            /// </summary>
            [NameInMap("AuditStatus")]
            [Validation(Required=false)]
            public string AuditStatus { get; set; }

            /// <summary>
            /// <para>The time when the configuration was updated. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796083200000</para>
            /// </summary>
            [NameInMap("ConfigUpdatedAt")]
            [Validation(Required=false)]
            public long? ConfigUpdatedAt { get; set; }

            /// <summary>
            /// <para>The ID of the ApsaraDB RDS instance. The instance must belong to the current caller account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-example</para>
            /// </summary>
            [NameInMap("DBInstanceName")]
            [Validation(Required=false)]
            public string DBInstanceName { get; set; }

            /// <summary>
            /// <para>The SQL analysis delivery mode returned by the current service. The value is displayed as actually returned. Do not infer billing or completeness based on the name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>delivery-mode-from-response</para>
            /// </summary>
            [NameInMap("DeliveryMode")]
            [Validation(Required=false)]
            public string DeliveryMode { get; set; }

            /// <summary>
            /// <para>The database DPI engine identifier, such as mysql. Do not infer the availability of a specific DPI engine version based on this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mysql</para>
            /// </summary>
            [NameInMap("Engine")]
            [Validation(Required=false)]
            public string Engine { get; set; }

            /// <summary>
            /// <para>The error code of the current failed item or task. The actual returned value prevails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message of the current failed item or task. Retain the RequestId for troubleshooting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain the original audit log delivery configuration. If this parameter is omitted, the existing configuration is retained. The default value for the first configuration is true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("KeepOldAudit")]
            [Validation(Required=false)]
            public bool? KeepOldAudit { get; set; }

            /// <summary>
            /// <para>The ID of the most recent SQL analysis change task for the instance. You can use this ID to query the task by calling the DescribeTaskInfo operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LastTaskId")]
            [Validation(Required=false)]
            public long? LastTaskId { get; set; }

            /// <summary>
            /// <para>The current pending or exception reason. An empty value does not independently prove that the task is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("PendingReason")]
            [Validation(Required=false)]
            public string PendingReason { get; set; }

            /// <summary>
            /// <para>The region ID of the instance. The request uses the ApsaraDB RDS endpoint of this region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The retention period cleanup switch returned by the service. Do not infer that cleanup is enabled based solely on the retention period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("RetentionCleanupEnabled")]
            [Validation(Required=false)]
            public bool? RetentionCleanupEnabled { get; set; }

        }

        /// <summary>
        /// <para>The cursor for the next page. An empty value indicates that the last page is reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The number of instances returned on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageCount")]
        [Validation(Required=false)]
        public int? PageCount { get; set; }

        /// <summary>
        /// <para>The number of instances whose configurations are being changed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PendingCount")]
        [Validation(Required=false)]
        public int? PendingCount { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C467B38-3910-447D-87BC-AC049166F216</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of returned instances in specified instance mode. This field is not returned in discovery mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
