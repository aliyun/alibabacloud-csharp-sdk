// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class UntagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to remove all tags from the resource. This parameter is valid only when TagKey.N is not specified in the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Removes all tags.</description></item>
        /// <item><description>false: Does not remove all tags.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("All")]
        [Validation(Required=false)]
        public bool? All { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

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
        /// <para>The list of resource IDs. You can specify up to 50 resource IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-bp67acfmxazb4ph****&quot;]</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>instance: ECS instance.</description></item>
        /// <item><description>disk: cloud disk.</description></item>
        /// <item><description>snapshot: snapshot.</description></item>
        /// <item><description>image: image.</description></item>
        /// <item><description>securitygroup: security group.</description></item>
        /// <item><description>volume: storage volume.</description></item>
        /// <item><description>eni: Elastic Network Interface (ENI).</description></item>
        /// <item><description>ddh: dedicated host.</description></item>
        /// <item><description>ddhcluster: dedicated host cluster.</description></item>
        /// <item><description>keypair: SSH key pair.</description></item>
        /// <item><description>launchtemplate: launch template.</description></item>
        /// <item><description>reservedinstance: reserved instance.</description></item>
        /// <item><description>snapshotpolicy: automatic snapshot policy.</description></item>
        /// <item><description>elasticityassurance: elasticity assurance.</description></item>
        /// <item><description>capacityreservation: capacity reservation.</description></item>
        /// <item><description>command: Cloud Assistant command.</description></item>
        /// <item><description>invocation: Cloud Assistant command execution result.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The list of tag keys of the resource. You can specify up to 20 tag keys.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;TestKey&quot;]</para>
        /// </summary>
        [NameInMap("TagKey")]
        [Validation(Required=false)]
        public List<string> TagKey { get; set; }

    }

}
