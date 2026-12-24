// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Clickhouse20230522.Models
{
    public class DescribeLangfuseSSOSettingsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeLangfuseSSOSettingsResponseBodyData Data { get; set; }
        public class DescribeLangfuseSSOSettingsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of SSO configurations.</para>
            /// </summary>
            [NameInMap("SsoConfigs")]
            [Validation(Required=false)]
            public List<DescribeLangfuseSSOSettingsResponseBodyDataSsoConfigs> SsoConfigs { get; set; }
            public class DescribeLangfuseSSOSettingsResponseBodyDataSsoConfigs : TeaModel {
                /// <summary>
                /// <para>Indicates whether accounts registered with the same email address through different methods can be merged into a single account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("AuthAllowAccountLinking")]
                [Validation(Required=false)]
                public string AuthAllowAccountLinking { get; set; }

                /// <summary>
                /// <para>The authentication check parameter of the SSO configuration. Valid values: pkce, state, nonce, and none. Separate multiple values with commas (,).</para>
                /// 
                /// <b>Example:</b>
                /// <para>pkce,state</para>
                /// </summary>
                [NameInMap("AuthChecks")]
                [Validation(Required=false)]
                public string AuthChecks { get; set; }

                /// <summary>
                /// <para>The email address domains that require SSO logon. Separate multiple domains with commas (,).</para>
                /// 
                /// <b>Example:</b>
                /// <para>company1.com,company2.com</para>
                /// </summary>
                [NameInMap("AuthDomainsWithSSOEnforcement")]
                [Validation(Required=false)]
                public string AuthDomainsWithSSOEnforcement { get; set; }

                /// <summary>
                /// <para>The SSO authentication type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>OIDC</b></description></item>
                /// <item><description><b>OAUTH</b></description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>OIDC</para>
                /// </summary>
                [NameInMap("AuthType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <para>The Auth URL parameter of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://0pmkjn****.com/authorize">https://0pmkjn****.com/authorize</a></para>
                /// </summary>
                [NameInMap("AuthUrl")]
                [Validation(Required=false)]
                public string AuthUrl { get; set; }

                /// <summary>
                /// <para>The client authentication method parameter of the SSO configuration. Valid values: client_secret_basic and client_secret_post.</para>
                /// 
                /// <b>Example:</b>
                /// <para>client_secret_basic</para>
                /// </summary>
                [NameInMap("ClientAuthMethod")]
                [Validation(Required=false)]
                public string ClientAuthMethod { get; set; }

                /// <summary>
                /// <para>The Client ID parameter of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24cf6d23*****</para>
                /// </summary>
                [NameInMap("ClientID")]
                [Validation(Required=false)]
                public string ClientID { get; set; }

                /// <summary>
                /// <para>The parameter in the response from the SSO endpoint used to retrieve the user&quot;s email address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>email</para>
                /// </summary>
                [NameInMap("EmailClaim")]
                [Validation(Required=false)]
                public string EmailClaim { get; set; }

                /// <summary>
                /// <para>Indicates whether logon through this SSO configuration is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("EnableSSOAuth")]
                [Validation(Required=false)]
                public string EnableSSOAuth { get; set; }

                /// <summary>
                /// <para>Indicates whether the ID token is used. This parameter must be set to true for OIDC SSO logon.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IdToken")]
                [Validation(Required=false)]
                public string IdToken { get; set; }

                /// <summary>
                /// <para>The Issuer URL parameter of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://0pmkjn****.com">https://0pmkjn****.com</a></para>
                /// </summary>
                [NameInMap("Issuer")]
                [Validation(Required=false)]
                public string Issuer { get; set; }

                /// <summary>
                /// <para>The parameter in the response from the SSO endpoint used to retrieve the username.</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("NameClaim")]
                [Validation(Required=false)]
                public string NameClaim { get; set; }

                /// <summary>
                /// <para>The scope parameter of the SSO configuration. Separate multiple values with spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>openid email profile</para>
                /// </summary>
                [NameInMap("Scope")]
                [Validation(Required=false)]
                public string Scope { get; set; }

                /// <summary>
                /// <para>The ID of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sso_id</para>
                /// </summary>
                [NameInMap("SsoConfigId")]
                [Validation(Required=false)]
                public string SsoConfigId { get; set; }

                /// <summary>
                /// <para>The name of the SSO configuration. This name is displayed on the Langfuse UI logon page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SSO_Config_name</para>
                /// </summary>
                [NameInMap("SsoConfigName")]
                [Validation(Required=false)]
                public string SsoConfigName { get; set; }

                /// <summary>
                /// <para>The parameter in the response from the SSO endpoint used to retrieve the unique ID of the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sub</para>
                /// </summary>
                [NameInMap("SubClaim")]
                [Validation(Required=false)]
                public string SubClaim { get; set; }

                /// <summary>
                /// <para>The Token URL parameter of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://0pmkjn****.com/token">https://0pmkjn****.com/token</a></para>
                /// </summary>
                [NameInMap("TokenUrl")]
                [Validation(Required=false)]
                public string TokenUrl { get; set; }

                /// <summary>
                /// <para>The User Info URL parameter of the SSO configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://0pmkjn****.com/userinfo">https://0pmkjn****.com/userinfo</a></para>
                /// </summary>
                [NameInMap("UserInfoUrl")]
                [Validation(Required=false)]
                public string UserInfoUrl { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F5178C10-1407-4987-9133-DE4DC9119F75</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
