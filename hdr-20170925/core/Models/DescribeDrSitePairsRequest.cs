// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeDrSitePairsRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the current page in a paged query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page in a paged query. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The list of site pair IDs. Separate multiple IDs with commas (,). JSON array strings enclosed in square brackets are also supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007l1j3pd3vpljjlpv3,s-000es8qawka2wsqqsw2a</para>
        /// </summary>
        [NameInMap("SitePairIds")]
        [Validation(Required=false)]
        public string SitePairIds { get; set; }

        /// <summary>
        /// <para>Filters site pairs by disaster recovery type. Separate multiple values with commas (,). JSON array strings are also supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zone2zone: cross-zone disaster recovery</description></item>
        /// <item><description>cloud2cloud: cross-region disaster recovery</description></item>
        /// <item><description>cross2cloud: cross-cloud disaster recovery</description></item>
        /// <item><description>onpremise2cloud: on-premises to Alibaba Cloud</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zone2zone</para>
        /// </summary>
        [NameInMap("SitePairType")]
        [Validation(Required=false)]
        public string SitePairType { get; set; }

        /// <summary>
        /// <para>Specifies whether to return statistics information. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: returns statistics information such as the number of protection groups</description></item>
        /// <item><description>false: does not return statistics information</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Statistics")]
        [Validation(Required=false)]
        public bool? Statistics { get; set; }

    }

}
