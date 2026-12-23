// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetCollaborationGroupBusinessScopeOptionsRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. If specified, the operation is executed as the user identified by opsUserId or opsUserCode.</para>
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
        /// <para>The technical name of the core object type for the business scope. If omitted, only core object type candidates are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opportunity</para>
        /// </summary>
        [NameInMap("coreObjectType")]
        [Validation(Required=false)]
        public string CoreObjectType { get; set; }

        /// <summary>
        /// <para>The selected direct relations. After submission, the two-hop candidates that can be further expanded and the corresponding attribute whitelist are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;targetObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;]}]</para>
        /// </summary>
        [NameInMap("directRelations")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsRequestDirectRelations> DirectRelations { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsRequestDirectRelations : TeaModel {
            /// <summary>
            /// <para>The technical name of the one-hop relation starting from the core object. It must be exactly one hop.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;belongs_to&quot;]</para>
            /// </summary>
            [NameInMap("relationPath")]
            [Validation(Required=false)]
            public List<string> RelationPath { get; set; }

            /// <summary>
            /// <para>The technical name of the directly related object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("targetObjectType")]
            [Validation(Required=false)]
            public string TargetObjectType { get; set; }

        }

        /// <summary>
        /// <para>The technical name of the published semantic graph. If omitted, only configurable graphs are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the attribute candidates for the core object, selected relations, and analysis views at the same time. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeAttributeOptions")]
        [Validation(Required=false)]
        public bool? IncludeAttributeOptions { get; set; }

        /// <summary>
        /// <para>The identifier value of the proxy user, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Pass either this parameter or opsUserId. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The identifier value of the proxy user, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Pass either this parameter or opsUserCode. If both are passed, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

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
