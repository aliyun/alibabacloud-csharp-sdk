// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class ListTagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that it is unique among different requests. The <b>ClientToken</b> parameter can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c593ea1-3bea-11e9-b96b-88e9fe63****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The token used to start the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token123</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID of the resource. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource IDs. You can specify up to 50 resource IDs.</para>
        /// <para><b>You must specify at least one of ResourceId.N and Tag.N</b>. If neither is specified, the request fails due to missing query conditions and returns the MissingParameter.ResourceIdsOrTags error. If you specify both Tag.N and ResourceId.N, the response includes only the EBS resources that meet both conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;pair-cn-c4d2t7f****&quot;]</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>dedicatedblockstoragecluster: dedicated block storage cluster.</description></item>
        /// <item><description>diskreplicapair: asynchronous replication relationship.</description></item>
        /// <item><description>diskreplicagroup: consistency replication group.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>diskreplicagroup</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tags. You can specify up to 20 tags.</para>
        /// <para><b>You must specify at least one of Tag.N and ResourceId.N</b>. If neither is specified, the request fails due to missing query conditions and returns the MissingParameter.ResourceIdsOrTags error. If you specify both Tag.N and ResourceId.N, the response includes only the EBS resources that meet both conditions.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<ListTagResourcesRequestTag> Tag { get; set; }
        public class ListTagResourcesRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key used to exactly match EBS resources. The tag key must be 1 to 128 characters in length. Valid values of N: 1 to 20.</para>
            /// <para>Usage notes for the <c>Tag.N</c> parameter: This parameter is used to exactly match EBS resources that are bound to specific tags. It consists of a key-value pair.</para>
            /// <list type="bullet">
            /// <item><description><para>If you specify only <c>Tag.N.Key</c>, all resources associated with the tag key are returned.</para>
            /// </description></item>
            /// <item><description><para>If you specify only <c>Tag.N.Value</c>, the <c>InvalidParameter.TagValue</c> error is returned.</para>
            /// </description></item>
            /// <item><description><para>If you specify multiple tag key-value pairs, only the EBS resources that meet all the tag key-value pairs are returned.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>tag-key</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value used to exactly match EBS resources. The tag value must be 1 to 128 characters in length. Valid values of N: 1 to 20.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tag-value</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
