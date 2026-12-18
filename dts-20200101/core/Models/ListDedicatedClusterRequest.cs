// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ListDedicatedClusterRequest : TeaModel {
        /// <summary>
        /// <para>The sort field when the response contains multiple DTS dedicated cluster instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>gmtCreated</b>: Creation time.</description></item>
        /// <item><description><b>orderCount</b>: Number of nodes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>gmtCreated</para>
        /// </summary>
        [NameInMap("OrderColumn")]
        [Validation(Required=false)]
        public string OrderColumn { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>asc</b>: Ascending order. This is the default value.</description></item>
        /// <item><description><b>desc</b>: Descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("OrderDirection")]
        [Validation(Required=false)]
        public string OrderDirection { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The page number. The value must be greater than 0 and not exceed the maximum value of the Integer data type. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of clusters to return on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The specific content of the query condition.</para>
        /// <remarks>
        /// <para>You must specify <b>Type</b> in advance to define the query condition.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtspk3f13r731m****</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfntftbiobqyky</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The cluster status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>init</b>: Initializing.</description></item>
        /// <item><description><b>schedule</b>: Pending scheduling.</description></item>
        /// <item><description><b>running</b>: Running.</description></item>
        /// <item><description><b>upgrade</b>: Upgrading.</description></item>
        /// <item><description><b>downgrade</b>: Downgrading.</description></item>
        /// <item><description><b>locked</b>: Locked.</description></item>
        /// <item><description><b>releasing</b>: Releasing.</description></item>
        /// <item><description><b>released</b>: Released.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>init</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The query key. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NAME</b>: The cluster name.</description></item>
        /// <item><description><b>INSTANCE</b>: The cluster instance ID.</description></item>
        /// <item><description><b>DEDICATEDCLUSTERID</b>: The dedicated cluster ID.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must specify <b>Params</b> to define the specific content of the query condition.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>NAME</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
