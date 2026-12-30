// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeSqlPatternCompareReportRequest : TeaModel {
        /// <summary>
        /// <para>The filtering interval of the average change rate for CHANGED reports. The format is <c>left~right</c>. The unit is percentage. The interval is left-open and right-closed. Examples:</para>
        /// <list type="bullet">
        /// <item><description><c>100~500</c>: Greater than 100% and less than or equal to 500%.</description></item>
        /// <item><description><c>100~</c>: Greater than 100%, with no upper limit.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The left boundary is required and cannot be less than 0. The right boundary cannot be less than the left boundary.</description></item>
        /// <item><description>This parameter is ignored for NEW reports.</description></item>
        /// <item><description>If the metric value at Time 1 is 0 and the metric value at Time 2 is greater than 0, the pattern is considered a zero-baseline growth and is classified as <c>SEVERE</c> (severe change). To exclude such patterns, set an upper limit for the change rate.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>100~500</para>
        /// </summary>
        [NameInMap("ChangeRate")]
        [Validation(Required=false)]
        public string ChangeRate { get; set; }

        /// <summary>
        /// <para>The ID of the AnalyticDB for MySQL instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-2ze1234567890****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the parameterized SQL pattern text. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>true</c>: Returns the pattern text.</description></item>
        /// <item><description><c>false</c>: Does not return the pattern text, which reduces the response size.</description></item>
        /// </list>
        /// <para>Default value: <c>true</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludePattern")]
        [Validation(Required=false)]
        public bool? IncludePattern { get; set; }

        /// <summary>
        /// <para>The analysis dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>QUERY_COUNT</c>: The number of query executions.</description></item>
        /// <item><description><c>CPU_COST</c>: The CPU consumption.</description></item>
        /// <item><description><c>SHUFFLE_SIZE</c>: The shuffle data volume.</description></item>
        /// <item><description><c>PEAK_MEMORY</c>: The peak memory consumption.</description></item>
        /// <item><description><c>SCAN_SIZE</c>: The scanned data volume.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CPU_COST</para>
        /// </summary>
        [NameInMap("MetricType")]
        [Validation(Required=false)]
        public string MetricType { get; set; }

        /// <summary>
        /// <para>Sorts the query results by a specified field. The value is a JSON array string, such as <c>[{&quot;Field&quot;:&quot;Time2SumValue&quot;,&quot;Type&quot;:&quot;Desc&quot;}]</c>. The array can contain only one object. Parameters:</para>
        /// <list type="bullet">
        /// <item><description><c>Field</c>: The sort field. Case-sensitive. Valid values:<list type="bullet">
        /// <item><description>NEW reports: <c>Time2SumValue</c>, <c>Time2AvgValue</c>, and <c>Time2MaxValue</c>.</description></item>
        /// <item><description>CHANGED reports: <c>AvgChangeRatePercent</c>, <c>AvgTime1Value</c>, <c>AvgTime2Value</c>, <c>SumChangeRatePercent</c>, <c>SumTime1Value</c>, <c>SumTime2Value</c>, <c>MaxChangeRatePercent</c>, <c>MaxTime1Value</c>, and <c>MaxTime2Value</c>.</description></item>
        /// <item><description>All report types and analysis dimensions: <c>AvgRt</c> and <c>MaxRt</c>.</description></item>
        /// <item><description><c>QUERY_COUNT</c>: <c>TotalQueryTime</c>.</description></item>
        /// <item><description><c>CPU_COST</c>: <c>QueryCount</c>, <c>AvgPlanningTime</c>, <c>MaxPlanningTime</c>, <c>AvgExecutionTime</c>, and <c>MaxExecutionTime</c>.</description></item>
        /// <item><description><c>SHUFFLE_SIZE</c> and <c>PEAK_MEMORY</c>: <c>QueryCount</c>.</description></item>
        /// <item><description><c>SCAN_SIZE</c>: <c>QueryCount</c> and <c>TotalScanCost</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><c>Type</c>: The sort order. Case-insensitive. Valid values:<list type="bullet">
        /// <item><description><c>Asc</c>: Ascending order.</description></item>
        /// <item><description><c>Desc</c>: Descending order.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>NEW reports are sorted by the <c>Time2SumValue</c> field in descending order by default.</description></item>
        /// <item><description>CHANGED reports are sorted by the <c>AvgChangeRatePercent</c> field in descending order by default.</description></item>
        /// <item><description>The <c>Field</c> must be applicable to the current report type and <c>MetricType</c>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;AvgChangeRatePercent&quot;,&quot;Type&quot;:&quot;Desc&quot;}]</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100.</para>
        /// <para>Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the SQL pattern comparison report.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("ReportId")]
        [Validation(Required=false)]
        public long? ReportId { get; set; }

    }

}
