// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CustomRoleDetail : TeaModel {
        /// <summary>
        /// <para>The creation time. The value is a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714058507</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The directly assigned denied permissions, without expanding sub-policies.</para>
        /// </summary>
        [NameInMap("deniedPolicies")]
        [Validation(Required=false)]
        public List<CustomRoleDetailDeniedPolicies> DeniedPolicies { get; set; }
        public class CustomRoleDetailDeniedPolicies : TeaModel {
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
        /// <para>The last modified time. The value is a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714058843</para>
        /// </summary>
        [NameInMap("modifiedAt")]
        [Validation(Required=false)]
        public long? ModifiedAt { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-namespace</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The complete set of effective (accepted) permissions, including directly assigned items (source is DIRECT) and items introduced by expanding sub-policies (source is SUB_POLICY).</para>
        /// </summary>
        [NameInMap("policies")]
        [Validation(Required=false)]
        public List<CustomRoleDetailPolicies> Policies { get; set; }
        public class CustomRoleDetailPolicies : TeaModel {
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

            /// <summary>
            /// <para>The permission source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DIRECT: directly assigned</description></item>
            /// <item><description>SUB_POLICY: introduced by recursively expanding sub-policies of directly assigned policies</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DIRECT</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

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
