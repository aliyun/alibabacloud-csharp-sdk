// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class DescribeL7RsPolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The back-to-origin parameter information.</para>
        /// </summary>
        [NameInMap("Attributes")]
        [Validation(Required=false)]
        public List<DescribeL7RsPolicyResponseBodyAttributes> Attributes { get; set; }
        public class DescribeL7RsPolicyResponseBodyAttributes : TeaModel {
            /// <summary>
            /// <para>The back-to-origin parameters.</para>
            /// </summary>
            [NameInMap("Attribute")]
            [Validation(Required=false)]
            public DescribeL7RsPolicyResponseBodyAttributesAttribute Attribute { get; set; }
            public class DescribeL7RsPolicyResponseBodyAttributesAttribute : TeaModel {
                /// <summary>
                /// <para>The timeout period for new connections.
                /// Valid values: <b>1</b> to <b>10</b> seconds. Default value: <b>5</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("ConnectTimeout")]
                [Validation(Required=false)]
                public int? ConnectTimeout { get; set; }

                /// <summary>
                /// <para>The failure timeout period, in seconds. If the addresses of the origin server have failed more than <b>MaxFails</b> times, the Settings of the addresses of the origin server are set to down for the <b>FailTimeout</b> period. The final value is the maximum of <b>ConnectTimeout</b> and <b>FailTimeout</b>.
                /// Valid values: <b>1</b> to <b>3600</b> seconds. Default value: <b>10</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("FailTimeout")]
                [Validation(Required=false)]
                public int? FailTimeout { get; set; }

                /// <summary>
                /// <para>The maximum number of failures for health checks.
                /// Valid values: <b>1</b> to <b>10</b>. Default value: <b>3</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("MaxFails")]
                [Validation(Required=false)]
                public int? MaxFails { get; set; }

                /// <summary>
                /// <para>The primary/secondary attribute flag. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>active</b>: primary.</description></item>
                /// <item><description><b>backup</b>: secondary.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The read connection timeout period.
                /// Valid values: <b>10</b> to <b>300</b> seconds. Default value: <b>120</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("ReadTimeout")]
                [Validation(Required=false)]
                public int? ReadTimeout { get; set; }

                /// <summary>
                /// <para>The write connection timeout period.
                /// Valid values: <b>10</b> to <b>300</b> seconds. Default value: <b>120</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("SendTimeout")]
                [Validation(Required=false)]
                public int? SendTimeout { get; set; }

                /// <summary>
                /// <para>The weight of the server. This parameter takes effect only when the round-robin algorithm (<b>ProxyMode</b> is set to <b>rr</b>) or the IP hash algorithm (<b>ProxyMode</b> is set to <b>ip_hash</b>) is used.</para>
                /// <para>Valid values: <b>1</b> to <b>100</b>. Default value: <b>100</b>. A server with a higher weight receives more requests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Weight")]
                [Validation(Required=false)]
                public int? Weight { get; set; }

            }

            /// <summary>
            /// <para>The address of the origin server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.<em><b>.</b></em>.1</para>
            /// </summary>
            [NameInMap("RealServer")]
            [Validation(Required=false)]
            public string RealServer { get; set; }

            /// <summary>
            /// <para>The address type of the origin server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: IP address.</description></item>
            /// <item><description><b>1</b>: domain name.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RsType")]
            [Validation(Required=false)]
            public int? RsType { get; set; }

        }

        /// <summary>
        /// <para>The load balancing algorithm for back-to-origin requests. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ip_hash</b>: the IP hash algorithm. Requests are mapped based on the source IP addresses. All requests from the same IP address are forwarded to the same origin server.</description></item>
        /// <item><description><b>rr</b>: the polling algorithm. The system will allocate all requests to different origin servers in turn.</description></item>
        /// <item><description><b>least_time</b>: the least time algorithm. This algorithm uses intelligent DNS parse capabilities to ensure the shortest latency for service traffic across the entire link from the protection node to the origin server.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>rr</para>
        /// </summary>
        [NameInMap("ProxyMode")]
        [Validation(Required=false)]
        public string ProxyMode { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9E7F6B2C-03F2-462F-9076-B782CF0DD502</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The maximum read and write connection timeout period for the current user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("RsAttrRwTimeoutMax")]
        [Validation(Required=false)]
        public long? RsAttrRwTimeoutMax { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable back-to-origin retries. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: enabled.</description></item>
        /// <item><description><b>0</b>: disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("UpstreamRetry")]
        [Validation(Required=false)]
        public int? UpstreamRetry { get; set; }

    }

}
