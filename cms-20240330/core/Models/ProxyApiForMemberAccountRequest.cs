// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ProxyApiForMemberAccountRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters passed to the proxied API. The request body uses a JSON object. The fields depend on the API specified by proxyApi.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MaxResults&quot;:10}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

    }

}
