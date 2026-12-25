// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeKnowledgeBaseAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of administrator accounts.</para>
        /// </summary>
        [NameInMap("Administrators")]
        [Validation(Required=false)]
        public List<string> Administrators { get; set; }

        /// <summary>
        /// <para>The number of associated AI applications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("BindingAppCount")]
        [Validation(Required=false)]
        public int? BindingAppCount { get; set; }

        /// <summary>
        /// <para>The creation time. The time is displayed in ISO 8601 format in UTC (YYYY-MM-DDTHH:mm:ssZ).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-08-14T05:58:42Z</para>
        /// </summary>
        [NameInMap("CreationTime")]
        [Validation(Required=false)]
        public string CreationTime { get; set; }

        /// <summary>
        /// <para>The description of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testDesc</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The vector dimensions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1536</para>
        /// </summary>
        [NameInMap("EmbeddingDimension")]
        [Validation(Required=false)]
        public int? EmbeddingDimension { get; set; }

        /// <summary>
        /// <para>The name of the embedding model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text-embedding-v4</para>
        /// </summary>
        [NameInMap("EmbeddingModel")]
        [Validation(Required=false)]
        public string EmbeddingModel { get; set; }

        /// <summary>
        /// <para>The index mode. Valid values: shared (shared index) and dedicated (dedicated index).</para>
        /// 
        /// <b>Example:</b>
        /// <para>dedicated</para>
        /// </summary>
        [NameInMap("IndexMode")]
        [Validation(Required=false)]
        public string IndexMode { get; set; }

        /// <summary>
        /// <para>Indicates whether the space chunking strategy is inherited.</para>
        /// </summary>
        [NameInMap("InheritSpaceStrategy")]
        [Validation(Required=false)]
        public bool? InheritSpaceStrategy { get; set; }

        /// <summary>
        /// <para>The unique identifier of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkb-xxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The type of the knowledge base. Valid values: PUBLIC and PERSONAL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("KnowledgeBaseType")]
        [Validation(Required=false)]
        public string KnowledgeBaseType { get; set; }

        /// <summary>
        /// <para>The ID of the knowledge space.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pks-xxxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeSpaceId")]
        [Validation(Required=false)]
        public string KnowledgeSpaceId { get; set; }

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
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>E56531A4-E552-40BA-9C58-137B80******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The name of the reranking model.</para>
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
        /// <item><description>balanced (default)</description></item>
        /// <item><description>precise</description></item>
        /// <item><description>semantic</description></item>
        /// <item><description>knn</description></item>
        /// <item><description>rrf</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("SearchMode")]
        [Validation(Required=false)]
        public string SearchMode { get; set; }

        /// <summary>
        /// <para>The number of shards.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("ShardCount")]
        [Validation(Required=false)]
        public int? ShardCount { get; set; }

        /// <summary>
        /// <para>The default chunking strategy for the knowledge base. This parameter is empty when the space configuration is inherited.</para>
        /// </summary>
        [NameInMap("ShardingStrategyConfig")]
        [Validation(Required=false)]
        public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfig ShardingStrategyConfig { get; set; }
        public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfig : TeaModel {
            /// <summary>
            /// <para>The default chunking strategy. This strategy is used when no rules are matched.</para>
            /// </summary>
            [NameInMap("DefaultStrategy")]
            [Validation(Required=false)]
            public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigDefaultStrategy DefaultStrategy { get; set; }
            public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigDefaultStrategy : TeaModel {
                /// <summary>
                /// <para>The parameters of the default chunking strategy.</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigDefaultStrategyParameters Parameters { get; set; }
                public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigDefaultStrategyParameters : TeaModel {
                    /// <summary>
                    /// <para>The maximum number of tokens in a single chunk.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>512</para>
                    /// </summary>
                    [NameInMap("MaxTokens")]
                    [Validation(Required=false)]
                    public int? MaxTokens { get; set; }

                    /// <summary>
                    /// <para>Indicates whether to merge adjacent small chunks under the same heading.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("MergePeers")]
                    [Validation(Required=false)]
                    public bool? MergePeers { get; set; }

                }

                /// <summary>
                /// <para>The type of the default chunking strategy. Valid values: hybrid and hierarchical.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hybrid</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The list of override rules matched in sequence.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRules> Rules { get; set; }
            public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRules : TeaModel {
                /// <summary>
                /// <para>The match conditions for the override rule.</para>
                /// </summary>
                [NameInMap("Match")]
                [Validation(Required=false)]
                public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesMatch Match { get; set; }
                public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesMatch : TeaModel {
                    /// <summary>
                    /// <para>The content type. Currently, only table is supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>table</para>
                    /// </summary>
                    [NameInMap("ContentType")]
                    [Validation(Required=false)]
                    public string ContentType { get; set; }

                }

                /// <summary>
                /// <para>The chunking strategy used when a match is successful.</para>
                /// </summary>
                [NameInMap("Strategy")]
                [Validation(Required=false)]
                public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesStrategy Strategy { get; set; }
                public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesStrategy : TeaModel {
                    /// <summary>
                    /// <para>The chunking strategy parameters used for the override rule.</para>
                    /// </summary>
                    [NameInMap("Parameters")]
                    [Validation(Required=false)]
                    public DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesStrategyParameters Parameters { get; set; }
                    public class DescribeKnowledgeBaseAttributeResponseBodyShardingStrategyConfigRulesStrategyParameters : TeaModel {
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
                        /// <para>The maximum number of tokens in a single chunk for the matched content.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>512</para>
                        /// </summary>
                        [NameInMap("MaxTokens")]
                        [Validation(Required=false)]
                        public int? MaxTokens { get; set; }

                    }

                    /// <summary>
                    /// <para>The type of the chunking strategy used after a rule is matched.</para>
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
        /// <para>Specifies whether source deletion synchronization is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceDeleteSyncEnabled")]
        [Validation(Required=false)]
        public bool? SourceDeleteSyncEnabled { get; set; }

        /// <summary>
        /// <para>Indicates whether staging audit is enabled.</para>
        /// </summary>
        [NameInMap("StagingEnabled")]
        [Validation(Required=false)]
        public bool? StagingEnabled { get; set; }

        /// <summary>
        /// <para>The status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Activation</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The total number of documents.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalDocs")]
        [Validation(Required=false)]
        public int? TotalDocs { get; set; }

        /// <summary>
        /// <para>The total size in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>318881</para>
        /// </summary>
        [NameInMap("TotalSizeBytes")]
        [Validation(Required=false)]
        public long? TotalSizeBytes { get; set; }

    }

}
