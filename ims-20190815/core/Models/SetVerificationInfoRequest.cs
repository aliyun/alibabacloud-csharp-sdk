// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class SetVerificationInfoRequest : TeaModel {
        /// <summary>
        /// <para>The email address.</para>
        /// <remarks>
        /// <para>This parameter is required when <c>VerifyType</c> is set to <c>email</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The mobile phone number.</para>
        /// <remarks>
        /// <para>This parameter is required when <c>VerifyType</c> is set to <c>sms</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>86-13900001234</para>
        /// </summary>
        [NameInMap("MobilePhone")]
        [Validation(Required=false)]
        public string MobilePhone { get; set; }

        /// <summary>
        /// <para>The logon name of the Resource Access Management (RAM) user.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test@example.onaliyun.com">test@example.onaliyun.com</a></para>
        /// </summary>
        [NameInMap("UserPrincipalName")]
        [Validation(Required=false)]
        public string UserPrincipalName { get; set; }

        /// <summary>
        /// <para>The multi-factor authentication method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>sms: secure phone</description></item>
        /// <item><description>email: security email address</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sms</para>
        /// </summary>
        [NameInMap("VerifyType")]
        [Validation(Required=false)]
        public string VerifyType { get; set; }

    }

}
