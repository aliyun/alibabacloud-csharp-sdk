// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class AddResolverRuleRequest : TeaModel {
        /// <summary>
        /// <para>The list of self-managed DNS clusters associated with the forwarding rule.</para>
        /// </summary>
        [NameInMap("EdgeDnsClusters")]
        [Validation(Required=false)]
        public List<AddResolverRuleRequestEdgeDnsClusters> EdgeDnsClusters { get; set; }
        public class AddResolverRuleRequestEdgeDnsClusters : TeaModel {
            /// <summary>
            /// <para>The ID of the self-managed DNS cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ec-1234567890123456789</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the outbound endpoint. The outbound endpoint is used to forward DNS query traffic to the IP addresses specified in the destination IP address list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr****</para>
        /// </summary>
        [NameInMap("EndpointId")]
        [Validation(Required=false)]
        public string EndpointId { get; set; }

        /// <summary>
        /// <para>The IP addresses and ports of the external DNS system. The IP addresses and ports of the destination servers to which DNS query traffic is forwarded. You can specify up to <b>6</b> IP addresses and ports. Both private and private IP addresses are supported.</para>
        /// <remarks>
        /// <para>If the external DNS server you specify uses a private IP address and the ECS instances in the VPC of the outbound endpoint do not have private IP addresses, activate a NAT gateway and configure SNAT entries for the VPC NAT gateway.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ForwardIp")]
        [Validation(Required=false)]
        public List<AddResolverRuleRequestForwardIp> ForwardIp { get; set; }
        public class AddResolverRuleRequestForwardIp : TeaModel {
            /// <summary>
            /// <para>The IP address of the forwarding destination.</para>
            /// <remarks>
            /// <para>IP addresses in the following CIDR blocks are reserved for the system and cannot be configured as IP addresses of the external DNS system: 100.100.2.136 to 100.100.2.138, and 100.100.2.116 to 100.100.2.118.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.XX.XX</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The port number of the forwarding destination.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8080</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

        }

        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>zh: Chinese.</para>
        /// </description></item>
        /// <item><description><para>en: English.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: en.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the forwarding rule. Specify a name based on your business requirements and the business meaning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The type of the forwarding rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OUTBOUND: Forwards DNS queries to external IP addresses. Currently, this is the only supported value.<remarks>
        /// <para>You cannot change this value after the forwarding rule is created.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OUTBOUND</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The list of VPCs associated with the forwarding rule.</para>
        /// </summary>
        [NameInMap("Vpcs")]
        [Validation(Required=false)]
        public List<AddResolverRuleRequestVpcs> Vpcs { get; set; }
        public class AddResolverRuleRequestVpcs : TeaModel {
            /// <summary>
            /// <para>The ID of the region where the VPC resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shenzhen</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the VPC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1abcdefghijklmno</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The type of the VPC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("VpcType")]
            [Validation(Required=false)]
            public string VpcType { get; set; }

            /// <summary>
            /// <para>The ID of the user to which the VPC belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1344387</para>
            /// </summary>
            [NameInMap("VpcUserId")]
            [Validation(Required=false)]
            public long? VpcUserId { get; set; }

        }

        /// <summary>
        /// <para>The domain name (zone) for which DNS resolution requests need to be forwarded.</para>
        /// <remarks>
        /// <para>You cannot change this value after the forwarding rule is created.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("ZoneName")]
        [Validation(Required=false)]
        public string ZoneName { get; set; }

    }

}
