// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsThreatLogsRequest : TeaModel {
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
        /// <para>The keyword used to query threat log content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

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
        /// <para>The page number. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of records to return per page in a paging query.</para>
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
        /// <para>Filters results by threat level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HIGH</para>
        /// </summary>
        [NameInMap("ThreatLevel")]
        [Validation(Required=false)]
        public string ThreatLevel { get; set; }

        /// <summary>
        /// <para>Filters results by the source IP address of the threat request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.1.1</para>
        /// </summary>
        [NameInMap("ThreatSourceIp")]
        [Validation(Required=false)]
        public string ThreatSourceIp { get; set; }

        /// <summary>
        /// <para>Filters results by threat type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MALWARE</para>
        /// </summary>
        [NameInMap("ThreatType")]
        [Validation(Required=false)]
        public string ThreatType { get; set; }

    }

}
