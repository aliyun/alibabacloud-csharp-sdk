// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class SearchKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The search text and the search configuration overrides for the current request. If mode, count, fusion, and reranking parameters are omitted, the knowledge base configuration is used. If the knowledge base is not configured, the system default values specified in each field description are used. If metadataFilter is omitted, no metadata filtering is applied.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public SearchKnowledgeBaseRequestBody Body { get; set; }
        public class SearchKnowledgeBaseRequestBody : TeaModel {
            /// <summary>
            /// <para>The audio query. If this parameter is provided, you must provide both the format and the pure Base64-encoded data. MP3, WAV, and M4A formats are supported. The decoded size cannot exceed 3 MiB, and the maximum duration is 30 seconds.</para>
            /// </summary>
            [NameInMap("audios")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyAudios> Audios { get; set; }
            public class SearchKnowledgeBaseRequestBodyAudios : TeaModel {
                /// <summary>
                /// <para>The pure Base64-encoded audio content. The decoded size cannot exceed 3 MiB, and the maximum duration is 30 seconds. Do not include URL or data URI prefixes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAAAHGZ0eXBpc29t</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>The audio format. MP3, WAV, and M4A are supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mp3</para>
                /// </summary>
                [NameInMap("format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

            /// <summary>
            /// <para>The image query. If this parameter is provided, you must provide both the format and the pure Base64-encoded data. PNG and JPEG formats are supported. The decoded size cannot exceed 5 MiB, and the total number of pixels cannot exceed 20 million.</para>
            /// </summary>
            [NameInMap("images")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyImages> Images { get; set; }
            public class SearchKnowledgeBaseRequestBodyImages : TeaModel {
                /// <summary>
                /// <para>The pure Base64-encoded image content. The decoded size cannot exceed 5 MiB, and the total number of pixels cannot exceed 20 million. Do not include URL or data URI prefixes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iVBORw0KGgo=</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>The image format. PNG and JPEG are supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>png</para>
                /// </summary>
                [NameInMap("format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

            /// <summary>
            /// <para>The media return mode. Default value: REFERENCE. For ready media results, a mediaToken is returned. You can use the mediaToken to call agentcore:GetChunkMediaUrl to obtain the media download URL. In URL mode, the mediaUrl, expiresAt, and contentType are returned directly based on search permissions. The tokens and signed URLs in both modes are valid for 15 minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>REFERENCE</para>
            /// </summary>
            [NameInMap("mediaReturnMode")]
            [Validation(Required=false)]
            public string MediaReturnMode { get; set; }

            /// <summary>
            /// <para>The JSON expression tree used to filter search results based on document metadata. The maximum length is 8,192 characters. Logical nodes include {&quot;AndAll&quot;:[child nodes...]} (all conditions met), {&quot;OrAll&quot;:[child nodes...]} (any condition met), and {&quot;NotAll&quot;:[child nodes...]} (no conditions met). Nesting is supported. Leaf nodes are formatted as {&quot;Key&quot;:field name,&quot;Operator&quot;:operator,&quot;Value&quot;:value}. For In and NotIn operators, use &quot;Values&quot;:[values...]. Valid operators are Equals, NotEquals, In, NotIn, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, StartsWith, and StringContains. Range operators apply only to LONG, DOUBLE, and DATETIME types. String operators apply only to the STRING type. Fields must be declared in the knowledge base metadataSchema. The nesting depth cannot exceed 5, and the total number of leaf conditions cannot exceed 20. DATETIME values accept ISO-8601 format with time zones, yyyy-MM-dd HH:mm:ss, or yyyy-MM-dd. OTS DSL, system fields, and tenant-controlled fields are not accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;AndAll&quot;:[{&quot;Key&quot;:&quot;env&quot;,&quot;Operator&quot;:&quot;In&quot;,&quot;Values&quot;:[&quot;prod&quot;,&quot;staging&quot;]},{&quot;Key&quot;:&quot;score&quot;,&quot;Operator&quot;:&quot;GreaterThan&quot;,&quot;Value&quot;:&quot;0.8&quot;}]}</para>
            /// </summary>
            [NameInMap("metadataFilter")]
            [Validation(Required=false)]
            public string MetadataFilter { get; set; }

            /// <summary>
            /// <para>The retrieval mode. KEYWORD indicates keyword retrieval, VECTOR indicates vector retrieval, and HYBRID indicates hybrid retrieval. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is HYBRID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HYBRID</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The text used for both keyword retrieval and vector retrieval. The maximum length is 4,096 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product documentation</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public string Query { get; set; }

            /// <summary>
            /// <para>The fusion algorithm. RRF indicates reciprocal rank fusion, and WEIGHTED indicates weighted normalization fusion. This parameter takes effect only in HYBRID mode. If WEIGHTED is explicitly passed in a non-HYBRID mode, an InvalidParameter error is returned. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is RRF.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RRF</para>
            /// </summary>
            [NameInMap("rankAlgorithm")]
            [Validation(Required=false)]
            public string RankAlgorithm { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable reranking. This parameter applies to the KEYWORD, VECTOR, and HYBRID modes. An explicit value overrides the knowledge base configuration. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is false.</para>
            /// </summary>
            [NameInMap("rerank")]
            [Validation(Required=false)]
            public bool? Rerank { get; set; }

            /// <summary>
            /// <para>The reranking model. This parameter takes effect in all search modes when reranking is enabled. Valid values: qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, and qwen3-vl-rerank. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is qwen3-rerank. Score distributions of different models cannot be compared horizontally. Use the same model for a specific knowledge base.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3-rerank</para>
            /// </summary>
            [NameInMap("rerankModel")]
            [Validation(Required=false)]
            public string RerankModel { get; set; }

            /// <summary>
            /// <para>The returned chunk types. You can specify a combination of TEXT, IMAGE, AUDIO, or VIDEO. Empty arrays or duplicate values are not allowed. If omitted, all chunk types supported by the knowledge base are searched. For plain text knowledge bases, only TEXT is searched. This parameter can also be omitted when using image, audio, or video queries. Specify TEXT to search only the body text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;IMAGE&quot;]</para>
            /// </summary>
            [NameInMap("resultTypes")]
            [Validation(Required=false)]
            public List<string> ResultTypes { get; set; }

            /// <summary>
            /// <para>The RRF fusion parameter k that overrides the knowledge base configuration for the current request. This parameter takes effect only in HYBRID mode and must be greater than 0. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 60.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("rrfK")]
            [Validation(Required=false)]
            public int? RrfK { get; set; }

            /// <summary>
            /// <para>The document tag filter used to filter chunks. If omitted, no tag filtering is applied. If specified, you can fill in only one of orAll and andAll. Each item supports 1 to 64 tags. Each tag must be 1 to 128 characters in length. Duplicate tags are automatically deduplicated. If metadataFilter is also specified, the document must meet both the tag and metadata filtering conditions.</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public SearchKnowledgeBaseRequestBodyTags Tags { get; set; }
            public class SearchKnowledgeBaseRequestBodyTags : TeaModel {
                /// <summary>
                /// <para>The document must contain all the specified tags.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;设备维护&quot;,&quot;水泵&quot;]</para>
                /// </summary>
                [NameInMap("andAll")]
                [Validation(Required=false)]
                public List<string> AndAll { get; set; }

                /// <summary>
                /// <para>The document matches if it contains any of the specified tags.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;设备维护&quot;,&quot;水泵&quot;]</para>
                /// </summary>
                [NameInMap("orAll")]
                [Validation(Required=false)]
                public List<string> OrAll { get; set; }

            }

            /// <summary>
            /// <para>The expected number of results. Valid values: 1 to 100. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 10. The actual number of results may be smaller after permission and filtering verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("topK")]
            [Validation(Required=false)]
            public int? TopK { get; set; }

            /// <summary>
            /// <para>The vector path weight for WEIGHTED fusion. Valid values: 0 to 1. The keyword path weight is 1 minus this value. If omitted, the knowledge base configuration is used. If the knowledge base is not configured, the default value is 0.7.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("vectorWeight")]
            [Validation(Required=false)]
            public double? VectorWeight { get; set; }

            /// <summary>
            /// <para>The video query. If this parameter is provided, you must provide both the format and the pure Base64-encoded data. MP4, MOV, and WebM formats are supported. The decoded size cannot exceed 5 MiB, and the maximum duration is 60 seconds.</para>
            /// </summary>
            [NameInMap("videos")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseRequestBodyVideos> Videos { get; set; }
            public class SearchKnowledgeBaseRequestBodyVideos : TeaModel {
                /// <summary>
                /// <para>The pure Base64-encoded video content. The decoded size cannot exceed 5 MiB, and the maximum duration is 60 seconds. Do not include URL or data URI prefixes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAAAHGZ0eXBpc29t</para>
                /// </summary>
                [NameInMap("data")]
                [Validation(Required=false)]
                public string Data { get; set; }

                /// <summary>
                /// <para>The video format. MP4, MOV, and WebM are supported.</para>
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
