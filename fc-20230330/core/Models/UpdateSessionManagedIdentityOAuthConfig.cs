// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class UpdateSessionManagedIdentityOAuthConfig : TeaModel {
        /// <summary>
        /// <para>The optional request-only authorization context for user-delegated OAuth with session binding enabled. Omit or pass null when not supplied. An empty object is invalid. It is never inherited, persisted, or returned by read APIs. It does not change identity or provider options. If user authorization is required for affected credentials, the entire update fails without changing the current configuration and returns all required authorization URLs. Complete authorization before retrying.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;callbackUrl&quot;:&quot;<a href="https://customer.example.com/oauth/callback%22,%22state%22:%22example-state-7c318db61db44ea1%22%7D">https://customer.example.com/oauth/callback&quot;,&quot;state&quot;:&quot;example-state-7c318db61db44ea1&quot;}</a></para>
        /// </summary>
        [NameInMap("authorizationContext")]
        [Validation(Required=false)]
        public ManagedIdentityOAuthAuthorizationContext AuthorizationContext { get; set; }

        /// <summary>
        /// <para>The per-provider M2M (2LO) OAuth options keyed by resource credential provider name. Omission retains the current table. A supplied object replaces the entire table, and an empty object clears it. Providers need not be referenced by the current rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;example-m2m-provider&quot;:{&quot;scopes&quot;:[&quot;read&quot;],&quot;customParameters&quot;:{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D%7D%7D">https://api.example.com&quot;}}}</a></para>
        /// </summary>
        [NameInMap("m2mOptions")]
        [Validation(Required=false)]
        public Dictionary<string, ManagedIdentityOAuthOptions> M2mOptions { get; set; }

        /// <summary>
        /// <para>The per-provider user-delegated (USER_FEDERATION / 3LO) OAuth options keyed by resource credential provider name. Omission retains the current table. A supplied object replaces the entire table, and an empty object clears it. Providers need not be referenced by the current rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;example-user-provider&quot;:{&quot;scopes&quot;:[&quot;openid&quot;,&quot;profile&quot;],&quot;customParameters&quot;:{&quot;audience&quot;:&quot;<a href="https://api.example.com%22%7D%7D%7D">https://api.example.com&quot;}}}</a></para>
        /// </summary>
        [NameInMap("userFederationOptions")]
        [Validation(Required=false)]
        public Dictionary<string, ManagedIdentityUserOAuthOptions> UserFederationOptions { get; set; }

        /// <summary>
        /// <para>A non-empty, case-sensitive user ID supplied by the authenticated customer backend. Mutually exclusive with userToken. Replaces the current user identity and clears any previous JWT. Omission retains the current identity. Never returned by Session read APIs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-12345</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The new non-empty user JWT without a Bearer prefix. It is mutually exclusive with userId. It replaces the current user identity and clears any previous userId. Omission retains the current identity. It is never returned by session read APIs. The example shows JWT format only. Use a valid JWT from the configured identity provider.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJ1c2VyLTEyMzQ1In0.ZXhhbXBsZS1zaWduYXR1cmU</para>
        /// </summary>
        [NameInMap("userToken")]
        [Validation(Required=false)]
        public string UserToken { get; set; }

    }

}
