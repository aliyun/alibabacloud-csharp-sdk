// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateTenantRoleRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The name field specifies the name of the new tenant role, and the policy field specifies an optional JSON string for the policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;example_reader&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The region ID. If you do not specify this parameter, the region of the current request is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ID of the MaxCompute tenant. If you do not specify this parameter, the tenant to which the current caller belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
