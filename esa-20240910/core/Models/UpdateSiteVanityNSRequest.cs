// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class UpdateSiteVanityNSRequest : TeaModel {
        /// <summary>
        /// <para>The site ID. You can call the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation to query the site ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

        /// <summary>
        /// <para>The list of custom name server names. You can specify 2 to 5 custom name server names. Separate multiple names with commas (,).</para>
        /// <remarks>
        /// <para>Each name must be a fully qualified domain name that ends with a period, such as ns1.example.com.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ns1.example.com,ns2.example.com</para>
        /// </summary>
        [NameInMap("VanityNSList")]
        [Validation(Required=false)]
        public string VanityNSList { get; set; }

    }

}
