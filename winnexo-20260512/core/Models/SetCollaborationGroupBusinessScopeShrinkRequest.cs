// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class SetCollaborationGroupBusinessScopeShrinkRequest : TeaModel {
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
        /// <para>The ID of the collaboration space, such as cg_123456.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cg_123456</para>
        /// </summary>
        [NameInMap("collaborationGroupId")]
        [Validation(Required=false)]
        public string CollaborationGroupId { get; set; }

        /// <summary>
        /// <para>The whitelist of technical names for the attributes of the core object.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;name&quot;,&quot;stage&quot;]</para>
        /// </summary>
        [NameInMap("coreAttributeNames")]
        [Validation(Required=false)]
        public string CoreAttributeNamesShrink { get; set; }

        /// <summary>
        /// <para>For the specified mode, pass 1 to 200 distinct core object IDs. For the ALL mode, pass an empty array or omit this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;opp_1001&quot;]</para>
        /// </summary>
        [NameInMap("coreObjectIds")]
        [Validation(Required=false)]
        public string CoreObjectIdsShrink { get; set; }

        /// <summary>
        /// <para>The technical name of the core object type for the business scope.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opportunity</para>
        /// </summary>
        [NameInMap("coreObjectType")]
        [Validation(Required=false)]
        public string CoreObjectType { get; set; }

        /// <summary>
        /// <para>The directly associated analysis views. If omitted, this is processed as an empty list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;analysisName&quot;:&quot;opportunity_summary&quot;,&quot;relationPath&quot;:[&quot;summarized_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
        /// </summary>
        [NameInMap("directAnalysisViews")]
        [Validation(Required=false)]
        public string DirectAnalysisViewsShrink { get; set; }

        /// <summary>
        /// <para>The direct association configurations. If omitted, this is processed as an empty list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;targetObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
        /// </summary>
        [NameInMap("directRelations")]
        [Validation(Required=false)]
        public string DirectRelationsShrink { get; set; }

        /// <summary>
        /// <para>The current scope version. Pass 0 for the initial setup.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("expectedScopeVersion")]
        [Validation(Required=false)]
        public long? ExpectedScopeVersion { get; set; }

        /// <summary>
        /// <para>The technical name of the published semantic graph.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>The indirect association configurations. If omitted, this is processed as an empty list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;targetObjectType&quot;:&quot;customer&quot;,&quot;viaObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;,&quot;managed_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
        /// </summary>
        [NameInMap("indirectRelations")]
        [Validation(Required=false)]
        public string IndirectRelationsShrink { get; set; }

        /// <summary>
        /// <para>The user code of the proxied user within the tenant. Used only when the application is configured to proxy by external user code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The WinNexo platform user ID of the proxied user. Used only when the application is configured to proxy by platform user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The scope mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SPECIFIED: specified objects.</description></item>
        /// <item><description>ALL: all objects dynamically selected.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPECIFIED</para>
        /// </summary>
        [NameInMap("scopeMode")]
        [Validation(Required=false)]
        public string ScopeMode { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. The caller must have access permissions for the target tenant. If omitted, the valid tenant is resolved based on existing identity rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
