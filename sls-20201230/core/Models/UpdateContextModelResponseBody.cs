// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateContextModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The updated model description. The maximum length is 1,024 characters. If the description field is not passed in this request, the original value is returned. If the field is cleared, an empty string &quot;&quot; is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>End-to-end coverage from order creation to payment</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The updated display name. If the displayName field is not passed in this request, the original value is returned. If the field is not set, an empty string &quot;&quot; is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis model</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The identifier of the context model, which is the same as the name in the request path. The identifier is unique under the same Alibaba Cloud account and cannot be modified after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The updated sources referenced by the model. The structure is the same as that in the request. If the sources field is not passed in this request, the original value is returned. If no sources are referenced, an empty object <c>{}</c> is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cn-hangzhou-app-logs&quot;: [&quot;*&quot;], &quot;cn-hangzhou-order-logs&quot;: [&quot;accesslog&quot;, &quot;errorlog&quot;]}</para>
        /// </summary>
        [NameInMap("sources")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> Sources { get; set; }

        /// <summary>
        /// <para>The time when the model was last updated. The time is in RFC 3339 UTC format, such as 2026-07-09T05:33:37Z. This field is updated after the display name, description, or sources are modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-09T05:33:37Z</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

    }

}
