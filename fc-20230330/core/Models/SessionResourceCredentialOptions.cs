// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class SessionResourceCredentialOptions : TeaModel {
        /// <summary>
        /// <para>Current effective, non-sensitive M2M OAuth options. An empty object means no additional options.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;example-m2m-provider&quot;:{&quot;scopes&quot;:[&quot;read&quot;],&quot;customParameters&quot;:{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D%7D%7D">https://api.example.com&quot;}}}</a></para>
        /// </summary>
        [NameInMap("m2mOptions")]
        [Validation(Required=false)]
        public Dictionary<string, ManagedIdentityOAuthOptions> M2mOptions { get; set; }

        /// <summary>
        /// <para>Current effective, non-sensitive user-delegated OAuth options. An empty object means no additional options. User identity and tokens are never returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;example-user-provider&quot;:{&quot;scopes&quot;:[&quot;openid&quot;,&quot;profile&quot;],&quot;customParameters&quot;:{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D%7D%7D">https://api.example.com&quot;}}}</a></para>
        /// </summary>
        [NameInMap("userFederationOptions")]
        [Validation(Required=false)]
        public Dictionary<string, ManagedIdentityUserOAuthOptions> UserFederationOptions { get; set; }

    }

}
