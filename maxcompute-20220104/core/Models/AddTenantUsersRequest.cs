// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class AddTenantUsersRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The users field is a non-empty list of users. Each item must include an accountName. If the account name is prefixed with ALIYUN$ or RAM$, the user is added by account name. For other accounts, an accountId must also be provided. The roles field is an optional list of tenant role names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;users&quot;:[{&quot;accountName&quot;:&quot;RAM$<a href="mailto:example-owner@example.com">example-owner@example.com</a>:analyst&quot;,&quot;roles&quot;:[&quot;example_reader&quot;]}]}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The region ID. If omitted, the region of the current request is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The MaxCompute tenant ID. If omitted, the tenant of the current caller is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
