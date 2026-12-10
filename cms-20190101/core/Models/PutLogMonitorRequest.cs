// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class PutLogMonitorRequest : TeaModel {
        /// <summary>
        /// <para>The definition of the aggregation calculation.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Aggregates")]
        [Validation(Required=false)]
        public List<PutLogMonitorRequestAggregates> Aggregates { get; set; }
        public class PutLogMonitorRequestAggregates : TeaModel {
            /// <summary>
            /// <para>The alias of the aggregation calculation. Valid values of N: 1 to 10.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Count</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The original field name for the aggregation calculation. Valid values of N: 1 to 10.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sourceCount</para>
            /// </summary>
            [NameInMap("FieldName")]
            [Validation(Required=false)]
            public string FieldName { get; set; }

            /// <summary>
            /// <para>The statistical method used to aggregate log data within the calculation period. Valid values of N: 1 to 10. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>count: count.</description></item>
            /// <item><description>sum: sum.</description></item>
            /// <item><description>avg: average value.</description></item>
            /// <item><description>max: maximum value.</description></item>
            /// <item><description>min: minimum value.</description></item>
            /// <item><description>countps: the average count per second for the specified field within the statistical period.</description></item>
            /// <item><description>sumps: the average sum per second for the specified field within the statistical period.</description></item>
            /// <item><description>distinct: the number of times the specified field appears within the statistical period after deduplication.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>count</para>
            /// </summary>
            [NameInMap("Function")]
            [Validation(Required=false)]
            public string Function { get; set; }

        }

        /// <summary>
        /// <para>The ID of the application group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7301****</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The spatial dimension aggregation for data. This is equivalent to the GROUP BY clause in SQL, which groups monitoring data based on specified dimensions. If no dimension is selected for GROUP BY, all monitoring data is aggregated based on the aggregation method.</para>
        /// </summary>
        [NameInMap("Groupbys")]
        [Validation(Required=false)]
        public List<PutLogMonitorRequestGroupbys> Groupbys { get; set; }
        public class PutLogMonitorRequestGroupbys : TeaModel {
            /// <summary>
            /// <para>The alias for GROUP BY. Valid values of N: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPUUtilization</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The field name for GROUP BY. Valid values of N: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cpu</para>
            /// </summary>
            [NameInMap("FieldName")]
            [Validation(Required=false)]
            public string FieldName { get; set; }

        }

        /// <summary>
        /// <para>The ID of the log monitoring task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16****</para>
        /// </summary>
        [NameInMap("LogId")]
        [Validation(Required=false)]
        public string LogId { get; set; }

        /// <summary>
        /// <para>The extended field. The extended field provides arithmetic operations for the results of statistical methods.</para>
        /// <para>For example, if you configure the total number of HTTP status code requests (TotalNumber) and the number of requests with an HTTP status code greater than 499 (5xxNumber) in the statistical method, you can use the extended field to calculate the server error rate: 5xxNumber/TotalNumber*100.</para>
        /// <para>JSON format: {&quot;extend&quot;:{&quot;errorPercent&quot;:&quot;5xxNumber/TotalNumber*100&quot;}}. The fields are described as follows:</para>
        /// <list type="bullet">
        /// <item><description><para>extend: required.</para>
        /// </description></item>
        /// <item><description><para>errorPercent: the alias of the new field generated from the calculation result. You can name it based on your actual needs. </para>
        /// </description></item>
        /// <item><description><para>errorPercent: the calculation expression of the existing field.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;extend&quot;:{&quot;errorPercent&quot;:&quot;5XXNumber/TotalNumber*100&quot;}}</para>
        /// </summary>
        [NameInMap("MetricExpress")]
        [Validation(Required=false)]
        public string MetricExpress { get; set; }

        /// <summary>
        /// <para>The name of the metric. For more information about the metrics supported by CloudMonitor for Alibaba Cloud services, see <a href="https://help.aliyun.com/document_detail/163515.html">Cloud service monitoring metrics</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cpu_total</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service Logstore.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-logstore</para>
        /// </summary>
        [NameInMap("SlsLogstore")]
        [Validation(Required=false)]
        public string SlsLogstore { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service project.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("SlsProject")]
        [Validation(Required=false)]
        public string SlsProject { get; set; }

        /// <summary>
        /// <para>The region where the Simple Log Service project resides.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SlsRegionId")]
        [Validation(Required=false)]
        public string SlsRegionId { get; set; }

        /// <summary>
        /// <para>The precomputation window time. Unit: seconds. CloudMonitor performs an aggregation calculation on the data at the defined precomputation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60,300</para>
        /// </summary>
        [NameInMap("Tumblingwindows")]
        [Validation(Required=false)]
        public string Tumblingwindows { get; set; }

        /// <summary>
        /// <para>The unit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Percent</para>
        /// </summary>
        [NameInMap("Unit")]
        [Validation(Required=false)]
        public string Unit { get; set; }

        /// <summary>
        /// <para>The filtering rule for screening, used together with ValueFilterRelation. This is equivalent to the WHERE clause in SQL. If you do not specify this parameter, all data is processed. For example, if the log contains the Level and Error fields and you want to count the number of times Error occurs per minute, you can define the statistical method as summing Level where Level=Error.</para>
        /// </summary>
        [NameInMap("ValueFilter")]
        [Validation(Required=false)]
        public List<PutLogMonitorRequestValueFilter> ValueFilter { get; set; }
        public class PutLogMonitorRequestValueFilter : TeaModel {
            /// <summary>
            /// <para>The name of the field matched in the log. Valid values of N: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>lh_source</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The matching method for the field value. Valid values of N: 1 to 10. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>contain</c>: contains.</description></item>
            /// <item><description><c>notContain</c>: does not contain.</description></item>
            /// <item><description><c>&gt;</c>: greater than.</description></item>
            /// <item><description><c>&lt;</c>: less than.</description></item>
            /// <item><description><c>&gt;=</c>: greater than or equal to.</description></item>
            /// <item><description><c>&lt;=</c>: less than or equal to.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>contain</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The value of the field matched in the log. Valid values of N: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The filter condition for log filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>and: AND.</para>
        /// </description></item>
        /// <item><description><para>or: OR.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter must be used together with <c>ValueFilter.N.Key</c>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>and</para>
        /// </summary>
        [NameInMap("ValueFilterRelation")]
        [Validation(Required=false)]
        public string ValueFilterRelation { get; set; }

    }

}
