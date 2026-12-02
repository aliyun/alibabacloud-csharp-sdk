// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeUserPermissionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of permissions.</para>
        /// </summary>
        [NameInMap("Permissions")]
        [Validation(Required=false)]
        public List<DescribeUserPermissionsResponseBodyPermissions> Permissions { get; set; }
        public class DescribeUserPermissionsResponseBodyPermissions : TeaModel {
            /// <summary>
            /// <para>The entity to which the permissions are granted. The value is <c>true</c> if the entity is a RAM role. Otherwise, the value is <c>false</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsRamRole")]
            [Validation(Required=false)]
            public string IsRamRole { get; set; }

            /// <summary>
            /// <para>A required parameter. The value is fixed to <c>0</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ParentId")]
            [Validation(Required=false)]
            public string ParentId { get; set; }

            /// <summary>
            /// <para>The ID of the grid instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c57b848115458460583a4260cb713****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>A required parameter. The value is fixed to <c>cluster</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cluster</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The name of the permission. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>istio-admin</c>: administrator.</para>
            /// </description></item>
            /// <item><description><para><c>istio-ops</c>: grid resource administrator.</para>
            /// </description></item>
            /// <item><description><para><c>istio-readonly</c>: read-only permission.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>istio-admin</para>
            /// </summary>
            [NameInMap("RoleName")]
            [Validation(Required=false)]
            public string RoleName { get; set; }

            /// <summary>
            /// <para>A required parameter. The value is fixed to <c>custom</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("RoleType")]
            [Validation(Required=false)]
            public string RoleType { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A7C9E37-C171-584F-9A99-869B48C4196D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
