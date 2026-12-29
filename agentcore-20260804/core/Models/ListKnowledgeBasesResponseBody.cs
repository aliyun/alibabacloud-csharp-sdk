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
            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The effective configuration with default values resolved. This configuration affects only subsequently uploaded or explicitly reprocessed assets.</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            [Obsolete]
            public ListKnowledgeBasesResponseBodyItemsChunkConfiguration ChunkConfiguration { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>The heading level. This parameter is required for BY_HEADING. Valid values: 1 to 6. Headings at or above this level are used as boundaries. Deeper headings are retained in the body text. Overlong sections fall back to paragraph or sentence chunking. Documents without headings fall back to intelligent chunking. This parameter is ignored for other strategies and validated by the backend based on the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>The maximum chunk size in characters. Valid values: 1 to 6000. This value follows the EB character length metric and does not represent the number of tokens. If omitted, the server default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>The overlap size in characters. This parameter takes effect only for BY_LENGTH. Default value: 0. Valid values: greater than or equal to 0 and less than the effective maxChunkSize. The chunk length after overlapping must not exceed the maximum chunk size. This parameter is ignored for other strategies and validated by the backend based on the strategy.</para>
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
                /// <para>Required and non-empty when the strategy is BY_SEPARATOR. It matches the literal string as a whole without using regular expressions. It is ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>The saved chunking strategy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>AUTO: Automatic chunking.</description></item>
                /// <item><description>BY_SEPARATOR: Chunking by separator.</description></item>
                /// <item><description>BY_LENGTH: Chunking by length. Returned only for backward compatibility with historical configurations.</description></item>
                /// <item><description>BY_HEADING: Chunking by heading. Returned only for backward compatibility with historical configurations.
                /// Currently, only AUTO and BY_SEPARATOR are accepted when you create or update configurations.</description></item>
                /// </list>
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
            /// <para>The configuration mode selected during creation. AUTO indicates intelligent configuration, and CUSTOM indicates custom configuration. The mode cannot be changed after creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AUTO</para>
            /// </summary>
            [NameInMap("configurationMode")]
            [Validation(Required=false)]
            public string ConfigurationMode { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 UTC format.</para>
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
            /// <para>The vector dimensions that actually take effect. Default value: 1024. It cannot be modified after creation.</para>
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
            /// <para>The name of the model that actually takes effect. It cannot be modified after creation. Default value: text-embedding-v4.</para>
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
                /// <para>The key status returned by the current key probe. Valid values: AVAILABLE, ACCESS_DENIED, KEY_DISABLED, KEY_PENDING_DELETION, KEY_NOT_FOUND, and DEPENDENCY_UNAVAILABLE. If real-time probing is not performed, the value is PENDING_VERIFICATION.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("keyStatus")]
                [Validation(Required=false)]
                public string KeyStatus { get; set; }

                /// <summary>
                /// <para>The masked key ID returned for identification purposes only.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****b1c2d3</para>
                /// </summary>
                [NameInMap("maskedKeyId")]
                [Validation(Required=false)]
                public string MaskedKeyId { get; set; }

                /// <summary>
                /// <para>The encryption mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NONE: Resource-level KMS encryption is disabled.</description></item>
                /// <item><description>PLATFORM_MANAGED: Platform-managed encryption.</description></item>
                /// <item><description>CUSTOMER_MANAGED: Customer-managed key encryption.</description></item>
                /// </list>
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
                /// <para>Specifies whether you can query the published version of the knowledge base through the existing search endpoint. This is independent of the verification status of the physical encryption of the index replica.</para>
                /// </summary>
                [NameInMap("protectedSearchEnabled")]
                [Validation(Required=false)]
                public bool? ProtectedSearchEnabled { get; set; }

                /// <summary>
                /// <para>The encryption coverage scope. This field is omitted in NONE mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>UNVERIFIED: Coverage pending verification.</description></item>
                /// <item><description>ORIGINALS_ONLY: Original files only.</description></item>
                /// <item><description>ORIGINALS_AND_PROCESSING: Original files and processed artifacts.</description></item>
                /// <item><description>OTS_BASE_TABLES_AND_OSS_BUCKET: Default encryption configuration for OTS base tables and OSS buckets.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ORIGINALS_ONLY</para>
                /// </summary>
                [NameInMap("scope")]
                [Validation(Required=false)]
                public string Scope { get; set; }

            }

            /// <summary>
            /// <para>The stable knowledge base ID generated by the platform, which is persistently bound to the tenantId and workspaceId. Queries and modifications must verify all three identifiers simultaneously. Access based solely on the ID is not allowed.</para>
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
                /// <para>The stable product error code. Internal task identifiers, stack traces, and storage addresses are not returned.</para>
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
            /// <para>The metadata schema determined during creation. It cannot be modified after creation and includes constant or system variable configurations.</para>
            /// </summary>
            [NameInMap("metadataSchema")]
            [Validation(Required=false)]
            public List<ListKnowledgeBasesResponseBodyItemsMetadataSchema> MetadataSchema { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsMetadataSchema : TeaModel {
                /// <summary>
                /// <para>The name of the metadata field for the knowledge base in the workspace. The name must be unique within the same schema and cannot occupy system control fields.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The data type of the field. Valid values: STRING, LONG, DOUBLE, BOOLEAN, and DATETIME. The backend parses uploaded and updated string values based on this type. Nested objects are not accepted.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The fixed value or system variable name. Supported system variables include DOCUMENT_NAME, FILE_TYPE, FILE_SIZE, DOCUMENT_UPLOAD_TIME, SOURCE_TYPE, SOURCE_URI, and SOURCE_MODIFIED_TIME. In this operation, DOCUMENT_* refers to the original asset. The variable names are retained for EB compatibility.</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The value mode. Valid values: CONSTANT and SYSTEM_VARIABLE. CONSTANT indicates a constant. If the value is not empty, a fixed value is used. If no value is configured, the value is assigned during upload. SYSTEM_VARIABLE indicates that the value is generated by the system and cannot be overridden by users. The value mode cannot be modified after the schema is created.</para>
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
            /// <para>In intelligent mode, only the multimodal switch enabled and the actually allowed file types assetTypes are returned. In custom mode, text configuration is returned through multimodal.text, along with the enabled image, audio, and video configurations. When creating a knowledge base, if any of embeddingModel, embeddingDimension, or chunkConfiguration is passed at the top level, the response also returns these three items at the top level. Updates do not change the return location.</para>
            /// </summary>
            [NameInMap("multimodal")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsMultimodal Multimodal { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsMultimodal : TeaModel {
                /// <summary>
                /// <para>When multimodal is disabled, only DOCUMENT is allowed. When multimodal is enabled and this parameter is omitted or an empty array is passed, all four types (DOCUMENT, IMAGE, AUDIO, and VIDEO) are supported by default. If a non-empty array is passed, only the listed types can be uploaded, and duplicates are not allowed. Pass [&quot;DOCUMENT&quot;] to allow only documents, or [&quot;IMAGE&quot;] to allow only independent images. When multimodal is enabled and document upload is allowed, not selecting IMAGE does not affect the extraction and retrieval of embedded images in documents. This setting does not restrict query inputs. The response returns the actual allowed upload types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;IMAGE&quot;,&quot;VIDEO&quot;]</para>
                /// </summary>
                [NameInMap("assetTypes")]
                [Validation(Required=false)]
                public List<string> AssetTypes { get; set; }

                /// <summary>
                /// <para>Settings for audio processing. Applicable only when AUDIO uploads are allowed. A text embedding model is used after audio transcription. Omit this field to use the default configurations.</para>
                /// </summary>
                [NameInMap("audio")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalAudio Audio { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalAudio : TeaModel {
                    /// <summary>
                    /// <para>The audio chunking strategy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>AUTO: Automatically chunks the audio based on speech content.</description></item>
                    /// <item><description>FIXED_DURATION: Chunks the audio by a fixed duration.
                    /// Default value: AUTO.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FIXED_DURATION</para>
                    /// </summary>
                    [NameInMap("chunkStrategy")]
                    [Validation(Required=false)]
                    public string ChunkStrategy { get; set; }

                    /// <summary>
                    /// <para>The duration of each audio chunk in seconds. Valid values: integers from 1 to 600. This parameter is required only when chunkStrategy is set to FIXED_DURATION. Do not specify this parameter when automatic chunking is used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6</para>
                    /// </summary>
                    [NameInMap("segmentSeconds")]
                    [Validation(Required=false)]
                    public int? SegmentSeconds { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to enable multimodal capabilities. Default value: false. When set to false, only the document body is parsed, and images in the document are not extracted separately. When set to true, the processing and retrieval of document illustrations and independent media are supported. It cannot be modified after creation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>Applies to both embedded images in documents and independent images. Omit the image parameter when using the default configurations.</para>
                /// </summary>
                [NameInMap("image")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalImage Image { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalImage : TeaModel {
                    /// <summary>
                    /// <para>AUTO indicates that the system automatically slices images. SINGLE_IMAGE indicates one slice per image. The default value is AUTO in intelligent mode and SINGLE_IMAGE in custom mode.</para>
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
                    /// <para>The embedding model shared by embedded images in documents and independent images. If omitted, the model is selected based on the region of the knowledge base. Select a model available in the current region.</para>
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
                        /// <para>Valid only for BY_HEADING. The heading level ranges from 1 to 6. Headings with a level number less than or equal to this value are used as chunk boundaries.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("headingLevel")]
                        [Validation(Required=false)]
                        public int? HeadingLevel { get; set; }

                        /// <summary>
                        /// <para>The maximum number of characters per chunk ranges from 1 to 6000. Default value: 512.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1024</para>
                        /// </summary>
                        [NameInMap("maxChunkSize")]
                        [Validation(Required=false)]
                        public int? MaxChunkSize { get; set; }

                        /// <summary>
                        /// <para>Valid only for BY_LENGTH. The number of overlapping characters between adjacent chunks. The value must be greater than or equal to 0 and less than maxChunkSize. Default value: 0.</para>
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
                        /// <para>Required and non-empty when the strategy is BY_SEPARATOR. It matches the literal string as a whole without using regular expressions. It is ignored for other strategies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>\n\n</para>
                        /// </summary>
                        [NameInMap("separator")]
                        [Validation(Required=false)]
                        public string Separator { get; set; }

                        /// <summary>
                        /// <para>If omitted, the default value is AUTO, which chunks content automatically. BY_SEPARATOR indicates chunking by separator.</para>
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
                /// <para>Settings for video processing. Applicable only when VIDEO uploads are allowed. Omit this field to use the default configurations.</para>
                /// </summary>
                [NameInMap("video")]
                [Validation(Required=false)]
                public ListKnowledgeBasesResponseBodyItemsMultimodalVideo Video { get; set; }
                public class ListKnowledgeBasesResponseBodyItemsMultimodalVideo : TeaModel {
                    /// <summary>
                    /// <para>The video chunking strategy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>AUTO: Automatically chunks the video based on content.</description></item>
                    /// <item><description>FIXED_DURATION: Chunks the video by a fixed duration, with the last chunk retaining the remaining duration.
                    /// Default value: AUTO.</description></item>
                    /// </list>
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
                    /// <para>The duration of each video chunk in seconds. Valid values: integers from 1 to 600. This parameter is required only when chunkStrategy is set to FIXED_DURATION. Do not specify this parameter when automatic chunking is used.</para>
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
            /// <para>The region where the knowledge base is located. This is the same as the region of the workspace and is maintained by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The effective search configuration with platform default values resolved. This configuration can be overridden by a single search request.</para>
            /// </summary>
            [NameInMap("searchConfiguration")]
            [Validation(Required=false)]
            public ListKnowledgeBasesResponseBodyItemsSearchConfiguration SearchConfiguration { get; set; }
            public class ListKnowledgeBasesResponseBodyItemsSearchConfiguration : TeaModel {
                /// <summary>
                /// <para>The search mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>KEYWORD: Keyword retrieve.</description></item>
                /// <item><description>VECTOR: AISearch retrieve.</description></item>
                /// <item><description>HYBRID: Hybrid retrieve.
                /// The request configuration takes precedence over the knowledge base configuration. If neither is configured, HYBRID is used.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>HYBRID</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The fusion algorithm. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>RRF: Reciprocal rank fusion.</description></item>
                /// <item><description>WEIGHTED: Weighted normalized fusion.
                /// This parameter takes effect only for HYBRID search. Default value: RRF.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>RRF</para>
                /// </summary>
                [NameInMap("rankAlgorithm")]
                [Validation(Required=false)]
                public string RankAlgorithm { get; set; }

                /// <summary>
                /// <para>Specifies whether reranking is enabled by default. This parameter applies to all three search modes. An explicit value in the request overrides this configuration. If neither is configured, the value is false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("rerankEnabled")]
                [Validation(Required=false)]
                public bool? RerankEnabled { get; set; }

                /// <summary>
                /// <para>The reranking model. Valid values: qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. The request configuration takes precedence over this configuration. If neither is configured, qwen3-rerank is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3-rerank</para>
                /// </summary>
                [NameInMap("rerankModel")]
                [Validation(Required=false)]
                public string RerankModel { get; set; }

                /// <summary>
                /// <para>The k parameter for RRF. The value must be greater than 0. Default value: 60.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("rrfK")]
                [Validation(Required=false)]
                public int? RrfK { get; set; }

                /// <summary>
                /// <para>The maximum number of results to return. Valid values: up to 100. The request configuration takes precedence over the knowledge base configuration. If neither is configured, 10 is used. The actual number of results may be less than this value after permission and published version filtering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("topK")]
                [Validation(Required=false)]
                public int? TopK { get; set; }

                /// <summary>
                /// <para>The vector path weight for WEIGHTED fusion. Default value: 0.7. The keyword path weight is 1 minus this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.7</para>
                /// </summary>
                [NameInMap("vectorWeight")]
                [Validation(Required=false)]
                public double? VectorWeight { get; set; }

            }

            /// <summary>
            /// <para>You can use GetKnowledgeBase and ListKnowledgeBases to query the creation progress: Creating indicates that the knowledge base is being created, Active indicates that the creation is successful, and CreateFailed indicates that the creation failed. A deletion acceptance response may return Deleting, DeleteFailed, or Deleted. After a deletion is accepted, GetKnowledgeBase returns a resource not found error, ListKnowledgeBases no longer displays the resource, and the backend continues the cleanup process. For the cause of a creation failure, see lastError.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The read-only tenant ownership. It is resolved by Magic based on the trusted gateway call identity and bound during creation, matching the tenant of the associated workspace. It cannot be specified or modified by the client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("tenantId")]
            [Validation(Required=false)]
            public string TenantId { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 UTC format.</para>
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
        /// <para>The token used to retrieve the next page of results. Pass the nextToken value from the previous response as is to continue pagination. An empty value indicates the end of pagination.</para>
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
