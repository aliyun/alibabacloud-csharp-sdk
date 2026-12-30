// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class CreateEgressProxyIpPoolRequest : TeaModel {
        /// <summary>
        /// <para>The address type of the egress proxy IP pool. The address type cannot be modified after creation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Intranet</b>: private network address. Only private network IPv4 addresses (PrivateIpv4Address) in a vSwitch are supported.</para>
        /// </description></item>
        /// <item><description><para><b>Internet</b>: public IP address. Only elastic IP addresses (EipAllocationId) are supported.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Intranet</para>
        /// </summary>
        [NameInMap("AddressType")]
        [Validation(Required=false)]
        public string AddressType { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value, but you must ensure that it is unique among different requests. The ClientToken parameter supports only ASCII characters.</para>
        /// <remarks>
        /// <para>Note If you do not specify this parameter, the system automatically uses the RequestId of the API request as the ClientToken. The RequestId of each API request is different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the egress proxy address pool. The description must be 2 to 256 characters in length and can contain Chinese characters, letters, digits, commas (,), periods (.), semicolons (;), forward slashes (/), at signs (@), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testIpPool</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run on the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: performs a dry run and does not create the egress proxy IP pool. The system checks whether the required parameters are specified, the request format is valid, and the service limits are met. If the request fails the dry run, an error message is returned. If the request passes the dry run, the DryRunOperation error code is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): performs a dry run and sends the request. If the request passes the dry run, an HTTP 2xx status code is returned and the operation is performed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy gateway to which the egress proxy IP pool belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epg-gw80bb6a94f835db****</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayId")]
        [Validation(Required=false)]
        public string EgressProxyGatewayId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy address pool. The name must be 2 to 128 characters in length. It must start with a letter or a Chinese character and can contain digits, periods (.), underscores (_), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testIpPool</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolName")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolName { get; set; }

        /// <summary>
        /// <para>The hash factor used for consistent hash scheduling. This parameter is required when the Scheduler parameter is set to ConsistentHash. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>SourceIP</b>: source IP address.</para>
        /// </description></item>
        /// <item><description><para><b>FiveTuple</b>: 5-tuple.</para>
        /// </description></item>
        /// <item><description><para><b>HttpHeader</b>: HTTP request header. If this value is used, you must also specify the corresponding HTTP request header name.</para>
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
        /// <para>The name of the custom hash request header. This parameter is required when the HashFactor parameter is set to HttpHeader. The name must be 1 to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>X-Forwarded-For</para>
        /// </summary>
        [NameInMap("HashHeaderName")]
        [Validation(Required=false)]
        public string HashHeaderName { get; set; }

        /// <summary>
        /// <para>The scheduling algorithm for egress IP addresses, which specifies how an egress IP address is selected from the IP pool. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Random</b> (default): random scheduling.</para>
        /// </description></item>
        /// <item><description><para><b>ConsistentHash</b>: consistent hashing. If this value is used, you must specify the HashFactor parameter.</para>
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
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateEgressProxyIpPoolRequestTag> Tag { get; set; }
        public class CreateEgressProxyIpPoolRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epg</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. The value can be up to 256 characters in length, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The mappings between zones and vSwitches, which are used to specify the zones, vSwitches, and IP addresses for the deployment of the egress proxy IP pool.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ZoneMappings")]
        [Validation(Required=false)]
        public List<CreateEgressProxyIpPoolRequestZoneMappings> ZoneMappings { get; set; }
        public class CreateEgressProxyIpPoolRequestZoneMappings : TeaModel {
            /// <summary>
            /// <para>The list of IP addresses. You can specify up to 100 IP addresses for each zone.</para>
            /// <list type="bullet">
            /// <item><description><para>If the AddressType parameter is set to Internet (public IP address), specify EipAllocationId.</para>
            /// </description></item>
            /// <item><description><para>If the AddressType parameter is set to Intranet (private network address), specify PrivateIpv4Address.</para>
            /// </description></item>
            /// </list>
            /// </summary>
            [NameInMap("IpAddresses")]
            [Validation(Required=false)]
            public List<CreateEgressProxyIpPoolRequestZoneMappingsIpAddresses> IpAddresses { get; set; }
            public class CreateEgressProxyIpPoolRequestZoneMappingsIpAddresses : TeaModel {
                /// <summary>
                /// <para>The ID of the elastic IP address (EIP) instance. Specify this parameter only when the AddressType parameter is set to Internet.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eip-2zep1zbmxnvoyt1vs****</para>
                /// </summary>
                [NameInMap("EipAllocationId")]
                [Validation(Required=false)]
                public string EipAllocationId { get; set; }

                /// <summary>
                /// <para>The private network IPv4 address. The address must be an active address in the vSwitch CIDR block. Specify this parameter only when the AddressType parameter is set to Intranet.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.10.1</para>
                /// </summary>
                [NameInMap("PrivateIpv4Address")]
                [Validation(Required=false)]
                public string PrivateIpv4Address { get; set; }

            }

            /// <summary>
            /// <para>The number of private IPv4 addresses to be automatically allocated. This parameter takes effect only when the AddressType parameter is set to Intranet. The system automatically allocates the specified number of private IPv4 addresses in the vSwitch corresponding to the zone.</para>
            /// <remarks>
            /// <para>Note If you specify both PrivateIpv4Address in IpAddresses and IpCount, the number of specified PrivateIpv4Address values cannot exceed the value of IpCount.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("IpCount")]
            [Validation(Required=false)]
            public int? IpCount { get; set; }

            /// <summary>
            /// <para>The ID of the vSwitch corresponding to the zone. Private IPv4 addresses are allocated from the CIDR block of the vSwitch.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-0jl8x3ridfqbikax5o****</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <para>The zone ID. You can call the DescribeZones operation to query the zone information corresponding to the zone ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai-b</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
