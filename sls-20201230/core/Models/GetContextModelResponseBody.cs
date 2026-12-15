// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetContextModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the model was created. The time is in RFC 3339 UTC format, such as 2026-07-09T05:33:37Z.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-09T05:33:37Z</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The description of the model. The maximum length is 1,024 characters. If no description is provided during creation or update, an empty string &quot;&quot; is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>End-to-end coverage from order creation to payment</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name. If not set, an empty string &quot;&quot; is returned and the name field is not used as a fallback. When displaying the name, use the displayName || name fallback logic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis model</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The identifier of the context model. It is the same as the name in the request path. It is unique under the same Alibaba Cloud account and cannot be modified after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The referenced sources. The keys are project names, and the values are lists of selected Logstores under each project, which is consistent with the structure submitted during creation. [&quot;*&quot;] indicates all Logstores under the project. Otherwise, it is a list of exact Logstore names. If no sources are referenced, an empty object {} is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cn-hangzhou-app-logs&quot;: [&quot;*&quot;], &quot;cn-hangzhou-order-logs&quot;: [&quot;accesslog&quot;, &quot;errorlog&quot;]}</para>
        /// </summary>
        [NameInMap("sources")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> Sources { get; set; }

        /// <summary>
        /// <para>The time when the model was last updated. The time is in RFC 3339 UTC format, such as 2026-07-09T05:33:37Z. It is updated after the display name, description, or sources are modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-09T05:33:37Z</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

    }

}
