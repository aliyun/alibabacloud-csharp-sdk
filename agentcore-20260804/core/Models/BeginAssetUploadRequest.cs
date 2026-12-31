// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class BeginAssetUploadRequest : TeaModel {
        /// <summary>
        /// <para>Creates or reuses an asset upload session. The file cannot be empty. In a standard platform library, the maximum size of a document, including embedded images, is 150 MiB. The maximum size of a standalone uploaded image, audio, or video is 1 GiB.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public BeginAssetUploadRequestBody Body { get; set; }
        public class BeginAssetUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>The optional stable asset identifier, restricted to the current tenant, workspace, and knowledge base. If the assetId is not specified but the clientToken is provided, it is stably derived based on the full resource scope and the clientToken. If neither is provided, a new asset is created for each request. When specifying an existing asset and starting a new session, overwrite must be set to true. Source version deduplication also requires a stable assetId and overwrite set to true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The chunking policy snapshot that takes effect only for the current asset content. If omitted, the default configurations of the knowledge base are used. The maxChunkSize is measured in characters, ranging from 1 to 6,000. In the first phase, only AUTO and BY_SEPARATOR are supported. For other limits, see KnowledgeBaseChunkConfigurationInput.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;strategy&quot;:&quot;AUTO&quot;,&quot;maxChunkSize&quot;:1000}</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            public BeginAssetUploadRequestBodyChunkConfiguration ChunkConfiguration { get; set; }
            public class BeginAssetUploadRequestBodyChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>Required for BY_HEADING, with a range of 1 to 6. Headings at or below this level are used as boundaries. Deeper headings are kept in the body text. Overlong sections fall back to paragraphs or sentences. Documents without headings fall back to intelligent chunking. Ignored for other strategies and validated by the backend according to the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>Ranges from 1 to 6,000 characters. It follows the character length metric of EB and is not the token count. If omitted, the server default value is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>Takes effect only for BY_LENGTH. The unit is characters, and the default value is 0. The valid value must be greater than or equal to 0 and less than the valid maxChunkSize. The length after overlapping must not exceed the maximum chunk size. Ignored for other strategies and validated by the backend according to the strategy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>40</para>
                /// </summary>
                [NameInMap("overlapSize")]
                [Validation(Required=false)]
                public int? OverlapSize { get; set; }

                /// <summary>
                /// <para>The text preprocessing rules before chunking.</para>
                /// </summary>
                [NameInMap("preprocessRules")]
                [Validation(Required=false)]
                public BeginAssetUploadRequestBodyChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                public class BeginAssetUploadRequestBodyChunkConfigurationPreprocessRules : TeaModel {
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
                /// <para>Required and non-empty for BY_SEPARATOR. It matches the literal string as a whole without using regular expressions. Ignored for other strategies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>The saved chunking strategy. AUTO indicates automatic chunking, and BY_SEPARATOR indicates chunking by separator. BY_LENGTH and BY_HEADING are returned only for historical configuration compatibility. In the first phase, only AUTO and BY_SEPARATOR are accepted when creating or updating configurations.</para>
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
            /// <para>The optional MIME type of the original file. If omitted, the platform infers it based on the fileName. The valid type is returned through the response contentType and signed headers. The Content-Type must be carried as-is during upload. CompleteAssetUpload then verifies it against the OSS object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>application/pdf</para>
            /// </summary>
            [NameInMap("contentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <summary>
            /// <para>The file name of the original file, with a maximum length of 255 characters. It must not contain OSS paths controlled by the client.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>guide.pdf</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The asset-level metadata key-value pairs. Only fields declared in the metadataSchema are allowed. The value is represented as a string and validated according to the field type. If the value is omitted, null, or an empty string, it is considered not provided and is automatically populated with fixed values or system variables in the schema. Explicit client overrides of fixed value or system variable fields are rejected by the backend.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;key&quot;:&quot;category&quot;,&quot;value&quot;:&quot;manual&quot;}]</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public List<BeginAssetUploadRequestBodyMetadata> Metadata { get; set; }
            public class BeginAssetUploadRequestBodyMetadata : TeaModel {
                /// <summary>
                /// <para>The field name declared in the metadataSchema. It must not be duplicated in the same request. Fixed value and system variable fields are generated by the server and do not accept client overrides.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The string parsed according to the schema type. If omitted or empty during upload, it indicates no value is assigned and is populated by the schema. In UpdateAsset, an omitted, null, or empty string indicates the deletion of the key, and unsubmitted keys remain unchanged. DATETIME accepts ISO 8601 with time zone, yyyy-MM-dd HH:mm:ss, or yyyy-MM-dd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to overwrite an existing asset. Default value: false. A value of true authorizes overwriting the same assetId but does not force re-importing. If the sourceETag deduplication conditions are met, the current session is reused. Otherwise, a new upload session and processing generation are created. The old published results remain available until the new results are successfully processed. The OSS objects of the old session are not overwritten in place.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("overwrite")]
            [Validation(Required=false)]
            public bool? Overwrite { get; set; }

            /// <summary>
            /// <para>The optional opaque version tag of the upstream source, with a maximum length of 1,024 characters. If not null, it must not be an empty string or contain only whitespace, which is validated by the backend. For OSS sources, use the source object ETag. For Lark sources, you can use the millisecond update time string. It is only used for source version equality checks, not compared with the target OSS object ETag, and not used for version sorting. The current session can be reused when a stable assetId is specified, overwrite is set to true, and the source identity, version, import parameters, and valid processing configurations remain unchanged. Providing the clientToken does not affect this rule. If explicitly provided and matching the most recent clientToken, the full canonicalized request must still be identical. Source version deduplication is not enabled when the sourceETag is not provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>source-etag-v1</para>
            /// </summary>
            [NameInMap("sourceETag")]
            [Validation(Required=false)]
            public string SourceETag { get; set; }

            /// <summary>
            /// <para>The optional last modification time of the upstream source system in epoch milliseconds. It is declared by the client and not verified by the system. It is used for the SOURCE_MODIFIED_TIME system variable. If not provided, the variable is empty. It is maintained by the system during event stream import.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1788000000000</para>
            /// </summary>
            [NameInMap("sourceModifiedTime")]
            [Validation(Required=false)]
            public long? SourceModifiedTime { get; set; }

            /// <summary>
            /// <para>The optional upstream source of the original file, with a maximum length of 1,024 characters. It is declared by the client and not verified by the system. It is used for the SOURCE_URI system variable. If not provided, the variable is empty. It is maintained by the system during event stream import.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://my-bucket/docs/guide.pdf</para>
            /// </summary>
            [NameInMap("sourceUri")]
            [Validation(Required=false)]
            public string SourceUri { get; set; }

        }

        /// <summary>
        /// <para>Optional. If provided, it must be a non-blank string with a maximum length of 128 characters. It is idempotent only for the token saved by the most recent Begin operation for this asset. Subsequent Begin operations, including requests that omit the clientToken, replace the most recent request token. When a match occurs, the same canonicalized request must be used, including the sourceETag. Otherwise, an idempotency conflict is returned. If not provided, it is processed as a new upload intent, and idempotency across request retries is not guaranteed. If the assetId is also not specified, a new asset is created for each request. This is independent of source version deduplication. When an old token replaced by a subsequent Begin operation arrives again, it is processed as a new intent. To overwrite an existing asset, overwrite must be set to true. The current session can be reused according to the sourceETag rules when a stable assetId is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asset-upload-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
