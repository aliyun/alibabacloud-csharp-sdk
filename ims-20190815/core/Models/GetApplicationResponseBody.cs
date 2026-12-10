// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class GetApplicationResponseBody : TeaModel {
        /// <summary>
        /// <para>The application information.</para>
        /// </summary>
        [NameInMap("Application")]
        [Validation(Required=false)]
        public GetApplicationResponseBodyApplication Application { get; set; }
        public class GetApplicationResponseBodyApplication : TeaModel {
            /// <summary>
            /// <para>The validity period of the access token. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3600</para>
            /// </summary>
            [NameInMap("AccessTokenValidity")]
            [Validation(Required=false)]
            public int? AccessTokenValidity { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID to which the application belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>177242285274****</para>
            /// </summary>
            [NameInMap("AccountId")]
            [Validation(Required=false)]
            public string AccountId { get; set; }

            /// <summary>
            /// <para>The application ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>472457090344041****</para>
            /// </summary>
            [NameInMap("AppId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>The application name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>myapp</para>
            /// </summary>
            [NameInMap("AppName")]
            [Validation(Required=false)]
            public string AppName { get; set; }

            /// <summary>
            /// <para>The application type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>WebApp: web applications that are based on browser interactions.</description></item>
            /// <item><description>NativeApp: local applications that run in operating systems, such as desktop or shift operating systems.</description></item>
            /// <item><description>ServerApp: applications that directly access Alibaba Cloud services without requiring user logon. Currently, only user synchronization applications based on the System for Cross-domain Identity Management protocol are supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WebApp</para>
            /// </summary>
            [NameInMap("AppType")]
            [Validation(Required=false)]
            public string AppType { get; set; }

            /// <summary>
            /// <para>The application assignment type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AllowAll: full assignment. All RAM users and roles within the account are allowed to use the application.</description></item>
            /// <item><description>OnDemand: on-demand assignment. Only specified RAM users and roles within the account are allowed to use the application.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AllowAll</para>
            /// </summary>
            [NameInMap("AssignmentType")]
            [Validation(Required=false)]
            public string AssignmentType { get; set; }

            /// <summary>
            /// <para>The creation time. Format: RFC 3339 (UTC). Example: 2020-10-23T08:06:57Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-23T08:06:57Z</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The delegated scope information of the application.</para>
            /// </summary>
            [NameInMap("DelegatedScope")]
            [Validation(Required=false)]
            public GetApplicationResponseBodyApplicationDelegatedScope DelegatedScope { get; set; }
            public class GetApplicationResponseBodyApplicationDelegatedScope : TeaModel {
                [NameInMap("PredefinedScopes")]
                [Validation(Required=false)]
                public GetApplicationResponseBodyApplicationDelegatedScopePredefinedScopes PredefinedScopes { get; set; }
                public class GetApplicationResponseBodyApplicationDelegatedScopePredefinedScopes : TeaModel {
                    [NameInMap("PredefinedScope")]
                    [Validation(Required=false)]
                    public List<GetApplicationResponseBodyApplicationDelegatedScopePredefinedScopesPredefinedScope> PredefinedScope { get; set; }
                    public class GetApplicationResponseBodyApplicationDelegatedScopePredefinedScopesPredefinedScope : TeaModel {
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        [NameInMap("Required")]
                        [Validation(Required=false)]
                        public bool? Required { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The display name of the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>myapp</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Specifies whether the application can be installed by other accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsMultiTenant")]
            [Validation(Required=false)]
            public bool? IsMultiTenant { get; set; }

            /// <summary>
            /// <para>Specifies whether user authorization is required. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: User authorization is required.</description></item>
            /// <item><description>false: User authorization is not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NeedPrincipalConsent")]
            [Validation(Required=false)]
            public bool? NeedPrincipalConsent { get; set; }

            /// <summary>
            /// <para>The OAuth protocol version of the application. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>2.0</c>: OAuth 2.0 protocol.</description></item>
            /// <item><description><c>2.1</c>: OAuth 2.1 protocol.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2.0</para>
            /// </summary>
            [NameInMap("ProtocolVersion")]
            [Validation(Required=false)]
            public string ProtocolVersion { get; set; }

            [NameInMap("RedirectUris")]
            [Validation(Required=false)]
            public GetApplicationResponseBodyApplicationRedirectUris RedirectUris { get; set; }
            public class GetApplicationResponseBodyApplicationRedirectUris : TeaModel {
                [NameInMap("RedirectUri")]
                [Validation(Required=false)]
                public List<string> RedirectUri { get; set; }

            }

            /// <summary>
            /// <para>The validity period of the refresh token. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7776000</para>
            /// </summary>
            [NameInMap("RefreshTokenValidity")]
            [Validation(Required=false)]
            public int? RefreshTokenValidity { get; set; }

            /// <summary>
            /// <para>Specifies whether an application secret is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SecretRequired")]
            [Validation(Required=false)]
            public bool? SecretRequired { get; set; }

            /// <summary>
            /// <para>The update time. Format: RFC 3339 (UTC). Example: 2020-10-23T08:06:57Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-23T08:06:57Z</para>
            /// </summary>
            [NameInMap("UpdateDate")]
            [Validation(Required=false)]
            public string UpdateDate { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6616F09B-2768-4C11-8866-A8EE4C4A583E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
