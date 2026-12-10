// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeHybridMonitorTaskListResponseBody : TeaModel {
        /// <summary>
        /// <para>The HTTP status code.</para>
        /// <remarks>
        /// <para>A status code of 200 indicates that the operation was successful.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// <list type="bullet">
        /// <item><description>If the operation is successful, success is returned.</description></item>
        /// <item><description>If the operation fails, an error message is returned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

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
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11145B76-566A-5D80-A8A3-FAD98D310079</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: The operation was successful.</para>
        /// </description></item>
        /// <item><description><para>false: The operation failed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

        /// <summary>
        /// <para>The list of monitoring tasks.</para>
        /// </summary>
        [NameInMap("TaskList")]
        [Validation(Required=false)]
        public List<DescribeHybridMonitorTaskListResponseBodyTaskList> TaskList { get; set; }
        public class DescribeHybridMonitorTaskListResponseBodyTaskList : TeaModel {
            /// <summary>
            /// <para>The tags of the monitoring task.</para>
            /// </summary>
            [NameInMap("AttachLabels")]
            [Validation(Required=false)]
            public List<DescribeHybridMonitorTaskListResponseBodyTaskListAttachLabels> AttachLabels { get; set; }
            public class DescribeHybridMonitorTaskListResponseBodyTaskListAttachLabels : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key1</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>value1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The interval at which the CloudMonitor agent collects host monitoring data. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>15</description></item>
            /// <item><description>30</description></item>
            /// <item><description>60</description></item>
            /// </list>
            /// <para>Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("CollectInterval")]
            [Validation(Required=false)]
            public int? CollectInterval { get; set; }

            /// <summary>
            /// <para>The endpoint from which the CloudMonitor agent collects host monitoring data.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://localhost">http://localhost</a></para>
            /// </summary>
            [NameInMap("CollectTargetEndpoint")]
            [Validation(Required=false)]
            public string CollectTargetEndpoint { get; set; }

            /// <summary>
            /// <para>The relative path used by the CloudMonitor agent for data collection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/metrics</para>
            /// </summary>
            [NameInMap("CollectTargetPath")]
            [Validation(Required=false)]
            public string CollectTargetPath { get; set; }

            /// <summary>
            /// <para>The type of the collection target, such as Spring, Tomcat, Nginx, Tengine, JVM, Redis, and MySQL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nginx</para>
            /// </summary>
            [NameInMap("CollectTargetType")]
            [Validation(Required=false)]
            public string CollectTargetType { get; set; }

            /// <summary>
            /// <para>The timeout period for the CloudMonitor agent to collect host monitoring data. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0</description></item>
            /// <item><description>15</description></item>
            /// <item><description>30</description></item>
            /// <item><description>60</description></item>
            /// </list>
            /// <para>Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("CollectTimout")]
            [Validation(Required=false)]
            public int? CollectTimout { get; set; }

            /// <summary>
            /// <para>The timestamp when the monitoring task was created.</para>
            /// <para>Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1639382496000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aliyun</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The additional information of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("ExtraInfo")]
            [Validation(Required=false)]
            public string ExtraInfo { get; set; }

            /// <summary>
            /// <para>The ID of the application group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3607****</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>The list of instances from which monitoring data is collected in batches.</para>
            /// </summary>
            [NameInMap("Instances")]
            [Validation(Required=false)]
            public List<string> Instances { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>C:\UserData\log*.Log</para>
            /// </summary>
            [NameInMap("LogFilePath")]
            [Validation(Required=false)]
            public string LogFilePath { get; set; }

            /// <summary>
            /// <para>The calculation method for local log monitoring.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;metric&quot;: &quot;metric1&quot;,&quot;filters&quot;: [{&quot;column&quot;: &quot;filed2&quot;,&quot;type&quot;: &quot;include&quot;,&quot;values&quot;: [&quot;222222&quot;]}],&quot;groupBys&quot;: [{&quot;column&quot;: &quot;filed3&quot;,&quot;name&quot;: &quot;filed3&quot;}],&quot;calculates&quot;: [{&quot;column&quot;: &quot;field1&quot;,&quot;name&quot;: &quot;avg&quot;,&quot;type&quot;: &quot;avg&quot;}]},{&quot;metric&quot;: &quot;metric2&quot;,&quot;filters&quot;: [{&quot;column&quot;: &quot;field1&quot;,&quot;type&quot;: &quot;include&quot;,&quot;values&quot;: [&quot;11111&quot;]}],&quot;groupBys&quot;: [{&quot;column&quot;: &quot;filed2&quot;,&quot;name&quot;: &quot;filed2&quot;}],&quot;calculates&quot;: [{&quot;column&quot;: &quot;field1&quot;,&quot;name&quot;: &quot;avg&quot;,&quot;type&quot;: &quot;avg&quot;}]}]</para>
            /// </summary>
            [NameInMap("LogProcess")]
            [Validation(Required=false)]
            public string LogProcess { get; set; }

            /// <summary>
            /// <para>The sample of local log data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;logContent&quot;:&quot;100.116.134.26 1119 - [13/Aug/2019:16:55:46 +0800] POST metrichub-cn-hongkong.aliyun.com /agent/metrics/putLines 200 0 &quot;-&quot; &quot;127.0.0.1:7001&quot; &quot;Go-http-client/1.1&quot; &quot;-&quot; &quot;-&quot; &quot;0a98a21a15656865460656276e&quot;&quot;,&quot;addData&quot;:{&quot;field1&quot;:[&quot;1119&quot;,&quot;1119&quot;],&quot;filed2&quot;:[&quot;POSTx&quot;,&quot;POST&quot;],&quot;filed3&quot;:[&quot;true&quot;,&quot;200&quot;]}}</para>
            /// </summary>
            [NameInMap("LogSample")]
            [Validation(Required=false)]
            public string LogSample { get; set; }

            /// <summary>
            /// <para>The splitting results of binary log data based on different matching modes.</para>
            /// <remarks>
            /// <para>The matching modes for binary log data include the full regex mode, delimiter mode, and JSON mode.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;: &quot;regex&quot;,&quot;regex&quot;: &quot;\d+\.\d+\.\d+\.\d+\s+(\d+)\s+\S+\s+[\d+/\S+/\d+:\d+:\d+:\d+\s+\+\d+\]\s+(\S+)\s+\S+\s+/\S+/\S+/\S+\s+(\d+)&quot;,&quot;columns&quot;: [{&quot;name&quot;: &quot;field1&quot;},{&quot;name&quot;: &quot;filed2&quot;,&quot;translate&quot;: {&quot;default&quot;: &quot;-&quot;,&quot;mappings&quot;: [{&quot;from&quot;: &quot;(\w+)&quot;,&quot;to&quot;: &quot;$1x&quot;,&quot;type&quot;: &quot;regex&quot;}]}},{&quot;name&quot;: &quot;filed3&quot;,&quot;translate&quot;: {&quot;default&quot;: &quot;-&quot;,&quot;mappings&quot;: [{&quot;from&quot;: &quot;NumberRange(100,300)&quot;,&quot;to&quot;: &quot;true&quot;,&quot;type&quot;: &quot;function&quot;}]}}]}</para>
            /// </summary>
            [NameInMap("LogSplit")]
            [Validation(Required=false)]
            public string LogSplit { get; set; }

            /// <summary>
            /// <para>The matching conditions for instances in the application group.</para>
            /// </summary>
            [NameInMap("MatchExpress")]
            [Validation(Required=false)]
            public List<DescribeHybridMonitorTaskListResponseBodyTaskListMatchExpress> MatchExpress { get; set; }
            public class DescribeHybridMonitorTaskListResponseBodyTaskListMatchExpress : TeaModel {
                /// <summary>
                /// <para>The matching method for the instance name. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>startWith: prefix match.</description></item>
                /// <item><description>endWith: suffix match.</description></item>
                /// <item><description>all: matches all.</description></item>
                /// <item><description>equals: exact match.</description></item>
                /// <item><description>contains: includes.</description></item>
                /// <item><description>notContains: does not include.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>all</para>
                /// </summary>
                [NameInMap("Function")]
                [Validation(Required=false)]
                public string Function { get; set; }

                /// <summary>
                /// <para>The name of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The value of the instance name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ECS_instance1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The logical relationship between the instance filtering conditions of the monitoring task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>or: OR.</description></item>
            /// <item><description>and: AND.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>or</para>
            /// </summary>
            [NameInMap("MatchExpressRelation")]
            [Validation(Required=false)]
            public string MatchExpressRelation { get; set; }

            /// <summary>
            /// <para>The namespace to which the host belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aliyun</para>
            /// </summary>
            [NameInMap("Namespace")]
            [Validation(Required=false)]
            public string Namespace { get; set; }

            /// <summary>
            /// <para>The network type of the host. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>vpc: Virtual Private Cloud (VPC).</description></item>
            /// <item><description>Internet: Internet.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>vpc</para>
            /// </summary>
            [NameInMap("NetworkType")]
            [Validation(Required=false)]
            public string NetworkType { get; set; }

            /// <summary>
            /// <para>The configuration information of Simple Log Service (SLS) log data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;express&quot;: [],&quot;filter&quot;: {&quot;filters&quot;: [{&quot;key&quot;: &quot;task_type&quot;,&quot;operator&quot;: &quot;=&quot;,&quot;value&quot;: &quot;1&quot;}]},&quot;groupby&quot;: [{&quot;alias&quot;: &quot;isp&quot;,&quot;key&quot;: &quot;isp&quot;,&quot;sqlKey&quot;: &quot;t.<c>isp</c>&quot;,&quot;valueKey&quot;: &quot;isp&quot;}],&quot;interval&quot;: 60,&quot;labels&quot;: [{&quot;name&quot;: &quot;<b>cms_app</b>&quot;,&quot;type&quot;: 0,&quot;value&quot;: &quot;sitemonitor&quot;}],&quot;statistics&quot;: [{&quot;alias&quot;: &quot;http_dns_time_avg&quot;,&quot;function&quot;: &quot;avg&quot;,&quot;key&quot;: &quot;http_dns_time&quot;}]}</para>
            /// </summary>
            [NameInMap("SLSProcess")]
            [Validation(Required=false)]
            public string SLSProcess { get; set; }

            /// <summary>
            /// <para>The SLS log configuration.</para>
            /// <remarks>
            /// <para>This parameter is returned only when TaskType is aliyun_sls.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("SLSProcessConfig")]
            [Validation(Required=false)]
            public DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfig SLSProcessConfig { get; set; }
            public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfig : TeaModel {
                /// <summary>
                /// <para>The arithmetic operation result of the extended fields in the SLS log statistical results.</para>
                /// </summary>
                [NameInMap("Express")]
                [Validation(Required=false)]
                public List<DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigExpress> Express { get; set; }
                public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigExpress : TeaModel {
                    /// <summary>
                    /// <para>The alias of the arithmetic operation result of the extended fields in the SLS log statistical results.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SuccRate</para>
                    /// </summary>
                    [NameInMap("Alias")]
                    [Validation(Required=false)]
                    public string Alias { get; set; }

                    /// <summary>
                    /// <para>The arithmetic operation result of the extended fields in the SLS log statistical results.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>success_count</para>
                    /// </summary>
                    [NameInMap("Express")]
                    [Validation(Required=false)]
                    public string Express { get; set; }

                }

                /// <summary>
                /// <para>The filtering conditions for parameters in SLS logs.</para>
                /// </summary>
                [NameInMap("Filter")]
                [Validation(Required=false)]
                public DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigFilter Filter { get; set; }
                public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigFilter : TeaModel {
                    /// <summary>
                    /// <para>The filtering conditions for parameters in SLS logs.</para>
                    /// </summary>
                    [NameInMap("Filters")]
                    [Validation(Required=false)]
                    public List<DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigFilterFilters> Filters { get; set; }
                    public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigFilterFilters : TeaModel {
                        /// <summary>
                        /// <para>The filtering method for the parameter value in SLS logs. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>contain: includes.</description></item>
                        /// <item><description>notContain: does not include.</description></item>
                        /// <item><description><remarks>
                        /// <para>: greater than.</para>
                        /// </remarks>
                        /// </description></item>
                        /// <item><description>&lt;: less than.</description></item>
                        /// <item><description>=: equal to.</description></item>
                        /// <item><description>!=: not equal to.</description></item>
                        /// <item><description><remarks>
                        /// <para>=: greater than or equal to.</para>
                        /// </remarks>
                        /// </description></item>
                        /// <item><description>&lt;=: less than or equal to.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>=</para>
                        /// </summary>
                        [NameInMap("Operator")]
                        [Validation(Required=false)]
                        public string Operator { get; set; }

                        /// <summary>
                        /// <para>The name of the parameter to be filtered in SLS logs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>host</para>
                        /// </summary>
                        [NameInMap("SLSKeyName")]
                        [Validation(Required=false)]
                        public string SLSKeyName { get; set; }

                        /// <summary>
                        /// <para>The filtering value of the parameter in SLS logs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>200</para>
                        /// </summary>
                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                    /// <summary>
                    /// <para>The logical relationship between multiple parameter filtering conditions. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>and: Logs are processed only when all filtering conditions are met. This is the default value.</description></item>
                    /// <item><description>or: Logs are processed when any filtering condition is met.</description></item>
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
                /// <para>Aggregates data by dimension, which is equivalent to the GROUP BY clause in SQL.</para>
                /// </summary>
                [NameInMap("GroupBy")]
                [Validation(Required=false)]
                public List<DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigGroupBy> GroupBy { get; set; }
                public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigGroupBy : TeaModel {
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
                public List<DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigStatistics> Statistics { get; set; }
                public class DescribeHybridMonitorTaskListResponseBodyTaskListSLSProcessConfigStatistics : TeaModel {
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
                    /// <para>The aggregation method used to process log data based on the selected statistical method within the calculation period. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>count: counts the occurrences.</description></item>
                    /// <item><description>sum: calculates the sum.</description></item>
                    /// <item><description>avg: calculates the average value.</description></item>
                    /// <item><description>max: calculates the maximum value.</description></item>
                    /// <item><description>min: calculates the minimum value.</description></item>
                    /// <item><description>value: samples data within the period.</description></item>
                    /// <item><description>countps: calculates the average number of occurrences per second for a specified field within the statistical period.</description></item>
                    /// <item><description>sumps: calculates the average sum per second for a specified field within the statistical period.</description></item>
                    /// <item><description>distinct: counts the number of times a specified field appears after deduplication within the statistical period.</description></item>
                    /// <item><description>distribution: calculates the number of times a field value falls within a specific range.</description></item>
                    /// <item><description>percentile: calculates the percentile of a field value, such as P50.</description></item>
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
                    /// <item><description><para>If Function is distribution, this parameter specifies the lower limit of the statistical range. For example, to count the number of 2XX HTTP status codes, enter 200.</para>
                    /// </description></item>
                    /// <item><description><para>If Function is percentile, this parameter specifies the percentile of the statistical distribution. For example, 0.5 represents P50.</para>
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
                    /// <para>This parameter is required only when Function is distribution. It specifies the upper limit of the statistical range. For example, to count the number of 2XX HTTP status codes, enter 299.</para>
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
            /// <remarks>
            /// <para>This parameter is returned only when you use a management account to call this operation.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>120886317861****</para>
            /// </summary>
            [NameInMap("TargetUserId")]
            [Validation(Required=false)]
            public string TargetUserId { get; set; }

            /// <summary>
            /// <para>The ID of the monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The name of the monitoring task.</para>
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
            /// <item><description>aliyun_fc: data import tasks for Alibaba Cloud services.</description></item>
            /// <item><description>aliyun_sls: metrics for Simple Log Service (SLS) logs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>aliyun_sls</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The region to which the host belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("UploadRegion")]
            [Validation(Required=false)]
            public string UploadRegion { get; set; }

            /// <summary>
            /// <para>The configuration file of the Alibaba Cloud service that is connected to Hybrid Cloud Monitoring.</para>
            /// <list type="bullet">
            /// <item><description>namespace: the namespace of the Alibaba Cloud service.</description></item>
            /// <item><description>metric_list: the metrics of the Alibaba Cloud service.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>products:- namespace: acs_ecs_dashboard metric_info: - metric_list: - cpu_total</para>
            /// </summary>
            [NameInMap("YARMConfig")]
            [Validation(Required=false)]
            public string YARMConfig { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
