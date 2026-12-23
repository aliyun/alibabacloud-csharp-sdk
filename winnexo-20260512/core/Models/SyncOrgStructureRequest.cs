// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class SyncOrgStructureRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. If specified, the operation is performed as the user identified by opsUserId or opsUserCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The enterprise identifier. The value must be the same as the corpId returned by listAvailableConfigs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exampleCorpId</para>
        /// </summary>
        [NameInMap("corpId")]
        [Validation(Required=false)]
        public string CorpId { get; set; }

        /// <summary>
        /// <para>The list of departments. The list must contain at least one root department.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("departments")]
        [Validation(Required=false)]
        public List<SyncOrgStructureRequestDepartments> Departments { get; set; }
        public class SyncOrgStructureRequestDepartments : TeaModel {
            /// <summary>
            /// <para>The department ID. This is an external identifier, and the client must ensure its uniqueness.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleDeptId</para>
            /// </summary>
            [NameInMap("deptId")]
            [Validation(Required=false)]
            public string DeptId { get; set; }

            /// <summary>
            /// <para>The department name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>string_value</para>
            /// </summary>
            [NameInMap("deptName")]
            [Validation(Required=false)]
            public string DeptName { get; set; }

            /// <summary>
            /// <para>The sort order. A smaller value indicates a higher priority.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("order")]
            [Validation(Required=false)]
            public long? Order { get; set; }

            /// <summary>
            /// <para>The parent department ID. A value of null indicates a level-1 or root department.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleParentDeptId</para>
            /// </summary>
            [NameInMap("parentDeptId")]
            [Validation(Required=false)]
            public string ParentDeptId { get; set; }

        }

        /// <summary>
        /// <para>The list of members. This parameter is required when syncMembers is set to true.</para>
        /// </summary>
        [NameInMap("members")]
        [Validation(Required=false)]
        public List<SyncOrgStructureRequestMembers> Members { get; set; }
        public class SyncOrgStructureRequestMembers : TeaModel {
            /// <summary>
            /// <para>The user identifier. In SAML scenarios, this is the email address or UPN, and it must match rbj_user_account.account_id.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleAccountId</para>
            /// </summary>
            [NameInMap("accountId")]
            [Validation(Required=false)]
            public string AccountId { get; set; }

            /// <summary>
            /// <para>The ID of the department to which the member belongs. The value must correspond to a deptId in departments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleDeptId</para>
            /// </summary>
            [NameInMap("deptId")]
            [Validation(Required=false)]
            public string DeptId { get; set; }

            /// <summary>
            /// <para>The user name. This parameter is optional and used for display purposes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SampleName.pdf</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The proxy user identifier value, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). You must specify either this parameter or opsUserId. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The proxy user identifier value, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). You must specify either this parameter or opsUserCode. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The platform type. Valid values: saml, oauth2, and custom.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>saml</para>
        /// </summary>
        [NameInMap("platformType")]
        [Validation(Required=false)]
        public string PlatformType { get; set; }

        /// <summary>
        /// <para>The SSO configuration ID. This parameter is optional for SAML and OAuth2. If not specified, it is automatically derived based on corpId. If multiple IdPs use the same corpId, you must explicitly specify this parameter. Otherwise, an AMBIGUOUS error is returned. This parameter is not required for custom.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exampleSsoSettingsId</para>
        /// </summary>
        [NameInMap("ssoSettingsId")]
        [Validation(Required=false)]
        public string SsoSettingsId { get; set; }

        /// <summary>
        /// <para>Specifies whether to synchronize member relationships. This parameter is forcibly set to false in custom mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("syncMembers")]
        [Validation(Required=false)]
        public bool? SyncMembers { get; set; }

        /// <summary>
        /// <para>The tenant ID. This is a common parameter. If not specified, the default tenant of the caller is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
