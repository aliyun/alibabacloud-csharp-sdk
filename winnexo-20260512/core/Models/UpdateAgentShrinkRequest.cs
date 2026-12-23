// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class UpdateAgentShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the digital employee. Use a decimal string.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("agentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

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
        /// <para>The avatar URL of the digital employee. You can pass an empty string to restore the default avatar during editing.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/agent-avatar.png">https://example.com/agent-avatar.png</a></para>
        /// </summary>
        [NameInMap("avatarUrl")]
        [Validation(Required=false)]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// <para>The list of business analysis references. When modifying the graph object configuration, this list must be submitted together with the primary object type, related objects, and business logic.</para>
        /// </summary>
        [NameInMap("businessAnalysis")]
        [Validation(Required=false)]
        public string BusinessAnalysisShrink { get; set; }

        /// <summary>
        /// <para>The list of business logic references. When modifying the graph object configuration, this list must be submitted together with the primary object type, related objects, and business analysis.</para>
        /// </summary>
        [NameInMap("businessLogics")]
        [Validation(Required=false)]
        public string BusinessLogicsShrink { get; set; }

        /// <summary>
        /// <para>Pass true to remove the department affiliation. You must not pass departmentId at the same time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("clearDepartment")]
        [Validation(Required=false)]
        public bool? ClearDepartment { get; set; }

        /// <summary>
        /// <para>The list of associated application connection codes. Pass an empty array to clear explicit bindings.</para>
        /// </summary>
        [NameInMap("connectionCodes")]
        [Validation(Required=false)]
        public string ConnectionCodesShrink { get; set; }

        /// <summary>
        /// <para>The ID of a valid position department in the current tenant. Use a decimal string. This parameter is mutually exclusive with setting clearDepartment to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("departmentId")]
        [Validation(Required=false)]
        public string DepartmentId { get; set; }

        /// <summary>
        /// <para>The business description of the digital employee. You can pass an empty string to clear it during editing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Compile sales weekly reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The unique display name of the digital employee within the tenant. Maximum length: 100 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales Assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The technical name of the published graph. You can establish a binding for an employee who is not yet bound to a graph. If already bound, you can only pass the original technical name of the graph.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>The responsibilities or job description of the digital employee. You can pass an empty string to clear it during editing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Follow up on sales opportunities</para>
        /// </summary>
        [NameInMap("jobDescription")]
        [Validation(Required=false)]
        public string JobDescription { get; set; }

        /// <summary>
        /// <para>The list of explicitly bound enterprise knowledge base root directory IDs. Pass an empty array to clear the bindings.</para>
        /// </summary>
        [NameInMap("linkedDirectories")]
        [Validation(Required=false)]
        public string LinkedDirectoriesShrink { get; set; }

        /// <summary>
        /// <para>The user code of the proxied user within the tenant. This parameter is used only when the proxy identity type of the application is source_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The WinNexo user ID of the proxied user. This parameter is used only when the proxy identity type of the application is winnexo_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The technical name of the primary object type in the graph. When modifying the primary object, related objects, business logic, or business analysis, you must provide primaryObjectType, relationObjectTypes, businessLogics, and businessAnalysis simultaneously.</para>
        /// 
        /// <b>Example:</b>
        /// <para>customer</para>
        /// </summary>
        [NameInMap("primaryObjectType")]
        [Validation(Required=false)]
        public string PrimaryObjectType { get; set; }

        /// <summary>
        /// <para>The list of skill codes recommended for display, up to 6 items. The skills must be enabled and should be enterprise-public skills or skills already bound to the employee. You can pass an empty array to clear explicit recommendation configurations.</para>
        /// </summary>
        [NameInMap("recommendedSkills")]
        [Validation(Required=false)]
        public string RecommendedSkillsShrink { get; set; }

        /// <summary>
        /// <para>The list of technical names for related object types. When modifying the graph object configuration, this list must be submitted together with the primary object type, business logic, and business analysis. An empty list follows the graph derivation rules.</para>
        /// </summary>
        [NameInMap("relationObjectTypes")]
        [Validation(Required=false)]
        public string RelationObjectTypesShrink { get; set; }

        /// <summary>
        /// <para>The list of associated skill codes. You can pass an empty array to remove explicit skill bindings. When changing associated skills, the system removes invalid recommended skill configurations.</para>
        /// </summary>
        [NameInMap("skills")]
        [Validation(Required=false)]
        public string SkillsShrink { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. If omitted, the default tenant of the caller is used. The caller must have access permissions for the tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
