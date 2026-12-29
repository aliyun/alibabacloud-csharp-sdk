// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateIdentityProviderRequest : TeaModel {
        /// <summary>
        /// <para>Submit business parameters as described in this operation. The body parameters of public APIs are mapped to the backend wrapper by the gateway. Do not mix them with the backend direct connection body wrapper.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateIdentityProviderRequestBody Body { get; set; }
        public class UpdateIdentityProviderRequestBody : TeaModel {
            /// <summary>
            /// <para>Specifies whether to allow members to log on through the configured identity provider. Before CustomSSO is enabled, a valid SAML or OIDC configuration must be saved. Disabling logon retains the existing configuration, which is not equivalent to disabling SCIM synchronization. In the event of an asynchronous failure, this expected value does not indicate that it has taken effect upstream.</para>
            /// </summary>
            [NameInMap("loginEnabled")]
            [Validation(Required=false)]
            public bool? LoginEnabled { get; set; }

            /// <summary>
            /// <para>The vendor configurations for DingTalk, Lark, and WeCom support partial updates: omitted fields retain the saved values, and the submitted values must not be null, empty strings, or blank strings. The complete configuration is verified after merging. CustomSSO updates use the protocol and the corresponding saml or oidc configuration, and do not accept this field. The returned value does not contain vendor keys.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;appSecret&quot;:&quot;example-app-secret&quot;}</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public UpdateIdentityProviderRequestBodyMetadata Metadata { get; set; }
            public class UpdateIdentityProviderRequestBodyMetadata : TeaModel {
                /// <summary>
                /// <para>The AgentId on the details page of the WeCom self-built application. Pass it as a string. If omitted, the saved value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000001</para>
                /// </summary>
                [NameInMap("agentId")]
                [Validation(Required=false)]
                public string AgentId { get; set; }

                /// <summary>
                /// <para>The Lark App ID. You can omit it during an update to retain the saved value. The merged Lark configuration of the old and new values must contain this item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cli_exampleappid01</para>
                /// </summary>
                [NameInMap("appId")]
                [Validation(Required=false)]
                public string AppId { get; set; }

                /// <summary>
                /// <para>The DingTalk AppKey. You can omit it during an update to retain the saved value. The merged DingTalk configuration of the old and new values must contain this item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dingexampleappkey01</para>
                /// </summary>
                [NameInMap("appKey")]
                [Validation(Required=false)]
                public string AppKey { get; set; }

                /// <summary>
                /// <para>The vendor application secret. If omitted during an update, the saved value is retained. You can submit this field separately to update the secret. The explicit value must not be empty. It is sensitive input and is not echoed in the response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-app-secret</para>
                /// </summary>
                [NameInMap("appSecret")]
                [Validation(Required=false)]
                public string AppSecret { get; set; }

                /// <summary>
                /// <para>When you configure incremental synchronization, enter the token of the WeCom directory event receiving server to verify the callback signature. If omitted, the saved value is used. It is not echoed in the response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-callback-token</para>
                /// </summary>
                [NameInMap("callbackToken")]
                [Validation(Required=false)]
                public string CallbackToken { get; set; }

                /// <summary>
                /// <para>The secret in &quot;Management Tools &gt; Directory Synchronization&quot; of WeCom. Configure it separately from the secret of the self-built application. If omitted, the saved value is used. It is not echoed in the response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-contact-sync-secret</para>
                /// </summary>
                [NameInMap("contactSyncSecret")]
                [Validation(Required=false)]
                public string ContactSyncSecret { get; set; }

                /// <summary>
                /// <para>The enterprise ID for DingTalk or WeCom. If omitted, the saved value is used. The merged configuration must contain this item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dingexamplecorpid01</para>
                /// </summary>
                [NameInMap("corpId")]
                [Validation(Required=false)]
                public string CorpId { get; set; }

                /// <summary>
                /// <para>When you configure incremental synchronization, enter the 43-character EncodingAESKey in the same server configuration to decrypt callback messages. If omitted, the saved value is used. It is not echoed in the response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopq</para>
                /// </summary>
                [NameInMap("encodingAesKey")]
                [Validation(Required=false)]
                public string EncodingAesKey { get; set; }

                /// <summary>
                /// <para>Required when synchronization is enabled for DingTalk and Lark. It is sensitive input and is unrelated to the SCIM token.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-encrypt-key</para>
                /// </summary>
                [NameInMap("encryptKey")]
                [Validation(Required=false)]
                public string EncryptKey { get; set; }

                /// <summary>
                /// <para>The HTTP or HTTPS base URL used to proxy WeCom API requests. We recommend that you use HTTPS, such as <c>https://proxy.example.com</c>. Do not enter the directory callback path. If omitted, the saved value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://proxy.example.com">https://proxy.example.com</a></para>
                /// </summary>
                [NameInMap("proxyUrl")]
                [Validation(Required=false)]
                public string ProxyUrl { get; set; }

                /// <summary>
                /// <para>Required when synchronization is enabled for DingTalk and Lark. It is sensitive input and is unrelated to the SCIM token.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-verification-token</para>
                /// </summary>
                [NameInMap("verificationToken")]
                [Validation(Required=false)]
                public string VerificationToken { get; set; }

            }

            /// <summary>
            /// <para>The OIDC logon configuration for CustomSSO. This configuration is mutually exclusive with the SAML configuration. It is used to configure an external IdP and does not support SCIM-based user synchronization. The client secret and private key are used only as sensitive inputs and are not returned in the response.</para>
            /// </summary>
            [NameInMap("oidc")]
            [Validation(Required=false)]
            public UpdateIdentityProviderRequestBodyOidc Oidc { get; set; }
            public class UpdateIdentityProviderRequestBodyOidc : TeaModel {
                /// <summary>
                /// <para>The authorization endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/authorize">https://idp.example.com/authorize</a></para>
                /// </summary>
                [NameInMap("authorizationEndpoint")]
                [Validation(Required=false)]
                public string AuthorizationEndpoint { get; set; }

                /// <summary>
                /// <para>The client authentication method.</para>
                /// 
                /// <b>Example:</b>
                /// <para>client_secret_post</para>
                /// </summary>
                [NameInMap("clientAuthMethod")]
                [Validation(Required=false)]
                public string ClientAuthMethod { get; set; }

                /// <summary>
                /// <para>The client ID of the external IdP.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-client</para>
                /// </summary>
                [NameInMap("clientId")]
                [Validation(Required=false)]
                public string ClientId { get; set; }

                /// <summary>
                /// <para>The client private key of the external IdP.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-----BEGIN PRIVATE KEY-----\nEXAMPLE_ONLY_REPLACE_WITH_YOUR_PKCS8_PRIVATE_KEY\n-----END PRIVATE KEY-----</para>
                /// </summary>
                [NameInMap("clientPrivateKey")]
                [Validation(Required=false)]
                public string ClientPrivateKey { get; set; }

                /// <summary>
                /// <para>The client secret of the external IdP.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-client-secret-not-for-production</para>
                /// </summary>
                [NameInMap("clientSecret")]
                [Validation(Required=false)]
                public string ClientSecret { get; set; }

                /// <summary>
                /// <para>The OIDC discovery endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/.well-known/openid-configuration">https://idp.example.com/.well-known/openid-configuration</a></para>
                /// </summary>
                [NameInMap("discoveryEndpoint")]
                [Validation(Required=false)]
                public string DiscoveryEndpoint { get; set; }

                /// <summary>
                /// <para>The issuer identifier of the OIDC identity provider. This value must match the iss claim in the ID token.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com">https://idp.example.com</a></para>
                /// </summary>
                [NameInMap("issuer")]
                [Validation(Required=false)]
                public string Issuer { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the automatic creation of a user upon the first OIDC logon (JIT). Valid values: true (enabled) and false (shutdown). Default value: false. If you do not specify this parameter during the initial configuration, the default value is used. If you do not specify this parameter during an update, the original value is retained. JIT is mutually exclusive with SCIM synchronization. JIT shutdown retains the users that have already been created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("jitProvisionEnabled")]
                [Validation(Required=false)]
                public bool? JitProvisionEnabled { get; set; }

                /// <summary>
                /// <para>The JWKS URI.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/jwks">https://idp.example.com/jwks</a></para>
                /// </summary>
                [NameInMap("jwksUri")]
                [Validation(Required=false)]
                public string JwksUri { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable Proof Key for Code Exchange (PKCE).</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("pkceRequired")]
                [Validation(Required=false)]
                public bool? PkceRequired { get; set; }

                /// <summary>
                /// <para>The list of scopes for the OIDC logon request. The list must include openid. You can add profile and email as needed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;openid&quot;,&quot;profile&quot;,&quot;email&quot;]</para>
                /// </summary>
                [NameInMap("scopes")]
                [Validation(Required=false)]
                public List<string> Scopes { get; set; }

                /// <summary>
                /// <para>The name of the ID token claim used to associate the OIDC logon user with an existing synchronized user. The value of this claim must match the externalId of the SCIM user. For example, for Microsoft Entra ID, you can use oid and map the SCIM externalId to the objectId of the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oid</para>
                /// </summary>
                [NameInMap("ssoMappingClaim")]
                [Validation(Required=false)]
                public string SsoMappingClaim { get; set; }

                /// <summary>
                /// <para>The token endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/token">https://idp.example.com/token</a></para>
                /// </summary>
                [NameInMap("tokenEndpoint")]
                [Validation(Required=false)]
                public string TokenEndpoint { get; set; }

                /// <summary>
                /// <para>The UserInfo endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/userinfo">https://idp.example.com/userinfo</a></para>
                /// </summary>
                [NameInMap("userinfoEndpoint")]
                [Validation(Required=false)]
                public string UserinfoEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The logon protocol for CustomSSO. SAML and OIDC are supported. When you submit the protocol configuration, use the protocol value corresponding to saml or oidc. You can omit this parameter if you only modify loginEnabled. DingTalk and Lark do not accept this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SAML</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The SAML configuration for CustomSSO. Choose either metadataXml or the four manual entry fields: entityId, loginUrl, bindingType, and x509Certificates. If not submitted, the existing configuration is retained. DingTalk and Lark do not accept this field.</para>
            /// </summary>
            [NameInMap("saml")]
            [Validation(Required=false)]
            public UpdateIdentityProviderRequestBodySaml Saml { get; set; }
            public class UpdateIdentityProviderRequestBodySaml : TeaModel {
                /// <summary>
                /// <para>HTTP-Redirect or HTTP-POST. Required for manual entry. The query returns the short name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HTTP-Redirect</para>
                /// </summary>
                [NameInMap("bindingType")]
                [Validation(Required=false)]
                public string BindingType { get; set; }

                /// <summary>
                /// <para>Required for manual entry. It must be non-empty and up to 2,048 characters in length. The existing configuration does not support replacement. It is different from our Entity ID queried by the SP.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/entity">https://idp.example.com/entity</a></para>
                /// </summary>
                [NameInMap("entityId")]
                [Validation(Required=false)]
                public string EntityId { get; set; }

                /// <summary>
                /// <para>Specifies whether to trigger automatic creation of a user when the user performs logon through SAML for the first time (JIT). A value of true enables the feature, and a value of false triggers shutdown. You can enable it directly during the initial configuration. If omitted, the default value is false. If omitted during an update, the original value is retained. JIT and SCIM synchronization are mutually exclusive. The shutdown of JIT retains the created users.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("jitProvisionEnabled")]
                [Validation(Required=false)]
                public bool? JitProvisionEnabled { get; set; }

                /// <summary>
                /// <para>Required for manual entry. It must be an absolute HTTPS URL and must not contain user credentials or fragments.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://idp.example.com/sso">https://idp.example.com/sso</a></para>
                /// </summary>
                [NameInMap("loginUrl")]
                [Validation(Required=false)]
                public string LoginUrl { get; set; }

                /// <summary>
                /// <para>The input is the XML text of a single IdP EntityDescriptor, up to 1 MiB in size. It is not a URL or file path. It is mutually exclusive with the four manual entry fields. DTD and external entities are prohibited. If both SSO bindings are declared at the same time, HTTP-POST takes precedence.</para>
                /// 
                /// <b>Example:</b>
                /// <para><EntityDescriptor xmlns="urn:oasis:names:tc:SAML:2.0:metadata" entityID="https://idp.example.com/entity"><IDPSSODescriptor protocolSupportEnumeration="urn:oasis:names:tc:SAML:2.0:protocol"><KeyDescriptor use="signing"><KeyInfo xmlns="http://www.w3.org/2000/09/xmldsig#"><X509Data><X509Certificate>MIICwDCCAaigAwIBAgIULlsHLfcADyBax5ZtFlj+YGzZVo0wDQYJKoZIhvcNAQELBQAwGjEYMBYGA1UEAwwPaWRwLmV4YW1wbGUuY29tMB4XDTI2MDEwMTAwMDAwMFoXDTM2MDEwMTAwMDAwMFowGjEYMBYGA1UEAwwPaWRwLmV4YW1wbGUuY29tMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAto0DN0W1CrPRzK9QZ9A1aApb4Lg8oGlp2c0PbN3LokXe/HzwxCMXx65IDnrenttxzTwp9BgUnUN/3LRzWaOL2UQ/vNYNW9LFLkI1T64UPyI7eyi28YlALhb41xkYhEp7rz+MjqifBzVZeTDUxBYtbK2hAhbYEL1+udwsXEx0KB7xuQ/rbI2OKeqAEAD1tfYg7T/SM2wrXNYhx+o1HtchM4/0I8Okkk27JQ4y3ofzC5sTySmFF1Y7XcpSd+5WSyazedhkAieo8AB01DkJV6nnKfH8sH0EBsnH3FP8FhqCLrIeEkjX9B9OcIRLGjiZqx4u/ryW1QhMldnv+pFfNjWy/wIDAQABMA0GCSqGSIb3DQEBCwUAA4IBAQC1hSQG8AwtGOoX2gKBK4Hi5XBrBreij8WlLTUWld0FINQ0Rg84f/27CjDthywj6wgxCesCuOVFhpxQa1UacsP/Gcai1aKABtLWImcaWECRYK5gDkwhTMFKM9mXA26hH1l4v/UR2iTpEK9H78egC4W7bs2LDTpPryuaNKTqP2O0tMbNkAHB8yecz5LxHXnxadL9Egow25g2RClvpifWqDnuS9TSbKkIWLcPLjocJj2K9ILpBwhXiXi/BiSgyYTLiYvVvih9vX4s+hKGZNJc0j92YLiOHDF0XH1oxgdVjfTmRiedeb2VZJZElptD92z0AqFR7z2d5B+OqpPA2gjuMLV5</X509Certificate></X509Data></KeyInfo></KeyDescriptor><SingleSignOnService Binding="urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect" Location="https://idp.example.com/sso"/></IDPSSODescriptor></EntityDescriptor></para>
                /// </summary>
                [NameInMap("metadataXml")]
                [Validation(Required=false)]
                public string MetadataXml { get; set; }

                /// <summary>
                /// <para>Required for manual entry. It must be a non-empty array using PEM X.509 certificate text. The current validity period is verified. Up to two certificates are allowed after deduplication.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;-----BEGIN CERTIFICATE-----\nMIICwDCCAaigAwIBAgIULlsHLfcADyBax5ZtFlj+YGzZVo0wDQYJKoZIhvcNAQEL\nBQAwGjEYMBYGA1UEAwwPaWRwLmV4YW1wbGUuY29tMB4XDTI2MDEwMTAwMDAwMFoX\nDTM2MDEwMTAwMDAwMFowGjEYMBYGA1UEAwwPaWRwLmV4YW1wbGUuY29tMIIBIjAN\nBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAto0DN0W1CrPRzK9QZ9A1aApb4Lg8\noGlp2c0PbN3LokXe/HzwxCMXx65IDnrenttxzTwp9BgUnUN/3LRzWaOL2UQ/vNYN\nW9LFLkI1T64UPyI7eyi28YlALhb41xkYhEp7rz+MjqifBzVZeTDUxBYtbK2hAhbY\nEL1+udwsXEx0KB7xuQ/rbI2OKeqAEAD1tfYg7T/SM2wrXNYhx+o1HtchM4/0I8Ok\nkk27JQ4y3ofzC5sTySmFF1Y7XcpSd+5WSyazedhkAieo8AB01DkJV6nnKfH8sH0E\nBsnH3FP8FhqCLrIeEkjX9B9OcIRLGjiZqx4u/ryW1QhMldnv+pFfNjWy/wIDAQAB\nMA0GCSqGSIb3DQEBCwUAA4IBAQC1hSQG8AwtGOoX2gKBK4Hi5XBrBreij8WlLTUW\nld0FINQ0Rg84f/27CjDthywj6wgxCesCuOVFhpxQa1UacsP/Gcai1aKABtLWImca\nWECRYK5gDkwhTMFKM9mXA26hH1l4v/UR2iTpEK9H78egC4W7bs2LDTpPryuaNKTq\nP2O0tMbNkAHB8yecz5LxHXnxadL9Egow25g2RClvpifWqDnuS9TSbKkIWLcPLjoc\nJj2K9ILpBwhXiXi/BiSgyYTLiYvVvih9vX4s+hKGZNJc0j92YLiOHDF0XH1oxgdV\njfTmRiedeb2VZJZElptD92z0AqFR7z2d5B+OqpPA2gjuMLV5\n-----END CERTIFICATE-----&quot;]</para>
                /// </summary>
                [NameInMap("x509Certificates")]
                [Validation(Required=false)]
                public List<string> X509Certificates { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to enable directory synchronization. If omitted, the original value is retained. For DingTalk and Lark, this switch controls the incremental synchronization of subsequent directory change events. For WeCom, enabling it for the first time triggers a full synchronization. To receive subsequent incremental events, you must configure directory callbacks. CustomSSO does not accept this field. You must use UpdateIdentityProviderSCIM.</para>
            /// </summary>
            [NameInMap("syncEnabled")]
            [Validation(Required=false)]
            public bool? SyncEnabled { get; set; }

            /// <summary>
            /// <para>Only DingTalk and Lark support setting the synchronization scope. Omit this field for WeCom. If omitted or set to null during an update, the original scope is retained. Saving the scope does not automatically execute a full synchronization.</para>
            /// </summary>
            [NameInMap("syncScope")]
            [Validation(Required=false)]
            public UpdateIdentityProviderRequestBodySyncScope SyncScope { get; set; }
            public class UpdateIdentityProviderRequestBodySyncScope : TeaModel {
                /// <summary>
                /// <para>For SelectedDepartments, it must contain at least one non-empty department ID, which should be obtained from ListIdentityProviderDepartments. For AllAuthorized, pass an empty array or omit it.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;10001&quot;]</para>
                /// </summary>
                [NameInMap("departmentIds")]
                [Validation(Required=false)]
                public List<string> DepartmentIds { get; set; }

                /// <summary>
                /// <para>AllAuthorized: the full authorization scope, subject to the application directory authorization limits. SelectedDepartments: the selected departments and all their sub-departments. When you explicitly submit syncScope, you must provide a valid mode, which is verified by the backend.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SelectedDepartments</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

            }

        }

    }

}
