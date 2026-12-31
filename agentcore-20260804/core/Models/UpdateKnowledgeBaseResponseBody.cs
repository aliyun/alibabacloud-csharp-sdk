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
            /// <para>The valid configuration with parsed default values. This configuration only affects subsequently uploaded or explicitly reprocessed assets.</para>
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
                /// <para>The maximum number of characters per chunk, ranging from 1 to 6000. This follows the character length metric of EB and is not the token count. If omitted, the server-side default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>Applies only to the BY_LENGTH strategy. The unit is characters, and the default value is 0. Valid values must be greater than or equal to 0 and less than the valid maxChunkSize, ensuring the total length does not exceed the maximum chunk size after overlapping. Ignored for other strategies and validated by the backend based on the strategy.</para>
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
                /// <para>Required and non-empty when the strategy is BY_SEPARATOR. Matches the literal string as a whole without using regular expressions. Ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>Returns the saved chunking strategy. AUTO indicates automatic chunking, and BY_SEPARATOR indicates separator-based chunking. BY_LENGTH and BY_HEADING are returned only for backward compatibility with historical configurations. Only AUTO and BY_SEPARATOR are accepted when creating or updating configurations in the first phase.</para>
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
            /// <para>The actual vector dimensions that take effect. Default value: 1024. It cannot be modified after creation.</para>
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
            /// <para>The actual model name that takes effect. It cannot be modified after creation. Default value: text-embedding-v4.</para>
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
                /// <para>The detailed status returned by the current key probe. Valid values: AVAILABLE, ACCESS_DENIED, KEY_DISABLED, KEY_PENDING_DELETION, KEY_NOT_FOUND, and DEPENDENCY_UNAVAILABLE. If real-time probing is not performed, the value is PENDING_VERIFICATION.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("keyStatus")]
                [Validation(Required=false)]
                public string KeyStatus { get; set; }

                /// <summary>
                /// <para>Only the masked key ID for identification is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****b1c2d3</para>
                /// </summary>
                [NameInMap("maskedKeyId")]
                [Validation(Required=false)]
                public string MaskedKeyId { get; set; }

                /// <summary>
                /// <para>Valid values: NONE indicates that resource-level KMS encryption is disabled, PLATFORM_MANAGED indicates platform-managed encryption, and CUSTOMER_MANAGED indicates customer-managed keys.</para>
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
                /// <para>Indicates whether the published version of the knowledge base can be queried through existing search endpoints. This is independent of the verification status for the physical encryption of index replicas.</para>
                /// </summary>
                [NameInMap("protectedSearchEnabled")]
                [Validation(Required=false)]
                public bool? ProtectedSearchEnabled { get; set; }

                /// <summary>
                /// <para>This field is omitted in NONE mode. Valid values: UNVERIFIED indicates that the coverage is pending verification, ORIGINALS_ONLY indicates original files, ORIGINALS_AND_PROCESSING indicates original files and processed artifacts, and OTS_BASE_TABLES_AND_OSS_BUCKET indicates the default encryption configuration for OTS base tables and OSS buckets.</para>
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
                /// <para>The stable product error code. Internal task identifiers, stack traces, or storage addresses are not returned.</para>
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
            /// <para>The metadata schema is determined during creation and cannot be modified afterward. It includes configurations for constants or system variables.</para>
            /// </summary>
            [NameInMap("metadataSchema")]
            [Validation(Required=false)]
            public List<UpdateKnowledgeBaseResponseBodyDataMetadataSchema> MetadataSchema { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataMetadataSchema : TeaModel {
                /// <summary>
                /// <para>The name of the metadata field for the knowledge base within the workspace. It must be unique within the same schema and cannot use reserved system control fields.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>STRING, LONG, DOUBLE, BOOLEAN, or DATETIME. Uploaded and updated string values are parsed by the backend based on this type. Nested objects are not accepted.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>A fixed value or system variable name. Supported variables include DOCUMENT_NAME, FILE_TYPE, FILE_SIZE, DOCUMENT_UPLOAD_TIME, SOURCE_TYPE, SOURCE_URI, and SOURCE_MODIFIED_TIME. In this API operation, DOCUMENT_* refers to the original asset. The variable names are retained for EB compatibility.</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>CONSTANT indicates a constant. If the value is not empty, a fixed value is used. If no value is configured, the value is assigned during upload. SYSTEM_VARIABLE indicates that the value is generated by the system and cannot be overwritten by users. The schema cannot be modified after creation.</para>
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
                    /// <para>AUTO indicates automatic slicing based on voice content. FIXED_DURATION indicates slicing based on a fixed duration. Default value: AUTO.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FIXED_DURATION</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>Valid values are integers from 1 to 600, in seconds. This parameter is required only when chunkStrategy is set to FIXED_DURATION. Do not specify this parameter when automatic chunking is used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6</para>
                    /// </summary>
                    [NameInMap("segmentSeconds")]
                    [Validation(Required=false)]
                    public int? SegmentSeconds { get; set; }

                }

                /// <summary>
                /// <para>Default value: false. Only the document body is parsed, and images in the document are not extracted separately. If set to true, the processing and retrieval of document illustrations and independent media are supported. It cannot be modified after creation.</para>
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
                    /// <para>AUTO indicates automatic slicing by the system. SINGLE_IMAGE indicates one slice per image. The default value is AUTO in intelligent mode and SINGLE_IMAGE in custom mode.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SINGLE_IMAGE</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, the value is selected by the system. The current default value is 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1024</para>
                    /// </summary>
                    [NameInMap("embeddingDimension")]
                    [Validation(Required=false)]
                    public int? EmbeddingDimension { get; set; }

                    /// <summary>
                    /// <para>The vector model shared by embedded images in documents and independent images. If omitted, the model is selected based on the region where the knowledge base is located. Select a model available in the current region.</para>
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
                        /// <para>Applies only to the BY_HEADING strategy. The heading level ranges from 1 to 6. Headings with a level less than or equal to this value are used as chunk boundaries.</para>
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
                        /// <para>Applies only to the BY_LENGTH strategy. The number of overlapping characters between adjacent chunks. Valid values: 0 to a value less than maxChunkSize. Default value: 0.</para>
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
                        /// <para>Required and non-empty when the strategy is BY_SEPARATOR. Matches the literal string as a whole without using regular expressions. Ignored for other strategies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>\n\n</para>
                        /// </summary>
                        [NameInMap("separator")]
                        [Validation(Required=false)]
                        public string Separator { get; set; }

                        /// <summary>
                        /// <para>Defaults to AUTO if omitted, which chunks text automatically based on content. BY_SEPARATOR chunks text based on separators.</para>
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
                    /// <para>Optional in custom mode. If omitted, the default value is text-embedding-v4. Omit this parameter in intelligent mode. It cannot be modified after creation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>text-embedding-v4</para>
                    /// </summary>
                    [NameInMap("embeddingModel")]
                    [Validation(Required=false)]
                    public string EmbeddingModel { get; set; }

                }

                /// <summary>
                /// <para>Settings are available only when VIDEO uploads are allowed. Omit video when using the default configurations.</para>
                /// </summary>
                [NameInMap("video")]
                [Validation(Required=false)]
                public UpdateKnowledgeBaseResponseBodyDataMultimodalVideo Video { get; set; }
                public class UpdateKnowledgeBaseResponseBodyDataMultimodalVideo : TeaModel {
                    /// <summary>
                    /// <para>Default value: AUTO. Automatically chunks the video based on its content. If you explicitly specify FIXED_DURATION, the video is chunked by a fixed duration, and the last chunk retains the remaining duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AUTO</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>If omitted, the value is selected by the system. The current default value is 1024. qwen3-vl-embedding supports 256, 512, 768, 1024, 1536, 2048, and 2560. qwen2.5-vl-embedding supports 512, 768, 1024, and 2048. tongyi-embedding-vision-plus supports 64, 128, 256, 512, 1024, and 1152.</para>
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
                    /// <para>This parameter is required only when chunkStrategy is set to FIXED_DURATION. Valid values are integers from 1 to 600, in seconds. Do not specify this parameter when automatic chunking is used.</para>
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
            /// <para>The region where the knowledge base is located. This is consistent with the region of the associated workspace and is maintained by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The effective search configuration with parsed platform default values. This configuration can be overridden by a single search request.</para>
            /// </summary>
            [NameInMap("searchConfiguration")]
            [Validation(Required=false)]
            public UpdateKnowledgeBaseResponseBodyDataSearchConfiguration SearchConfiguration { get; set; }
            public class UpdateKnowledgeBaseResponseBodyDataSearchConfiguration : TeaModel {
                /// <summary>
                /// <para>Valid values: KEYWORD for keyword search, VECTOR for vector retrieval, and HYBRID for hybrid search. The request configuration takes precedence over the knowledge base configuration. If neither is configured, HYBRID is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HYBRID</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>Specifies the fusion algorithm. Valid values: RRF for reciprocal rank fusion, and WEIGHTED for weighted normalization fusion. This parameter takes effect only when the search mode is HYBRID. Default value: RRF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RRF</para>
                /// </summary>
                [NameInMap("rankAlgorithm")]
                [Validation(Required=false)]
                public string RankAlgorithm { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable reranking by default. This parameter applies to all three search modes. If explicitly specified in the request, the request parameter overrides this configuration. If neither is configured, the default value is false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("rerankEnabled")]
                [Validation(Required=false)]
                public bool? RerankEnabled { get; set; }

                /// <summary>
                /// <para>Specifies the reranking model. Valid values: qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. The request parameter takes precedence over this configuration. If neither is configured, qwen3-rerank is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3-rerank</para>
                /// </summary>
                [NameInMap("rerankModel")]
                [Validation(Required=false)]
                public string RerankModel { get; set; }

                /// <summary>
                /// <para>Specifies the k parameter for RRF. The value must be greater than 0. Default value: 60.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("rrfK")]
                [Validation(Required=false)]
                public int? RrfK { get; set; }

                /// <summary>
                /// <para>Specifies the maximum number of results to return. The maximum value is 100. The request parameter takes precedence over the knowledge base configuration. If neither is configured, 10 is used. The actual number of returned results may be less than this value after permission and published version filtering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("topK")]
                [Validation(Required=false)]
                public int? TopK { get; set; }

                /// <summary>
                /// <para>Specifies the vector branch weight for the WEIGHTED algorithm. The keyword branch weight is 1 minus this value. Default value: 0.7.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.7</para>
                /// </summary>
                [NameInMap("vectorWeight")]
                [Validation(Required=false)]
                public double? VectorWeight { get; set; }

            }

            /// <summary>
            /// <para>You can call the GetKnowledgeBase and ListKnowledgeBases operations to query the creation progress. Creating indicates that the knowledge base is being created. Active indicates that the creation is successful. CreateFailed indicates that the creation failed. The deletion acceptance response may return Deleting, DeleteFailed, or Deleted. After a deletion is accepted, GetKnowledgeBase returns that the resource does not exist, ListKnowledgeBases no longer displays the resource, and the system continues to clean up the resource in the background. For the cause of a creation failure, see lastError.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The read-only tenant ownership. It is resolved by Magic based on the trusted gateway call identity and bound during creation. It matches the tenant of the workspace to which the resource belongs. Client-specified or modified values are not accepted.</para>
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
