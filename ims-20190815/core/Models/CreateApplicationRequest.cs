// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class CreateApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the access token.</para>
        /// <para>Valid values: 900 to 10800. Unit: seconds.</para>
        /// <para>Default value: 3600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("AccessTokenValidity")]
        [Validation(Required=false)]
        public int? AccessTokenValidity { get; set; }

        /// <summary>
        /// <para>The application name.</para>
        /// <para>The maximum length is 64 characters. Only letters, digits, periods (.), underscores (_), and hyphens (-) are allowed.</para>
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
        /// <item><description>WebApp: web applications that interact with users through browsers. </description></item>
        /// <item><description>NativeApp: native applications that run in operating systems, primarily on desktop or shift operating systems. </description></item>
        /// <item><description>ServerApp: applications that directly access Alibaba Cloud services without requiring user logons. Currently, only user synchronization applications based on the System for Cross-domain Identity Management protocol are supported.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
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
        /// <item><description>AllowAll: assigns the application to all RAM users and roles in the account, allowing them to use the application.</description></item>
        /// <item><description>OnDemand: assigns the application only to specified RAM users and roles in the account, allowing only them to use the application.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AllowAll</para>
        /// </summary>
        [NameInMap("AssignmentType")]
        [Validation(Required=false)]
        public string AssignmentType { get; set; }

        /// <summary>
        /// <para>The display name of the application.</para>
        /// <para>Maximum length: 24 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myapp</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>Specifies whether the application can be installed by other accounts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: For NativeApp and ServerApp applications, if this value is empty, the default value is true.</description></item>
        /// <item><description>false: For WebApp applications, if this value is empty, the default value is false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsMultiTenant")]
        [Validation(Required=false)]
        public bool? IsMultiTenant { get; set; }

        /// <summary>
        /// <para>Specifies whether user authorization is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: In addition to the authorization required during application installation, users must also authorize the application <b>each time</b> they use it for OAuth logon.</description></item>
        /// <item><description>false: Authorization is required only during application installation. Users do not need additional authorization when they use the application for OAuth logon later.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedPrincipalConsent")]
        [Validation(Required=false)]
        public bool? NeedPrincipalConsent { get; set; }

        /// <summary>
        /// <para>The scopes of the application.</para>
        /// <para>For the valid values and descriptions of application scopes, see <a href="https://help.aliyun.com/document_detail/93693.html">OAuth scopes</a>. You can also call the <a href="https://help.aliyun.com/document_detail/187206.html">ListPredefinedScopes</a> operation to obtain the scopes supported by different application types.</para>
        /// <para>Separate multiple scopes with semicolons (;).</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliuid;profile</para>
        /// </summary>
        [NameInMap("PredefinedScopes")]
        [Validation(Required=false)]
        public string PredefinedScopes { get; set; }

        /// <summary>
        /// <para>The OAuth protocol version of the application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>2.0: OAuth 2.0 protocol.</description></item>
        /// <item><description>2.1: OAuth 2.1 protocol.</description></item>
        /// </list>
        /// <para>Default value: 2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0</para>
        /// </summary>
        [NameInMap("ProtocolVersion")]
        [Validation(Required=false)]
        public string ProtocolVersion { get; set; }

        /// <summary>
        /// <para>The redirect URIs.</para>
        /// <para>Separate multiple URIs with semicolons (;).</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com">https://www.example.com</a></para>
        /// </summary>
        [NameInMap("RedirectUris")]
        [Validation(Required=false)]
        public string RedirectUris { get; set; }

        /// <summary>
        /// <para>The validity period of the refresh token.</para>
        /// <para>Valid values: 7200 to 31536000. Unit: seconds.</para>
        /// <para>Default value:</para>
        /// <list type="bullet">
        /// <item><description>For NativeApp and ServerApp applications, if this value is empty, the default value is 2592000 seconds (30 days).</description></item>
        /// <item><description>For WebApp applications, if this value is empty, the default value is 7776000 seconds (90 days).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2592000</para>
        /// </summary>
        [NameInMap("RefreshTokenValidity")]
        [Validation(Required=false)]
        public int? RefreshTokenValidity { get; set; }

        /// <summary>
        /// <para>The required scopes of the application.</para>
        /// <para>You can set one or more scopes in RequiredScopes as required. After a scope is set as required, it is selected by default and cannot be deselected when a user authorizes the application.</para>
        /// <para>Separate multiple scopes with semicolons (;).</para>
        /// <remarks>
        /// <para>If a scope that you specify in RequiredScopes is not included in PredefinedScopes, the required scope does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>aliuid</para>
        /// </summary>
        [NameInMap("RequiredScopes")]
        [Validation(Required=false)]
        public string RequiredScopes { get; set; }

        /// <summary>
        /// <para>Specifies whether an application secret is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><list type="bullet">
        /// <item><description>For WebApp and ServerApp applications, this value is forcibly set to true and cannot be modified.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><list type="bullet">
        /// <item><description>For NativeApp applications, you can set this value to true or false. If you do not specify this value, the default value is false. Because such applications often run in untrusted environments and cannot effectively protect application secrets, do not set this value to true unless necessary. For more information, see <a href="https://help.aliyun.com/document_detail/93697.html">Log on to Alibaba Cloud from a native application</a>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SecretRequired")]
        [Validation(Required=false)]
        public bool? SecretRequired { get; set; }

    }

}
