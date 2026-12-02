// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class GrantUserPermissionsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of permissions. The value is a JSON array string. You must pass all permissions. To add a permission, add an item to the list. To delete a permission, remove the item from the list. The following list describes the fields in the example value:</para>
        /// <list type="bullet">
        /// <item><description><para><c>IsCustom</c>: A required parameter. The value is fixed to <c>true</c>.</para>
        /// </description></item>
        /// <item><description><para><c>Cluster</c>: The ID of the service mesh instance.</para>
        /// </description></item>
        /// <item><description><para><c>RoleName</c>: The name of the permission. Valid values: <c>istio-admin</c>, <c>istio-ops</c>, and <c>istio-readonly</c>. These values correspond to the administrator, mesh resource administrator, and read-only permissions, respectively.</para>
        /// </description></item>
        /// <item><description><para><c>IsRamRole</c>: The entity to which the permissions are granted. Set the value to <c>true</c> if the entity is a RAM role. Otherwise, set the value to <c>false</c>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;IsCustom&quot;:true,&quot;RoleName&quot;:&quot;istio-ops&quot;,&quot;Cluster&quot;:&quot;c57b848115458460583a4260cb713****&quot;,&quot;RoleType&quot;:&quot;custom&quot;,&quot;IsRamRole&quot;:false},{&quot;IsCustom&quot;:true,&quot;RoleName&quot;:&quot;istio-ops&quot;,&quot;Cluster&quot;:&quot;c4ec191f4e12145c09286ea3e2b8f****&quot;,&quot;RoleType&quot;:&quot;custom&quot;,&quot;IsRamRole&quot;:false}]</para>
        /// </summary>
        [NameInMap("Permissions")]
        [Validation(Required=false)]
        public string Permissions { get; set; }

        /// <summary>
        /// <para>The ID of the RAM user or RAM role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>27852573609480****</para>
        /// </summary>
        [NameInMap("SubAccountUserId")]
        [Validation(Required=false)]
        public string SubAccountUserId { get; set; }

        /// <summary>
        /// <para>A list of RAM user or RAM role IDs. You can grant permissions to multiple users at a time.</para>
        /// </summary>
        [NameInMap("SubAccountUserIds")]
        [Validation(Required=false)]
        public string SubAccountUserIdsShrink { get; set; }

    }

}
