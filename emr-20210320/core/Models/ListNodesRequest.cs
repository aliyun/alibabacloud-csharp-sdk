// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListNodesRequest : TeaModel {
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
        /// <para>The maximum number of entries to return per request. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that specifies the starting position for the query. Leave this parameter empty to start the query from the beginning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The IDs of the node groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ng-869471354ecd****&quot;]</para>
        /// </summary>
        [NameInMap("NodeGroupIds")]
        [Validation(Required=false)]
        public List<string> NodeGroupIds { get; set; }

        /// <summary>
        /// <para>The IDs of the nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-bp1cudc25w2bfwl5****&quot;]</para>
        /// </summary>
        [NameInMap("NodeIds")]
        [Validation(Required=false)]
        public List<string> NodeIds { get; set; }

        /// <summary>
        /// <para>The names of the nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;core1-1&quot;]</para>
        /// </summary>
        [NameInMap("NodeNames")]
        [Validation(Required=false)]
        public List<string> NodeNames { get; set; }

        /// <summary>
        /// <para>The states of the nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;CREATED&quot;]</para>
        /// </summary>
        [NameInMap("NodeStates")]
        [Validation(Required=false)]
        public List<string> NodeStates { get; set; }

        /// <summary>
        /// <para>The private IP addresses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;172.12.0.91&quot;]</para>
        /// </summary>
        [NameInMap("PrivateIps")]
        [Validation(Required=false)]
        public List<string> PrivateIps { get; set; }

        /// <summary>
        /// <para>The public IP addresses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;120.13.14.38&quot;]</para>
        /// </summary>
        [NameInMap("PublicIps")]
        [Validation(Required=false)]
        public List<string> PublicIps { get; set; }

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

        /// <summary>
        /// <para>The tags bound to the nodes.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

    }

}
