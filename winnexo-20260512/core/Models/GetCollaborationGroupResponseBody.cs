// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetCollaborationGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The complete list of technical names of digital workers in the current workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales_assistant&quot;]</para>
        /// </summary>
        [NameInMap("agentNames")]
        [Validation(Required=false)]
        public List<string> AgentNames { get; set; }

        /// <summary>
        /// <para>The visible business scope configuration. This value is null if the scope is not configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;graphName&quot;:&quot;sales_graph&quot;,&quot;coreObjectType&quot;:&quot;opportunity&quot;,&quot;scopeMode&quot;:&quot;SPECIFIED&quot;,&quot;coreObjectIds&quot;:[&quot;opp_1001&quot;],&quot;coreAttributeNames&quot;:[&quot;name&quot;,&quot;stage&quot;],&quot;directRelations&quot;:[{&quot;targetObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}],&quot;indirectRelations&quot;:[{&quot;targetObjectType&quot;:&quot;customer&quot;,&quot;viaObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;,&quot;managed_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}],&quot;directAnalysisViews&quot;:[{&quot;analysisName&quot;:&quot;opportunity_summary&quot;,&quot;relationPath&quot;:[&quot;summarized_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}],&quot;mappingStatus&quot;:&quot;MAPPED&quot;,&quot;isComplete&quot;:true}</para>
        /// </summary>
        [NameInMap("businessScope")]
        [Validation(Required=false)]
        public GetCollaborationGroupResponseBodyBusinessScope BusinessScope { get; set; }
        public class GetCollaborationGroupResponseBodyBusinessScope : TeaModel {
            /// <summary>
            /// <para>The whitelist of technical names for the attributes of the core object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;name&quot;,&quot;stage&quot;]</para>
            /// </summary>
            [NameInMap("coreAttributeNames")]
            [Validation(Required=false)]
            public List<string> CoreAttributeNames { get; set; }

            /// <summary>
            /// <para>In SPECIFIED mode, pass 1 to 200 distinct core object IDs. In ALL mode, pass an empty array or omit this parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;opp_1001&quot;]</para>
            /// </summary>
            [NameInMap("coreObjectIds")]
            [Validation(Required=false)]
            public List<string> CoreObjectIds { get; set; }

            /// <summary>
            /// <para>The technical name of the core object type for the business scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opportunity</para>
            /// </summary>
            [NameInMap("coreObjectType")]
            [Validation(Required=false)]
            public string CoreObjectType { get; set; }

            /// <summary>
            /// <para>The directly associated analysis views. If omitted, it is treated as an empty list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;analysisName&quot;:&quot;opportunity_summary&quot;,&quot;relationPath&quot;:[&quot;summarized_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
            /// </summary>
            [NameInMap("directAnalysisViews")]
            [Validation(Required=false)]
            public List<GetCollaborationGroupResponseBodyBusinessScopeDirectAnalysisViews> DirectAnalysisViews { get; set; }
            public class GetCollaborationGroupResponseBodyBusinessScopeDirectAnalysisViews : TeaModel {
                /// <summary>
                /// <para>The technical name of the directly associated analysis view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>opportunity_summary</para>
                /// </summary>
                [NameInMap("analysisName")]
                [Validation(Required=false)]
                public string AnalysisName { get; set; }

                /// <summary>
                /// <para>The technical names of the attributes that are allowed to be accessed in this analysis view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;name&quot;]</para>
                /// </summary>
                [NameInMap("attributeNames")]
                [Validation(Required=false)]
                public List<string> AttributeNames { get; set; }

                /// <summary>
                /// <para>The technical name of the one-hop relationship from the core object to the analysis view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;summarized_by&quot;]</para>
                /// </summary>
                [NameInMap("relationPath")]
                [Validation(Required=false)]
                public List<string> RelationPath { get; set; }

            }

            /// <summary>
            /// <para>The direct association configuration. If omitted, it is treated as an empty list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;targetObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
            /// </summary>
            [NameInMap("directRelations")]
            [Validation(Required=false)]
            public List<GetCollaborationGroupResponseBodyBusinessScopeDirectRelations> DirectRelations { get; set; }
            public class GetCollaborationGroupResponseBodyBusinessScopeDirectRelations : TeaModel {
                /// <summary>
                /// <para>The technical names of the attributes that are allowed to be accessed for this target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;name&quot;]</para>
                /// </summary>
                [NameInMap("attributeNames")]
                [Validation(Required=false)]
                public List<string> AttributeNames { get; set; }

                /// <summary>
                /// <para>The technical name of the one-hop relationship starting from the core object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;belongs_to&quot;]</para>
                /// </summary>
                [NameInMap("relationPath")]
                [Validation(Required=false)]
                public List<string> RelationPath { get; set; }

                /// <summary>
                /// <para>The technical name of the directly associated object type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer</para>
                /// </summary>
                [NameInMap("targetObjectType")]
                [Validation(Required=false)]
                public string TargetObjectType { get; set; }

            }

            /// <summary>
            /// <para>The technical name of the published semantic graph.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales_graph</para>
            /// </summary>
            [NameInMap("graphName")]
            [Validation(Required=false)]
            public string GraphName { get; set; }

            /// <summary>
            /// <para>The indirect association configuration. If omitted, it is treated as an empty list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;targetObjectType&quot;:&quot;customer&quot;,&quot;viaObjectType&quot;:&quot;account&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;,&quot;managed_by&quot;],&quot;attributeNames&quot;:[&quot;name&quot;]}]</para>
            /// </summary>
            [NameInMap("indirectRelations")]
            [Validation(Required=false)]
            public List<GetCollaborationGroupResponseBodyBusinessScopeIndirectRelations> IndirectRelations { get; set; }
            public class GetCollaborationGroupResponseBodyBusinessScopeIndirectRelations : TeaModel {
                /// <summary>
                /// <para>The technical names of the attributes that are allowed to be accessed for this target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;name&quot;]</para>
                /// </summary>
                [NameInMap("attributeNames")]
                [Validation(Required=false)]
                public List<string> AttributeNames { get; set; }

                /// <summary>
                /// <para>The technical name of the two-hop relationship starting from the core object and passing through an intermediate object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;belongs_to&quot;,&quot;managed_by&quot;]</para>
                /// </summary>
                [NameInMap("relationPath")]
                [Validation(Required=false)]
                public List<string> RelationPath { get; set; }

                /// <summary>
                /// <para>The technical name of the indirectly associated object type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer</para>
                /// </summary>
                [NameInMap("targetObjectType")]
                [Validation(Required=false)]
                public string TargetObjectType { get; set; }

                /// <summary>
                /// <para>The technical name of the intermediate object type that has been selected for direct association.</para>
                /// 
                /// <b>Example:</b>
                /// <para>account</para>
                /// </summary>
                [NameInMap("viaObjectType")]
                [Validation(Required=false)]
                public string ViaObjectType { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the scope can be fully read back. This can be used to construct a full save request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("isComplete")]
            [Validation(Required=false)]
            public bool? IsComplete { get; set; }

            /// <summary>
            /// <para>The permission mapping status of the current configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MAPPED</para>
            /// </summary>
            [NameInMap("mappingStatus")]
            [Validation(Required=false)]
            public string MappingStatus { get; set; }

            /// <summary>
            /// <para>The scope mode. SPECIFIED indicates specified objects, and ALL indicates dynamically selecting all objects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SPECIFIED</para>
            /// </summary>
            [NameInMap("scopeMode")]
            [Validation(Required=false)]
            public string ScopeMode { get; set; }

        }

        /// <summary>
        /// <para>The business status code. A string value of 200 is returned upon success. For failures, use the error code to identify the cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The ID of the collaboration workspace, such as cg_123456.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cg_123456</para>
        /// </summary>
        [NameInMap("collaborationGroupId")]
        [Validation(Required=false)]
        public string CollaborationGroupId { get; set; }

        /// <summary>
        /// <para>The goal of the current workspace. This value is empty if the goal is not set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Follow up on key opportunities weekly</para>
        /// </summary>
        [NameInMap("goal")]
        [Validation(Required=false)]
        public string Goal { get; set; }

        /// <summary>
        /// <para>The description of the business execution result. In case of failure, it includes a description to help the caller locate the cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The name of the current workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales collaboration workspace</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request, which is used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01900000-0000-7000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The current version of the scope configuration. The value is 0 if the scope is not configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("scopeVersion")]
        [Validation(Required=false)]
        public long? ScopeVersion { get; set; }

        /// <summary>
        /// <para>The optimistic lock version of the workspace main table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public long? Version { get; set; }

    }

}
