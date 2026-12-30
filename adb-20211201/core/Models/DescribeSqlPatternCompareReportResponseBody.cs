// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeSqlPatternCompareReportResponseBody : TeaModel {
        /// <summary>
        /// <para>The pattern details on the current page. An empty array is returned if no matching results are found.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeSqlPatternCompareReportResponseBodyItems> Items { get; set; }
        public class DescribeSqlPatternCompareReportResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The display string for the average execution duration in Time 2, in seconds. Returned only in the CPU_COST dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.4s</para>
            /// </summary>
            [NameInMap("AvgExecutionTime")]
            [Validation(Required=false)]
            public string AvgExecutionTime { get; set; }

            /// <summary>
            /// <para>The display string for the average planning duration in Time 2, in seconds. Returned only in the CPU_COST dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1s</para>
            /// </summary>
            [NameInMap("AvgPlanningTime")]
            [Validation(Required=false)]
            public string AvgPlanningTime { get; set; }

            /// <summary>
            /// <para>The display string for the average query response time in Time 2, in seconds. Returned in all analysis dimensions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5s</para>
            /// </summary>
            [NameInMap("AvgRt")]
            [Validation(Required=false)]
            public string AvgRt { get; set; }

            /// <summary>
            /// <para>The display string for the maximum execution duration in Time 2, in seconds. Returned only in the CPU_COST dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.8s</para>
            /// </summary>
            [NameInMap("MaxExecutionTime")]
            [Validation(Required=false)]
            public string MaxExecutionTime { get; set; }

            /// <summary>
            /// <para>The display string for the maximum planning duration in Time 2, in seconds. Returned only in the CPU_COST dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.2s</para>
            /// </summary>
            [NameInMap("MaxPlanningTime")]
            [Validation(Required=false)]
            public string MaxPlanningTime { get; set; }

            /// <summary>
            /// <para>The display string for the maximum query response time in Time 2, in seconds. Returned in all analysis dimensions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2s</para>
            /// </summary>
            [NameInMap("MaxRt")]
            [Validation(Required=false)]
            public string MaxRt { get; set; }

            /// <summary>
            /// <para>The primary metric mapping of the current analysis dimension. Valid values for the key:</para>
            /// <list type="bullet">
            /// <item><description>QUERY_COUNT: The number of query executions.</description></item>
            /// <item><description>CPU_COST: The CPU consumption.</description></item>
            /// <item><description>SHUFFLE_SIZE: The shuffle data volume.</description></item>
            /// <item><description>PEAK_MEMORY: The peak memory consumption.</description></item>
            /// <item><description>SCAN_SIZE: The scan data volume.</description></item>
            /// </list>
            /// <remarks>
            /// <para>Each result contains only one key that matches the MetricType request parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;CPU_COST&quot;:{&quot;MetricCode&quot;:&quot;CPU_COST&quot;,&quot;MetricName&quot;:&quot;OperatorCost&quot;,&quot;Primary&quot;:true,&quot;Time2&quot;:{&quot;AvgDisplayValue&quot;:&quot;3s&quot;,&quot;AvgRatioPercent&quot;:10.0,&quot;AvgValue&quot;:3.0,&quot;MaxDisplayValue&quot;:&quot;9s&quot;,&quot;MaxValue&quot;:9.0,&quot;SumDisplayValue&quot;:&quot;180s&quot;,&quot;SumRatioPercent&quot;:10.0,&quot;SumValue&quot;:180.0}}}</para>
            /// </summary>
            [NameInMap("MetricValues")]
            [Validation(Required=false)]
            public Dictionary<string, ItemsMetricValuesValue> MetricValues { get; set; }

            /// <summary>
            /// <para>The parameterized SQL pattern text. If IncludePattern is false, this field is empty or not returned. If the text is unavailable, a prompt containing the hash identifier may be returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT * FROM orders WHERE order_id = ?</para>
            /// </summary>
            [NameInMap("Pattern")]
            [Validation(Required=false)]
            public string Pattern { get; set; }

            /// <summary>
            /// <para>The number of query executions in Time 2, in times. Returned in the CPU_COST, SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE dimensions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("QueryCount")]
            [Validation(Required=false)]
            public long? QueryCount { get; set; }

            /// <summary>
            /// <para>The display string for the number of query executions in Time 2. The applicable scope is the same as that of QueryCount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120 times</para>
            /// </summary>
            [NameInMap("QueryCountDisplayValue")]
            [Validation(Required=false)]
            public string QueryCountDisplayValue { get; set; }

            /// <summary>
            /// <para>The global serial number in the current filtered and sorted results. The number starts from 1 and is continuous across pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Rank")]
            [Validation(Required=false)]
            public long? Rank { get; set; }

            /// <summary>
            /// <para>The change level of the current analysis dimension. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NEW: New pattern. Returned only in NEW reports.</description></item>
            /// <item><description>SLIGHT: Slight change. The average change rate is (0%, 20%].</description></item>
            /// <item><description>MODERATE: Moderate change. The average change rate is (20%, 50%].</description></item>
            /// <item><description>HIGH: High change. The average change rate is (50%, 100%].</description></item>
            /// <item><description>SEVERE: Severe change. The average change rate is greater than 100%, or it belongs to zero-baseline growth.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The change level only indicates the metric growth amplitude and cannot be used alone to determine the cause of a fault.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>SEVERE</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The hash identifier of the SQL pattern, returned as a string. Save and pass it as a string to avoid precision loss caused by converting it to a number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456789</para>
            /// </summary>
            [NameInMap("SqlPatternHash")]
            [Validation(Required=false)]
            public string SqlPatternHash { get; set; }

            /// <summary>
            /// <para>The display string for the total query duration in Time 2, in seconds. Returned only in the QUERY_COUNT dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60s</para>
            /// </summary>
            [NameInMap("TotalQueryTime")]
            [Validation(Required=false)]
            public string TotalQueryTime { get; set; }

            /// <summary>
            /// <para>The display string for the total scan duration in Time 2, in seconds. Returned only in the SCAN_SIZE dimension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12s</para>
            /// </summary>
            [NameInMap("TotalScanCost")]
            [Validation(Required=false)]
            public string TotalScanCost { get; set; }

        }

        /// <summary>
        /// <para>The analysis dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>QUERY_COUNT</c>: The number of query executions.</description></item>
        /// <item><description><c>CPU_COST</c>: The CPU consumption.</description></item>
        /// <item><description><c>SHUFFLE_SIZE</c>: The shuffle data volume.</description></item>
        /// <item><description><c>PEAK_MEMORY</c>: The peak memory consumption.</description></item>
        /// <item><description><c>SCAN_SIZE</c>: The scanned data volume.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CPU_COST</para>
        /// </summary>
        [NameInMap("MetricType")]
        [Validation(Required=false)]
        public string MetricType { get; set; }

        /// <summary>
        /// <para>The current page number, starting from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of entries returned per page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the SQL pattern comparison report.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("ReportId")]
        [Validation(Required=false)]
        public long? ReportId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9A1B2C3D-4E5F-6789-ABCD-0123456789AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of patterns that match the current report, analysis dimension, and change rate filter conditions. This is not the number of entries on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
