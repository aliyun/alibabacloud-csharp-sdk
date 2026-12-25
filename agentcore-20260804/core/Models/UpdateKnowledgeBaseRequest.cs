// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The request body for updating a knowledge base. You must specify at least one field to update. Unspecified fields remain unchanged. To clear the description, pass an empty string to the description field. If the description field is omitted, the description is not modified.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateKnowledgeBaseRequestBody Body { get; set; }
        public class UpdateKnowledgeBaseRequestBody : TeaModel {
            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The valid configuration with parsed default values. This configuration affects only subsequently uploaded or explicitly reprocessed assets.</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            [Obsolete]
            public UpdateKnowledgeBaseRequestBodyChunkConfiguration ChunkConfiguration { get; set; }
            public class UpdateKnowledgeBaseRequestBodyChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>The heading level used as chunk boundaries. This parameter is required when the strategy is set to BY_HEADING. Valid values: 1 to 6. Headings with a level less than or equal to this value are used as boundaries. Deeper headings are retained in the body text. Overlong sections fall back to paragraph or sentence chunking. Documents without headings fall back to intelligent chunking. This parameter is ignored for other strategies and is validated by the backend based on the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>The maximum number of characters in a chunk. Valid values: 1 to 6000. The length is measured in characters rather than tokens. If omitted, the server-side default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>The number of overlapping characters between adjacent chunks. This parameter takes effect only when the strategy is set to BY_LENGTH. The unit is characters. Default value: 0. Valid values: 0 to a value less than the effective maxChunkSize, ensuring that the total length after overlapping does not exceed the maximum chunk size. This parameter is ignored for other strategies and is validated by the backend based on the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>40</para>
                /// </summary>
                [NameInMap("overlapSize")]
                [Validation(Required=false)]
                public int? OverlapSize { get; set; }

                /// <summary>
                /// <para>The text preprocessing rules applied before chunking.</para>
                /// </summary>
                [NameInMap("preprocessRules")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestBodyChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                public class UpdateKnowledgeBaseRequestBodyChunkConfigurationPreprocessRules : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to remove URLs and email addresses during parsing.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("removeUrlsAndEmails")]
                    [Validation(Required=false)]
                    public bool? RemoveUrlsAndEmails { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to replace consecutive spaces, line breaks, and tabs with a single space.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("replaceConsecutiveWhitespace")]
                    [Validation(Required=false)]
                    public bool? ReplaceConsecutiveWhitespace { get; set; }

                }

                /// <summary>
                /// <para>The separator. This parameter is required and cannot be empty when the strategy is set to BY_SEPARATOR. The system matches the separator as a literal string without using regular expressions. This parameter is ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>The saved chunking strategy. AUTO indicates automatic chunking, and BY_SEPARATOR indicates chunking by separator. BY_LENGTH and BY_HEADING are returned only for backward compatibility with historical configurations. Only AUTO and BY_SEPARATOR are accepted when you create or update a configuration in the first phase.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AUTO</para>
                /// </summary>
                [NameInMap("strategy")]
                [Validation(Required=false)]
                public string Strategy { get; set; }

            }

            /// <summary>
            /// <para>The description of the knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product documentation knowledge base</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The multimodal configuration. This configuration can be modified only in custom mode (CUSTOM). Use multimodal.text.chunkConfiguration to set text chunking rules, multimodal.image.chunkStrategy to set the image chunking strategy, and multimodal.video.chunkStrategy and multimodal.video.segmentSeconds to set the video chunking strategy and segment duration.</para>
            /// </summary>
            [NameInMap("multimodal")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseRequestBodyMultimodal Multimodal { get; set; }
            public class UpdateKnowledgeBaseRequestBodyMultimodal : TeaModel {
                /// <summary>
                /// <para>Modifies the chunking strategy for embedded and standalone images in documents.</para>
                /// </summary>
                [NameInMap("image")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestBodyMultimodalImage Image { get; set; }
                public class UpdateKnowledgeBaseRequestBodyMultimodalImage : TeaModel {
                    /// <summary>
                    /// <para>The image chunking strategy. Valid values: AUTO (the system automatically chunks images) and SINGLE_IMAGE (each image is processed as a single chunk).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SINGLE_IMAGE</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                }

                /// <summary>
                /// <para>Modifies the default text chunking configuration for documents.</para>
                /// </summary>
                [NameInMap("text")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestBodyMultimodalText Text { get; set; }
                public class UpdateKnowledgeBaseRequestBodyMultimodalText : TeaModel {
                    /// <summary>
                    /// <para>The default chunking configuration for documents. This configuration can be modified only in custom mode.</para>
                    /// </summary>
                    [NameInMap("chunkConfiguration")]
                    [Validation(Required=false)]
                    public UpdateKnowledgeBaseRequestBodyMultimodalTextChunkConfiguration ChunkConfiguration { get; set; }
                    public class UpdateKnowledgeBaseRequestBodyMultimodalTextChunkConfiguration : TeaModel {
                        /// <summary>
                        /// <para>The heading level used as chunk boundaries. This parameter takes effect only when the strategy is set to BY_HEADING. Valid values: 1 to 6. Headings with a level less than or equal to this value are used as chunk boundaries.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("headingLevel")]
                        [Validation(Required=false)]
                        public int? HeadingLevel { get; set; }

                        /// <summary>
                        /// <para>The maximum number of characters in a chunk. Valid values: 1 to 6000. Default value: 512.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1024</para>
                        /// </summary>
                        [NameInMap("maxChunkSize")]
                        [Validation(Required=false)]
                        public int? MaxChunkSize { get; set; }

                        /// <summary>
                        /// <para>The number of overlapping characters between adjacent chunks. This parameter takes effect only when the strategy is set to BY_LENGTH. Valid values: 0 to a value less than maxChunkSize. Default value: 0.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>40</para>
                        /// </summary>
                        [NameInMap("overlapSize")]
                        [Validation(Required=false)]
                        public int? OverlapSize { get; set; }

                        /// <summary>
                        /// <para>The text preprocessing rules applied before chunking.</para>
                        /// </summary>
                        [NameInMap("preprocessRules")]
                        [Validation(Required=false)]
                        public UpdateKnowledgeBaseRequestBodyMultimodalTextChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                        public class UpdateKnowledgeBaseRequestBodyMultimodalTextChunkConfigurationPreprocessRules : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to remove URLs and email addresses during parsing.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("removeUrlsAndEmails")]
                            [Validation(Required=false)]
                            public bool? RemoveUrlsAndEmails { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to replace consecutive spaces, line breaks, and tabs with a single space.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("replaceConsecutiveWhitespace")]
                            [Validation(Required=false)]
                            public bool? ReplaceConsecutiveWhitespace { get; set; }

                        }

                        /// <summary>
                        /// <para>The separator. This parameter is required and cannot be empty when the strategy is set to BY_SEPARATOR. The system matches the separator as a literal string without using regular expressions. This parameter is ignored for other strategies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>\n\n</para>
                        /// </summary>
                        [NameInMap("separator")]
                        [Validation(Required=false)]
                        public string Separator { get; set; }

                        /// <summary>
                        /// <para>The chunking strategy. If omitted, the default value is AUTO, which chunks text automatically based on content. BY_SEPARATOR chunks text based on separators.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>AUTO</para>
                        /// </summary>
                        [NameInMap("strategy")]
                        [Validation(Required=false)]
                        public string Strategy { get; set; }

                    }

                }

                /// <summary>
                /// <para>The video processing configuration. You can modify the video chunking strategy or segment duration only when the assetTypes parameter of the knowledge base includes VIDEO.</para>
                /// </summary>
                [NameInMap("video")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseRequestBodyMultimodalVideo Video { get; set; }
                public class UpdateKnowledgeBaseRequestBodyMultimodalVideo : TeaModel {
                    /// <summary>
                    /// <para>The video chunking strategy. Valid values: AUTO (chunks videos automatically based on content) and FIXED_DURATION (chunks videos based on a fixed duration). If omitted, the current chunking strategy is retained.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FIXED_DURATION</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>The duration of each video segment, in seconds. Valid values: integers from 1 to 600. This parameter is required when the strategy is switched to FIXED_DURATION. If the current strategy is already FIXED_DURATION, you can modify this parameter independently. Do not specify this parameter when the strategy is set to AUTO.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6</para>
                    /// </summary>
                    [NameInMap("segmentSeconds")]
                    [Validation(Required=false)]
                    public int? SegmentSeconds { get; set; }

                }

            }

            /// <summary>
            /// <para>The updated name of the knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>product-docs-v2</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Updates the default search configuration at the knowledge base level, which takes effect immediately for subsequent search requests. If omitted, the configuration is not modified.</para>
            /// </summary>
            [NameInMap("searchConfiguration")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseRequestBodySearchConfiguration SearchConfiguration { get; set; }
            public class UpdateKnowledgeBaseRequestBodySearchConfiguration : TeaModel {
                /// <summary>
                /// <para>The retrieve mode. KEYWORD indicates keyword retrieve, VECTOR indicates vector retrieve, and HYBRID indicates hybrid retrieve. The request parameter takes precedence over the knowledge base configuration. If neither is configured, HYBRID is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HYBRID</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The fusion algorithm. RRF indicates reciprocal rank fusion, and WEIGHTED indicates weighted normalization fusion. This parameter takes effect only when the search mode is HYBRID. The default value is RRF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RRF</para>
                /// </summary>
                [NameInMap("rankAlgorithm")]
                [Validation(Required=false)]
                public string RankAlgorithm { get; set; }

                /// <summary>
                /// <para>Specifies whether reranking is enabled by default. This parameter applies to all three search modes. If explicitly specified in the request, the request parameter overrides this configuration. If neither is configured, the default value is false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("rerankEnabled")]
                [Validation(Required=false)]
                public bool? RerankEnabled { get; set; }

                /// <summary>
                /// <para>The reranking model. Supported models include qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. The request parameter takes precedence over this configuration. If neither is configured, qwen3-rerank is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3-rerank</para>
                /// </summary>
                [NameInMap("rerankModel")]
                [Validation(Required=false)]
                public string RerankModel { get; set; }

                /// <summary>
                /// <para>The k parameter for RRF. The default value is 60. The value must be greater than 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("rrfK")]
                [Validation(Required=false)]
                public int? RrfK { get; set; }

                /// <summary>
                /// <para>The default number of results to return. A maximum of 100 results can be returned. The request parameter takes precedence over the knowledge base configuration. If neither is configured, 10 is used. The actual number of returned results may be less than this value after filtering by permissions and published versions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("topK")]
                [Validation(Required=false)]
                public int? TopK { get; set; }

                /// <summary>
                /// <para>The vector path weight for WEIGHTED. The default value is 0.7. The keyword path weight is 1 minus this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.7</para>
                /// </summary>
                [NameInMap("vectorWeight")]
                [Validation(Required=false)]
                public double? VectorWeight { get; set; }

            }

        }

        /// <summary>
        /// <para>Optional. The client token for idempotency. If a retry is performed on the same knowledge base with the same client token and the same update content, the accepted result is returned without further modifications. If the content is different, an IdempotencyConflict error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kb-update-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
