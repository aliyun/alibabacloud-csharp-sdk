// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam20211201.Models
{
    public class UpdateCloudPermissionTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether users are allowed to apply for the permission template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AllowRequest")]
        [Validation(Required=false)]
        public bool? AllowRequest { get; set; }

        /// <summary>
        /// <para>The applicable scope of the permission template, including the scope type and specified users, groups, or organizational units.</para>
        /// </summary>
        [NameInMap("ApplicableScope")]
        [Validation(Required=false)]
        public UpdateCloudPermissionTemplateRequestApplicableScope ApplicableScope { get; set; }
        public class UpdateCloudPermissionTemplateRequestApplicableScope : TeaModel {
            /// <summary>
            /// <para>The list of group IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;group_d6sbsusdfa4h66ec3il7yxxxx&quot;]</para>
            /// </summary>
            [NameInMap("GroupIds")]
            [Validation(Required=false)]
            public List<string> GroupIds { get; set; }

            /// <summary>
            /// <para>The list of organizational unit IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;ou_d6sbsuudfgf4h66ec3il7yxxxx&quot;]</para>
            /// </summary>
            [NameInMap("OrganizationalUnitIds")]
            [Validation(Required=false)]
            public List<string> OrganizationalUnitIds { get; set; }

            /// <summary>
            /// <para>The type of the application scope. Valid values: global and custom.</para>
            /// 
            /// <b>Example:</b>
            /// <para>global</para>
            /// </summary>
            [NameInMap("ScopeType")]
            [Validation(Required=false)]
            public string ScopeType { get; set; }

            /// <summary>
            /// <para>The list of user IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;user_d6sbsuumeta4h66ec3il7yxxxx&quot;]</para>
            /// </summary>
            [NameInMap("UserIds")]
            [Validation(Required=false)]
            public List<string> UserIds { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to exempt the template from approval. Valid values: enabled and disabled. If this parameter is not specified, the original value is retained. Only templates created by administrators can be exempted from approval. Disabling this feature does not restrict the creator type. When you enable or maintain the approval exemption and replace policies, the target policies cannot contain confirmed high-risk policies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>disabled</para>
        /// </summary>
        [NameInMap("ApprovalExemptStatus")]
        [Validation(Required=false)]
        public string ApprovalExemptStatus { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure idempotence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-example</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The cloud account ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ac_mkv7rgt4d7i4u7zqtzev2mxxxx</para>
        /// </summary>
        [NameInMap("CloudAccountId")]
        [Validation(Required=false)]
        public string CloudAccountId { get; set; }

        /// <summary>
        /// <para>The list of cloud account resources.</para>
        /// </summary>
        [NameInMap("CloudAccountResources")]
        [Validation(Required=false)]
        public List<UpdateCloudPermissionTemplateRequestCloudAccountResources> CloudAccountResources { get; set; }
        public class UpdateCloudPermissionTemplateRequestCloudAccountResources : TeaModel {
            /// <summary>
            /// <para>The ID of the cloud account resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>car_01lap4os3aaerckla05vftnsl8edo</para>
            /// </summary>
            [NameInMap("CloudAccountResourceId")]
            [Validation(Required=false)]
            public string CloudAccountResourceId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the permission template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cpt_mkv7rgt4d7i4u7zqtzev2mxxxx</para>
        /// </summary>
        [NameInMap("CloudPermissionTemplateId")]
        [Validation(Required=false)]
        public string CloudPermissionTemplateId { get; set; }

        /// <summary>
        /// <para>The name of the permission template. The name can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dev-default</para>
        /// </summary>
        [NameInMap("CloudPermissionTemplateName")]
        [Validation(Required=false)]
        public string CloudPermissionTemplateName { get; set; }

        /// <summary>
        /// <para>The description of the permission template. The description can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance_for_test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the IDaaS EIAM instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idaas_ue2jvisn35ea5lmthk267xxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The maximum session duration of the role, in seconds. For human users, this is the upper limit for role SSO session duration and cloud role session duration. For machine users, this is the upper limit for Security Token Service (STS) role session duration. Valid values: 3600 to 43200. The value must be a multiple of 60. If this parameter is not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>43200</para>
        /// </summary>
        [NameInMap("RoleMaxSessionDurationSeconds")]
        [Validation(Required=false)]
        public int? RoleMaxSessionDurationSeconds { get; set; }

        /// <summary>
        /// <para>The default validity period of STS tokens for machine users, in seconds. This parameter applies only to machine user templates and cannot be greater than the maximum role session duration. Valid values: 3600 to 43200. The value must be a multiple of 60. If this parameter is not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7200</para>
        /// </summary>
        [NameInMap("StsTokenDefaultDurationSeconds")]
        [Validation(Required=false)]
        public int? StsTokenDefaultDurationSeconds { get; set; }

    }

}
