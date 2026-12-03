// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class ListTagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The token for the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a4883</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The IDs of the SMC resources, including migration sources and migration tasks. The list can contain up to 50 IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-bp1e2fsl57knvuug****</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>The SMC resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>sourceserver: migration source</description></item>
        /// <item><description>replicationjob: migration task</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sourceserver</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<ListTagResourcesRequestTag> Tag { get; set; }
        public class ListTagResourcesRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the SMC resource. The tag key must be 1 to 64 characters in length. N ranges from 1 to 20.</para>
            /// <para>Tag.N is used to precisely search for SMC resources bound to specific tags and consists of a key-value pair.</para>
            /// <list type="bullet">
            /// <item><description>Tag keys and values are case-sensitive.</description></item>
            /// <item><description>If only Tag.N.Key is specified, all resources associated with the tag key are returned.</description></item>
            /// <item><description>If only Tag.N.Value is specified, the InvalidParameter.TagValue error is returned.</description></item>
            /// <item><description>If multiple tag key-value pairs are specified, only SMC resources that match all the specified tag key-value pairs are returned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the SMC resource. The tag value must be 1 to 64 characters in length. N ranges from 1 to 20.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
