// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class UpdateApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>472457090344041****</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        /// <summary>
        /// <para>The validity period of the access token.</para>
        /// <para>Valid values: 900 to 10800. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("NewAccessTokenValidity")]
        [Validation(Required=false)]
        public int? NewAccessTokenValidity { get; set; }

        /// <summary>
        /// <para>The application assignment type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AllowAll: Full assignment. All RAM users and roles under the account are allowed to use the application.</description></item>
        /// <item><description>OnDemand: On-demand assignment. Only specified RAM users and roles under the account are allowed to use the application.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AlloAll</para>
        /// </summary>
        [NameInMap("NewAssignmentType")]
        [Validation(Required=false)]
        public string NewAssignmentType { get; set; }

        /// <summary>
        /// <para>The display name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NewApp</para>
        /// </summary>
        [NameInMap("NewDisplayName")]
        [Validation(Required=false)]
        public string NewDisplayName { get; set; }

        /// <summary>
        /// <para>Specifies whether the application can be installed by other accounts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Allowed.</para>
        /// </description></item>
        /// <item><description><para>false: Not allowed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NewIsMultiTenant")]
        [Validation(Required=false)]
        public bool? NewIsMultiTenant { get; set; }

        /// <summary>
        /// <para>Specifies whether user authorization is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: In addition to the authorization required during application installation, the user must also authorize the application <b>each time</b> they use it for OAuth logon.</description></item>
        /// <item><description>false: Authorization is required only during application installation. No additional authorization is required when the user uses the application for OAuth logon later.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NewNeedPrincipalConsent")]
        [Validation(Required=false)]
        public bool? NewNeedPrincipalConsent { get; set; }

        /// <summary>
        /// <para>The application permission scopes.</para>
        /// <para>For the valid values and descriptions of application permission scopes, see <a href="https://help.aliyun.com/document_detail/93693.html">OAuth scopes</a>. You can also call the <a href="https://help.aliyun.com/document_detail/187206.html">ListPredefinedScopes</a> operation to obtain the application permission scopes supported by different application types.</para>
        /// <para>Separate multiple scopes with semicolons (;).</para>
        /// <para>The new scopes overwrite the original scopes. For example, if the original scope is /acs/ccc and the new scope is /acs/alidns, the effective scope is /acs/alidns. To add /acs/alidns to the original scopes, set the new scopes to /acs/ccc;/acs/alidns.</para>
        /// 
        /// <b>Example:</b>
        /// <para>openid</para>
        /// </summary>
        [NameInMap("NewPredefinedScopes")]
        [Validation(Required=false)]
        public string NewPredefinedScopes { get; set; }

        /// <summary>
        /// <para>The callback URLs. Separate multiple URLs with semicolons (;).</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.example.com">https://www.example.com</a></para>
        /// </summary>
        [NameInMap("NewRedirectUris")]
        [Validation(Required=false)]
        public string NewRedirectUris { get; set; }

        /// <summary>
        /// <para>The validity period of the refresh token.</para>
        /// <para>Valid values: 7200 to 31536000. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7776000</para>
        /// </summary>
        [NameInMap("NewRefreshTokenValidity")]
        [Validation(Required=false)]
        public int? NewRefreshTokenValidity { get; set; }

        /// <summary>
        /// <para>The required application permission scopes.</para>
        /// <para>You can set one or more scopes in RequiredScopes as required. After a scope is set as required, it is selected by default and cannot be deselected when a user authorizes the application.</para>
        /// <para>If you also specify NewPredefinedScopes, the scope list of the application is reset by using NewPredefinedScopes first, and then this parameter is used to specify whether the scopes are required.</para>
        /// <para>Separate multiple scopes with semicolons (;).</para>
        /// <para>The new required scopes overwrite the original required scopes.</para>
        /// <remarks>
        /// <para>If a scope specified in RequiredScopes is not included in PredefinedScopes, the required setting for this scope does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>profile;aliuid</para>
        /// </summary>
        [NameInMap("NewRequiredScopes")]
        [Validation(Required=false)]
        public string NewRequiredScopes { get; set; }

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
        /// <item><description>For NativeApp applications, you can set this value to true or false. If you do not specify this parameter, the default value is false. Because such applications usually run in untrusted environments and cannot effectively protect application secrets, do not set this value to true unless necessary. For more information, see <a href="https://help.aliyun.com/document_detail/93697.html">Log on to Alibaba Cloud from a native application</a>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NewSecretRequired")]
        [Validation(Required=false)]
        public bool? NewSecretRequired { get; set; }

    }

}
