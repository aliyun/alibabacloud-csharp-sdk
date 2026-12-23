// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsThreatStatisticsRequest : TeaModel {
        /// <summary>
        /// <para>The sort order. Valid values: ASC for ascending order and DESC for descending order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The primary domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The end date of the query. Format: YYYY-MM-DD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-07-01</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Valid values: zh for Chinese and en for English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The field used to sort results. Valid values: totalCount, domainCount, latestThreatTime, and timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>totalCount</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return per page in a paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The start date of the query. Format: YYYY-MM-DD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-06-14</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The subdomain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("SubDomain")]
        [Validation(Required=false)]
        public string SubDomain { get; set; }

        /// <summary>
        /// <para>The threat level used to filter results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HIGH</para>
        /// </summary>
        [NameInMap("ThreatLevel")]
        [Validation(Required=false)]
        public string ThreatLevel { get; set; }

        /// <summary>
        /// <para>The source IP address of the threat request used to filter results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.1.1</para>
        /// </summary>
        [NameInMap("ThreatSourceIp")]
        [Validation(Required=false)]
        public string ThreatSourceIp { get; set; }

        /// <summary>
        /// <para>The threat type used to filter results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MALWARE</para>
        /// </summary>
        [NameInMap("ThreatType")]
        [Validation(Required=false)]
        public string ThreatType { get; set; }

        /// <summary>
        /// <para>The type of the threat statistics list. Valid values: DOMAIN, SUB_DOMAIN, THREAT_EVENT, THREAT_SOURCE, and THREAT_DETAIL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DOMAIN</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
