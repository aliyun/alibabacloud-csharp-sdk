// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class OperateOdpsCatalogRequest : TeaModel {
        /// <summary>
        /// <para>The request body to forward to the catalog. If the target API operation accepts JSON, serialize the JSON object into a string. You can omit this parameter when querying the list of semantic models.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;description&quot;:&quot;Sales analysis semantic model&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The additional request headers to forward to the catalog. The key is the header name and the value is the corresponding string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Accept&quot;:&quot;application/json&quot;}</para>
        /// </summary>
        [NameInMap("headers")]
        [Validation(Required=false)]
        public Dictionary<string, string> Headers { get; set; }

        /// <summary>
        /// <para>The HTTP method to forward to the catalog. Specify GET, POST, PUT, DELETE, or PATCH based on the target API operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GET</para>
        /// </summary>
        [NameInMap("method")]
        [Validation(Required=false)]
        public string Method { get; set; }

        /// <summary>
        /// <para>The path of the target catalog API operation, which starts with /api/catalog/v1alpha/. Place query parameters in searchParams.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/api/catalog/v1alpha/namespaces/1234567890123456/semanticSpecs</para>
        /// </summary>
        [NameInMap("pathName")]
        [Validation(Required=false)]
        public string PathName { get; set; }

        /// <summary>
        /// <para>The query parameters to forward to the catalog. The key is the parameter name and the value is passed as a string, such as setting pageSize to &quot;20&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;pageSize&quot;:&quot;20&quot;}</para>
        /// </summary>
        [NameInMap("searchParams")]
        [Validation(Required=false)]
        public Dictionary<string, string> SearchParams { get; set; }

    }

}
