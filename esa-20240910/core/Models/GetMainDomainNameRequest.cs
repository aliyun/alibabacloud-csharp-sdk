// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class GetMainDomainNameRequest : TeaModel {
        /// <summary>
        /// <para>The name of the site. Set the value to the name of a site that is added to Edge Security Acceleration (ESA) within the current account. You can call the <a href="~~ListSites~~">ListSites</a> operation to query site names. If the site does not exist, the operation returns a 404 SiteNotFound error.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub.example.com</para>
        /// </summary>
        [NameInMap("SiteName")]
        [Validation(Required=false)]
        public string SiteName { get; set; }

    }

}
