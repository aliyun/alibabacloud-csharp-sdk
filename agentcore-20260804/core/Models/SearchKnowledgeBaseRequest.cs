// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class SearchKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The search text and the search configuration overrides for the current request. If the mode, count, fusion, and reranking parameters are omitted, the knowledge base configuration is used. If the knowledge base is not configured, the system default values specified in each field description are used. If metadataFilter is omitted, no metadata filtering is applied.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public SearchKnowledgeBaseRequestBody Body { get; set; }
        public class SearchKnowledgeBaseRequestBody : TeaModel {
            /// <summary>
            /// <para>提供此项时，须同时提供 format 和纯 Base64 编码的 data。支持 mp3、wav、m4a，解码后不超过 3 MiB，最长 30 秒。</para>
            /// </summary>
            [NameInMap("audios")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyAudios> Audios { get; set; }
            public class SearchKnowledgeBaseRequestBodyAudios : TeaModel {
                /// <summary>
                /// <para>纯 Base64 编码，解码后不超过 3 MiB。最长 30 秒。禁止传入 URL 或 data URI 前缀。</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAAAHGZ0eXBpc29t</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>支持 mp3、wav、m4a。</para>
                /// 
                /// <b>Example:</b>
                /// <para>mp3</para>
                /// </summary>
                [NameInMap("format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

            /// <summary>
            /// <para>提供此项时，须同时提供 format 和纯 Base64 编码的 data。支持 png 和 jpeg，解码后不超过 5 MiB，像素总数不超过 2000 万。</para>
            /// </summary>
            [NameInMap("images")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyImages> Images { get; set; }
            public class SearchKnowledgeBaseRequestBodyImages : TeaModel {
                /// <summary>
                /// <para>纯 Base64 编码，解码后不超过 5 MiB，像素总数不超过 2000 万。禁止传入 URL 或 data URI 前缀。</para>
                /// 
                /// <b>Example:</b>
                /// <para>iVBORw0KGgo=</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>支持 png 和 jpeg。</para>
                /// 
                /// <b>Example:</b>
                /// <para>png</para>
                /// </summary>
                [NameInMap("format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

            /// <summary>
            /// <para>默认 REFERENCE。已就绪的媒体结果返回 mediaToken，使用 mediaToken 通过 agentcore:GetChunkMediaUrl 换取媒体下载地址。URL 模式凭检索权限直接返回 mediaUrl、expiresAt 和 contentType。两种模式的令牌和签名地址有效期均为 15 分钟。</para>
            /// 
            /// <b>Example:</b>
            /// <para>REFERENCE</para>
            /// </summary>
            [NameInMap("mediaReturnMode")]
            [Validation(Required=false)]
            public string MediaReturnMode { get; set; }

            /// <summary>
            /// <para>The JSON expression tree used to filter search results by document metadata. The maximum length is 8,192 characters. Logical nodes include {&quot;AndAll&quot;:[child nodes...]} (all conditions met), {&quot;OrAll&quot;:[child nodes...]} (any condition met), and {&quot;NotAll&quot;:[child nodes...]} (no conditions met). Nesting is supported. Leaf nodes are formatted as {&quot;Key&quot;:field name,&quot;Operator&quot;:operator,&quot;Value&quot;:value}. For In and NotIn operators, use &quot;Values&quot;:[values...]. Valid operators include Equals, NotEquals, In, NotIn, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, StartsWith, and StringContains. Range operators apply only to LONG, DOUBLE, and DATETIME types. String operators apply only to the STRING type. Fields must be declared in the metadataSchema of the knowledge base. The nesting depth cannot exceed 5, and the total number of leaf conditions cannot exceed 20. DATETIME values accept ISO-8601 format with time zones, yyyy-MM-dd HH:mm:ss, or yyyy-MM-dd. OTS DSL, system fields, and tenant control fields are not accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;AndAll&quot;:[{&quot;Key&quot;:&quot;env&quot;,&quot;Operator&quot;:&quot;In&quot;,&quot;Values&quot;:[&quot;prod&quot;,&quot;staging&quot;]},{&quot;Key&quot;:&quot;score&quot;,&quot;Operator&quot;:&quot;GreaterThan&quot;,&quot;Value&quot;:&quot;0.8&quot;}]}</para>
            /// </summary>
            [NameInMap("metadataFilter")]
            [Validation(Required=false)]
            public string MetadataFilter { get; set; }

            /// <summary>
            /// <para>The retrieve mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>KEYWORD: Keyword retrieve.</description></item>
            /// <item><description>VECTOR: Vector retrieve.</description></item>
            /// <item><description>HYBRID: Hybrid retrieve.
            /// If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is HYBRID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HYBRID</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The text used for both keyword retrieve and vector retrieve. The maximum length is 4,096 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product documentation</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public string Query { get; set; }

            /// <summary>
            /// <para>The fusion algorithm. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RRF: Reciprocal rank fusion.</description></item>
            /// <item><description>WEIGHTED: Weighted normalization fusion.
            /// This parameter takes effect only in HYBRID mode. If WEIGHTED is explicitly passed in a non-HYBRID mode, an InvalidParameter error is returned. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is RRF.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RRF</para>
            /// </summary>
            [NameInMap("rankAlgorithm")]
            [Validation(Required=false)]
            public string RankAlgorithm { get; set; }

            /// <summary>
            /// <para>Specifies whether to rerank the results. This parameter applies to the KEYWORD, VECTOR, and HYBRID modes. An explicit value overrides the knowledge base configuration. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is false.</para>
            /// </summary>
            [NameInMap("rerank")]
            [Validation(Required=false)]
            public bool? Rerank { get; set; }

            /// <summary>
            /// <para>The reranking model. This parameter takes effect in all search modes when reranking is enabled. Valid values: qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is qwen3-rerank. Score distributions across different models are not comparable. Use a fixed model for each knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3-rerank</para>
            /// </summary>
            [NameInMap("rerankModel")]
            [Validation(Required=false)]
            public string RerankModel { get; set; }

            /// <summary>
            /// <para>可组合指定 TEXT、IMAGE、AUDIO 或 VIDEO，不允许空数组或重复值。省略时检索知识库支持的全部切片类型，纯文本库仅检索 TEXT。使用图片、音频或视频查询时也可省略。仅检索正文时请指定 TEXT。</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;IMAGE&quot;]</para>
            /// </summary>
            [NameInMap("resultTypes")]
            [Validation(Required=false)]
            public List<string> ResultTypes { get; set; }

            /// <summary>
            /// <para>The RRF fusion parameter k that overrides the knowledge base configuration for the current request. This parameter takes effect only in HYBRID mode and must be greater than 0. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 60.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("rrfK")]
            [Validation(Required=false)]
            public int? RrfK { get; set; }

            /// <summary>
            /// <para>按文档标签筛选切片。省略时不按标签过滤。指定时只能填写 orAll 和 andAll 中的一项。每项支持 1 至 64 个标签，每个标签为 1 至 128 个字符，重复标签会去重。同时指定 metadataFilter 时，文档必须同时满足标签和元数据过滤条件。</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public SearchKnowledgeBaseRequestBodyTags Tags { get; set; }
            public class SearchKnowledgeBaseRequestBodyTags : TeaModel {
                /// <summary>
                /// <para>文档必须同时包含全部指定标签。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;设备维护&quot;,&quot;水泵&quot;]</para>
                /// </summary>
                [NameInMap("andAll")]
                [Validation(Required=false)]
                public List<string> AndAll { get; set; }

                /// <summary>
                /// <para>文档包含任一指定标签即可。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;设备维护&quot;,&quot;水泵&quot;]</para>
                /// </summary>
                [NameInMap("orAll")]
                [Validation(Required=false)]
                public List<string> OrAll { get; set; }

            }

            /// <summary>
            /// <para>The expected number of results. Valid values: 1 to 100. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 10. The actual number of results may be smaller after permission and filtering verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("topK")]
            [Validation(Required=false)]
            public int? TopK { get; set; }

            /// <summary>
            /// <para>The vector path weight for WEIGHTED fusion. Valid values: 0 to 1. The keyword path weight is 1 minus this value. If this parameter is omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 0.7.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("vectorWeight")]
            [Validation(Required=false)]
            public double? VectorWeight { get; set; }

            /// <summary>
            /// <para>提供此项时，须同时提供 format 和纯 Base64 编码的 data。支持 mp4、mov、webm，解码后不超过 5 MiB，最长 60 秒。</para>
            /// </summary>
            [NameInMap("videos")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyVideos> Videos { get; set; }
            public class SearchKnowledgeBaseRequestBodyVideos : TeaModel {
                /// <summary>
                /// <para>纯 Base64 编码，解码后不超过 5 MiB，最长 60 秒。禁止传入 URL 或 data URI 前缀。</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAAAHGZ0eXBpc29t</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>支持 mp4、mov、webm。</para>
                /// 
                /// <b>Example:</b>
                /// <para>mp4</para>
                /// </summary>
                [NameInMap("format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

        }

    }

}
