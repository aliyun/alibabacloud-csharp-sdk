// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetVbrFlowTopNShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the member accounts.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public string AccountIdsShrink { get; set; }

        /// <summary>
        /// <para>The ID of the CEN connection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tr-attach-dnv870gmqzmb5u****</para>
        /// </summary>
        [NameInMap("AttachmentId")]
        [Validation(Required=false)]
        public string AttachmentId { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a UNIX timestamp in milliseconds. You can query data within a maximum time span of 24 hours.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239092000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The CEN instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cen-ia8kw1zjv4hyal****</para>
        /// </summary>
        [NameInMap("CenId")]
        [Validation(Required=false)]
        public string CenId { get; set; }

        /// <summary>
        /// <para>The cloud IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>112.74.XX.XX</para>
        /// </summary>
        [NameInMap("CloudIp")]
        [Validation(Required=false)]
        public string CloudIp { get; set; }

        /// <summary>
        /// <para>The cloud port number.</para>
        /// <remarks>
        /// <para>You only need to configure this parameter when <b>GroupBy</b> is set to <b>CloudPort</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>443</para>
        /// </summary>
        [NameInMap("CloudPort")]
        [Validation(Required=false)]
        public string CloudPort { get; set; }

        /// <summary>
        /// <para>The traffic direction for the current region or IP address. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>in</b>: Traffic from the data center to Alibaba Cloud.</description></item>
        /// <item><description><b>out</b>: Traffic from Alibaba Cloud to the data center.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>in</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a UNIX timestamp in milliseconds. You can query data within a maximum time span of 24 hours.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239093000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The dimension for ranking hybrid cloud traffic. This parameter is case-sensitive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1Tuple</b>: Queries the ranking by Cloud Enterprise Network (CEN), connection, Virtual Border Router (VBR), and IP address dimensions in hybrid cloud traffic.</description></item>
        /// <item><description><b>2Tuple</b>: Queries the ranking by the source and destination IP address dimensions in hybrid cloud traffic.</description></item>
        /// <item><description><b>5Tuple</b>: Queries the ranking by the source and destination IP addresses, source and destination ports, and protocol dimensions in hybrid cloud traffic.</description></item>
        /// <item><description><b>CloudPort</b>: Queries the ranking by the cloud port dimension in hybrid cloud traffic.</description></item>
        /// <item><description><b>OtherPort</b>: Queries the ranking by the data center port dimension in hybrid cloud traffic.</description></item>
        /// <item><description><b>Protocol</b>: Queries the ranking by the protocol dimension in hybrid cloud traffic.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1Tuple</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public string GroupBy { get; set; }

        /// <summary>
        /// <para>The metric used to sort the data. Default value: <b>Bytes</b>, which indicates that the data is sorted by traffic volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bytes</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The data center IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>122.112.XX.XX</para>
        /// </summary>
        [NameInMap("OtherIp")]
        [Validation(Required=false)]
        public string OtherIp { get; set; }

        /// <summary>
        /// <para>The data center port number.</para>
        /// <remarks>
        /// <para>You only need to configure this parameter when <b>GroupBy</b> is set to <b>OtherPort</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>40002</para>
        /// </summary>
        [NameInMap("OtherPort")]
        [Validation(Required=false)]
        public string OtherPort { get; set; }

        /// <summary>
        /// <para>The protocol number. Common protocol numbers include: 1 (ICMP), 4 (IP), 6 (TCP), 17 (UDP), and 41 (IPv6).</para>
        /// <remarks>
        /// <para>All protocols are supported. You only need to configure this parameter when <b>GroupBy</b> is set to <b>5Tuple</b> or <b>Protocol</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The cloud region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>desc</b>: Descending order.</description></item>
        /// <item><description><b>asc</b>: Ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The number of top-ranked entries to display. Default value: <b>10</b>, which indicates that the top 10 entries are displayed. Maximum value: <b>100</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TopN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the multi-account management feature. Default value: <b>false</b>, which indicates that the feature is not used. </para>
        /// <remarks>
        /// <para>The multi-account management feature is disabled by default. To use this feature, contact your account manager to apply for permissions.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseMultiAccount")]
        [Validation(Required=false)]
        public bool? UseMultiAccount { get; set; }

        /// <summary>
        /// <para>The VBR instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vbr-k1atj46citwuek42j****</para>
        /// </summary>
        [NameInMap("VirtualBorderRouterId")]
        [Validation(Required=false)]
        public string VirtualBorderRouterId { get; set; }

    }

}
