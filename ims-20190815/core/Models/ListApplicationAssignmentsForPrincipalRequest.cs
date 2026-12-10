// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class ListApplicationAssignmentsForPrincipalRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of results per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. This parameter is not required for the first call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The principal name of the RAM user or the name of the RAM role.</para>
        /// <list type="bullet">
        /// <item><description>User principal name: The format is <c>&lt;username&gt;@&lt;account-id&gt;.onaliyun.com</c>. You can obtain it by calling the GetUser or ListUsers API operation.</description></item>
        /// <item><description>Role name: You can obtain it by calling the RAM ListRoles API operation.</description></item>
        /// </list>
        /// <para>This parameter is required. If you do not specify this parameter, the call fails and the error code <c>MissingPrincipalName</c> (400) is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:user@example.onaliyun.com">user@example.onaliyun.com</a></para>
        /// </summary>
        [NameInMap("PrincipalName")]
        [Validation(Required=false)]
        public string PrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the target principal for the application assignment.</para>
        /// <list type="bullet">
        /// <item><description>user: The principal type is RAM user. In this case, PrincipalName must be a user principal name.</description></item>
        /// <item><description>role: The principal type is RAM role. In this case, PrincipalName must be a role name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("PrincipalType")]
        [Validation(Required=false)]
        public string PrincipalType { get; set; }

    }

}
