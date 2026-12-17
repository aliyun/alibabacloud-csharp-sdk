// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class UpdateResolverRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the endpoint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr****</para>
        /// </summary>
        [NameInMap("EndpointId")]
        [Validation(Required=false)]
        public string EndpointId { get; set; }

        /// <summary>
        /// <para>The list of IP addresses and ports of external DNS servers. These are the IP addresses and ports of the destination servers to which DNS query traffic is forwarded. You can specify up to six destination servers. Both private and public IP addresses are supported.</para>
        /// <remarks>
        /// <para>If the specified external DNS server uses a public IP address and the ECS instances in the VPC of your outbound endpoint are not assigned public IP addresses, activate NAT Gateway and create and manage SNAT entries for the VPC NAT gateway.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ForwardIp")]
        [Validation(Required=false)]
        public List<UpdateResolverRuleRequestForwardIp> ForwardIp { get; set; }
        public class UpdateResolverRuleRequestForwardIp : TeaModel {
            /// <summary>
            /// <para>The destination IP address for forwarding.</para>
            /// <remarks>
            /// <para>IP addresses in the following ranges are reserved for the system and cannot be configured as IP addresses of the external DNS system:
            ///  100.100.2.136-100.100.2.138
            ///  100.100.2.116-100.100.2.118</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.XX.XX</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The port number of the destination IP address for forwarding.</para>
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
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.
        /// Default value: en.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the forwarding rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ForwardingRule-test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The list of priority forwarding configurations.</para>
        /// </summary>
        [NameInMap("PriorityForwardConfigs")]
        [Validation(Required=false)]
        public List<UpdateResolverRuleRequestPriorityForwardConfigs> PriorityForwardConfigs { get; set; }
        public class UpdateResolverRuleRequestPriorityForwardConfigs : TeaModel {
            /// <summary>
            /// <para>The list of DNS over HTTPS (DoH) service addresses provided by Alibaba Cloud DNS.</para>
            /// </summary>
            [NameInMap("AlidnsServiceAddresses")]
            [Validation(Required=false)]
            public List<string> AlidnsServiceAddresses { get; set; }

            /// <summary>
            /// <para>The list of custom DoH service addresses.</para>
            /// </summary>
            [NameInMap("CustomAddresses")]
            [Validation(Required=false)]
            public List<string> CustomAddresses { get; set; }

            /// <summary>
            /// <para>The enabling status of the priority forwarding configuration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>enable: Enabled.</description></item>
            /// <item><description>disable: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enable</para>
            /// </summary>
            [NameInMap("EnableStatus")]
            [Validation(Required=false)]
            public string EnableStatus { get; set; }

            /// <summary>
            /// <para>The priority of the priority forwarding configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

            /// <summary>
            /// <para>The protocol used for priority forwarding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>doh</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The ID of the forwarding rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr****</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public string RuleId { get; set; }

    }

}
