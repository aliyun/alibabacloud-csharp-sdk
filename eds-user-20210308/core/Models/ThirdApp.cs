// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class ThirdApp : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>app-example</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public string AppKey { get; set; }

        /// <summary>
        /// <para>The application name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample business application</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The OIDC configuration.</para>
        /// </summary>
        [NameInMap("OidcSsoConfig")]
        [Validation(Required=false)]
        public ThirdAppOidcSsoConfig OidcSsoConfig { get; set; }
        public class ThirdAppOidcSsoConfig : TeaModel {
            /// <summary>
            /// <para>1</para>
            /// 
            /// <b>Example:</b>
            /// <para>1200</para>
            /// </summary>
            [NameInMap("AccessTokenEffectiveTime")]
            [Validation(Required=false)]
            public int? AccessTokenEffectiveTime { get; set; }

            /// <summary>
            /// <para>1</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("CodeEffectiveTime")]
            [Validation(Required=false)]
            public int? CodeEffectiveTime { get; set; }

            /// <summary>
            /// <para>Specifies whether authorization logon is enabled.</para>
            /// </summary>
            [NameInMap("EnableAuthLogin")]
            [Validation(Required=false)]
            public bool? EnableAuthLogin { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// </summary>
            [NameInMap("Endpoints")]
            [Validation(Required=false)]
            public ThirdAppOidcSsoConfigEndpoints Endpoints { get; set; }
            public class ThirdAppOidcSsoConfigEndpoints : TeaModel {
                /// <summary>
                /// <para>The authorization endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://eds-local.wuying.aliyuncs.com/login">https://eds-local.wuying.aliyuncs.com/login</a></para>
                /// </summary>
                [NameInMap("AuthorizationEndpoint")]
                [Validation(Required=false)]
                public string AuthorizationEndpoint { get; set; }

                /// <summary>
                /// <para>The discovery endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/app-example/oidc/.well-known/openid-configuration">https://example.com/app/app-example/oidc/.well-known/openid-configuration</a></para>
                /// </summary>
                [NameInMap("DiscoveryEndpoint")]
                [Validation(Required=false)]
                public string DiscoveryEndpoint { get; set; }

                /// <summary>
                /// <para>The guest authorization endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://eds-local.wuying.aliyuncs.com/authorize_native">https://eds-local.wuying.aliyuncs.com/authorize_native</a></para>
                /// </summary>
                [NameInMap("GuestAuthorizationEndpoint")]
                [Validation(Required=false)]
                public string GuestAuthorizationEndpoint { get; set; }

                /// <summary>
                /// <para>Issuer</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc">https://example.com/app/login/app-example/oidc</a></para>
                /// </summary>
                [NameInMap("Issuer")]
                [Validation(Required=false)]
                public string Issuer { get; set; }

                /// <summary>
                /// <para>The signature public key endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc/jwks">https://example.com/app/login/app-example/oidc/jwks</a></para>
                /// </summary>
                [NameInMap("JwksEndpoint")]
                [Validation(Required=false)]
                public string JwksEndpoint { get; set; }

                /// <summary>
                /// <para>The logout endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc/logout">https://example.com/app/login/app-example/oidc/logout</a></para>
                /// </summary>
                [NameInMap("LogoutEndpoint")]
                [Validation(Required=false)]
                public string LogoutEndpoint { get; set; }

                /// <summary>
                /// <para>The revocation endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc/revoke">https://example.com/app/login/app-example/oidc/revoke</a></para>
                /// </summary>
                [NameInMap("RevokeEndpoint")]
                [Validation(Required=false)]
                public string RevokeEndpoint { get; set; }

                /// <summary>
                /// <para>The token endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc/token">https://example.com/app/login/app-example/oidc/token</a></para>
                /// </summary>
                [NameInMap("TokenEndpoint")]
                [Validation(Required=false)]
                public string TokenEndpoint { get; set; }

                /// <summary>
                /// <para>The user information endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/app/login/app-example/oidc/userinfo">https://example.com/app/login/app-example/oidc/userinfo</a></para>
                /// </summary>
                [NameInMap("UserinfoEndpoint")]
                [Validation(Required=false)]
                public string UserinfoEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The authorization.</para>
            /// </summary>
            [NameInMap("GrantScopes")]
            [Validation(Required=false)]
            public List<string> GrantScopes { get; set; }

            /// <summary>
            /// <para>The type.</para>
            /// </summary>
            [NameInMap("GrantTypes")]
            [Validation(Required=false)]
            public List<string> GrantTypes { get; set; }

            /// <summary>
            /// <para>The signature type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RSA-SHA256</para>
            /// </summary>
            [NameInMap("IdTokenAlgorithmType")]
            [Validation(Required=false)]
            public string IdTokenAlgorithmType { get; set; }

            /// <summary>
            /// <para>1</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("IdTokenEffectiveTime")]
            [Validation(Required=false)]
            public int? IdTokenEffectiveTime { get; set; }

            /// <summary>
            /// <para>The URI whitelist.</para>
            /// </summary>
            [NameInMap("RedirectUris")]
            [Validation(Required=false)]
            public List<string> RedirectUris { get; set; }

            /// <summary>
            /// <para>1</para>
            /// 
            /// <b>Example:</b>
            /// <para>86400</para>
            /// </summary>
            [NameInMap("RefreshTokenEffective")]
            [Validation(Required=false)]
            public int? RefreshTokenEffective { get; set; }

        }

        /// <summary>
        /// <para>The secrets.</para>
        /// </summary>
        [NameInMap("Secrets")]
        [Validation(Required=false)]
        public List<ThirdAppSecrets> Secrets { get; set; }
        public class ThirdAppSecrets : TeaModel {
            /// <summary>
            /// <para>Specifies whether the secret is enabled.</para>
            /// </summary>
            [NameInMap("Enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The ciphertext.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A1b2C3d4E5f6G7****j0K1l2M3n4O5p6</para>
            /// </summary>
            [NameInMap("Secret")]
            [Validation(Required=false)]
            public string Secret { get; set; }

        }

    }

}
