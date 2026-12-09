// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeSqlPatternRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/129857.html">DescribeDBClusters</a> operation to query the details of all AnalyticDB for MySQL clusters in a specified region, including the cluster ID.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp1r053byu48p****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies the sorting of query results by a specified field. The format is a JSON character string, such as <c>[{&quot;Field&quot;:&quot;Pattern&quot;,&quot;Type&quot;:&quot;Asc&quot;}]</c>, where:</para>
        /// <list type="bullet">
        /// <item><description><para><c>Field</c>: the sorting field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>Pattern</c>: SQL pattern.</description></item>
        /// <item><description><c>AccessIP</c>: client IP address.</description></item>
        /// <item><description><c>User</c>: username.</description></item>
        /// <item><description><c>QueryCount</c>: total number of queries.</description></item>
        /// <item><description><c>AvgPeakMemory</c>: average peak memory. Unit: KB.</description></item>
        /// <item><description><c>MaxPeakMemory</c>: Peak Volume memory. Unit: KB.</description></item>
        /// <item><description><c>AvgCpuTime</c>: average computation time. Unit: ms.</description></item>
        /// <item><description><c>MaxCpuTime</c>: maximum computation time. Unit: ms.</description></item>
        /// <item><description><c>AvgStageCount</c>: average number of stages.</description></item>
        /// <item><description><c>MaxStageCount</c>: maximum number of stages.</description></item>
        /// <item><description><c>AvgTaskCount</c>: average number of tasks.</description></item>
        /// <item><description><c>MaxTaskCount</c>: maximum number of tasks.</description></item>
        /// <item><description><c>AvgScanSize</c>: average scan size. Unit: KB.</description></item>
        /// <item><description><c>MaxScanSize</c>: maximum scan size. Unit: KB.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><c>Type</c>: the sorting method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>Asc</c>: sorting in ascending order.</description></item>
        /// <item><description><c>Desc</c>: sorting in descending order.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the Settings for this parameter are not specified, sorting is performed in ascending order by the <c>Pattern</c> field by default.</description></item>
        /// <item><description>To perform sorting by the <c>AccessIP</c> field, you must set the <c>Type</c> parameter to <c>accessip</c>. To perform sorting by the <c>User</c> field, you must leave the <c>Type</c> parameter empty or set it to <c>user</c>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;Pattern&quot;,&quot;Type&quot;:&quot;Asc&quot;}]</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The page number. The value must be a positive integer that does not exceed the maximum value of the Integer data type. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. The value must be a positive integer. Default value: <b>30</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/143074.html">DescribeRegions</a> operation to query the regions and zones supported by AnalyticDB for MySQL, including the region ID.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The keyword of the SQL pattern to include.</para>
        /// <remarks>
        /// <para>If this parameter is not specified, the details of all SQL patterns in the cluster on the date specified by the <c>StartTime</c> parameter are returned by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT</para>
        /// </summary>
        [NameInMap("SqlPattern")]
        [Validation(Required=false)]
        public string SqlPattern { get; set; }

        /// <summary>
        /// <para>The date to query. The format is <i>yyyy-MM-dd</i> (UTC).</para>
        /// <remarks>
        /// <para>You can query only data within the last 30 days.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2021-08-30</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>Aggregates SQL patterns by a specified dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>user</c>: aggregates by user.</description></item>
        /// <item><description><c>accessip</c>: aggregates by access IP address.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If this parameter is not specified, SQL patterns are aggregated by <c>user</c> by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
