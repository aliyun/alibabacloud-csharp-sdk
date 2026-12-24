// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class UpdateSessionManagedIdentityConfig : TeaModel {
        /// <summary>
        /// <para>The OAuth provider option tables and user identity to update. Omitted tables retain their current values. Empty objects clear them. Non-empty objects replace the corresponding table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;m2mOptions&quot;:{},&quot;userId&quot;:&quot;user-12345&quot;}</para>
        /// </summary>
        [NameInMap("oauth")]
        [Validation(Required=false)]
        public UpdateSessionManagedIdentityOAuthConfig Oauth { get; set; }

    }

}
