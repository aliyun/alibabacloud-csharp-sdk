// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class BeginAssetUploadRequest : TeaModel {
        /// <summary>
        /// <para>新建资产或为已有资产申请上传地址。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public BeginAssetUploadRequestBody Body { get; set; }
        public class BeginAssetUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>资产标识。省略时自动生成。如果同时省略 clientToken，每次请求都将创建新资产。覆盖上传时请指定已有资产的 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>智能模式下请省略。自定义模式可设置本次上传的文档分块策略。支持 AUTO 和 BY_SEPARATOR。maxChunkSize 为 1 至 6000 个字符。省略时使用知识库默认配置。</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;strategy&quot;:&quot;AUTO&quot;,&quot;maxChunkSize&quot;:1000}</para>
            /// </summary>
            [NameInMap("chunkConfiguration")]
            [Validation(Required=false)]
            public BeginAssetUploadRequestBodyChunkConfiguration ChunkConfiguration { get; set; }
            public class BeginAssetUploadRequestBodyChunkConfiguration : TeaModel {
                /// <summary>
                /// <para>仅 BY_HEADING 生效。标题层级为 1 至 6，层级数字小于或等于该值的标题作为分块边界。</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("headingLevel")]
                [Validation(Required=false)]
                public int? HeadingLevel { get; set; }

                /// <summary>
                /// <para>分块的最大字符数，取值为 1 至 6000。</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("maxChunkSize")]
                [Validation(Required=false)]
                public int? MaxChunkSize { get; set; }

                /// <summary>
                /// <para>仅 BY_LENGTH 生效。相邻分块的重叠字符数，取值大于等于 0 且小于 maxChunkSize，默认为 0。</para>
                /// 
                /// <b>Example:</b>
                /// <para>40</para>
                /// </summary>
                [NameInMap("overlapSize")]
                [Validation(Required=false)]
                public int? OverlapSize { get; set; }

                /// <summary>
                /// <para>切分前的文本预处理规则。</para>
                /// </summary>
                [NameInMap("preprocessRules")]
                [Validation(Required=false)]
                public BeginAssetUploadRequestBodyChunkConfigurationPreprocessRules PreprocessRules { get; set; }
                public class BeginAssetUploadRequestBodyChunkConfigurationPreprocessRules : TeaModel {
                    /// <summary>
                    /// <para>是否在解析时删除 URL 和邮箱地址。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("removeUrlsAndEmails")]
                    [Validation(Required=false)]
                    public bool? RemoveUrlsAndEmails { get; set; }

                    /// <summary>
                    /// <para>是否将连续空格、换行、制表符替换为单个空格。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("replaceConsecutiveWhitespace")]
                    [Validation(Required=false)]
                    public bool? ReplaceConsecutiveWhitespace { get; set; }

                }

                /// <summary>
                /// <para>BY_SEPARATOR 下必填且非空，按字面字符串整体匹配，不使用正则；其他策略忽略。</para>
                /// 
                /// <b>Example:</b>
                /// <para>\n\n</para>
                /// </summary>
                [NameInMap("separator")]
                [Validation(Required=false)]
                public string Separator { get; set; }

                /// <summary>
                /// <para>分块策略。AUTO 表示自动分块，BY_SEPARATOR 表示按分隔符分块。</para>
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
            /// <para>原件 MIME 类型，省略时根据 fileName 推断。PUT 请求须原样携带响应 headers 中的 Content-Type。</para>
            /// 
            /// <b>Example:</b>
            /// <para>application/pdf</para>
            /// </summary>
            [NameInMap("contentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <summary>
            /// <para>原件文件名，最长 255 个字符，不得携带路径。新增和覆盖时，文件类型必须在知识库允许的上传范围内。多模态库的允许类型可通过 GetKnowledgeBase 返回的 multimodal.assetTypes 查看。图片支持 png、jpg、jpeg，音频支持 mp3、wav、m4a，视频支持 mp4、mov、webm。文档内嵌图片不受独立图片上传限制。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>guide.pdf</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>资产级元数据键值对，仅允许 metadataSchema 声明的字段，value 使用字符串表示并按字段类型校验。value 省略、为 null 或空字符串时视为未提供，按 schema 中的固定值或系统变量自动填充；客户端显式覆盖固定值或系统变量字段时由后端拒绝。</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;key&quot;:&quot;category&quot;,&quot;value&quot;:&quot;manual&quot;}]</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public List<BeginAssetUploadRequestBodyMetadata> Metadata { get; set; }
            public class BeginAssetUploadRequestBodyMetadata : TeaModel {
                /// <summary>
                /// <para>metadataSchema 中声明的字段名；同一请求中不得重复。固定值及系统变量字段由服务端生成，不接受客户覆盖。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>department</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>按 schema 类型解析的字符串。上传时省略或空值表示未赋值，由 schema 填充；UpdateAsset 中省略、null 或空串表示删除该 key，未提交的 key 保持不变。DATETIME 接受 ISO 8601 含时区、yyyy-MM-dd HH:mm:ss 或 yyyy-MM-dd。</para>
                /// 
                /// <b>Example:</b>
                /// <para>engineering</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>是否允许覆盖同一 assetId 的资产，默认为 false。设置为 true 时，若满足 sourceETag 的复用条件，则复用上传会话。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("overwrite")]
            [Validation(Required=false)]
            public bool? Overwrite { get; set; }

            /// <summary>
            /// <para>来源文件的版本标识，如源对象的 ETag，最长 1024 个字符，不能为空或仅包含空白。指定 assetId 和 overwrite=true 时，如果来源、版本、导入参数及处理配置均未改变，可复用当前有效会话。省略该字段则不按来源版本去重。</para>
            /// 
            /// <b>Example:</b>
            /// <para>source-etag-v1</para>
            /// </summary>
            [NameInMap("sourceETag")]
            [Validation(Required=false)]
            public string SourceETag { get; set; }

            /// <summary>
            /// <para>可选的上游源系统最后修改时间，epoch 毫秒，由客户声明、系统不核实；用于 SOURCE_MODIFIED_TIME 系统变量，不传时该变量为空，事件流导入时由系统维护。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1788000000000</para>
            /// </summary>
            [NameInMap("sourceModifiedTime")]
            [Validation(Required=false)]
            public long? SourceModifiedTime { get; set; }

            /// <summary>
            /// <para>可选的上游原件出处，最长 1024 个字符，由客户声明、系统不核实；用于 SOURCE_URI 系统变量，不传时该变量为空，事件流导入时由系统维护。</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://my-bucket/docs/guide.pdf</para>
            /// </summary>
            [NameInMap("sourceUri")]
            [Validation(Required=false)]
            public string SourceUri { get; set; }

            /// <summary>
            /// <para>当前资产的标签，最多 64 个，每个为 1 至 128 个字符。重复标签会去重。覆盖上传时省略则保留已发布的标签。</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;设备维护&quot;]</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

        }

        /// <summary>
        /// <para>可选的幂等标识，最长 128 个字符，不能仅包含空白。仅对该资产最近一次上传请求有效。以相同标识重试时，请保持所有参数一致，否则返回 409。再次发起上传会替换前一次标识。</para>
        /// 
        /// <b>Example:</b>
        /// <para>asset-upload-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
