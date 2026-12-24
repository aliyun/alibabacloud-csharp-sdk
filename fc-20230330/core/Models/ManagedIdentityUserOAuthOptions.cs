// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class ManagedIdentityUserOAuthOptions : TeaModel {
        /// <summary>
        /// <para>Additional non-sensitive parameters passed to the OAuth provider, keyed by parameter name. Supported names and value types are defined by the provider.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D">https://api.example.com&quot;}</a></para>
        /// </summary>
        [NameInMap("customParameters")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomParameters { get; set; }

        /// <summary>
        /// <para>OAuth scopes requested from this provider. Scope names and supported combinations are defined by the provider.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;openid&quot;,&quot;profile&quot;]</para>
        /// </summary>
        [NameInMap("scopes")]
        [Validation(Required=false)]
        public List<string> Scopes { get; set; }

    }

}
