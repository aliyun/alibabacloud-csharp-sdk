// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class PurchaseStaticIPInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The site instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>esa-site-23kde*****</para>
        /// </summary>
        [NameInMap("SiteInstanceId")]
        [Validation(Required=false)]
        public string SiteInstanceId { get; set; }

    }

}
