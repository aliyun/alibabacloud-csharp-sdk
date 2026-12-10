// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetInternetTupleShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of IDs of the member accounts.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public List<long?> AccountIds { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373600099</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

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
        /// <para>The list of cloud IP addresses for batch filtering.</para>
        /// </summary>
        [NameInMap("CloudIpList")]
        [Validation(Required=false)]
        public string CloudIpListShrink { get; set; }

        /// <summary>
        /// <para>The ISP on the Alibaba Cloud side.</para>
        /// <remarks>
        /// <para>Typically, the value is Alibaba or Alibaba Cloud.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba</para>
        /// </summary>
        [NameInMap("CloudIsp")]
        [Validation(Required=false)]
        public string CloudIsp { get; set; }

        /// <summary>
        /// <para>The port on the Alibaba Cloud side. </para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>443</para>
        /// </summary>
        [NameInMap("CloudPort")]
        [Validation(Required=false)]
        public string CloudPort { get; set; }

        /// <summary>
        /// <para>The traffic direction to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>in</b>: inbound traffic to Alibaba Cloud.</description></item>
        /// <item><description><b>out</b>: outbound traffic from Alibaba Cloud.</description></item>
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
        /// <para>The end time of the query. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373700099</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The instance ID on the Alibaba Cloud side.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-sample*</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The list of instance IDs for batch filtering.</para>
        /// </summary>
        [NameInMap("InstanceList")]
        [Validation(Required=false)]
        public string InstanceListShrink { get; set; }

        /// <summary>
        /// <para>The metric by which to sort the data. Default value: <b>ByteCount</b>, which indicates sorting by traffic volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ByteCount</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The city of the peer.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>2</b> or <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("OtherCity")]
        [Validation(Required=false)]
        public string OtherCity { get; set; }

        /// <summary>
        /// <para>The country of the peer.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>2</b> or <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>China</para>
        /// </summary>
        [NameInMap("OtherCountry")]
        [Validation(Required=false)]
        public string OtherCountry { get; set; }

        /// <summary>
        /// <para>The IP address of the peer.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>2</b> or <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>122.112.XX.XX</para>
        /// </summary>
        [NameInMap("OtherIp")]
        [Validation(Required=false)]
        public string OtherIp { get; set; }

        /// <summary>
        /// <para>The ISP of the peer. </para>
        /// <remarks>
        /// <para>Specify this parameter when you want to view ISP information.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>China Mobile</para>
        /// </summary>
        [NameInMap("OtherIsp")]
        [Validation(Required=false)]
        public string OtherIsp { get; set; }

        /// <summary>
        /// <para>The port of the peer.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>40002</para>
        /// </summary>
        [NameInMap("OtherPort")]
        [Validation(Required=false)]
        public string OtherPort { get; set; }

        /// <summary>
        /// <para>The protocol number. All protocols are supported. </para>
        /// <remarks>
        /// <para>This parameter is required only when <b>TupleType</b> is set to <b>5</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The region ID of the public network traffic to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The sort order of the traffic data. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>desc</b>: descending order. </description></item>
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
        /// <para>The number of top-ranked entries to display. Default value: <b>10</b>, which indicates that the top 10 entries are displayed. Maximum value: <b>100</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TopN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

        /// <summary>
        /// <para>The tuple type to query. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: 1-tuple. </description></item>
        /// <item><description><b>2</b>: 2-tuple. </description></item>
        /// <item><description><b>5</b>: 5-tuple.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TupleType")]
        [Validation(Required=false)]
        public int? TupleType { get; set; }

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
