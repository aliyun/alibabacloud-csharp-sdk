// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class LivyProxyRequest : TeaModel {
        /// <summary>
        /// <para>The request body to forward, encoded in Base64. Omit this parameter if there is no request body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJraW5kIjoicHlzcGFyayJ9</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The HTTP request headers to forward to the Livy server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Accept&quot;:&quot;application/json&quot;}</para>
        /// </summary>
        [NameInMap("headers")]
        [Validation(Required=false)]
        public Dictionary<string, string> Headers { get; set; }

        /// <summary>
        /// <para>The HTTP method to forward, such as GET, POST, or DELETE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>POST</para>
        /// </summary>
        [NameInMap("method")]
        [Validation(Required=false)]
        public string Method { get; set; }

        /// <summary>
        /// <para>The relative path to forward to the Livy server, which can include query parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/sessions</para>
        /// </summary>
        [NameInMap("uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
