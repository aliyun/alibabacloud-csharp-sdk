// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetInstanceInspectionsRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the task. The value is a UNIX timestamp in milliseconds.</para>
        /// <remarks>
        /// <para>The end time must be later than the start time.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1655427625000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The database engine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MySQL</b></description></item>
        /// <item><description><b>Redis</b></description></item>
        /// <item><description><b>PolarDB MySQL</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The database service to which the instance belongs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RDS</b>: cloud instances.</description></item>
        /// <item><description><b>ECS</b>: self-managed instances on ECS instances.</description></item>
        /// <item><description><b>IDC</b>: self-managed instances in data centers.</description></item>
        /// </list>
        /// <remarks>
        /// <para>IDC refers to a user data center.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("InstanceArea")]
        [Validation(Required=false)]
        public string InstanceArea { get; set; }

        /// <summary>
        /// <para>The page number. The value must be an integer greater than 0 and less than or equal to the maximum value of the Integer data type. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public string PageNo { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page. Default value: 10.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek2eil6npi****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The filter conditions. You can filter data based on the following conditions:</para>
        /// <list type="bullet">
        /// <item><description>To filter by a single instance ID, use the following format: {&quot;InstanceId&quot;:&quot;Instance ID&quot;}.</description></item>
        /// <item><description>To filter by multiple instance IDs, use the following format: {&quot;InstanceIds&quot;:[&quot;Instance ID 1&quot;,&quot;Instance ID 2&quot;]}. Separate multiple instance IDs with commas (,).</description></item>
        /// <item><description>To filter by the region where the instance is located, use the following format: {&quot;region&quot;:&quot;Region ID&quot;}.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;InstanceId&quot;:&quot;rm-bp10usoc1erj7****&quot;}</para>
        /// </summary>
        [NameInMap("SearchMap")]
        [Validation(Required=false)]
        public string SearchMap { get; set; }

        /// <summary>
        /// <para>The start time of the task. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1655416825000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

    }

}
