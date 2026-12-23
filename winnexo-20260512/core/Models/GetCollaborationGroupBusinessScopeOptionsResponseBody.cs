// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetCollaborationGroupBusinessScopeOptionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The attribute candidates for the core object, selected direct relations, two-hop relations, and analysis views.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;attributes&quot;:[{&quot;disabledReason&quot;:null,&quot;displayName&quot;:&quot;Name&quot;,&quot;name&quot;:&quot;name&quot;,&quot;readable&quot;:true}],&quot;forbiddenCount&quot;:0,&quot;selectedAttributeNames&quot;:[&quot;name&quot;],&quot;selectedCount&quot;:1,&quot;targetDisplayName&quot;:&quot;Opportunity&quot;,&quot;targetKind&quot;:&quot;object_type&quot;,&quot;targetName&quot;:&quot;opportunity&quot;,&quot;totalCount&quot;:10}]</para>
        /// </summary>
        [NameInMap("attributeOptions")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyAttributeOptions> AttributeOptions { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyAttributeOptions : TeaModel {
            /// <summary>
            /// <para>The attribute candidates for the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;disabledReason&quot;:null,&quot;displayName&quot;:&quot;Name&quot;,&quot;name&quot;:&quot;name&quot;,&quot;readable&quot;:true}]</para>
            /// </summary>
            [NameInMap("attributes")]
            [Validation(Required=false)]
            public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyAttributeOptionsAttributes> Attributes { get; set; }
            public class GetCollaborationGroupBusinessScopeOptionsResponseBodyAttributeOptionsAttributes : TeaModel {
                /// <summary>
                /// <para>The reason why the attribute cannot be selected. The value is null if the attribute is readable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NO_READ_PERMISSION</para>
                /// </summary>
                [NameInMap("disabledReason")]
                [Validation(Required=false)]
                public string DisabledReason { get; set; }

                /// <summary>
                /// <para>The display name of the attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Name</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The technical name of the attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Specifies whether the current administrator has read permissions on the attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("readable")]
                [Validation(Required=false)]
                public bool? Readable { get; set; }

            }

            /// <summary>
            /// <para>The number of attributes for which you do not have read permissions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("forbiddenCount")]
            [Validation(Required=false)]
            public int? ForbiddenCount { get; set; }

            /// <summary>
            /// <para>The default selected attributes. If a configuration is saved, this is the whitelist. If no configuration is saved, this includes all readable attributes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;name&quot;,&quot;stage&quot;]</para>
            /// </summary>
            [NameInMap("selectedAttributeNames")]
            [Validation(Required=false)]
            public List<string> SelectedAttributeNames { get; set; }

            /// <summary>
            /// <para>The number of selected attributes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("selectedCount")]
            [Validation(Required=false)]
            public int? SelectedCount { get; set; }

            /// <summary>
            /// <para>The display name of the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Opportunity</para>
            /// </summary>
            [NameInMap("targetDisplayName")]
            [Validation(Required=false)]
            public string TargetDisplayName { get; set; }

            /// <summary>
            /// <para>The target type. Valid values: object_type and analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>object_type</para>
            /// </summary>
            [NameInMap("targetKind")]
            [Validation(Required=false)]
            public string TargetKind { get; set; }

            /// <summary>
            /// <para>The technical name of the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opportunity</para>
            /// </summary>
            [NameInMap("targetName")]
            [Validation(Required=false)]
            public string TargetName { get; set; }

            /// <summary>
            /// <para>The total number of attributes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The business execution status code. The value is 200 if the call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The analysis view candidates directly related to the core object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;analysisName&quot;:&quot;opportunity_summary&quot;,&quot;displayName&quot;:&quot;Opportunity Summary&quot;,&quot;relationPath&quot;:[&quot;summarized_by&quot;]}]</para>
        /// </summary>
        [NameInMap("directAnalysisViews")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyDirectAnalysisViews> DirectAnalysisViews { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyDirectAnalysisViews : TeaModel {
            /// <summary>
            /// <para>The technical name of the analysis view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opportunity_summary</para>
            /// </summary>
            [NameInMap("analysisName")]
            [Validation(Required=false)]
            public string AnalysisName { get; set; }

            /// <summary>
            /// <para>The display name of the analysis view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Opportunity Summary</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name path of the relation from the core object to the analysis view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;summarized_by&quot;]</para>
            /// </summary>
            [NameInMap("relationPath")]
            [Validation(Required=false)]
            public List<string> RelationPath { get; set; }

        }

        /// <summary>
        /// <para>The one-level direct relation candidates of the core object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;displayName&quot;:&quot;Associated Customer&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;],&quot;targetObjectType&quot;:&quot;account&quot;}]</para>
        /// </summary>
        [NameInMap("directRelations")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyDirectRelations> DirectRelations { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyDirectRelations : TeaModel {
            /// <summary>
            /// <para>The display name of the relation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Associated Customer</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name path of the one-hop relation starting from the core object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;belongs_to&quot;]</para>
            /// </summary>
            [NameInMap("relationPath")]
            [Validation(Required=false)]
            public List<string> RelationPath { get; set; }

            /// <summary>
            /// <para>The technical name of the related object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("targetObjectType")]
            [Validation(Required=false)]
            public string TargetObjectType { get; set; }

        }

        /// <summary>
        /// <para>The graphs that can be configured by the current administrator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;displayName&quot;:&quot;Sales Graph&quot;,&quot;graphName&quot;:&quot;sales_graph&quot;}]</para>
        /// </summary>
        [NameInMap("graphs")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyGraphs> Graphs { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyGraphs : TeaModel {
            /// <summary>
            /// <para>The display name of the graph.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Graph</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name of the graph.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales_graph</para>
            /// </summary>
            [NameInMap("graphName")]
            [Validation(Required=false)]
            public string GraphName { get; set; }

        }

        /// <summary>
        /// <para>The two-hop candidates of the selected direct relations that can be further expanded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;displayName&quot;:&quot;Customer Manager&quot;,&quot;relationPath&quot;:[&quot;belongs_to&quot;,&quot;managed_by&quot;],&quot;targetObjectType&quot;:&quot;customer&quot;,&quot;viaObjectType&quot;:&quot;account&quot;}]</para>
        /// </summary>
        [NameInMap("indirectRelations")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyIndirectRelations> IndirectRelations { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyIndirectRelations : TeaModel {
            /// <summary>
            /// <para>The display name of the relation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Customer Manager</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name path of the two-hop relation starting from the core object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;belongs_to&quot;,&quot;managed_by&quot;]</para>
            /// </summary>
            [NameInMap("relationPath")]
            [Validation(Required=false)]
            public List<string> RelationPath { get; set; }

            /// <summary>
            /// <para>The technical name of the related object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("targetObjectType")]
            [Validation(Required=false)]
            public string TargetObjectType { get; set; }

            /// <summary>
            /// <para>The selected direct relation object type that the two-hop path passes through.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("viaObjectType")]
            [Validation(Required=false)]
            public string ViaObjectType { get; set; }

        }

        /// <summary>
        /// <para>The business result description. It contains the error message if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The candidates that can be used as core object types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;allDisabledReason&quot;:null,&quot;canSelectAll&quot;:true,&quot;displayName&quot;:&quot;Opportunity&quot;,&quot;name&quot;:&quot;opportunity&quot;}]</para>
        /// </summary>
        [NameInMap("objectTypes")]
        [Validation(Required=false)]
        public List<GetCollaborationGroupBusinessScopeOptionsResponseBodyObjectTypes> ObjectTypes { get; set; }
        public class GetCollaborationGroupBusinessScopeOptionsResponseBodyObjectTypes : TeaModel {
            /// <summary>
            /// <para>The prompt when all data cannot be selected. The value is null if all data can be selected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You do not have permissions on all data of this object type</para>
            /// </summary>
            [NameInMap("allDisabledReason")]
            [Validation(Required=false)]
            public string AllDisabledReason { get; set; }

            /// <summary>
            /// <para>Specifies whether you have permissions on all data of the object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("canSelectAll")]
            [Validation(Required=false)]
            public bool? CanSelectAll { get; set; }

            /// <summary>
            /// <para>The display name of the object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Opportunity</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name of the object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opportunity</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The tracking ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
