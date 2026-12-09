// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeSQLPatternsRequest : TeaModel {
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
        /// <para>The end time of the query. Format: <i>yyyy-MM-ddTHH:mm:ssZ</i> (UTC time).</para>
        /// <remarks>
        /// <para>The end time must be later than the start time.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-09-30T00:15:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The SQL keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The language of the file title for downloaded files and some error messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Simplified Chinese (default).</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// <item><description><b>ja</b>: Japanese.</description></item>
        /// <item><description><b>zh-tw</b>: Traditional Chinese.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>Specifies the sorting of the query results by a specified field. The format is a JSON string. Example: <c>[{&quot;Field&quot;:&quot;AverageQueryTime&quot;,&quot;Type&quot;:&quot;Asc&quot;}]</c>. The parameters are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para><c>Field</c>: the sorting field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>PatternCreationTime</c>: the earliest commit time of the pattern within the query time range.</description></item>
        /// <item><description><c>AverageQueryTime</c>: the average total time consumed by the pattern within the query time range.</description></item>
        /// <item><description><c>MaxQueryTime</c>: the maximum total time consumed by the pattern within the query time range.</description></item>
        /// <item><description><c>AverageExecutionTime</c>: the average time taken to execute the pattern within the query time range.</description></item>
        /// <item><description><c>MaxExecutionTime</c>: the maximum time taken to execute the pattern within the query time range.</description></item>
        /// <item><description><c>AveragePeakMemory</c>: the average peak memory of the pattern within the query time range.</description></item>
        /// <item><description><c>MaxPeakMemory</c>: the maximum peak memory of the pattern within the query time range.</description></item>
        /// <item><description><c>AverageScanSize</c>: the average amount of data read by the pattern within the query time range.</description></item>
        /// <item><description><c>MaxScanSize</c>: the maximum amount of data read by the pattern within the query time range.</description></item>
        /// <item><description><c>QueryCount</c>: the number of executions of the pattern within the query time range.</description></item>
        /// <item><description><c>FailedCount</c>: the number of failures of the pattern within the query time range.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><c>Type</c>: the sorting order. Valid values (case-insensitive):</para>
        /// <list type="bullet">
        /// <item><description><c>Asc</c>: ascending order.</description></item>
        /// <item><description><c>Desc</c>: descending order.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;AverageQueryTime&quot;,&quot;Type&quot;:&quot;Asc&quot;}]</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The page number. The value must be a positive integer that does not exceed the maximum value of the Integer data type.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the default value is <b>1</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>30</b></description></item>
        /// <item><description><b>50</b></description></item>
        /// <item><description><b>100</b></description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the default value is <b>30</b>.</para>
        /// </remarks>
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
        /// <para>The hash value of the SQL pattern, which is used to filter specific SQL patterns.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456789</para>
        /// </summary>
        [NameInMap("SqlPatternHash")]
        [Validation(Required=false)]
        public long? SqlPatternHash { get; set; }

        /// <summary>
        /// <para>The start time of the query. Format: <i>yyyy-MM-ddTHH:mm:ssZ</i> (UTC time).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can only query data from the last 14 days. For example, if the current time is 2021-11-22T12:00:00Z, the earliest data you can query is from 2021-11-09T12:00:00Z.</description></item>
        /// <item><description>The interval between the start time and the end time of the query cannot exceed 24 hours.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-09-30T00:10:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_user</para>
        /// </summary>
        [NameInMap("UserName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

    }

}
