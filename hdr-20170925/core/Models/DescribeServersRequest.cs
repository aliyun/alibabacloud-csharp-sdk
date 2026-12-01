// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeServersRequest : TeaModel {
        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The IDs of the protected servers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[&quot;sr-0005qxusucbi38lqfc2q&quot;,&quot;sr-0005qxusucbi38lqfc2r&quot;]&quot;</para>
        /// </summary>
        [NameInMap("ServerIds")]
        [Validation(Required=false)]
        public string ServerIds { get; set; }

        /// <summary>
        /// <para>The site pair ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007rvzart0u501t4e5r</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

    }

}
