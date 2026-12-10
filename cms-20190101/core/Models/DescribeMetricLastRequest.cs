// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeMetricLastRequest : TeaModel {
        /// <summary>
        /// <para>The monitoring dimensions of the specified resources.</para>
        /// <para>Format: a set of <c>key:value</c> pairs, such as <c>{&quot;userId&quot;:&quot;120886317861****&quot;}</c> and <c>{&quot;instanceId&quot;:&quot;i-2ze2d6j5uhg20x47****&quot;}</c>.</para>
        /// <remarks>
        /// <para>A single request supports batch queries for up to 50 instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;instanceId&quot;:&quot;i-2ze2d6j5uhg20x47****&quot;}]</para>
        /// </summary>
        [NameInMap("Dimensions")]
        [Validation(Required=false)]
        public string Dimensions { get; set; }

        /// <summary>
        /// <para>The end time of the query for the metric.</para>
        /// <para>The system automatically limits the start time of the query (the query window size) based on the data precision:</para>
        /// <ol>
        /// <item><description>Second-level data: The maximum query span is 20 minutes (start time = Max(startTime, EndTime - 20min)).</description></item>
        /// <item><description>Minute-level data: The maximum query span is 2 hours (start time = Max(startTime, EndTime - 2h)).</description></item>
        /// <item><description>Hour-level data: The maximum query span is 2 days (start time = Max(startTime, EndTime - 2d)).</description></item>
        /// </ol>
        /// <remarks>
        /// <para>If the specified startTime is earlier than the limited time, the system automatically uses the limited time as the actual start time of the query.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2019-01-31 10:10:00</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The expression used for real-time computation on existing query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;groupby&quot;:[&quot;userId&quot;,&quot;instanceId&quot;]}</para>
        /// </summary>
        [NameInMap("Express")]
        [Validation(Required=false)]
        public string Express { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page for a paged query. This parameter is used for paging.</para>
        /// <para>Default value: 1000, which means 1,000 entries of monitoring data per page.</para>
        /// <remarks>
        /// <para>The maximum value of Length for a single request is 1440.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("Length")]
        [Validation(Required=false)]
        public string Length { get; set; }

        /// <summary>
        /// <para>The name of the metric for the cloud service.</para>
        /// <para>For more information about metric names, see <a href="https://help.aliyun.com/document_detail/163515.html">Cloud service monitoring metrics</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CPUUtilization</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The data namespace of the cloud service.</para>
        /// <para>For more information about the data namespaces of cloud services, see <a href="https://help.aliyun.com/document_detail/163515.html">Cloud service monitoring metrics</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs_ecs_dashboard</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// <list type="bullet">
        /// <item><description>If the number of returned results that match the query conditions exceeds the page size, this pagination token is returned.</description></item>
        /// <item><description>To obtain the next page of data, use the returned token as a request parameter. Repeat this process until no token is returned, which indicates that all data has been retrieved.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>15761432850009dd70bb64cff1f0fff6c0b08ffff073be5fb1e785e2b020f7fed9b5e137bd810a6d6cff5ae****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The statistical period of the monitoring data.</para>
        /// <para>Valid values: 15, 60, 900, and 3600.</para>
        /// <para>Unit: seconds.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you do not specify the statistical period, the monitoring data is queried based on the reporting period applied for when the metric was registered.<list type="bullet">
        /// <item><description>The statistical period varies with the metric (<c>MetricName</c>) of each cloud service. For more information, see the <c>Min Periods</c> column on the <b>Metric list</b> page of the target cloud service in <a href="https://help.aliyun.com/document_detail/163515.html">Cloud service monitoring metrics</a>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The start time.</para>
        /// <para>Two formats are supported: 1. UNIX timestamp string in milliseconds, which is the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970; 2. ISO 8601 standard time string in the YYYY-MM-DDThh:mm:ssZ format, in UTC.</para>
        /// <remarks>
        /// <para>The query range uses a left-open and right-closed interval. StartTime cannot be equal to or greater than EndTime, and the interval between them must be less than or equal to 31 days.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2019-01-31 10:00:00</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

    }

}
