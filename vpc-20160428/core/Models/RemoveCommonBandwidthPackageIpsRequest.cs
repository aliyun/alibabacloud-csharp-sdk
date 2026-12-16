// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class RemoveCommonBandwidthPackageIpsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Internet Shared Bandwidth instance from which you want to remove public IP addresses.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cbwp-2ze2ic1xd2qeqk145****</para>
        /// </summary>
        [NameInMap("BandwidthPackageId")]
        [Validation(Required=false)]
        public string BandwidthPackageId { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure idempotence. To retry a request, use the same ClientToken. To send a different request, use a different ClientToken.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The list of IDs of the public IP resource instances to be removed. You can specify up to 10 IDs in each request, and all IDs must correspond to the same resource type specified by IpType.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("IpInstanceIds")]
        [Validation(Required=false)]
        public List<string> IpInstanceIds { get; set; }

        /// <summary>
        /// <para>The type of the public IP resource to be removed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>EIP (default): elastic IP address.</description></item>
        /// <item><description>VpcIpv6: VPC IPv6 address.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EIP</para>
        /// </summary>
        [NameInMap("IpType")]
        [Validation(Required=false)]
        public string IpType { get; set; }

        /// <summary>
        /// <para>The region ID of the Internet Shared Bandwidth instance. You can call the DescribeRegions operation to query region IDs.</para>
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
