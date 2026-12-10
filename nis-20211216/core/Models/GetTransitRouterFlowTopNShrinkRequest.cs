// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetTransitRouterFlowTopNShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the member accounts.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public string AccountIdsShrink { get; set; }

        /// <summary>
        /// <para>The ID of the CEN bandwidth plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cenbwp-ia8kw1zjv4hyal****</para>
        /// </summary>
        [NameInMap("BandwithPackageId")]
        [Validation(Required=false)]
        public string BandwithPackageId { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a UNIX timestamp in milliseconds. The maximum time span for a single query is 24 hours.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373600099</para>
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
        /// <para>The traffic direction relative to the current region or IP address. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>in</b>: inbound traffic.</description></item>
        /// <item><description><b>out</b>: outbound traffic.</description></item>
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
        /// <para>The end time of the query. The value is a UNIX timestamp in milliseconds. The maximum time span for a single query is 24 hours.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239093000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The dimension by which to rank cross-region traffic. The value is case-sensitive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1Tuple</b>: ranks cross-region traffic by current region, Cloud Enterprise Network (CEN), and IP address.</description></item>
        /// <item><description><b>2Tuple</b>: ranks cross-region traffic by source and destination regions, and source and destination IP addresses.</description></item>
        /// <item><description><b>5Tuple</b>: ranks cross-region traffic by source and destination IP addresses, source and destination ports, and protocol.</description></item>
        /// <item><description><b>Cen</b>: ranks cross-region traffic by CEN instance.</description></item>
        /// <item><description><b>RegionPair</b>: ranks cross-region traffic by source and destination regions.</description></item>
        /// <item><description><b>Port</b>: ranks cross-region traffic by port.</description></item>
        /// <item><description><b>Protocol</b>: ranks cross-region traffic by protocol.</description></item>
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
        /// <para>The metric by which to sort data. Default value: Bytes, which indicates sorting by traffic volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bytes</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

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
        /// <para>The peer port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10869</para>
        /// </summary>
        [NameInMap("OtherPort")]
        [Validation(Required=false)]
        public string OtherPort { get; set; }

        /// <summary>
        /// <para>The peer region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ap-southeast-1</para>
        /// </summary>
        [NameInMap("OtherRegion")]
        [Validation(Required=false)]
        public string OtherRegion { get; set; }

        /// <summary>
        /// <para>The protocol number. All protocols are supported. You only need to configure this parameter when <b>GroupBy</b> is set to <b>5Tuple</b> or <b>Protocol</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The sorting order for traffic data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>desc</b>: descending order.</description></item>
        /// <item><description><b>asc</b>: ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The local IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.8.XX.XX</para>
        /// </summary>
        [NameInMap("ThisIp")]
        [Validation(Required=false)]
        public string ThisIp { get; set; }

        /// <summary>
        /// <para>The local port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("ThisPort")]
        [Validation(Required=false)]
        public string ThisPort { get; set; }

        /// <summary>
        /// <para>The current region, which is the region where <b>ThisIp</b> is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("ThisRegion")]
        [Validation(Required=false)]
        public string ThisRegion { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return. Default value: <b>10</b>. Maximum value: <b>100</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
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

    }

}
