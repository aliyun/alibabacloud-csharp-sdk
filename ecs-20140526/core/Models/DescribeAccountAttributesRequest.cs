// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribeAccountAttributesRequest : TeaModel {
        /// <summary>
        /// <para>The attribute name of the resource quota to query in the specified region. Valid values of N: 1 to 8. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>instance-network-type: the available network types.</para>
        /// </description></item>
        /// <item><description><para>max-security-groups: the maximum number of security groups.</para>
        /// </description></item>
        /// <item><description><para>max-elastic-network-interfaces: the maximum number of elastic network interface controllers (NICs).</para>
        /// </description></item>
        /// <item><description><para>max-postpaid-instance-vcpu-count: the maximum number of vCPUs for pay-as-you-go instances.</para>
        /// </description></item>
        /// <item><description><para>max-spot-instance-vcpu-count: the maximum number of vCPUs for spot instances.</para>
        /// </description></item>
        /// <item><description><para>used-postpaid-instance-vcpu-count: the number of vCPUs used by pay-as-you-go instances.</para>
        /// </description></item>
        /// <item><description><para>used-spot-instance-vcpu-count: the number of vCPUs used by spot instances.</para>
        /// </description></item>
        /// <item><description><para>max-postpaid-yundisk-capacity: the maximum total capacity of pay-as-you-go disks used as data disks. (This parameter is deprecated.)</para>
        /// </description></item>
        /// <item><description><para>used-postpaid-yundisk-capacity: the used capacity of pay-as-you-go disks used as data disks. (This parameter is deprecated.)</para>
        /// </description></item>
        /// <item><description><para>max-dedicated-hosts: the maximum number of dedicated hosts.</para>
        /// </description></item>
        /// <item><description><para>supported-postpaid-instance-types: the supported pay-as-you-go I/O optimization instance types.</para>
        /// </description></item>
        /// <item><description><para>max-axt-command-count: the maximum number of Cloud Assistant commands.</para>
        /// </description></item>
        /// <item><description><para>max-axt-invocation-daily: the maximum number of Cloud Assistant commands that you can execute per day.</para>
        /// </description></item>
        /// <item><description><para>real-name-authentication: whether the account has completed real-name registration.</para>
        /// <remarks>
        /// <para>You can create ECS instances in regions in the Chinese mainland only after you complete real-name registration.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>max-cloud-assistant-activation-count: the maximum number of activation codes for Cloud Assistant managed instances.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: null.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;max-security-groups&quot;]</para>
        /// </summary>
        [NameInMap("AttributeName")]
        [Validation(Required=false)]
        public List<string> AttributeName { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-b</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
