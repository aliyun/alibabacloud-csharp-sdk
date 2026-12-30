// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class AddIpAddressesToEgressProxyIpPoolRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value, but you must ensure that it is unique among different requests. The client token can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>Note: If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request is unique.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Sends a precheck request. The system does not add IP addresses to the egress IP address pool. The system checks items such as whether the required parameters are specified, the request format, and the service limits. If the request fails the precheck, the corresponding error is returned. If the request passes the precheck, the DryRunOperation error code is returned.</description></item>
        /// <item><description>false (default): Sends a regular request. If the request passes the precheck, the HTTP 2xx status code is returned and the operation is performed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy IP address pool to which you want to add IP addresses.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eppool-gw80606a59ecc10****</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolId")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolId { get; set; }

        /// <summary>
        /// <para>The zone mappings, which are used to specify the zones in which you want to add IP addresses and the IP addresses to be added. The zones must be existing zones of the egress proxy IP address pool.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ZoneMappings")]
        [Validation(Required=false)]
        public List<AddIpAddressesToEgressProxyIpPoolRequestZoneMappings> ZoneMappings { get; set; }
        public class AddIpAddressesToEgressProxyIpPoolRequestZoneMappings : TeaModel {
            /// <summary>
            /// <para>The list of IP addresses to be added.</para>
            /// </summary>
            [NameInMap("IpAddresses")]
            [Validation(Required=false)]
            public List<AddIpAddressesToEgressProxyIpPoolRequestZoneMappingsIpAddresses> IpAddresses { get; set; }
            public class AddIpAddressesToEgressProxyIpPoolRequestZoneMappingsIpAddresses : TeaModel {
                /// <summary>
                /// <para>The ID of the elastic IP address (EIP). Specify this parameter only when the address type (AddressType) of the IP address pool is Internet.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eip-2zep1zbmxnvoyt1vsj****</para>
                /// </summary>
                [NameInMap("EipAllocationId")]
                [Validation(Required=false)]
                public string EipAllocationId { get; set; }

                /// <summary>
                /// <para>The private IPv4 address. The address must be an active address within the vSwitch CIDR block. Specify this parameter only when the address type (AddressType) of the IP address pool is Intranet.</para>
                /// 
                /// <b>Example:</b>
                /// <para>172.16.1.1</para>
                /// </summary>
                [NameInMap("PrivateIpv4Address")]
                [Validation(Required=false)]
                public string PrivateIpv4Address { get; set; }

            }

            /// <summary>
            /// <para>The number of private IPv4 addresses to be automatically allocated. This parameter takes effect only when the address type (AddressType) of the IP address pool is Intranet. The system automatically allocates the specified number of active private IPv4 addresses in the vSwitch that corresponds to the zone.</para>
            /// <remarks>
            /// <para>Note: For each zone mapping of a private IP address pool, you must specify at least one of PrivateIpv4Address in IpAddresses and IpCount. If you specify both PrivateIpv4Address in IpAddresses and IpCount, the number of specified PrivateIpv4Address values cannot exceed the value of IpCount.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("IpCount")]
            [Validation(Required=false)]
            public int? IpCount { get; set; }

            /// <summary>
            /// <para>The zone ID. The zone must be an existing zone of the egress proxy IP address pool.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-g</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
