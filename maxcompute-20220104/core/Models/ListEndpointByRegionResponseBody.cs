// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListEndpointByRegionResponseBody : TeaModel {
        /// <summary>
        /// <para>The MaxCompute service and Tunnel endpoints for various network types in the region.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListEndpointByRegionResponseBodyData Data { get; set; }
        public class ListEndpointByRegionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The MaxCompute service and Tunnel endpoints for the Alibaba Cloud product interconnect network. The API retains the classic field name.</para>
            /// </summary>
            [NameInMap("classic")]
            [Validation(Required=false)]
            public ListEndpointByRegionResponseBodyDataClassic Classic { get; set; }
            public class ListEndpointByRegionResponseBodyDataClassic : TeaModel {
                /// <summary>
                /// <para>The endpoint used to access the MaxCompute service over the Alibaba Cloud product interconnect network.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://service.cn-hangzhou-intranet.maxcompute.aliyun-inc.com/api">https://service.cn-hangzhou-intranet.maxcompute.aliyun-inc.com/api</a></para>
                /// </summary>
                [NameInMap("mcEndpoint")]
                [Validation(Required=false)]
                public string McEndpoint { get; set; }

                /// <summary>
                /// <para>The endpoint used for Tunnel data transfer over the Alibaba Cloud product interconnect network.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://dt.cn-hangzhou-intranet.maxcompute.aliyun-inc.com">https://dt.cn-hangzhou-intranet.maxcompute.aliyun-inc.com</a></para>
                /// </summary>
                [NameInMap("tunnelEndpoint")]
                [Validation(Required=false)]
                public string TunnelEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The MaxCompute service and Tunnel endpoints for the Internet.</para>
            /// </summary>
            [NameInMap("external")]
            [Validation(Required=false)]
            public ListEndpointByRegionResponseBodyDataExternal External { get; set; }
            public class ListEndpointByRegionResponseBodyDataExternal : TeaModel {
                /// <summary>
                /// <para>The endpoint for public network access to the MaxCompute service.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://service.cn-hangzhou.maxcompute.aliyun.com/api">https://service.cn-hangzhou.maxcompute.aliyun.com/api</a></para>
                /// </summary>
                [NameInMap("mcEndpoint")]
                [Validation(Required=false)]
                public string McEndpoint { get; set; }

                /// <summary>
                /// <para>The endpoint used for Tunnel data transfer over the Internet.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://dt.cn-hangzhou.maxcompute.aliyun.com">https://dt.cn-hangzhou.maxcompute.aliyun.com</a></para>
                /// </summary>
                [NameInMap("tunnelEndpoint")]
                [Validation(Required=false)]
                public string TunnelEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The ID of the MaxCompute region to which these endpoints belong.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The MaxCompute service and Tunnel endpoints for Virtual Private Cloud (VPC).</para>
            /// </summary>
            [NameInMap("vpc")]
            [Validation(Required=false)]
            public ListEndpointByRegionResponseBodyDataVpc Vpc { get; set; }
            public class ListEndpointByRegionResponseBodyDataVpc : TeaModel {
                /// <summary>
                /// <para>The endpoint used to access the MaxCompute service over a VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://service.cn-hangzhou-vpc.maxcompute.aliyun-inc.com/api">https://service.cn-hangzhou-vpc.maxcompute.aliyun-inc.com/api</a></para>
                /// </summary>
                [NameInMap("mcEndpoint")]
                [Validation(Required=false)]
                public string McEndpoint { get; set; }

                /// <summary>
                /// <para>The endpoint used for Tunnel data transfer over a VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://dt.cn-hangzhou-vpc.maxcompute.aliyun-inc.com">https://dt.cn-hangzhou-vpc.maxcompute.aliyun-inc.com</a></para>
                /// </summary>
                [NameInMap("tunnelEndpoint")]
                [Validation(Required=false)]
                public string TunnelEndpoint { get; set; }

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
        /// <para>The HTTP status code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EFAB5AA9-394A-5B28-81FB-A32F03C4DD13</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
