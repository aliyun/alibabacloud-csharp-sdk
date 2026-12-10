// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class GetUserRequest : TeaModel {
        /// <summary>
        /// <para>The AccessKey ID of the Resource Access Management (RAM) user.</para>
        /// <remarks>
        /// <para>You must specify exactly one of the following parameters: <c>UserPrincipalName</c>, <c>UserId</c>, and <c>UserAccessKeyId</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>LTAI*******************</para>
        /// </summary>
        [NameInMap("UserAccessKeyId")]
        [Validation(Required=false)]
        public string UserAccessKeyId { get; set; }

        /// <summary>
        /// <para>The ID of the Resource Access Management (RAM) user.</para>
        /// <remarks>
        /// <para>You must specify exactly one of the following parameters: <c>UserPrincipalName</c>, <c>UserId</c>, and <c>UserAccessKeyId</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20732900249392****</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The logon Resource Access Management (RAM) user.</para>
        /// <para>The format is <c>&lt;username&gt;@&lt;AccountAlias&gt;.onaliyun.com</c>, where <c>&lt;username&gt;</c> is the Resource Access Management (RAM) user and <c>&lt;AccountAlias&gt;.onaliyun.com</c> is the default domain name. </para>
        /// <para>The <c>UserPrincipalName</c> must be 1 to 128 characters in length and can contain letters, digits, periods (.), hyphens (-), and underscores (_). The <c>&lt;username&gt;</c> must be 1 to 64 characters in length.</para>
        /// <remarks>
        /// <para>You must specify exactly one of the following parameters: <c>UserPrincipalName</c>, <c>UserId</c>, and <c>UserAccessKeyId</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test@example.onaliyun.com">test@example.onaliyun.com</a></para>
        /// </summary>
        [NameInMap("UserPrincipalName")]
        [Validation(Required=false)]
        public string UserPrincipalName { get; set; }

    }

}
