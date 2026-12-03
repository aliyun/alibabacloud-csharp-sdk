// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class CheckSiteProjectNameRequest : TeaModel {
        /// <summary>
        /// <para>The project name of the real-time log task. The name can contain only hyphens and cannot contain underscores. For the length range and naming rules, see examples such as &quot;ali-dcdn-log-56&quot;.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ali-dcdn-log-56</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The site ID. You can obtain the site ID by calling the <a href="https://help.aliyun.com/document_detail/2850189.html">ListSites</a> operation. You must specify this parameter when checking the project name of a real-time log task. If this parameter is not specified, the API returns an InvalidParameter(400) error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12312312213212</para>
        /// </summary>
        [NameInMap("SiteId")]
        [Validation(Required=false)]
        public long? SiteId { get; set; }

    }

}
