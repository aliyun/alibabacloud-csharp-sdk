// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class DeleteApplicationAssignmentRequest : TeaModel {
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
        /// <para>The RAM user principal name or role name.</para>
        /// <list type="bullet">
        /// <item><description>User principal name: The format is <c>&lt;username&gt;@&lt;account-id&gt;.onaliyun.com</c>. You can query it by calling the <c>GetUser</c> or <c>ListUsers</c> API.</description></item>
        /// <item><description>Role name: You can query it by calling the RAM <c>ListRoles</c> API.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:user@example.onaliyun.com">user@example.onaliyun.com</a></para>
        /// </summary>
        [NameInMap("PrincipalName")]
        [Validation(Required=false)]
        public string PrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the target principal for the application assignment. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>user: The principal type is RAM user. In this case, PrincipalName must be the user principal name.</description></item>
        /// <item><description>role: The principal type is RAM role. In this case, PrincipalName must be the role name.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("PrincipalType")]
        [Validation(Required=false)]
        public string PrincipalType { get; set; }

    }

}
