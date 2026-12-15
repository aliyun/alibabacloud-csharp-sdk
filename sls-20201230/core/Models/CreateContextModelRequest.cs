// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateContextModelRequest : TeaModel {
        /// <summary>
        /// <para>The model description, which is used for explanatory text. For short titles displayed in the UI, use <c>displayName</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>End-to-end coverage from order creation to payment</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name, which serves as a short title for UI display. It can contain Chinese characters, spaces, and punctuation marks, with a maximum length of 256 characters (counted by characters, not bytes). If this parameter is not specified or is left empty, it indicates that the display name is not set. In this case, the API returns an empty string <c>&quot;&quot;</c> (it is not backfilled as <c>name</c>). For display purposes, it can fall back to <c>displayName || name</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis model</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The identifier of the context model. It supports only uppercase and lowercase letters, digits, underscores (_), and hyphens (-), and cannot exceed 64 characters in length. It must be unique within the same Alibaba Cloud account and cannot be modified after creation. All other context model API operations use this name to locate the resource.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The referenced sources. The key is the project name (so the same project does not appear repeatedly), and the value is an array of selected Logstore names under the project. <c>[&quot;*&quot;]</c> indicates all Logstores under the project. Otherwise, it is an exact list of Logstore names. Note: An empty array <c>[]</c> is rejected (400). To select all, you must explicitly specify <c>[&quot;*&quot;]</c> to prevent an accidentally passed empty set from being expanded to all Logstores. <c>[&quot;*&quot;]</c> cannot be mixed with specific Logstore names (400). Wildcard or prefix matching is not supported. Names containing <c>*</c> are rejected (400). If this field is not specified, no sources are referenced.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cn-hangzhou-app-logs&quot;: [&quot;*&quot;], &quot;cn-hangzhou-order-logs&quot;: [&quot;accesslog&quot;, &quot;errorlog&quot;]}</para>
        /// </summary>
        [NameInMap("sources")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> Sources { get; set; }

    }

}
