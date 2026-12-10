// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetNatTopNRequest : TeaModel {
        /// <summary>
        /// <para>The start timestamp in milliseconds for the metric query. If <b>EndTime</b> is not specified, the query returns data at the point in time specified by <b>BeginTime</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239092000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The end timestamp in milliseconds for the metric query. The maximum difference between <b>BeginTime</b> and <b>EndTime</b> cannot exceed 24 hours, which is <b>86400000</b> milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239093000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The IP address for which to query monitoring metrics. If the Ip parameter is specified, you do not need to specify <b>TopN</b> or <b>OrderBy</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.156.101</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>The instance ID of the NAT gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ngw-sample***</para>
        /// </summary>
        [NameInMap("NatGatewayId")]
        [Validation(Required=false)]
        public string NatGatewayId { get; set; }

        /// <summary>
        /// <para>The metric used to rank the real-time SNAT forwarding data of the NAT gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>InBps</b>: inbound traffic. Unit: bit/s.</description></item>
        /// <item><description><b>OutBps</b>: outbound traffic. Unit: bit/s.</description></item>
        /// <item><description><b>InPps</b>: inbound packet rate. Unit: packets per second.</description></item>
        /// <item><description><b>OutPps</b>: outbound packet rate. Unit: packets per second.</description></item>
        /// <item><description><b>NewSessionPerSecond</b>: New Connections. Unit: connections per second.</description></item>
        /// <item><description><b>ActiveSessionCount</b>: Concurrent Connections. Unit: connections.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>InBps</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The region ID of the NAT gateway instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The number of entries to return for the real-time SNAT forwarding data rankings of the NAT gateway. Valid values: <b>1 to 100</b>. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TopN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

    }

}
