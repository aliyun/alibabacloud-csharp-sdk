// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateTenantRolesToUserRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The accountName and accountId parameters are used to identify the user. The grant parameter specifies the list of role names to grant, and the revoke parameter specifies the list of role names to revoke.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;accountName&quot;:&quot;RAM$<a href="mailto:example-owner@example.com">example-owner@example.com</a>:analyst&quot;,&quot;accountId&quot;:&quot;1234567890123457&quot;,&quot;grant&quot;:[&quot;example_reader&quot;]}</para>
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
