// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetInternetTupleResponseBody : TeaModel {
        /// <summary>
        /// <para>The ranked list of Internet traffic details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetInternetTupleResponseBodyData> Data { get; set; }
        public class GetInternetTupleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The access point where traffic enters Alibaba Cloud. </para>
            /// <remarks>
            /// <para>This parameter is valid only when <b>InstanceId</b> is an Anycast elastic IP address.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hongkong-pop</para>
            /// </summary>
            [NameInMap("AccessRegion")]
            [Validation(Required=false)]
            public string AccessRegion { get; set; }

            /// <summary>
            /// <para>The data timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1684373600099</para>
            /// </summary>
            [NameInMap("BeginTime")]
            [Validation(Required=false)]
            public string BeginTime { get; set; }

            /// <summary>
            /// <para>The traffic volume in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>88</para>
            /// </summary>
            [NameInMap("ByteCount")]
            [Validation(Required=false)]
            public double? ByteCount { get; set; }

            /// <summary>
            /// <para>The city on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hangzhou</para>
            /// </summary>
            [NameInMap("CloudCity")]
            [Validation(Required=false)]
            public string CloudCity { get; set; }

            /// <summary>
            /// <para>The country or region on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China</para>
            /// </summary>
            [NameInMap("CloudCountry")]
            [Validation(Required=false)]
            public string CloudCountry { get; set; }

            /// <summary>
            /// <para>The IP address on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>112.74.XX.XX</para>
            /// </summary>
            [NameInMap("CloudIp")]
            [Validation(Required=false)]
            public string CloudIp { get; set; }

            /// <summary>
            /// <para>The Internet service provider (ISP) on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China Mobile</para>
            /// </summary>
            [NameInMap("CloudIsp")]
            [Validation(Required=false)]
            public string CloudIsp { get; set; }

            /// <summary>
            /// <para>The port on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>443</para>
            /// </summary>
            [NameInMap("CloudPort")]
            [Validation(Required=false)]
            public string CloudPort { get; set; }

            /// <summary>
            /// <para>The product code of the instance associated with the Alibaba Cloud IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EIP</para>
            /// </summary>
            [NameInMap("CloudProduct")]
            [Validation(Required=false)]
            public string CloudProduct { get; set; }

            /// <summary>
            /// <para>The province on the Alibaba Cloud side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhejiang</para>
            /// </summary>
            [NameInMap("CloudProvince")]
            [Validation(Required=false)]
            public string CloudProvince { get; set; }

            /// <summary>
            /// <para>The traffic direction. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>in</b>: Inbound traffic to Alibaba Cloud. </description></item>
            /// <item><description><b>out</b>: Outbound traffic from Alibaba Cloud.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>in</para>
            /// </summary>
            [NameInMap("Direction")]
            [Validation(Required=false)]
            public string Direction { get; set; }

            /// <summary>
            /// <para>The inbound traffic volume to Alibaba Cloud. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>88</para>
            /// </summary>
            [NameInMap("InByteCount")]
            [Validation(Required=false)]
            public double? InByteCount { get; set; }

            /// <summary>
            /// <para>The number of inbound out-of-order packets to Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("InOutOrderCount")]
            [Validation(Required=false)]
            public double? InOutOrderCount { get; set; }

            /// <summary>
            /// <para>The number of inbound traffic packets to Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>33</para>
            /// </summary>
            [NameInMap("InPacketCount")]
            [Validation(Required=false)]
            public double? InPacketCount { get; set; }

            /// <summary>
            /// <para>The number of inbound retransmitted packets to Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("InRetranCount")]
            [Validation(Required=false)]
            public double? InRetranCount { get; set; }

            /// <summary>
            /// <para>The instance ID associated with the Alibaba Cloud IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eip-sample*</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The peer city. This value is mostly empty when <b>OtherCountry</b> is outside China.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Austin</para>
            /// </summary>
            [NameInMap("OtherCity")]
            [Validation(Required=false)]
            public string OtherCity { get; set; }

            /// <summary>
            /// <para>The peer country or region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>United States</para>
            /// </summary>
            [NameInMap("OtherCountry")]
            [Validation(Required=false)]
            public string OtherCountry { get; set; }

            /// <summary>
            /// <para>The peer IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>122.112.XX.XX</para>
            /// </summary>
            [NameInMap("OtherIp")]
            [Validation(Required=false)]
            public string OtherIp { get; set; }

            /// <summary>
            /// <para>The peer ISP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>amazon.com</para>
            /// </summary>
            [NameInMap("OtherIsp")]
            [Validation(Required=false)]
            public string OtherIsp { get; set; }

            /// <summary>
            /// <para>The peer port.</para>
            /// 
            /// <b>Example:</b>
            /// <para>40002</para>
            /// </summary>
            [NameInMap("OtherPort")]
            [Validation(Required=false)]
            public string OtherPort { get; set; }

            /// <summary>
            /// <para>The product associated with the peer IP address. This value is empty if the IP address is not on Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("OtherProduct")]
            [Validation(Required=false)]
            public string OtherProduct { get; set; }

            /// <summary>
            /// <para>The peer province. This value is mostly empty when <b>OtherCountry</b> is outside China.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Texas</para>
            /// </summary>
            [NameInMap("OtherProvince")]
            [Validation(Required=false)]
            public string OtherProvince { get; set; }

            /// <summary>
            /// <para>The outbound traffic volume from Alibaba Cloud. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>66</para>
            /// </summary>
            [NameInMap("OutByteCount")]
            [Validation(Required=false)]
            public double? OutByteCount { get; set; }

            /// <summary>
            /// <para>The number of out-of-order packets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("OutOrderCount")]
            [Validation(Required=false)]
            public double? OutOrderCount { get; set; }

            /// <summary>
            /// <para>The number of outbound out-of-order packets from Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("OutOutOrderCount")]
            [Validation(Required=false)]
            public double? OutOutOrderCount { get; set; }

            /// <summary>
            /// <para>The number of outbound traffic packets from Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22</para>
            /// </summary>
            [NameInMap("OutPacketCount")]
            [Validation(Required=false)]
            public double? OutPacketCount { get; set; }

            /// <summary>
            /// <para>The number of outbound retransmitted packets from Alibaba Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("OutRetranCount")]
            [Validation(Required=false)]
            public double? OutRetranCount { get; set; }

            /// <summary>
            /// <para>The number of traffic packets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>66</para>
            /// </summary>
            [NameInMap("PacketCount")]
            [Validation(Required=false)]
            public double? PacketCount { get; set; }

            /// <summary>
            /// <para>The protocol number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The retransmission rate of TCP packets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1</para>
            /// </summary>
            [NameInMap("RetransmitRate")]
            [Validation(Required=false)]
            public double? RetransmitRate { get; set; }

            /// <summary>
            /// <para>The round-trip time (RTT). Unit: us.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("Rtt")]
            [Validation(Required=false)]
            public double? Rtt { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D5E98683-355B-5867-8D3D-A24755F6895B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
