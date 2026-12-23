// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateAgentShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. When using the application proxy identity, specify the proxied user through opsUserId or opsUserCode based on the application configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The custom avatar URL of the digital employee. If omitted, the default avatar is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/agent-avatar.png">https://example.com/agent-avatar.png</a></para>
        /// </summary>
        [NameInMap("avatarUrl")]
        [Validation(Required=false)]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// <para>The list of business analysis references, such as business.analysis.customer_sales.</para>
        /// </summary>
        [NameInMap("businessAnalysis")]
        [Validation(Required=false)]
        public string BusinessAnalysisShrink { get; set; }

        /// <summary>
        /// <para>The list of business logic references, such as business.logic.customer_status.</para>
        /// </summary>
        [NameInMap("businessLogics")]
        [Validation(Required=false)]
        public string BusinessLogicsShrink { get; set; }

        /// <summary>
        /// <para>The list of application connection codes to be bound. The connections must be within the configurable scope of the current tenant.</para>
        /// </summary>
        [NameInMap("connectionCodes")]
        [Validation(Required=false)]
        public string ConnectionCodesShrink { get; set; }

        /// <summary>
        /// <para>The ID of a valid department in the current tenant, represented as a decimal string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("departmentId")]
        [Validation(Required=false)]
        public string DepartmentId { get; set; }

        /// <summary>
        /// <para>The business description of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Compile weekly sales reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The unique display name of the digital employee in the tenant, with a maximum of 100 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales Assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The technical name of the published graph. It can be omitted if no graph is bound, but must be provided when primaryObjectType is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>The responsibilities or job description of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Follow up on sales opportunities</para>
        /// </summary>
        [NameInMap("jobDescription")]
        [Validation(Required=false)]
        public string JobDescription { get; set; }

        /// <summary>
        /// <para>The list of root directory IDs of the enterprise knowledge base to be bound. The directories must be within the configurable scope of the current tenant.</para>
        /// </summary>
        [NameInMap("linkedDirectories")]
        [Validation(Required=false)]
        public string LinkedDirectoriesShrink { get; set; }

        /// <summary>
        /// <para>The unique technical name of the digital employee in the tenant. It must start with a lowercase letter and can be followed by lowercase letters, digits, underscores, or hyphens, with a maximum of 100 characters. graph_schema_ is a reserved prefix for graphs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_assistant</para>
        /// </summary>
        [NameInMap("operatingObjectName")]
        [Validation(Required=false)]
        public string OperatingObjectName { get; set; }

        /// <summary>
        /// <para>The user code of the proxied user in the tenant. Used only when the proxy identity type of the application is source_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The WinNexo user ID of the proxied user. Used only when the proxy identity type of the application is winnexo_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The technical name of the primary object type in the graph. It must be provided when associated object types, business logics, or business analyses are specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>customer</para>
        /// </summary>
        [NameInMap("primaryObjectType")]
        [Validation(Required=false)]
        public string PrimaryObjectType { get; set; }

        /// <summary>
        /// <para>The list of skill codes recommended for display, with a maximum of 6 items. The skills must be enabled and should be enterprise-public skills or skills already bound to the employee.</para>
        /// </summary>
        [NameInMap("recommendedSkills")]
        [Validation(Required=false)]
        public string RecommendedSkillsShrink { get; set; }

        /// <summary>
        /// <para>The list of technical names for associated object types. An empty list follows the graph inference rules.</para>
        /// </summary>
        [NameInMap("relationObjectTypes")]
        [Validation(Required=false)]
        public string RelationObjectTypesShrink { get; set; }

        /// <summary>
        /// <para>The list of skill codes to be bound. The skills must be within the configurable scope of the current tenant.</para>
        /// </summary>
        [NameInMap("skills")]
        [Validation(Required=false)]
        public string SkillsShrink { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. If omitted, the default tenant of the caller is used, and the caller must have access permissions for the tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
