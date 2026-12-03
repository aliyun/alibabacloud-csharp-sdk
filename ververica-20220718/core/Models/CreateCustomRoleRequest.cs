// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CreateCustomRoleRequest : TeaModel {
        /// <summary>
        /// <para>The list of policy IDs denied to the role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("deniedPolicyIds")]
        [Validation(Required=false)]
        public List<string> DeniedPolicyIds { get; set; }

        /// <summary>
        /// <para>The description of the role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom development role</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of policy IDs granted to the role.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;06d81ae2-xxxx-xxxx-xxxx-xxxxxxxxxxxx&quot;]</para>
        /// </summary>
        [NameInMap("policyIds")]
        [Validation(Required=false)]
        public List<string> PolicyIds { get; set; }

        /// <summary>
        /// <para>The name of the role.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>developer-role</para>
        /// </summary>
        [NameInMap("roleName")]
        [Validation(Required=false)]
        public string RoleName { get; set; }

    }

}
