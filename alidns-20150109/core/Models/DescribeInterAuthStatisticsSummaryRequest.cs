// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeInterAuthStatisticsSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The sort direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>DESC: descending order. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>ASC: ascending order.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The end time of the query (timestamp, in milliseconds).</para>
        /// <remarks>
        /// <para>Warning: If the query time span is too large and the volume of resolution logs for the queried domain name is too high, the query may time out or return inaccurate results.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1741526400000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public long? EndTimestamp { get; set; }

        /// <summary>
        /// <para>The growth type used in the report for subdomains with sudden spikes or drops in request volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>up
        /// down</para>
        /// </summary>
        [NameInMap("GrowType")]
        [Validation(Required=false)]
        public string GrowType { get; set; }

        /// <summary>
        /// <para>The sort parameter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>createDate: sorts by creation time. If this parameter is empty, the results are sorted by creation time by default.</description></item>
        /// <item><description>expireDate: sorts by expiration time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The current page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in a paged query. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The sampling period. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>DAY: day.</para>
        /// </description></item>
        /// <item><description><para>WEEK: week.</para>
        /// </description></item>
        /// <item><description><para>MONTH: month.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DAY</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The DNS response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Rcode")]
        [Validation(Required=false)]
        public string Rcode { get; set; }

        /// <summary>
        /// <para>The region of the resolution cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ap-southeast-3</para>
        /// </summary>
        [NameInMap("ServerRegion")]
        [Validation(Required=false)]
        public string ServerRegion { get; set; }

        /// <summary>
        /// <para>The route type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud: cloud routes.</description></item>
        /// <item><description>local: on-premises routes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>File</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The start time of the query (timestamp, in milliseconds).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1516779348000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public long? StartTimestamp { get; set; }

        /// <summary>
        /// <para>The type of the statistical metric.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QTYPE_RATIO
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QTYPE_RATIO: the proportion of DNS request record types</description></item>
        /// <item><description>RCODE_DOMAIN: the top domain names with negative responses</description></item>
        /// <item><description>RCODE_SOURCE_IP: the top source IP addresses for a specific domain name with negative responses</description></item>
        /// <item><description>REQUEST_ZONE: the ranking of domain name request volumes at the zone level</description></item>
        /// <item><description>REQUEST_DOMAIN: the ranking of subdomain request volumes at the domain name level</description></item>
        /// <item><description>SOURCE_REGION: the geographical distribution of request sources</description></item>
        /// <item><description>SOURCE_ISP: the Internet Service Provider (ISP) distribution of request sources</description></item>
        /// <item><description>SOURCE_IP: the details of source IP addresses, including region, ISP, and proportion</description></item>
        /// <item><description>LINE_HIT: the details of resolution line hits</description></item>
        /// <item><description>LINE_RATIO: the traffic proportion of resolution lines</description></item>
        /// </list>
        /// </summary>
        [NameInMap("StatisticalType")]
        [Validation(Required=false)]
        public string StatisticalType { get; set; }

        /// <summary>
        /// <para>The zone name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("ZoneName")]
        [Validation(Required=false)]
        public string ZoneName { get; set; }

    }

}
