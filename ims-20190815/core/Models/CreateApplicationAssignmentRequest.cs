// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class CreateApplicationAssignmentRequest : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// <para>Before calling this operation, the assignment type (<c>AssignmentType</c>) of the target application must be set to <c>OnDemand</c> (on-demand assignment). Valid values of the assignment type:</para>
        /// <list type="bullet">
        /// <item><description><c>AllowAll</c>: No assignment is required. All RAM users and roles are allowed to access the application.</description></item>
        /// <item><description><c>OnDemand</c>: On-demand assignment. RAM users and roles can access the application only after it is assigned to them.</description></item>
        /// </list>
        /// <para>If the current assignment type of the target application is <c>AllowAll</c>, you must first call <c>SetApplicationAssignmentType</c> to switch it to <c>OnDemand</c>, and then call this operation to assign the application to the specified principal. You can call <c>GetApplicationProvisionInfo</c> or <c>ListApplicationProvisionInfos</c> to query the current assignment type of the target application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>472457090344041****</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        /// <summary>
        /// <para>The principal name of the RAM user or the role name.</para>
        /// <list type="bullet">
        /// <item><description>User principal name: The format is <c>&lt;username&gt;@&lt;account-id&gt;.onaliyun.com</c>. You can obtain it by calling the <c>GetUser</c> or <c>ListUsers</c> operation.</description></item>
        /// <item><description>Role name: You can obtain it by calling the RAM <c>ListRoles</c> operation.</description></item>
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
        /// <para>The type of the principal to which the application is assigned.</para>
        /// <list type="bullet">
        /// <item><description>user: The principal is a RAM user. In this case, PrincipalName must be the user principal name.</description></item>
        /// <item><description>role: The principal is a RAM role. In this case, PrincipalName must be the role name.</description></item>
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
