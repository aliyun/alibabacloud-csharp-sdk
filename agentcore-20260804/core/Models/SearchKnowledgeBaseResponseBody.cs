// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class SearchKnowledgeBaseResponseBody : TeaModel {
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
        /// <para>Contains only published results that the caller is authorized to access.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public SearchKnowledgeBaseResponseBodyData Data { get; set; }
        public class SearchKnowledgeBaseResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The final authorized and published candidates, which may be fewer than topK. Backend failures return an error rather than faking success with empty results.</para>
            /// </summary>
            [NameInMap("chunks")]
            [Validation(Required=false)]
            public List<SearchKnowledgeBaseResponseBodyDataChunks> Chunks { get; set; }
            public class SearchKnowledgeBaseResponseBodyDataChunks : TeaModel {
                /// <summary>
                /// <para>The asset to which the matched chunk belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asset-001</para>
                /// </summary>
                [NameInMap("assetId")]
                [Validation(Required=false)]
                public string AssetId { get; set; }

                /// <summary>
                /// <para>The display name of the matched asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>guide.pdf</para>
                /// </summary>
                [NameInMap("assetName")]
                [Validation(Required=false)]
                public string AssetName { get; set; }

                /// <summary>
                /// <para>The 1-based logical sequence number within the published asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("chunkSeq")]
                [Validation(Required=false)]
                public int? ChunkSeq { get; set; }

                /// <summary>
                /// <para>An opaque token to be passed back as-is during updates. It is validated against the current published results at the beginning of the request, and an error is returned if it has expired. It does not track concurrently published new results after pure start-stop operations, and must not be parsed or generated manually.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ct-0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("chunkToken")]
                [Validation(Required=false)]
                public string ChunkToken { get; set; }

                /// <summary>
                /// <para>TEXT 表示正文，IMAGE 表示独立图片或文档中的图片，AUDIO 和 VIDEO 表示音视频片段。省略时按 TEXT 处理。</para>
                /// 
                /// <b>Example:</b>
                /// <para>IMAGE</para>
                /// </summary>
                [NameInMap("chunkType")]
                [Validation(Required=false)]
                public string ChunkType { get; set; }

                /// <summary>
                /// <para>The chunk content that has passed permission, enablement status, and published version validations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Welcome to the product</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>OCR 为识别文字，CAPTION 为图注，OCR_AND_CAPTION 为两者合并，ASR 为转写，SUBTITLE 为字幕，MIXED 为多来源，NONE 为无文字。</para>
                /// 
                /// <b>Example:</b>
                /// <para>OCR</para>
                /// </summary>
                [NameInMap("contentSource")]
                [Validation(Required=false)]
                public string ContentSource { get; set; }

                /// <summary>
                /// <para>签名地址对应媒体文件的 MIME 类型。</para>
                /// 
                /// <b>Example:</b>
                /// <para>video/mp4</para>
                /// </summary>
                [NameInMap("contentType")]
                [Validation(Required=false)]
                public string ContentType { get; set; }

                /// <summary>
                /// <para>媒体签名地址过期的 UTC 时间。</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-17T10:00:45Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The file name that matches the published original file. It is not affected by changes to the asset display name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>guide.pdf</para>
                /// </summary>
                [NameInMap("fileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>文档页码、段落、整图或音视频起止时间。</para>
                /// </summary>
                [NameInMap("location")]
                [Validation(Required=false)]
                public SearchKnowledgeBaseResponseBodyDataChunksLocation Location { get; set; }
                public class SearchKnowledgeBaseResponseBodyDataChunksLocation : TeaModel {
                    /// <summary>
                    /// <para>相对于页面左上角，依次为左、上、右、下边界，无法定位时省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[50,80,850,620]</para>
                    /// </summary>
                    [NameInMap("boxPx")]
                    [Validation(Required=false)]
                    public List<int?> BoxPx { get; set; }

                    /// <summary>
                    /// <para>相对原始媒体起点的毫秒数。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>768000</para>
                    /// </summary>
                    [NameInMap("endMs")]
                    [Validation(Required=false)]
                    public long? EndMs { get; set; }

                    /// <summary>
                    /// <para>图片在对应位置的序号，从 1 开始。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("figure")]
                    [Validation(Required=false)]
                    public int? Figure { get; set; }

                    /// <summary>
                    /// <para>page 表示页，slide 表示幻灯片，paragraph 表示段落，image 表示整图，time 表示时间区间。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>page</para>
                    /// </summary>
                    [NameInMap("kind")]
                    [Validation(Required=false)]
                    public string Kind { get; set; }

                    /// <summary>
                    /// <para>视觉检索命中视频画面的毫秒位置。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>754000</para>
                    /// </summary>
                    [NameInMap("matchedFrameMs")]
                    [Validation(Required=false)]
                    public long? MatchedFrameMs { get; set; }

                    /// <summary>
                    /// <para>从 1 开始，仅在 kind 为 page 时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("page")]
                    [Validation(Required=false)]
                    public int? Page { get; set; }

                    /// <summary>
                    /// <para>依次为宽和高，无法定位页面时省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[1200,1600]</para>
                    /// </summary>
                    [NameInMap("pageSizePx")]
                    [Validation(Required=false)]
                    public List<int?> PageSizePx { get; set; }

                    /// <summary>
                    /// <para>从 1 开始，仅在 kind 为 paragraph 时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("paragraph")]
                    [Validation(Required=false)]
                    public int? Paragraph { get; set; }

                    /// <summary>
                    /// <para>从 1 开始，仅在 kind 为 slide 时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("slide")]
                    [Validation(Required=false)]
                    public int? Slide { get; set; }

                    /// <summary>
                    /// <para>相对原始媒体起点的毫秒数。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>750000</para>
                    /// </summary>
                    [NameInMap("startMs")]
                    [Validation(Required=false)]
                    public long? StartMs { get; set; }

                }

                /// <summary>
                /// <para>有效期 15 分钟。拥有目标知识库 agentcore:GetChunkMediaUrl 权限的用户可将此令牌原样传给 GetChunkMediaUrl，获取该切片的媒体签名地址。过期后请重新查询。</para>
                /// 
                /// <b>Example:</b>
                /// <para>mt-example</para>
                /// </summary>
                [NameInMap("mediaToken")]
                [Validation(Required=false)]
                public string MediaToken { get; set; }

                /// <summary>
                /// <para>URL 模式直返的媒体签名地址，有效期 15 分钟，以 expiresAt 为准。请勿持久保存或写入日志。</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/media/clip.mp4">https://example.com/media/clip.mp4</a></para>
                /// </summary>
                [NameInMap("mediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

                /// <summary>
                /// <para>The ranking score interpreted by scoreType. It is not guaranteed to be normalized and cannot be directly compared across different modes or queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0325</para>
                /// </summary>
                [NameInMap("score")]
                [Validation(Required=false)]
                public double? Score { get; set; }

                /// <summary>
                /// <para>Retains the detailed normalized scores for the vector, keyword, fusion, and reranking stages. Stages not involved are not returned.</para>
                /// </summary>
                [NameInMap("scores")]
                [Validation(Required=false)]
                public SearchKnowledgeBaseResponseBodyDataChunksScores Scores { get; set; }
                public class SearchKnowledgeBaseResponseBodyDataChunksScores : TeaModel {
                    /// <summary>
                    /// <para>The normalized score for the fusion stage. It is not returned if this stage is not involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.85</para>
                    /// </summary>
                    [NameInMap("fusion")]
                    [Validation(Required=false)]
                    public double? Fusion { get; set; }

                    /// <summary>
                    /// <para>The normalized score for the keyword channel. It is not returned if this stage is not involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.8</para>
                    /// </summary>
                    [NameInMap("keyword")]
                    [Validation(Required=false)]
                    public double? Keyword { get; set; }

                    /// <summary>
                    /// <para>The normalized score for the reranking stage. It is not returned if this stage is not involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.92</para>
                    /// </summary>
                    [NameInMap("rerank")]
                    [Validation(Required=false)]
                    public double? Rerank { get; set; }

                    /// <summary>
                    /// <para>The normalized score for the vector channel. It is not returned if this stage is not involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.9</para>
                    /// </summary>
                    [NameInMap("vector")]
                    [Validation(Required=false)]
                    public double? Vector { get; set; }

                    /// <summary>
                    /// <para>图文模型的视觉向量通道归一化分数，仅视觉向量命中时返回。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.85</para>
                    /// </summary>
                    [NameInMap("visual")]
                    [Validation(Required=false)]
                    public double? Visual { get; set; }

                }

                /// <summary>
                /// <para>The source location, such as p.3 for PDF pages, s.2 for PPT slides, or a worksheet name. It is not returned if it cannot be mapped.</para>
                /// 
                /// <b>Example:</b>
                /// <para>p.3</para>
                /// </summary>
                [NameInMap("sourceLocation")]
                [Validation(Required=false)]
                public string SourceLocation { get; set; }

                /// <summary>
                /// <para>The title hierarchy to which the matched chunk belongs. It is not returned if it cannot be located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Product Guide &gt; Configuration</para>
                /// </summary>
                [NameInMap("titlePath")]
                [Validation(Required=false)]
                public string TitlePath { get; set; }

            }

            /// <summary>
            /// <para>Specifies the actual final ranking stage: keyword, vector, rrf, weighted, or rerank. This does not replace the detailed scores.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rrf</para>
            /// </summary>
            [NameInMap("scoreType")]
            [Validation(Required=false)]
            public string ScoreType { get; set; }

            /// <summary>
            /// <para>The server-side processing duration for this knowledge base retrieval, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("timeSpent")]
            [Validation(Required=false)]
            public long? TimeSpent { get; set; }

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
