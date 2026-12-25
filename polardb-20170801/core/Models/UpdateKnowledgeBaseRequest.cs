// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class UpdateKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string array of PAS administrator account external IDs. The entire list is replaced when this parameter is provided, and the original list is retained when this parameter is omitted. An empty array [] clears explicit administrators without changing the owner of the personal knowledge base. Requires PolarRAG 1.0.13 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;alice&quot;]</para>
        /// </summary>
        [NameInMap("Administrators")]
        [Validation(Required=false)]
        public string Administrators { get; set; }

        /// <summary>
        /// <para>The description of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test desc</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to inherit the space chunking strategy. Set this parameter to true to resume inheriting the space chunking strategy. In this case, you cannot specify ShardingStrategyConfig at the same time. If you explicitly set this parameter to false, you must specify ShardingStrategyConfig at the same time. Requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("InheritSpaceStrategy")]
        [Validation(Required=false)]
        public bool? InheritSpaceStrategy { get; set; }

        /// <summary>
        /// <para>The ID of the knowledge base to update. You can obtain the ID from the response of the CreateKnowledgeBase operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkb-xxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The name of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The search mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>balanced: Balanced mode. This is the default value.</description></item>
        /// <item><description>precise: Precise mode.</description></item>
        /// <item><description>semantic: Semantic mode.</description></item>
        /// <item><description>knn: KNN mode.</description></item>
        /// <item><description>rrf: RRF fusion.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("SearchMode")]
        [Validation(Required=false)]
        public string SearchMode { get; set; }

        /// <summary>
        /// <para>The default chunking strategy configuration for the knowledge base. If this parameter and InheritSpaceStrategy are omitted, the existing chunking strategy is retained. Simple strategies and composite strategies that match by content type are supported. Requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DefaultStrategy&quot;:{&quot;Type&quot;:&quot;hybrid&quot;}}</para>
        /// </summary>
        [NameInMap("ShardingStrategyConfig")]
        [Validation(Required=false)]
        public UpdateKnowledgeBaseRequestShardingStrategyConfig ShardingStrategyConfig { get; set; }
        public class UpdateKnowledgeBaseRequestShardingStrategyConfig : TeaModel {
            /// <summary>
            /// <para>Required when ShardingStrategyConfig is provided. This strategy is used when no rules are matched.</para>
            /// </summary>
            [NameInMap("DefaultStrategy")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategy DefaultStrategy { get; set; }
            public class UpdateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategy : TeaModel {
                /// <summary>
                /// <para>The default chunking strategy parameters. You can specify MaxTokens and MergePeers only when Type is set to hybrid.</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategyParameters Parameters { get; set; }
                public class UpdateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategyParameters : TeaModel {
                    /// <summary>
                    /// <para>The maximum number of tokens per chunk. The value must be a positive integer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>512</para>
                    /// </summary>
                    [NameInMap("MaxTokens")]
                    [Validation(Required=false)]
                    public int? MaxTokens { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to merge adjacent small chunks under the same heading.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("MergePeers")]
                    [Validation(Required=false)]
                    public bool? MergePeers { get; set; }

                }

                /// <summary>
                /// <para>Required when DefaultStrategy is provided. Valid values: hybrid and hierarchical.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hybrid</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The optional list of override rules. Currently, a maximum of one rule is supported. Each rule must specify both Match and Strategy.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<UpdateKnowledgeBaseRequestShardingStrategyConfigRules> Rules { get; set; }
            public class UpdateKnowledgeBaseRequestShardingStrategyConfigRules : TeaModel {
                /// <summary>
                /// <para>Required when a rule is provided. Matches table content based on exact match of the content type.</para>
                /// </summary>
                [NameInMap("Match")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestShardingStrategyConfigRulesMatch Match { get; set; }
                public class UpdateKnowledgeBaseRequestShardingStrategyConfigRulesMatch : TeaModel {
                    /// <summary>
                    /// <para>Required when Match is provided. Currently, only table is supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>table</para>
                    /// </summary>
                    [NameInMap("ContentType")]
                    [Validation(Required=false)]
                    public string ContentType { get; set; }

                }

                /// <summary>
                /// <para>Required when a rule is provided. This strategy is used after a successful match.</para>
                /// </summary>
                [NameInMap("Strategy")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestShardingStrategyConfigRulesStrategy Strategy { get; set; }
                public class UpdateKnowledgeBaseRequestShardingStrategyConfigRulesStrategy : TeaModel {
                    /// <summary>
                    /// <para>The chunking strategy parameters for the override rule. You can specify MaxTokens only when Type is set to hybrid. Valid values for MarkdownTables: auto, on, and off.</para>
                    /// </summary>
                    [NameInMap("Parameters")]
                    [Validation(Required=false)]
                    public UpdateKnowledgeBaseRequestShardingStrategyConfigRulesStrategyParameters Parameters { get; set; }
                    public class UpdateKnowledgeBaseRequestShardingStrategyConfigRulesStrategyParameters : TeaModel {
                        /// <summary>
                        /// <para>The Markdown table processing mode. Valid values: auto, on, and off.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>auto</para>
                        /// </summary>
                        [NameInMap("MarkdownTables")]
                        [Validation(Required=false)]
                        public string MarkdownTables { get; set; }

                        /// <summary>
                        /// <para>The maximum number of tokens per chunk for matched content. The value must be a positive integer.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>512</para>
                        /// </summary>
                        [NameInMap("MaxTokens")]
                        [Validation(Required=false)]
                        public int? MaxTokens { get; set; }

                    }

                    /// <summary>
                    /// <para>Required when Strategy is provided. Valid values: hybrid and hierarchical.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hierarchical</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>Specifies whether to enable source deletion synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceDeleteSyncEnabled")]
        [Validation(Required=false)]
        public bool? SourceDeleteSyncEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable staging review. After this feature is enabled, newly uploaded and synchronized documents can be retrieved only after they are reviewed and published. An administrator is required. Requires PolarRAG 1.0.15 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("StagingEnabled")]
        [Validation(Required=false)]
        public bool? StagingEnabled { get; set; }

    }

}
