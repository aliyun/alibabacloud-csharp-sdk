// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CustomRole : TeaModel {
        /// <summary>
        /// <para>The creation time, represented as a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714058507</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The directly assigned denied permissions, excluding expanded sub-policies.</para>
        /// </summary>
        [NameInMap("deniedPolicies")]
        [Validation(Required=false)]
        public List<CustomRoleDeniedPolicies> DeniedPolicies { get; set; }
        public class CustomRoleDeniedPolicies : TeaModel {
            /// <summary>
            /// <para>The policy ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>06d81ae2-xxxx-xxxx-xxxx-xxxxxxxxxxxx</para>
            /// </summary>
            [NameInMap("policyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SECURITY__LIST_CUSTOM_ROLES</para>
            /// </summary>
            [NameInMap("policyName")]
            [Validation(Required=false)]
            public string PolicyName { get; set; }

        }

        /// <summary>
        /// <para>The role description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom development role</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The last modified time, represented as a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714058843</para>
        /// </summary>
        [NameInMap("modifiedAt")]
        [Validation(Required=false)]
        public long? ModifiedAt { get; set; }

        /// <summary>
        /// <para>The project name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-namespace</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The directly assigned accepted permissions, excluding expanded sub-policies.</para>
        /// </summary>
        [NameInMap("policies")]
        [Validation(Required=false)]
        public List<CustomRolePolicies> Policies { get; set; }
        public class CustomRolePolicies : TeaModel {
            /// <summary>
            /// <para>The policy ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>06d81ae2-xxxx-xxxx-xxxx-xxxxxxxxxxxx</para>
            /// </summary>
            [NameInMap("policyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SECURITY__LIST_CUSTOM_ROLES</para>
            /// </summary>
            [NameInMap("policyName")]
            [Validation(Required=false)]
            public string PolicyName { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether the role is predefined.</para>
        /// </summary>
        [NameInMap("preDefined")]
        [Validation(Required=false)]
        public bool? PreDefined { get; set; }

        /// <summary>
        /// <para>The role ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5f2d9a8c-xxxx-xxxx-xxxx-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("roleId")]
        [Validation(Required=false)]
        public string RoleId { get; set; }

        /// <summary>
        /// <para>The role name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>developer-role</para>
        /// </summary>
        [NameInMap("roleName")]
        [Validation(Required=false)]
        public string RoleName { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a14bd5d90a****</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
