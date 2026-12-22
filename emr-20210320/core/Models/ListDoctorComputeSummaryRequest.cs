// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListDoctorComputeSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b933c5aac8fe****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The type of resource to filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>engine: Filters results by engine type.</description></item>
        /// <item><description>queue: Filters results by queue.</description></item>
        /// <item><description>cluster: Displays results for the entire cluster.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, the information about the entire cluster is displayed by default. Only a single resource type is supported. If you specify multiple resource types, only the first one takes effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;queue&quot;]</para>
        /// </summary>
        [NameInMap("ComponentTypes")]
        [Validation(Required=false)]
        public List<string> ComponentTypes { get; set; }

        /// <summary>
        /// <para>The date and time in ISO 8601 format. Example: 2023-01-01 represents January 1, 2023.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01</para>
        /// </summary>
        [NameInMap("DateTime")]
        [Validation(Required=false)]
        public string DateTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return in a single request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that indicates the position from which to start reading.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort field. Valid values:</para>
        /// <ol>
        /// <item><description>vcoreSeconds: The total CPU usage of the resource.</description></item>
        /// <item><description>memSeconds: The total memory usage of the resource.</description></item>
        /// <item><description>vcoreUtilization: The average CPU utilization of the resource. This is equivalent to %CPU in Linux Top.</description></item>
        /// <item><description>memUtilization: The average memory utilization of the resource.</description></item>
        /// <item><description>vcoreSecondsDayGrowthRatio: The day-over-day growth ratio of the total CPU usage of the resource.</description></item>
        /// <item><description>memSecondsDayGrowthRatio: The day-over-day growth ratio of the total memory usage of the resource.</description></item>
        /// <item><description>readSize: The total amount of data read from the file system by the resource.</description></item>
        /// <item><description>writeSize: The total amount of data written to the file system by the resource.</description></item>
        /// <item><description>healthyJobCount: The total number of healthy jobs.</description></item>
        /// <item><description>subHealthyJobCount: The total number of sub-healthy jobs.</description></item>
        /// <item><description>unhealthyJobCount: The total number of unhealthy jobs.</description></item>
        /// <item><description>needAttentionJobCount: The total number of jobs that require attention.</description></item>
        /// <item><description>score: The resource job score.</description></item>
        /// <item><description>scoreDayGrowthRatio: The day-over-day growth ratio of the resource job score.</description></item>
        /// </ol>
        /// 
        /// <b>Example:</b>
        /// <para>score</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ASC: ascending order</para>
        /// </description></item>
        /// <item><description><para>DESC: descending order</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
