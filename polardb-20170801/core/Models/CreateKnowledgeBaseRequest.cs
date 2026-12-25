// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string array of the external_id of PAS administrator accounts. A public knowledge base supports up to 100 administrators, and a personal knowledge base supports up to 1 administrator who becomes the owner. This parameter is required when staging is enabled. Requires PolarRAG 1.0.15 or later.</para>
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
        /// <para>testkbDesc</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The vector dimensions of the dedicated knowledge base. The value must be a dimension supported by the selected embedding model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("EmbeddingDimension")]
        [Validation(Required=false)]
        public int? EmbeddingDimension { get; set; }

        /// <summary>
        /// <para>The embedding model used by the dedicated knowledge base. If this parameter is omitted, the configuration of the knowledge space is inherited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3.7-text-embedding</para>
        /// </summary>
        [NameInMap("EmbeddingModel")]
        [Validation(Required=false)]
        public string EmbeddingModel { get; set; }

        /// <summary>
        /// <para>The index mode. Valid values: shared and dedicated. The shared value indicates a shared index, and the dedicated value indicates a dedicated index. Default value: shared. A dedicated index requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dedicated</para>
        /// </summary>
        [NameInMap("IndexMode")]
        [Validation(Required=false)]
        public string IndexMode { get; set; }

        /// <summary>
        /// <para>The type of the knowledge base. Valid values: PERSONAL and PUBLIC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("KnowledgeBaseType")]
        [Validation(Required=false)]
        public string KnowledgeBaseType { get; set; }

        /// <summary>
        /// <para>The unique identifier of the knowledge space.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pks-xxxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeSpaceId")]
        [Validation(Required=false)]
        public string KnowledgeSpaceId { get; set; }

        /// <summary>
        /// <para>The name of the knowledge base.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testkb</para>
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
        /// <para>The rerank model used by the dedicated knowledge base. If this parameter is omitted, the configuration of the knowledge space is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3-vl-rerank</para>
        /// </summary>
        [NameInMap("RerankModel")]
        [Validation(Required=false)]
        public string RerankModel { get; set; }

        /// <summary>
        /// <para>The search mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>balanced: Uses the balanced mode. This is the default value.</description></item>
        /// <item><description>precise: Uses the precise mode.</description></item>
        /// <item><description>semantic: Uses the semantic mode.</description></item>
        /// <item><description>knn: Uses the KNN mode.</description></item>
        /// <item><description>rrf: Uses the RRF fusion mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("SearchMode")]
        [Validation(Required=false)]
        public string SearchMode { get; set; }

        /// <summary>
        /// <para>The default chunking strategy configuration of the knowledge base. If this parameter is omitted, the strategy of the knowledge space is inherited. Simple strategies and composite strategies matched by content type are supported. Requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DefaultStrategy&quot;:{&quot;Type&quot;:&quot;hybrid&quot;}}</para>
        /// </summary>
        [NameInMap("ShardingStrategyConfig")]
        [Validation(Required=false)]
        public CreateKnowledgeBaseRequestShardingStrategyConfig ShardingStrategyConfig { get; set; }
        public class CreateKnowledgeBaseRequestShardingStrategyConfig : TeaModel {
            /// <summary>
            /// <para>This parameter is required when ShardingStrategyConfig is passed. This strategy is used when no rules are hit.</para>
            /// </summary>
            [NameInMap("DefaultStrategy")]
            [Validation(Required=false)]
            public CreateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategy DefaultStrategy { get; set; }
            public class CreateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategy : TeaModel {
                /// <summary>
                /// <para>The parameters of the default chunking strategy. MaxTokens and MergePeers can be specified only when Type is set to hybrid.</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public CreateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategyParameters Parameters { get; set; }
                public class CreateKnowledgeBaseRequestShardingStrategyConfigDefaultStrategyParameters : TeaModel {
                    /// <summary>
                    /// <para>The maximum number of tokens in a single chunk. The value must be a positive integer.</para>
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
                /// <para>This parameter is required when DefaultStrategy is passed. Valid values: hybrid and hierarchical.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hybrid</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The list of optional override rules. Currently, up to one rule is supported. Each rule must specify both Match and Strategy.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<CreateKnowledgeBaseRequestShardingStrategyConfigRules> Rules { get; set; }
            public class CreateKnowledgeBaseRequestShardingStrategyConfigRules : TeaModel {
                /// <summary>
                /// <para>This parameter is required when a rule is passed. Matches table content by content type equivalence.</para>
                /// </summary>
                [NameInMap("Match")]
                [Validation(Required=false)]
                public CreateKnowledgeBaseRequestShardingStrategyConfigRulesMatch Match { get; set; }
                public class CreateKnowledgeBaseRequestShardingStrategyConfigRulesMatch : TeaModel {
                    /// <summary>
                    /// <para>This parameter is required when Match is passed. Currently, only table is supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>table</para>
                    /// </summary>
                    [NameInMap("ContentType")]
                    [Validation(Required=false)]
                    public string ContentType { get; set; }

                }

                /// <summary>
                /// <para>This parameter is required when a rule is passed. This strategy is used after a successful match.</para>
                /// </summary>
                [NameInMap("Strategy")]
                [Validation(Required=false)]
                public CreateKnowledgeBaseRequestShardingStrategyConfigRulesStrategy Strategy { get; set; }
                public class CreateKnowledgeBaseRequestShardingStrategyConfigRulesStrategy : TeaModel {
                    /// <summary>
                    /// <para>The chunking strategy parameters of the override rule. MaxTokens can be specified only when Type is set to hybrid. MarkdownTables supports auto, on, or off.</para>
                    /// </summary>
                    [NameInMap("Parameters")]
                    [Validation(Required=false)]
                    public CreateKnowledgeBaseRequestShardingStrategyConfigRulesStrategyParameters Parameters { get; set; }
                    public class CreateKnowledgeBaseRequestShardingStrategyConfigRulesStrategyParameters : TeaModel {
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
                        /// <para>The maximum number of tokens in a single chunk of the matched content. The value must be a positive integer.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>512</para>
                        /// </summary>
                        [NameInMap("MaxTokens")]
                        [Validation(Required=false)]
                        public int? MaxTokens { get; set; }

                    }

                    /// <summary>
                    /// <para>This parameter is required when Strategy is passed. Valid values: hybrid and hierarchical.</para>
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
