// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class CreateHybridMonitorTaskRequest : TeaModel {
        /// <summary>
        /// <para>The tags of the metric.</para>
        /// <remarks>
        /// <para>This parameter is required only when TaskType is set to aliyun_sls.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("AttachLabels")]
        [Validation(Required=false)]
        public List<CreateHybridMonitorTaskRequestAttachLabels> AttachLabels { get; set; }
        public class CreateHybridMonitorTaskRequestAttachLabels : TeaModel {
            /// <summary>
            /// <para>The tag key of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>app_service</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The tag value of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The list of Alibaba Cloud account IDs used to connect other cloud providers to CloudMonitor.</para>
        /// </summary>
        [NameInMap("CloudAccessId")]
        [Validation(Required=false)]
        public List<string> CloudAccessId { get; set; }

        /// <summary>
        /// <para>The collection period of the metric. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>15</description></item>
        /// <item><description>60 (default)</description></item>
        /// </list>
        /// <para>Unit: seconds.</para>
        /// <remarks>
        /// <para>This parameter is required only when TaskType is set to aliyun_sls.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("CollectInterval")]
        [Validation(Required=false)]
        public string CollectInterval { get; set; }

        /// <summary>
        /// <para>The type of the collection target for monitoring data.</para>
        /// <list type="bullet">
        /// <item><description>If TaskType is set to aliyun_fc, enter aliyun_fc.</description></item>
        /// <item><description>If TaskType is set to aliyun_sls, enter the name of the Logstore group for SLS logs.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun_fc</para>
        /// </summary>
        [NameInMap("CollectTargetType")]
        [Validation(Required=false)]
        public string CollectTargetType { get; set; }

        /// <summary>
        /// <para>The description of the monitoring task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud service data import task</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the application group.</para>
        /// <para>For more information about how to obtain the ID of an application group, see <a href="https://help.aliyun.com/document_detail/115032.html">DescribeMonitorGroups</a>.</para>
        /// <remarks>
        /// <para>This parameter is required only when TaskType is set to aliyun_sls.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3607****</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The name of the metric repository.</para>
        /// <para>For more information about how to obtain the name of a metric repository, see <a href="https://help.aliyun.com/document_detail/428880.html">DescribeHybridMonitorNamespaceList</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The SLS log configuration.</para>
        /// <remarks>
        /// <para>This parameter is required only when TaskType is set to aliyun_sls.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("SLSProcessConfig")]
        [Validation(Required=false)]
        public CreateHybridMonitorTaskRequestSLSProcessConfig SLSProcessConfig { get; set; }
        public class CreateHybridMonitorTaskRequestSLSProcessConfig : TeaModel {
            /// <summary>
            /// <para>The arithmetic operation result of the extended fields in the SLS log statistical result.</para>
            /// </summary>
            [NameInMap("Express")]
            [Validation(Required=false)]
            public List<CreateHybridMonitorTaskRequestSLSProcessConfigExpress> Express { get; set; }
            public class CreateHybridMonitorTaskRequestSLSProcessConfigExpress : TeaModel {
                /// <summary>
                /// <para>The alias of the arithmetic operation result of the extended fields in the SLS log statistical result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SuccRate</para>
                /// </summary>
                [NameInMap("Alias")]
                [Validation(Required=false)]
                public string Alias { get; set; }

                /// <summary>
                /// <para>The arithmetic operation result of the extended fields in the SLS log statistical result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>success_count</para>
                /// </summary>
                [NameInMap("Express")]
                [Validation(Required=false)]
                public string Express { get; set; }

            }

            /// <summary>
            /// <para>The filter conditions for parameters in SLS logs.</para>
            /// </summary>
            [NameInMap("Filter")]
            [Validation(Required=false)]
            public CreateHybridMonitorTaskRequestSLSProcessConfigFilter Filter { get; set; }
            public class CreateHybridMonitorTaskRequestSLSProcessConfigFilter : TeaModel {
                /// <summary>
                /// <para>The list of filter conditions for parameters in SLS logs.</para>
                /// </summary>
                [NameInMap("Filters")]
                [Validation(Required=false)]
                public List<CreateHybridMonitorTaskRequestSLSProcessConfigFilterFilters> Filters { get; set; }
                public class CreateHybridMonitorTaskRequestSLSProcessConfigFilterFilters : TeaModel {
                    /// <summary>
                    /// <para>The filter method for parameter values in SLS logs. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>contain: Contains.</description></item>
                    /// <item><description>notContain: Does not contain.</description></item>
                    /// <item><description><remarks>
                    /// <para>: Greater than.</para>
                    /// </remarks>
                    /// </description></item>
                    /// <item><description>&lt;: Less than.</description></item>
                    /// <item><description>=: Equal to.</description></item>
                    /// <item><description>!=: Not equal to.</description></item>
                    /// <item><description><remarks>
                    /// <para>=: Greater than or equal to.</para>
                    /// </remarks>
                    /// </description></item>
                    /// <item><description>&lt;=: Less than or equal to.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>=</para>
                    /// </summary>
                    [NameInMap("Operator")]
                    [Validation(Required=false)]
                    public string Operator { get; set; }

                    /// <summary>
                    /// <para>The name of the filtered parameter in SLS logs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>code</para>
                    /// </summary>
                    [NameInMap("SLSKeyName")]
                    [Validation(Required=false)]
                    public string SLSKeyName { get; set; }

                    /// <summary>
                    /// <para>The filter value of the parameter in SLS logs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>200</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The relationship between multiple parameter filter conditions. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>and (default): Logs are processed only when all filter conditions are met.</description></item>
                /// <item><description>or: Logs are processed when any filter condition is met.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>and</para>
                /// </summary>
                [NameInMap("Relation")]
                [Validation(Required=false)]
                public string Relation { get; set; }

            }

            /// <summary>
            /// <para>Aggregates data by spatial dimension, which is equivalent to the GROUP BY clause in SQL.</para>
            /// </summary>
            [NameInMap("GroupBy")]
            [Validation(Required=false)]
            public List<CreateHybridMonitorTaskRequestSLSProcessConfigGroupBy> GroupBy { get; set; }
            public class CreateHybridMonitorTaskRequestSLSProcessConfigGroupBy : TeaModel {
                /// <summary>
                /// <para>The alias of the SLS log statistical result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ApiResult</para>
                /// </summary>
                [NameInMap("Alias")]
                [Validation(Required=false)]
                public string Alias { get; set; }

                /// <summary>
                /// <para>The name of the parameter for SLS log statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>code</para>
                /// </summary>
                [NameInMap("SLSKeyName")]
                [Validation(Required=false)]
                public string SLSKeyName { get; set; }

            }

            /// <summary>
            /// <para>The statistical method for SLS logs.</para>
            /// </summary>
            [NameInMap("Statistics")]
            [Validation(Required=false)]
            public List<CreateHybridMonitorTaskRequestSLSProcessConfigStatistics> Statistics { get; set; }
            public class CreateHybridMonitorTaskRequestSLSProcessConfigStatistics : TeaModel {
                /// <summary>
                /// <para>The alias of the SLS log statistical result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>level_count</para>
                /// </summary>
                [NameInMap("Alias")]
                [Validation(Required=false)]
                public string Alias { get; set; }

                /// <summary>
                /// <para>Aggregates log data based on the selected statistical method within the calculation period. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>count: Counts the occurrences.</description></item>
                /// <item><description>sum: Calculates the sum.</description></item>
                /// <item><description>avg: Calculates the average value.</description></item>
                /// <item><description>max: Calculates the maximum value.</description></item>
                /// <item><description>min: Calculates the minimum value.</description></item>
                /// <item><description>value: Samples data within the period.</description></item>
                /// <item><description>countps: Calculates the average count per second of the specified field within the statistical period.</description></item>
                /// <item><description>sumps: Calculates the average sum per second of the specified field within the statistical period.</description></item>
                /// <item><description>distinct: Calculates the number of occurrences of the specified field after deduplication within the statistical period.</description></item>
                /// <item><description>distribution: Calculates the number of occurrences of field values within a specific range.</description></item>
                /// <item><description>percentile: Calculates the percentile distribution of field values, such as P50.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>count</para>
                /// </summary>
                [NameInMap("Function")]
                [Validation(Required=false)]
                public string Function { get; set; }

                /// <summary>
                /// <para>The statistical value of SLS logs.</para>
                /// <list type="bullet">
                /// <item><description><para>If Function is set to distribution, this parameter specifies the lower limit of the statistical range. For example, to count the number of 2XX HTTP status codes, enter 200.</para>
                /// </description></item>
                /// <item><description><para>If Function is set to percentile, this parameter specifies the percentile of the statistical distribution. For example, 0.5 indicates P50.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("Parameter1")]
                [Validation(Required=false)]
                public string Parameter1 { get; set; }

                /// <summary>
                /// <para>The statistical value of SLS logs.</para>
                /// <remarks>
                /// <para>This parameter is required only when Function is set to distribution. It specifies the upper limit of the statistical range. For example, to count the number of 2XX HTTP status codes, enter 299.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>299</para>
                /// </summary>
                [NameInMap("Parameter2")]
                [Validation(Required=false)]
                public string Parameter2 { get; set; }

                /// <summary>
                /// <para>The name of the parameter for SLS log statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("SLSKeyName")]
                [Validation(Required=false)]
                public string SLSKeyName { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the member.</para>
        /// <para>When you call this operation by using a management account, you can import the Alibaba Cloud services of any member in the resource directory to Hybrid Cloud Monitoring. This allows you to implement unified cross-account monitoring of target Alibaba Cloud services in an enterprise by using the resource directory.</para>
        /// <remarks>
        /// <para>This parameter is required only when TaskType is set to aliyun_fc.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>120886317861****</para>
        /// </summary>
        [NameInMap("TargetUserId")]
        [Validation(Required=false)]
        public string TargetUserId { get; set; }

        /// <summary>
        /// <para>The IDs of the members. Separate multiple member IDs with commas (,).</para>
        /// <remarks>
        /// <para>This parameter is required only when you call this operation by using a management account.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>120886317861****</para>
        /// </summary>
        [NameInMap("TargetUserIdList")]
        [Validation(Required=false)]
        public string TargetUserIdList { get; set; }

        /// <summary>
        /// <para>The name of the monitoring task.</para>
        /// <list type="bullet">
        /// <item><description>If TaskType is set to aliyun_fc, enter the name of the data import task for the Alibaba Cloud service.</description></item>
        /// <item><description>If TaskType is set to aliyun_sls, enter the name of the metric for SLS logs.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun_task</para>
        /// </summary>
        [NameInMap("TaskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The type of the monitoring task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>aliyun_fc: data import task for Alibaba Cloud services.</description></item>
        /// <item><description>aliyun_sls: metric for SLS logs.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun_fc</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

        /// <summary>
        /// <para>The configuration file for the Alibaba Cloud service that is connected to Hybrid Cloud Monitoring.</para>
        /// <list type="bullet">
        /// <item><description>namespace: the namespace of the Alibaba Cloud service. For more information about how to query the namespace of an Alibaba Cloud service, see <a href="https://help.aliyun.com/document_detail/98846.html">DescribeMetricMetaList</a>.</description></item>
        /// <item><description>metric_list: the metrics of the Alibaba Cloud service. For more information about how to query the metrics of an Alibaba Cloud service, see <a href="https://help.aliyun.com/document_detail/98846.html">DescribeMetricMetaList</a>.</description></item>
        /// </list>
        /// <para>Sample configuration file:</para>
        /// <pre><c>products:
        /// - namespace: acs_ecs_dashboard
        ///   metric_info:
        ///   - metric_list:
        ///     - cpu_total
        ///     - cpu_idle
        ///     - diskusage_utilization
        ///     - CPUUtilization
        ///     - DiskReadBPS
        ///     - InternetOut
        ///     - IntranetOut
        ///     - cpu_system
        /// - namespace: acs_rds_dashboard
        ///   metric_info:
        ///   - metric_list:
        ///     - MySQL_QPS
        ///     - MySQL_TPS
        /// </c></pre>
        /// <remarks>
        /// <para>This parameter is required when TaskType is set to aliyun_fc.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>products:- namespace: acs_ecs_dashboard  metric_info:  - metric_list:    - cpu_total</para>
        /// </summary>
        [NameInMap("YARMConfig")]
        [Validation(Required=false)]
        public string YARMConfig { get; set; }

    }

}
