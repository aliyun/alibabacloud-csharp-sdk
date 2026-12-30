// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class ListAssumableCloudAccountRolesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of cloud roles on the current page. An empty array is returned if no matching roles are found.</para>
        /// </summary>
        [NameInMap("entities")]
        [Validation(Required=false)]
        public List<ListAssumableCloudAccountRolesResponseBodyEntities> Entities { get; set; }
        public class ListAssumableCloudAccountRolesResponseBodyEntities : TeaModel {
            /// <summary>
            /// <para>The description of the managed cloud account. This field is empty if the description is not configured or obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cloud account for the production environment</para>
            /// </summary>
            [NameInMap("cloudAccountDescription")]
            [Validation(Required=false)]
            public string CloudAccountDescription { get; set; }

            /// <summary>
            /// <para>The ID of the managed cloud account in IDaaS. This is different from the account identifier assigned by the cloud provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ca_01kmegjc11qa1txxxxx</para>
            /// </summary>
            [NameInMap("cloudAccountId")]
            [Validation(Required=false)]
            public string CloudAccountId { get; set; }

            /// <summary>
            /// <para>The name of the managed cloud account configured in IDaaS. This field is empty if the name is not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Production account</para>
            /// </summary>
            [NameInMap("cloudAccountName")]
            [Validation(Required=false)]
            public string CloudAccountName { get; set; }

            /// <summary>
            /// <para>The description of the cloud role itself, which is independent of the permission template description. This field is empty if the description is not configured or obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Read-only role for the production environment</para>
            /// </summary>
            [NameInMap("cloudAccountRoleDescription")]
            [Validation(Required=false)]
            public string CloudAccountRoleDescription { get; set; }

            /// <summary>
            /// <para>The unique identifier of the role on the cloud provider side. For Alibaba Cloud RAM roles, the role ARN is returned. Pass this value as is when exchanging for temporary access credentials.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::xxx:role/role-test</para>
            /// </summary>
            [NameInMap("cloudAccountRoleExternalId")]
            [Validation(Required=false)]
            public string CloudAccountRoleExternalId { get; set; }

            /// <summary>
            /// <para>The ID of the cloud role in IDaaS. This field is used for deduplication during merged queries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>carole_01kmek49aqxxxx</para>
            /// </summary>
            [NameInMap("cloudAccountRoleId")]
            [Validation(Required=false)]
            public string CloudAccountRoleId { get; set; }

            /// <summary>
            /// <para>The name of the cloud role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>role-test</para>
            /// </summary>
            [NameInMap("cloudAccountRoleName")]
            [Validation(Required=false)]
            public string CloudAccountRoleName { get; set; }

            /// <summary>
            /// <para>The cloud provider to which the cloud account belongs. For example, alibaba_cloud indicates Alibaba Cloud, aws indicates AWS, and tencent_cloud indicates Tencent Cloud.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alibaba_cloud</para>
            /// </summary>
            [NameInMap("cloudAccountVendorType")]
            [Validation(Required=false)]
            public string CloudAccountVendorType { get; set; }

            /// <summary>
            /// <para>The description of the permission template associated with the role. This field is empty if the description is not configured or obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Allows viewing production environment resources</para>
            /// </summary>
            [NameInMap("cloudPermissionTemplateDescription")]
            [Validation(Required=false)]
            public string CloudPermissionTemplateDescription { get; set; }

            /// <summary>
            /// <para>The ID of the permission template associated with the role. This field is empty if no template is associated or the association information is not obtained. An associated template does not mean that the current principal obtained authorization through this template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cpt_mkv7rgt4d7i4u7zqtzev2mxxxx</para>
            /// </summary>
            [NameInMap("cloudPermissionTemplateId")]
            [Validation(Required=false)]
            public string CloudPermissionTemplateId { get; set; }

            /// <summary>
            /// <para>The name of the permission template associated with the role. This field is empty if no template is associated or the name is not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Read-only template</para>
            /// </summary>
            [NameInMap("cloudPermissionTemplateName")]
            [Validation(Required=false)]
            public string CloudPermissionTemplateName { get; set; }

            /// <summary>
            /// <para>Specifies whether the role is created by a permission template. true indicates that the role is created by a template, and false indicates that it is not. If this field is not returned or is empty, the creation method is unknown. This field cannot be used to determine how the current principal obtained the authorization.</para>
            /// </summary>
            [NameInMap("createdByPermissionTemplate")]
            [Validation(Required=false)]
            public bool? CreatedByPermissionTemplate { get; set; }

            /// <summary>
            /// <para>The status of the cloud role. enabled indicates that the role is enabled, and disabled indicates that the role is disabled. Disabled roles may appear in the list but cannot be used for credential exchange.</para>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of roles to return per page. The actual number of roles returned on the current page is subject to the length of entities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If this field is empty or not returned, it indicates that the last page has been reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NTxxxxxexample</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the query conditions. For merged queries, this is the number of deduplicated roles.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
