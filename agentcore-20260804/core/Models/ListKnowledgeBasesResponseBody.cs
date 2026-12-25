// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListKnowledgeBasesResponseBody : TeaModel {
        /// <summary>
        /// <para>The stable result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The actual HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The list of knowledge bases returned on the current page.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListKnowledgeBasesResponseBodyItems> Items { get; set; }
        public class ListKnowledgeBasesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>Specifies whether asset tags can be set and used for filtering through the tags parameter of SearchKnowledgeBase.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("assetTagsEnabled")]
            [Validation(Required=false)]
            public bool? AssetTagsEnabled { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The valid configuration with default values resolved. This configuration only affects subsequently uploaded or explicitly reprocessed assets.</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            [Obsolete]
            public ListKnowledgeBasesResponseBodyItemsChunkConfiguration ChunkConfiguration { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>Required when the strategy is BY_HEADING. Valid values: 1 to 6. Headings at or above this level are used as boundaries. Deeper headings are retained in the body text. Overlong sections fall back to paragraph or sentence chunking. Documents without headings fall back to intelligent chunking. This parameter is ignored for other strategies and validated by the backend based on the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>Valid values: 1 to 6000 characters. This parameter measures character length rather than token count. If omitted, the server default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>Takes effect only when the strategy is BY_LENGTH. The unit is characters, and the default value is 0. Valid values must be greater than or equal to 0 and less than the effective maxChunkSize. The chunk length after overlapping must not exceed the maximum chunk length. This parameter is ignored for other strategies and validated by the backend based on the strategy.</para>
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
                public ListKnowledgeBasesResponseBodyItemsChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsChunkConfigurationPreprocessRules : TeaModel {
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
                /// <para>Required and non-empty when the strategy is BY_SEPARATOR. It matches the literal string as a whole without using regular expressions. This parameter is ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>Returns the saved chunking strategy. AUTO indicates automatic chunking, and BY_SEPARATOR indicates chunking by separator. BY_LENGTH and BY_HEADING are returned only for backward compatibility with historical configurations. Only AUTO and BY_SEPARATOR are accepted when you create or update a configuration in the first phase.</para>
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
            /// <para>The configuration mode selected during creation. AUTO indicates intelligent configuration, and CUSTOM indicates custom configuration. This mode cannot be changed after creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AUTO</para>
            /// </summary>
            [NameInMap("configurationMode")]
            [Validation(Required=false)]
            public string ConfigurationMode { get; set; }

            /// <summary>
            /// <para>The time in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-27T02:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product documentation</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The vector dimensions that actually take effect. Default value: 1024. This parameter cannot be modified after creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("embeddingDimension")]
            [Validation(Required=false)]
            [Obsolete]
            public int? EmbeddingDimension { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The name of the model that actually takes effect. This parameter cannot be modified after creation. Default value: text-embedding-v4.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text-embedding-v4</para>
            /// </summary>
            [NameInMap("embeddingModel")]
            [Validation(Required=false)]
            [Obsolete]
            public string EmbeddingModel { get; set; }

            /// <summary>
            /// <para>The encryption configuration of the knowledge base. To query the real-time key usage status, call GetKnowledgeBase.</para>
            /// </summary>
            [NameInMap("encryption")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsEncryption Encryption { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsEncryption : TeaModel {
                /// <summary>
                /// <para>The version of the verified coverage list.</para>
                /// 
                /// <b>Example:</b>
                /// <para>kb-customer-envelope-index-v1</para>
                /// </summary>
                [NameInMap("coverageVersion")]
                [Validation(Required=false)]
                public string CoverageVersion { get; set; }

                /// <summary>
                /// <para>Based on the current key probe, the detailed status is AVAILABLE, ACCESS_DENIED, KEY_DISABLED, KEY_PENDING_DELETION, KEY_NOT_FOUND, or DEPENDENCY_UNAVAILABLE. If real-time probing is not performed, the status is PENDING_VERIFICATION.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("keyStatus")]
                [Validation(Required=false)]
                public string KeyStatus { get; set; }

                /// <summary>
                /// <para>Only the masked key ID used for identification is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****b1c2d3</para>
                /// </summary>
                [NameInMap("maskedKeyId")]
                [Validation(Required=false)]
                public string MaskedKeyId { get; set; }

                /// <summary>
                /// <para>NONE indicates that resource-level KMS encryption is disabled. PLATFORM_MANAGED indicates platform-managed encryption. CUSTOMER_MANAGED indicates customer-managed keys.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CUSTOMER_MANAGED</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>Specifies whether protected processing is enabled for the resource. The key is still verified before processing.</para>
                /// </summary>
                [NameInMap("protectedProcessingEnabled")]
                [Validation(Required=false)]
                public bool? ProtectedProcessingEnabled { get; set; }

                /// <summary>
                /// <para>Indicates whether the published version of the knowledge base can be queried through existing search endpoints. This is independent of the verification status of physical encryption for index replicas.</para>
                /// </summary>
                [NameInMap("protectedSearchEnabled")]
                [Validation(Required=false)]
                public bool? ProtectedSearchEnabled { get; set; }

                /// <summary>
                /// <para>This field is omitted in NONE mode. UNVERIFIED indicates that the coverage is pending verification. ORIGINALS_ONLY indicates original files. ORIGINALS_AND_PROCESSING indicates original files and processed artifacts. OTS_BASE_TABLES_AND_OSS_BUCKET indicates the default encryption configuration for OTS base tables and OSS buckets.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ORIGINALS_ONLY</para>
                /// </summary>
                [NameInMap("scope")]
                [Validation(Required=false)]
                public string Scope { get; set; }

            }

            /// <summary>
            /// <para>The stable knowledge base ID generated by the platform. It is persistently bound to the tenantId and workspaceId. Queries and modifications must verify all three identifiers simultaneously. Access based solely on the ID is not allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>kb-001</para>
            /// </summary>
            [NameInMap("knowledgeBaseId")]
            [Validation(Required=false)]
            public string KnowledgeBaseId { get; set; }

            /// <summary>
            /// <para>The desensitized error summary when a lifecycle operation fails.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastError")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsLastError LastError { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsLastError : TeaModel {
                /// <summary>
                /// <para>The stable product error code. Internal task identifiers, stacks, or storage addresses are not returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ProcessingFailed</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The desensitized error summary that can be displayed to users.</para>
                /// 
                /// <b>Example:</b>
                /// <para>File parsing failed</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

            /// <summary>
            /// <para>The metadata field definitions. These are determined upon creation and cannot be modified afterward. They include configurations for constants or system variables.</para>
            /// </summary>
            [NameInMap("metadataSchema")]
            [Validation(Required=false)]
            public List<ListKnowledgeBasesResponseBodyItemsMetadataSchema> MetadataSchema { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsMetadataSchema : TeaModel {
                /// <summary>
                /// <para>The name of the metadata field for the knowledge base within the workspace. It must be unique within the same schema and cannot occupy system control fields.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The field type. Valid values: STRING, LONG, DOUBLE, BOOLEAN, and DATETIME. Uploaded and updated string values are parsed by the backend based on this type. Nested objects are not accepted.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The fixed value or system variable name. The following variables are used: DOCUMENT_NAME, FILE_TYPE, FILE_SIZE, DOCUMENT_UPLOAD_TIME, SOURCE_TYPE, SOURCE_URI, and SOURCE_MODIFIED_TIME. In this operation, DOCUMENT_* refers to the original asset. The variable names are retained for EB compatibility.</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The value mode. CONSTANT indicates a constant: a fixed value is used when the value is not empty, and the value is assigned during upload if no value is configured. SYSTEM_VARIABLE indicates that the value is generated by the system and cannot be overwritten by users. This mode cannot be modified after the schema is created.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CONSTANT</para>
                /// </summary>
                [NameInMap("valueMode")]
                [Validation(Required=false)]
                public string ValueMode { get; set; }

            }

            /// <summary>
            /// <para>In intelligent mode, only the actually allowed file types (assetTypes) are returned. In custom mode, text configurations are returned through multimodal.text, and enabled image and video configurations are also returned. When creating a multimodal knowledge base, if any of embeddingModel, embeddingDimension, or chunkConfiguration is passed at the top level, the response also returns these three items at the top level. Updates do not change the return location.</para>
            /// </summary>
            [NameInMap("multimodal")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsMultimodal Multimodal { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsMultimodal : TeaModel {
                /// <summary>
                /// <para>If this parameter is omitted or an empty array is passed during creation, all four types (DOCUMENT, IMAGE, AUDIO, and VIDEO) are supported by default. If a non-empty array is passed, only the listed types can be uploaded, and duplicates are not allowed. Pass [&quot;DOCUMENT&quot;] to allow only documents, or [&quot;IMAGE&quot;] to allow only standalone images. When documents are allowed, not selecting IMAGE does not affect the extraction and retrieval of embedded images in documents. This setting does not restrict query inputs. The response returns the actual allowed upload types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;IMAGE&quot;,&quot;VIDEO&quot;]</para>
                /// </summary>
                [NameInMap("assetTypes")]
                [Validation(Required=false)]
                public List<string> AssetTypes { get; set; }

                /// <summary>
                /// <para>Applies to embedded images in documents and standalone images. Omit the image parameter when using the default configurations.</para>
                /// </summary>
                [NameInMap("image")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalImage Image { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalImage : TeaModel {
                    /// <summary>
                    /// <para>AUTO indicates automatic slicing by the system. SINGLE_IMAGE indicates one slice per image. The default value is AUTO in intelligent mode and SINGLE_IMAGE in custom mode.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SINGLE_IMAGE</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, the value is selected by the system. Current default value: 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>The vector model shared by embedded images in documents and standalone images. If omitted, the model is selected based on the region where the knowledge base is located. Select a model available in the current region.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>qwen3-vl-embedding</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                }

                /// <summary>
                /// <para>The text embedding model, dimension, and chunking configuration in custom mode. This parameter can be omitted during creation. This field is not returned in intelligent mode.</para>
                /// </summary>
                [NameInMap("text")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalText Text { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalText : TeaModel {
                    /// <summary>
                    /// <para>Automatic chunking is used by default. Modifications apply to newly uploaded or reprocessed documents.</para>
                    /// </summary>
                    [NameInMap("chunkConfiguration")]
                    [Validation(Required=false)]
                    public ListKnowledgeBasesResponseBodyItemsMultimodalTextChunkConfiguration ChunkConfiguration { get; set; }
                    public class ListKnowledgeBasesResponseBodyItemsMultimodalTextChunkConfiguration : TeaModel {
                        /// <summary>
                        /// <para>This parameter takes effect only when the strategy is BY_HEADING. The heading level ranges from 1 to 6. Headings with a level number less than or equal to this value are used as chunk boundaries.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("headingLevel")]
                        [Validation(Required=false)]
                        public int? HeadingLevel { get; set; }

                        /// <summary>
                        /// <para>The maximum number of characters per chunk. Valid values: 1 to 6000. Default value: 512.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1024</para>
                        /// </summary>
                        [NameInMap("maxChunkSize")]
                        [Validation(Required=false)]
                        public int? MaxChunkSize { get; set; }

                        /// <summary>
                        /// <para>This parameter takes effect only when the strategy is BY_LENGTH. The number of overlapping characters between adjacent chunks. Valid values: greater than or equal to 0 and less than maxChunkSize. Default value: 0.</para>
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
                        public ListKnowledgeBasesResponseBodyItemsMultimodalTextChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                        public class ListKnowledgeBasesResponseBodyItemsMultimodalTextChunkConfigurationPreprocessRules : TeaModel {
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
                        /// <para>Required and non-empty when the strategy is BY_SEPARATOR. It matches the literal string as a whole without using regular expressions. This parameter is ignored for other strategies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>\n\n</para>
                        /// </summary>
                        [NameInMap("separator")]
                        [Validation(Required=false)]
                        public string Separator { get; set; }

                        /// <summary>
                        /// <para>If omitted, the default value is AUTO, which indicates automatic chunking based on content. BY_SEPARATOR indicates chunking based on separators.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>AUTO</para>
                        /// </summary>
                        [NameInMap("strategy")]
                        [Validation(Required=false)]
                        public string Strategy { get; set; }

                    }

                    /// <summary>
                    /// <para>Default value: 1024. text-embedding-v3 supports 64, 128, 256, 512, 768, and 1024. text-embedding-v4 supports 64, 128, 256, 512, 768, 1024, 1536, and 2048. qwen3.7-text-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen3.7-text-embedding-flash supports 256, 512, 768, and 1024. This parameter cannot be modified after creation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>Optional in custom mode. If omitted, the default value is text-embedding-v4. Omit this parameter in intelligent mode. This parameter cannot be modified after creation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>text-embedding-v4</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                }

                /// <summary>
                /// <para>This parameter can be set in Settings only when VIDEO upload is allowed. Omit the video parameter when using the default configurations.</para>
                /// </summary>
                [NameInMap("video")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalVideo Video { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalVideo : TeaModel {
                    /// <summary>
                    /// <para>Default value: AUTO. Chunks the video automatically based on its content. If explicitly set to FIXED_DURATION, chunks the video by a fixed duration, and the last chunk retains the remaining duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AUTO</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, the value is selected by the system. Current default value: 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>The embedding model used for video chunk frames. If omitted, the model is selected based on the region of the knowledge base. Select a model available in the current region.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>qwen3-vl-embedding</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                    /// <summary>
                    /// <para>Required only when chunkStrategy is set to FIXED_DURATION. Valid values: integers from 1 to 600, in seconds. Do not specify this parameter for automatic chunking.</para>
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
            /// <para>The display name of the knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>product-docs</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The region where the knowledge base is located. This matches the region of the associated workspace and is maintained by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The valid search configuration with platform default values resolved. This configuration can be overridden by a single search request.</para>
            /// </summary>
            [NameInMap("searchConfiguration")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsSearchConfiguration SearchConfiguration { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsSearchConfiguration : TeaModel {
                /// <summary>
                /// <para>KEYWORD indicates keyword retrieval, VECTOR indicates vector retrieval, and HYBRID indicates hybrid retrieval. The request configuration takes precedence over the knowledge base configuration. If neither is configured, HYBRID is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HYBRID</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>RRF indicates reciprocal rank fusion, and WEIGHTED indicates weighted normalization fusion. This parameter takes effect only for HYBRID search. The system default value is RRF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RRF</para>
                /// </summary>
                [NameInMap("rankAlgorithm")]
                [Validation(Required=false)]
                public string RankAlgorithm { get; set; }

                /// <summary>
                /// <para>Applies to all three search modes. This configuration is overridden if explicitly specified in the request. If neither is configured, the value is false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("rerankEnabled")]
                [Validation(Required=false)]
                public bool? RerankEnabled { get; set; }

                /// <summary>
                /// <para>Supported models: qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. The request configuration takes precedence over this configuration. If neither is configured, qwen3-rerank is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3-rerank</para>
                /// </summary>
                [NameInMap("rerankModel")]
                [Validation(Required=false)]
                public string RerankModel { get; set; }

                /// <summary>
                /// <para>The k parameter for RRF. The system default value is 60. The value must be greater than 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("rrfK")]
                [Validation(Required=false)]
                public int? RrfK { get; set; }

                /// <summary>
                /// <para>A maximum of 100 results are returned. The request configuration takes precedence over the knowledge base configuration. If neither is configured, 10 is used. The actual number of results may be less than this value after permission and published version filtering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("topK")]
                [Validation(Required=false)]
                public int? TopK { get; set; }

                /// <summary>
                /// <para>The vector weight for WEIGHTED fusion. The system default value is 0.7. The keyword weight is 1 minus this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.7</para>
                /// </summary>
                [NameInMap("vectorWeight")]
                [Validation(Required=false)]
                public double? VectorWeight { get; set; }

            }

            /// <summary>
            /// <para>You can call the GetKnowledgeBase and ListKnowledgeBases operations to query the creation progress. Creating indicates that the knowledge base is being created, Active indicates that the creation is successful, and CreateFailed indicates that the creation failed. The deletion acceptance response may return Deleting, DeleteFailed, or Deleted. After a deletion request is accepted, GetKnowledgeBase returns a resource not found error, ListKnowledgeBases no longer displays the resource, and the backend continues cleanup. For the cause of a creation failure, see lastError.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The read-only tenant to which the resource belongs. It is resolved by Magic based on the trusted gateway call identity and bound during creation. It matches the tenant of the associated workspace. Client-specified or modified values are not accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("tenantId")]
            [Validation(Required=false)]
            public string TenantId { get; set; }

            /// <summary>
            /// <para>The time in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-27T02:05:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The AgentCore workspace to which the resource belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-001</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

        /// <summary>
        /// <para>The page size used for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The description of the data masking result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. Pass the nextToken value from the previous response as is to continue pagination. An empty value indicates that no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A00000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of knowledge bases in the current workspace. Pagination ends when nextToken is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
