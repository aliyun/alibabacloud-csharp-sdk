// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ProxyApiForMemberAccountResponseBody : TeaModel {
        /// <summary>
        /// <para>The response content of the proxied API, returned as a JSON string. Exceptions captured during proxy execution are also serialized into this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;body&quot;:{&quot;requestId&quot;:&quot;B8E87A64-C589-53F2-A710-EB6D1D0C69E4&quot;,&quot;tagKeys&quot;:[&quot;test_key&quot;]},&quot;headers&quot;:{&quot;content-type&quot;:&quot;application/json&quot;},&quot;statusCode&quot;:200}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>D4E8B2C1-6F3A-52D7-9C40-81A57E2F6B94</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
