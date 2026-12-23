// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeInternetDnsLogsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the dedicated configuration for Public DNS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51**4</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public long? AccountId { get; set; }

        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a timestamp in milliseconds.</para>
        /// <remarks>
        /// <para>Warning: If the query time span is large and the volume of DNS resolution logs for the queried domain name is excessive, the query may time out or return inaccurate results.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1741526400000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public long? EndTimestamp { get; set; }

        /// <summary>
        /// <para>The language of the returned value. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese</description></item>
        /// <item><description>en: English</description></item>
        /// </list>
        /// <para>Default value: en.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The module type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AUTHORITY: Internet authoritative DNS (default).</description></item>
        /// <item><description>RECURSION: Internet recursive DNS.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AUTHORITY</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public string Module { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size for paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable precise sorting. The performance of imprecise sorting is higher than that of precise sorting. Default value: FALSE. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FALSE: Imprecise sorting.</description></item>
        /// <item><description>TRUE: Precise sorting.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("PreciseSort")]
        [Validation(Required=false)]
        public bool? PreciseSort { get; set; }

        /// <summary>
        /// <para>The query parameters. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>sourceIp: The source IP address.</description></item>
        /// <item><description>queryNameFuzzy: The domain name (fuzzy match).</description></item>
        /// <item><description>queryType: The record type.</description></item>
        /// <item><description>value: The DNS resolution result.</description></item>
        /// <item><description>status: The status.</description></item>
        /// <item><description>serverIp: The IP address of the DNS server.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sourceIp&quot;:&quot;59.82.XX.XX&quot;,&quot;queryType&quot;:&quot;A&quot;}</para>
        /// </summary>
        [NameInMap("QueryCondition")]
        [Validation(Required=false)]
        public string QueryCondition { get; set; }

        /// <summary>
        /// <para>The access protocol type for Internet recursive DNS resolution. Valid values: HTTPDNS and UDP.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HTTPDNS</para>
        /// </summary>
        [NameInMap("RecursionProtocolType")]
        [Validation(Required=false)]
        public string RecursionProtocolType { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1738848000000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public long? StartTimestamp { get; set; }

    }

}
