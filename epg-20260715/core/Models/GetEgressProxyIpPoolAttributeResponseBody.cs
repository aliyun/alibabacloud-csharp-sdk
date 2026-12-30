// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class GetEgressProxyIpPoolAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The address type of the egress proxy IP pool. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Intranet</b>: private IP address. Only private IPv4 addresses (PrivateIpv4Address) within a vSwitch can be added.</para>
        /// </description></item>
        /// <item><description><para><b>Internet</b>: public IP address. Only elastic IP addresses (EipAllocationId) can be added.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Intranet</para>
        /// </summary>
        [NameInMap("AddressType")]
        [Validation(Required=false)]
        public string AddressType { get; set; }

        /// <summary>
        /// <para>The time when the egress proxy IP pool was created. The time is displayed in UTC in the <c>YYYY-MM-DDThh:mm:ssZ</c> format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-07-02T02:49:05Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the egress proxy IP pool. The description must be 2 to 256 characters in length and can contain Chinese characters and letters. It can also contain digits, commas (,), periods (.), semicolons (;), forward slashes (/), at signs (@), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy gateway to which the egress proxy IP pool belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epg-gw80bb6a94f835db****</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayId")]
        [Validation(Required=false)]
        public string EgressProxyGatewayId { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy IP pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eppool-gw80d96a96ca0b00****</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolId")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy IP pool. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolName")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolName { get; set; }

        /// <summary>
        /// <para>The hash factor used for consistent hashing scheduling. This parameter is returned only when the Scheduler parameter is set to ConsistentHash. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>SourceIP</b>: source IP address.</para>
        /// </description></item>
        /// <item><description><para><b>FiveTuple</b>: 5-tuple.</para>
        /// </description></item>
        /// <item><description><para><b>HttpHeader</b>: HTTP request header.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SourceIP</para>
        /// </summary>
        [NameInMap("HashFactor")]
        [Validation(Required=false)]
        public string HashFactor { get; set; }

        /// <summary>
        /// <para>The name of the custom hash request header. This parameter is returned only when the HashFactor parameter is set to HttpHeader.</para>
        /// 
        /// <b>Example:</b>
        /// <para>X-Forwarded-For</para>
        /// </summary>
        [NameInMap("HashHeaderName")]
        [Validation(Required=false)]
        public string HashHeaderName { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A05AB8-D4FC-5B68-B645-5BA513A94F36</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The scheduling algorithm for egress IP addresses, which determines how an egress IP address is selected from the IP pool. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Random</b>: random scheduling.</para>
        /// </description></item>
        /// <item><description><para><b>ConsistentHash</b>: consistent hashing. If this value is used, the hash factor HashFactor is also returned.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Random</para>
        /// </summary>
        [NameInMap("Scheduler")]
        [Validation(Required=false)]
        public string Scheduler { get; set; }

        /// <summary>
        /// <para>The status of the egress proxy IP pool. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Provisioning</b>: The pool is being created.</para>
        /// </description></item>
        /// <item><description><para><b>Available</b>: The pool is available.</para>
        /// </description></item>
        /// <item><description><para><b>Configuring</b>: The pool is being reconfigured.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<GetEgressProxyIpPoolAttributeResponseBodyTags> Tags { get; set; }
        public class GetEgressProxyIpPoolAttributeResponseBodyTags : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length, cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. The value can be up to 256 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The list of zone and vSwitch mappings for the egress proxy IP pool, including the IP addresses in each zone.</para>
        /// </summary>
        [NameInMap("ZoneMappings")]
        [Validation(Required=false)]
        public List<GetEgressProxyIpPoolAttributeResponseBodyZoneMappings> ZoneMappings { get; set; }
        public class GetEgressProxyIpPoolAttributeResponseBodyZoneMappings : TeaModel {
            /// <summary>
            /// <para>The list of IP addresses in the zone.</para>
            /// </summary>
            [NameInMap("IpAddresses")]
            [Validation(Required=false)]
            public List<GetEgressProxyIpPoolAttributeResponseBodyZoneMappingsIpAddresses> IpAddresses { get; set; }
            public class GetEgressProxyIpPoolAttributeResponseBodyZoneMappingsIpAddresses : TeaModel {
                /// <summary>
                /// <para>The ID of the elastic IP address (EIP) instance. This parameter is returned when the AddressType parameter is set to Internet.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eip-2zep1zbmxnvoyt1vsj****</para>
                /// </summary>
                [NameInMap("EipAllocationId")]
                [Validation(Required=false)]
                public string EipAllocationId { get; set; }

                /// <summary>
                /// <para>The private IPv4 address. When the AddressType parameter is set to Intranet, this is a private IPv4 address within the vSwitch CIDR block.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.10.1</para>
                /// </summary>
                [NameInMap("PrivateIpv4Address")]
                [Validation(Required=false)]
                public string PrivateIpv4Address { get; set; }

                /// <summary>
                /// <para>The public IPv4 address. When the AddressType parameter is set to Internet, this is the public IPv4 address that corresponds to the elastic IP address (EIP).</para>
                /// 
                /// <b>Example:</b>
                /// <para>48.101.2.1</para>
                /// </summary>
                [NameInMap("PublicIpv4Address")]
                [Validation(Required=false)]
                public string PublicIpv4Address { get; set; }

            }

            /// <summary>
            /// <para>The ID of the vSwitch that corresponds to the zone. Private IPv4 addresses are allocated from the CIDR block of this vSwitch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-uf64h3tjn2xsd94mb****</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <para>The zone ID. You can call the DescribeZones operation to query information about zones in a region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-guangzhou-b</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
