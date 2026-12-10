// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class GetLoginProfileResponseBody : TeaModel {
        /// <summary>
        /// <para>The console logon profile.</para>
        /// </summary>
        [NameInMap("LoginProfile")]
        [Validation(Required=false)]
        public GetLoginProfileResponseBodyLoginProfile LoginProfile { get; set; }
        public class GetLoginProfileResponseBodyLoginProfile : TeaModel {
            /// <summary>
            /// <para>Specifies whether console logon is automatically disabled when the idle disablement conditions are met. This feature is enabled by default and cannot be disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AutoDisableLoginStatus")]
            [Validation(Required=false)]
            public string AutoDisableLoginStatus { get; set; }

            /// <summary>
            /// <para>The last console logon time in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-14T07:25:25Z</para>
            /// </summary>
            [NameInMap("LastLoginTime")]
            [Validation(Required=false)]
            public string LastLoginTime { get; set; }

            /// <summary>
            /// <para>Specifies whether the user is required to enable multi-factor authentication (MFA). Valid values:</para>
            /// <list type="bullet">
            /// <item><description>false: MFA is not required.</description></item>
            /// <item><description>true: MFA is required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("MFABindRequired")]
            [Validation(Required=false)]
            public bool? MFABindRequired { get; set; }

            /// <summary>
            /// <para>Specifies whether the Resource Access Management (RAM) user must reset the password upon the next logon. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>false: The user is not required to reset the password.</description></item>
            /// <item><description>true: The user must reset the password.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("PasswordResetRequired")]
            [Validation(Required=false)]
            public bool? PasswordResetRequired { get; set; }

            /// <summary>
            /// <para>The status of the initial password. An initial password is the password set when console logon is newly created or re-enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>&quot;NotInitial&quot;: The password is not an initial password.</description></item>
            /// <item><description>&quot;InitialValid&quot;: The initial password is valid.</description></item>
            /// <item><description>&quot;InitialExpired&quot;: The initial password has expired.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NotInitial</para>
            /// </summary>
            [NameInMap("PasswordStatus")]
            [Validation(Required=false)]
            public string PasswordStatus { get; set; }

            /// <summary>
            /// <para>Indicates whether console logon is enabled or disabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Active: Console logon is enabled.</description></item>
            /// <item><description>Inactive: Console logon is disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-14T06:56:45Z</para>
            /// </summary>
            [NameInMap("UpdateDate")]
            [Validation(Required=false)]
            public string UpdateDate { get; set; }

            /// <summary>
            /// <para>The logon name of the Resource Access Management (RAM) user.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:test@example.onaliyun.com">test@example.onaliyun.com</a></para>
            /// </summary>
            [NameInMap("UserPrincipalName")]
            [Validation(Required=false)]
            public string UserPrincipalName { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E517F18B-632C-48FC-93F1-CDCBCC6F8444</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
