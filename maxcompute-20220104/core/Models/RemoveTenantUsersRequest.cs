// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class RemoveTenantUsersRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The users field is a list of account ID strings for the users to remove. You can obtain the account IDs by calling ListTenantUsers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;users&quot;:[&quot;1234567890123457&quot;]}</para>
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
        /// <para>The MaxCompute tenant ID. If omitted, the tenant to which the current caller belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
