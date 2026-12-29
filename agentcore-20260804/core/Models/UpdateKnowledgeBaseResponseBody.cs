// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateKnowledgeBaseResponseBody : TeaModel {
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
        /// <para>The updated knowledge base details.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateKnowledgeBaseResponseBodyData Data { get; set; }
        public class UpdateKnowledgeBaseResponseBodyData : TeaModel {
            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The valid configuration with parsed default values. This configuration affects only subsequently newly uploaded or explicitly reprocessed assets.</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            [Obsolete]
            public UpdateKnowledgeBaseResponseBodyDataChunkConfiguration ChunkConfiguration { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>Required when the strategy is BY_HEADING. Valid values: 1 to 6. Headings with a level less than or equal to this value are used as boundaries. Deeper headings are retained in the body text. Overlong sections fall back to paragraph or sentence chunking. Documents without headings fall back to intelligent chunking. Ignored for other strategies and validated by the backend based on the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>The maximum number of characters per chunk, ranging from 1 to 6000. This value follows the character length metric of EB and is not the token count. If omitted, the server-side default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>Takes effect only when the strategy is BY_LENGTH. The unit is characters. Default value: 0. Valid values must be greater than or equal to 0 and less than the valid maxChunkSize, ensuring that the chunk length does not exceed the maximum limit after overlapping. Ignored for other strategies and validated by the backend based on the strategy.</para>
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
                public UpdateKnowledgeBaseResponseBodyDataChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataChunkConfigurationPreprocessRules : TeaModel {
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
                /// <para>Required and cannot be empty when the strategy is BY_SEPARATOR. Matches the literal string as a whole without using regular expressions. Ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>Returns the saved chunking strategy. AUTO indicates automatic chunking, and BY_SEPARATOR indicates chunking by separator. BY_LENGTH and BY_HEADING are returned only for backward compatibility with historical configurations. Only AUTO and BY_SEPARATOR are accepted when creating or updating configurations in the first phase.</para>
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
            /// <para>The configuration mode selected during creation. AUTO indicates intelligent configuration, and CUSTOM indicates custom configuration. The mode cannot be switched after creation.</para>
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
            /// <para>The actual effective vector dimensions. Default value: 1024. It cannot be modified after creation.</para>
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
            /// <para>The actual effective model name. It cannot be modified after creation. Default value: text-embedding-v4.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text-embedding-v4</para>
            /// </summary>
            [NameInMap("embeddingModel")]
            [Validation(Required=false)]
            [Obsolete]
            public string EmbeddingModel { get; set; }

            /// <summary>
            /// <para>The encryption configuration of the knowledge base. To query the real-time key status, call GetKnowledgeBase.</para>
            /// </summary>
            [NameInMap("encryption")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseResponseBodyDataEncryption Encryption { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataEncryption : TeaModel {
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
                /// <para>Based on the current key probe, the detailed status is returned as AVAILABLE, ACCESS_DENIED, KEY_DISABLED, KEY_PENDING_DELETION, KEY_NOT_FOUND, or DEPENDENCY_UNAVAILABLE. If real-time probing is not performed, the status is PENDING_VERIFICATION.</para>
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
                /// <para>NONE indicates that resource-level KMS encryption is not enabled. PLATFORM_MANAGED indicates platform-managed encryption. CUSTOMER_MANAGED indicates a customer-managed key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CUSTOMER_MANAGED</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>Indicates whether protected processing is enabled for the resource. The key is still verified before processing.</para>
                /// </summary>
                [NameInMap("protectedProcessingEnabled")]
                [Validation(Required=false)]
                public bool? ProtectedProcessingEnabled { get; set; }

                /// <summary>
                /// <para>Indicates whether published versions of the knowledge base can be queried through existing search endpoints. This is independent of the verification status of physical encryption for index replicas.</para>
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
            /// <para>The masked error summary when a lifecycle operation fails.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("lastError")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseResponseBodyDataLastError LastError { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataLastError : TeaModel {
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
                /// <para>The masked error summary that can be displayed to users.</para>
                /// 
                /// <b>Example:</b>
                /// <para>File parsing failed</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

            /// <summary>
            /// <para>The metadata field definition. It is determined during creation and cannot be modified afterward. It includes configurations for constants or system variables.</para>
            /// </summary>
            [NameInMap("metadataSchema")]
            [Validation(Required=false)]
            public List<UpdateKnowledgeBaseResponseBodyDataMetadataSchema> MetadataSchema { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataMetadataSchema : TeaModel {
                /// <summary>
                /// <para>The name of the metadata field for the knowledge base in the workspace. It must be unique within the same schema and cannot occupy system control fields.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The field type. Valid values: STRING, LONG, DOUBLE, BOOLEAN, or DATETIME. Uploaded and updated string values are parsed by the backend based on this type. Nested objects are not accepted.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The fixed value or system variable name. The following variables are used: DOCUMENT_NAME, FILE_TYPE, FILE_SIZE, DOCUMENT_UPLOAD_TIME, SOURCE_TYPE, SOURCE_URI, and SOURCE_MODIFIED_TIME. DOCUMENT_* refers to the original asset in this operation, and the variable names are retained for EB compatibility.</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The value mode. CONSTANT indicates a constant: a fixed value is used when the value is not empty, and the value is assigned during upload if not configured. SYSTEM_VARIABLE indicates that the value is generated by the system and cannot be overwritten by customers. The schema cannot be modified after creation.</para>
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
            /// <para>In intelligent mode, only the multimodal switch enabled and the actual allowed file types assetTypes are returned. In custom mode, text configurations are returned through multimodal.text, and enabled image, audio, and video configurations are returned. When creating a knowledge base, if any of embeddingModel, embeddingDimension, or chunkConfiguration is passed at the top level, the response also returns these three items at the top level. Updates do not change the return location.</para>
            /// </summary>
            [NameInMap("multimodal")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseResponseBodyDataMultimodal Multimodal { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataMultimodal : TeaModel {
                /// <summary>
                /// <para>When multimodal is disabled, only DOCUMENT is allowed. When enabled, if this parameter is omitted or an empty array is passed, all four types (DOCUMENT, IMAGE, AUDIO, and VIDEO) are supported by default. If a non-empty array is passed, only the listed types can be uploaded, and duplicates are not allowed. Pass [&quot;DOCUMENT&quot;] to allow only documents, or [&quot;IMAGE&quot;] to allow only independent images. When multimodal is enabled and document upload is allowed, not selecting IMAGE does not affect the extraction and retrieval of embedded images in documents. This setting does not restrict query inputs. The response returns the actual allowed upload types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;IMAGE&quot;,&quot;VIDEO&quot;]</para>
                /// </summary>
                [NameInMap("assetTypes")]
                [Validation(Required=false)]
                public List<string> AssetTypes { get; set; }

                /// <summary>
                /// <para>Settings can be configured only when AUDIO upload is allowed. The text embedding model is used after audio transcription. Omit audio when using the default configurations.</para>
                /// </summary>
                [NameInMap("audio")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseResponseBodyDataMultimodalAudio Audio { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataMultimodalAudio : TeaModel {
                    /// <summary>
                    /// <para>AUTO indicates automatic slicing based on voice content, and FIXED_DURATION indicates slicing by fixed duration. Default value: AUTO.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FIXED_DURATION</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>The value must be an integer from 1 to 600, in seconds. This parameter is required only when chunkStrategy is set to FIXED_DURATION. Do not specify this parameter when automatic chunking is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6</para>
                    /// </summary>
                    [NameInMap("segmentSeconds")]
                    [Validation(Required=false)]
                    public int? SegmentSeconds { get; set; }

                }

                /// <summary>
                /// <para>Default value: false. Only the document body is parsed, and images in the document are not extracted separately. When set to true, the processing and retrieval of document illustrations and independent media are supported. It cannot be modified after creation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>Applies to embedded images in documents and independent images. Omit image when using the default configurations.</para>
                /// </summary>
                [NameInMap("image")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseResponseBodyDataMultimodalImage Image { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataMultimodalImage : TeaModel {
                    /// <summary>
                    /// <para>AUTO indicates automatic slicing by the system, and SINGLE_IMAGE indicates one slice per image. Default value in intelligent mode: AUTO. Default value in custom mode: SINGLE_IMAGE.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SINGLE_IMAGE</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, it is selected by the system. Current default value: 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>The vector model shared by embedded images in documents and independent images. If omitted, it is selected based on the region of the knowledge base. Select a model available in the current region.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>qwen3-vl-embedding</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                }

                /// <summary>
                /// <para>The text embedding model, dimension, and chunking configuration in custom mode. It can be omitted during creation. This field is not returned in intelligent mode.</para>
                /// </summary>
                [NameInMap("text")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseResponseBodyDataMultimodalText Text { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataMultimodalText : TeaModel {
                    /// <summary>
                    /// <para>Automatic chunking is used by default. Modifications apply to newly uploaded or reprocessed documents.</para>
                    /// </summary>
                    [NameInMap("chunkConfiguration")]
                    [Validation(Required=false)]
                    public UpdateKnowledgeBaseResponseBodyDataMultimodalTextChunkConfiguration ChunkConfiguration { get; set; }
                    public class UpdateKnowledgeBaseResponseBodyDataMultimodalTextChunkConfiguration : TeaModel {
                        /// <summary>
                        /// <para>Takes effect only when the strategy is BY_HEADING. The heading level ranges from 1 to 6. Headings with a level number less than or equal to this value are used as chunk boundaries.</para>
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
                        /// <para>Takes effect only when the strategy is BY_LENGTH. The number of overlapping characters between adjacent chunks. Valid values: greater than or equal to 0 and less than maxChunkSize. Default value: 0.</para>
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
                        public UpdateKnowledgeBaseResponseBodyDataMultimodalTextChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                        public class UpdateKnowledgeBaseResponseBodyDataMultimodalTextChunkConfigurationPreprocessRules : TeaModel {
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
                        /// <para>Required and cannot be empty when the strategy is BY_SEPARATOR. Matches the literal string as a whole without using regular expressions. Ignored for other strategies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>\n\n</para>
                        /// </summary>
                        [NameInMap("separator")]
                        [Validation(Required=false)]
                        public string Separator { get; set; }

                        /// <summary>
                        /// <para>Defaults to AUTO if omitted, which chunks content automatically. BY_SEPARATOR indicates chunking by separator.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>AUTO</para>
                        /// </summary>
                        [NameInMap("strategy")]
                        [Validation(Required=false)]
                        public string Strategy { get; set; }

                    }

                    /// <summary>
                    /// <para>Default value: 1024. text-embedding-v3 supports 64, 128, 256, 512, 768, and 1024. text-embedding-v4 supports 64, 128, 256, 512, 768, 1024, 1536, and 2048. qwen3.7-text-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen3.7-text-embedding-flash supports 256, 512, 768, and 1024. It cannot be modified after creation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>Optional in custom mode. Default value: text-embedding-v4 if omitted. Omit this parameter in intelligent mode. It cannot be modified after creation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>text-embedding-v4</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                }

                /// <summary>
                /// <para>Settings can be applied only when VIDEO uploads are allowed. Omit video when using the default configurations.</para>
                /// </summary>
                [NameInMap("video")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseResponseBodyDataMultimodalVideo Video { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataMultimodalVideo : TeaModel {
                    /// <summary>
                    /// <para>The default value is AUTO, which automatically chunks the video based on its content. If FIXED_DURATION is explicitly specified, the video is chunked by a fixed duration, and the last chunk retains the remaining duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AUTO</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, it is selected by the system. Current default value: 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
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
                    /// <para>This parameter is required only when chunkStrategy is set to FIXED_DURATION. The value must be an integer from 1 to 600, in seconds. Do not specify this parameter when automatic chunking is enabled.</para>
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
            /// <para>The region where the knowledge base is located. This is consistent with the workspace to which it belongs and is maintained by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The effective search configuration with resolved platform default values. This configuration can be overridden by a single search request.</para>
            /// </summary>
            [NameInMap("searchConfiguration")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseResponseBodyDataSearchConfiguration SearchConfiguration { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataSearchConfiguration : TeaModel {
                /// <summary>
                /// <para>KEYWORD indicates keyword retrieve, VECTOR indicates AISearch, and HYBRID indicates hybrid retrieve. The request configuration takes precedence over the knowledge base configuration. If neither is configured, HYBRID is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HYBRID</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The fusion algorithm. RRF indicates reciprocal rank fusion, and WEIGHTED indicates weighted normalization fusion. This parameter takes effect only in HYBRID mode. The default value is RRF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RRF</para>
                /// </summary>
                [NameInMap("rankAlgorithm")]
                [Validation(Required=false)]
                public string RankAlgorithm { get; set; }

                /// <summary>
                /// <para>Specifies whether reranking is enabled by default. This applies to all three search modes. An explicit value in the request overrides this configuration. If neither is configured, the default value is false.</para>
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
                /// <para>The maximum number of results to return is 100. The request parameter takes precedence over the knowledge base configuration. If neither is configured, 10 is used. The actual number of results may be less than this value after filtering by permissions and published versions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("topK")]
                [Validation(Required=false)]
                public int? TopK { get; set; }

                /// <summary>
                /// <para>The vector path weight for WEIGHTED fusion. The default value is 0.7. The keyword path weight is 1 minus this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.7</para>
                /// </summary>
                [NameInMap("vectorWeight")]
                [Validation(Required=false)]
                public double? VectorWeight { get; set; }

            }

            /// <summary>
            /// <para>You can call GetKnowledgeBase and ListKnowledgeBases to query the creation progress. Creating indicates that the creation is in progress, Active indicates that the creation is successful, and CreateFailed indicates that the creation failed. The deletion acceptance response may return Deleting, DeleteFailed, or Deleted. After a deletion is accepted, GetKnowledgeBase returns that the resource does not exist, ListKnowledgeBases no longer displays the resource, and the backend continues to clean up the resource. For the cause of a creation failure, see lastError.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The read-only tenant ownership. It is resolved by Magic based on the trusted gateway call identity and bound during creation. It matches the tenant of the associated workspace. Client-specified or modified values are not accepted.</para>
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
        /// <para>The actual HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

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
        /// <para>The request trace ID.</para>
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

    }

}
