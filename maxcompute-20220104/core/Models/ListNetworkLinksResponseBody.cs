// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListNetworkLinksResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListNetworkLinksResponseBodyData Data { get; set; }
        public class ListNetworkLinksResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of network link information.</para>
            /// </summary>
            [NameInMap("networkLinkInfoList")]
            [Validation(Required=false)]
            public List<ListNetworkLinksResponseBodyDataNetworkLinkInfoList> NetworkLinkInfoList { get; set; }
            public class ListNetworkLinksResponseBodyDataNetworkLinkInfoList : TeaModel {
                /// <summary>
                /// <para>The creation time of the network connectivity. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1661914382000</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The name of the network link.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analytics-vpc-link</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The network configuration of the pass-through network connectivity, including the vSwitch and security group. To retrieve this configuration, invoke GetNetworkLink.</para>
                /// </summary>
                [NameInMap("passthroughProperties")]
                [Validation(Required=false)]
                public ListNetworkLinksResponseBodyDataNetworkLinkInfoListPassthroughProperties PassthroughProperties { get; set; }
                public class ListNetworkLinksResponseBodyDataNetworkLinkInfoListPassthroughProperties : TeaModel {
                    /// <summary>
                    /// <para>The security group in the selected VPC.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-2ze9v7m3p6k8x4t1s2ab</para>
                    /// </summary>
                    [NameInMap("securityGroup")]
                    [Validation(Required=false)]
                    public string SecurityGroup { get; set; }

                    /// <summary>
                    /// <para>The vSwitch ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vsw-2ze9v7m3p6k8x4t1s2ab</para>
                    /// </summary>
                    [NameInMap("vSwitchId")]
                    [Validation(Required=false)]
                    public string VSwitchId { get; set; }

                }

                /// <summary>
                /// <para>The region ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-beijing</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The configuration of the reverse access network connectivity, including the destination address and active zone. To retrieve this configuration, invoke GetNetworkLink.</para>
                /// </summary>
                [NameInMap("reverseaccessProperties")]
                [Validation(Required=false)]
                public ListNetworkLinksResponseBodyDataNetworkLinkInfoListReverseaccessProperties ReverseaccessProperties { get; set; }
                public class ListNetworkLinksResponseBodyDataNetworkLinkInfoListReverseaccessProperties : TeaModel {
                    /// <summary>
                    /// <para>The destination IP address or domain name and port for reverse access. Multiple destinations are separated by semicolons.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>192.0.2.10:443</para>
                    /// </summary>
                    [NameInMap("target")]
                    [Validation(Required=false)]
                    public string Target { get; set; }

                    /// <summary>
                    /// <para>The zone ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-beijing-a</para>
                    /// </summary>
                    [NameInMap("zoneId")]
                    [Validation(Required=false)]
                    public string ZoneId { get; set; }

                }

                /// <summary>
                /// <para>The status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The network type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PASSTHROUGH</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The ID of the VPC associated with the network connectivity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-2ze9v7m3p6k8x4t1s2ab</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
