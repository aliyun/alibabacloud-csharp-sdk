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
        /// <para>The published results that the caller has permission to access.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public SearchKnowledgeBaseResponseBodyData Data { get; set; }
        public class SearchKnowledgeBaseResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The final authorized and published candidates. The number of candidates may be less than topK. If a backend failure occurs, an error is returned instead of a fake success with empty results.</para>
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
                /// <para>The logical sequence number starting from 1 within the published asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("chunkSeq")]
                [Validation(Required=false)]
                public int? ChunkSeq { get; set; }

                /// <summary>
                /// <para>The opaque token passed back as-is during updates. It is verified against the current published results at the beginning of the request, and an error is reported if it has expired. After a simple start/stop operation, it does not follow newly published concurrent results, and must not be parsed or generated manually.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ct-0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("chunkToken")]
                [Validation(Required=false)]
                public string ChunkToken { get; set; }

                /// <summary>
                /// <para>The type of the chunk. TEXT indicates body text, IMAGE indicates a standalone image or an image in a document, and AUDIO and VIDEO indicate audio and video segments. If omitted, it is processed as TEXT.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IMAGE</para>
                /// </summary>
                [NameInMap("chunkType")]
                [Validation(Required=false)]
                public string ChunkType { get; set; }

                /// <summary>
                /// <para>The chunk content that has passed the permission, enablement status, and published version verification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Welcome to the product</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The source of the text. OCR indicates recognized text, CAPTION indicates image captions, OCR_AND_CAPTION indicates a combination of both, ASR indicates transcription, SUBTITLE indicates subtitles, MIXED indicates multiple sources, and NONE indicates no text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OCR</para>
                /// </summary>
                [NameInMap("contentSource")]
                [Validation(Required=false)]
                public string ContentSource { get; set; }

                /// <summary>
                /// <para>The MIME type of the media file corresponding to the signed URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para>video/mp4</para>
                /// </summary>
                [NameInMap("contentType")]
                [Validation(Required=false)]
                public string ContentType { get; set; }

                /// <summary>
                /// <para>The UTC time when the signed media URL expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-17T10:00:45Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The file name consistent with the published original file, which is not affected by changes to the asset display name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>guide.pdf</para>
                /// </summary>
                [NameInMap("fileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The location of the chunk, such as the document page number, paragraph, full image, or the start and end time of an audio or video segment.</para>
                /// </summary>
                [NameInMap("location")]
                [Validation(Required=false)]
                public SearchKnowledgeBaseResponseBodyDataChunksLocation Location { get; set; }
                public class SearchKnowledgeBaseResponseBodyDataChunksLocation : TeaModel {
                    /// <summary>
                    /// <para>The left, top, right, and bottom boundaries relative to the upper-left corner of the page. This field is omitted if the image cannot be located.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[50,80,850,620]</para>
                    /// </summary>
                    [NameInMap("boxPx")]
                    [Validation(Required=false)]
                    public List<int?> BoxPx { get; set; }

                    /// <summary>
                    /// <para>The start time of the segment in milliseconds relative to the beginning of the original media.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>768000</para>
                    /// </summary>
                    [NameInMap("endMs")]
                    [Validation(Required=false)]
                    public long? EndMs { get; set; }

                    /// <summary>
                    /// <para>The sequence number of the image at the corresponding location, starting from 1.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("figure")]
                    [Validation(Required=false)]
                    public int? Figure { get; set; }

                    /// <summary>
                    /// <para>The type of location. page indicates a page, slide indicates a slide, paragraph indicates a paragraph, image indicates a full image, and time indicates a time interval.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>page</para>
                    /// </summary>
                    [NameInMap("kind")]
                    [Validation(Required=false)]
                    public string Kind { get; set; }

                    /// <summary>
                    /// <para>The timestamp in milliseconds of the video frame matched by visual retrieval.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>754000</para>
                    /// </summary>
                    [NameInMap("matchedFrameMs")]
                    [Validation(Required=false)]
                    public long? MatchedFrameMs { get; set; }

                    /// <summary>
                    /// <para>The page number starting from 1. This field is returned only when kind is page.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("page")]
                    [Validation(Required=false)]
                    public int? Page { get; set; }

                    /// <summary>
                    /// <para>The width and height of the page in pixels. This field is omitted if the page cannot be located.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[1200,1600]</para>
                    /// </summary>
                    [NameInMap("pageSizePx")]
                    [Validation(Required=false)]
                    public List<int?> PageSizePx { get; set; }

                    /// <summary>
                    /// <para>The paragraph number starting from 1. This field is returned only when kind is paragraph.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("paragraph")]
                    [Validation(Required=false)]
                    public int? Paragraph { get; set; }

                    /// <summary>
                    /// <para>The slide number starting from 1. This field is returned only when kind is slide.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("slide")]
                    [Validation(Required=false)]
                    public int? Slide { get; set; }

                    /// <summary>
                    /// <para>The start time of the segment in milliseconds relative to the beginning of the original media.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>750000</para>
                    /// </summary>
                    [NameInMap("startMs")]
                    [Validation(Required=false)]
                    public long? StartMs { get; set; }

                }

                /// <summary>
                /// <para>The token is valid for 15 minutes. Users with the agentcore:GetChunkMediaUrl permission for the target knowledge base can pass this token as-is to GetChunkMediaUrl to obtain the signed media URL for the chunk. Query again after the token expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mt-example</para>
                /// </summary>
                [NameInMap("mediaToken")]
                [Validation(Required=false)]
                public string MediaToken { get; set; }

                /// <summary>
                /// <para>The signed media URL returned directly in URL mode. It is valid for 15 minutes, subject to expiresAt. Do not persist or log this URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/media/clip.mp4">https://example.com/media/clip.mp4</a></para>
                /// </summary>
                [NameInMap("mediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

                /// <summary>
                /// <para>The ranking score interpreted by scoreType. Normalization is not guaranteed, and scores cannot be directly compared across different modes or queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0325</para>
                /// </summary>
                [NameInMap("score")]
                [Validation(Required=false)]
                public double? Score { get; set; }

                /// <summary>
                /// <para>The detailed normalized scores for the vector, keyword, fusion, and reranking stages. Stages that are not involved are not returned.</para>
                /// </summary>
                [NameInMap("scores")]
                [Validation(Required=false)]
                public SearchKnowledgeBaseResponseBodyDataChunksScores Scores { get; set; }
                public class SearchKnowledgeBaseResponseBodyDataChunksScores : TeaModel {
                    /// <summary>
                    /// <para>The normalized score of the fusion stage. This score is not returned if the stage is not used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.85</para>
                    /// </summary>
                    [NameInMap("fusion")]
                    [Validation(Required=false)]
                    public double? Fusion { get; set; }

                    /// <summary>
                    /// <para>The normalized score of the keyword channel. This score is not returned if the channel is not used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.8</para>
                    /// </summary>
                    [NameInMap("keyword")]
                    [Validation(Required=false)]
                    public double? Keyword { get; set; }

                    /// <summary>
                    /// <para>The normalized score of the reranking stage. This score is not returned if the stage is not used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.92</para>
                    /// </summary>
                    [NameInMap("rerank")]
                    [Validation(Required=false)]
                    public double? Rerank { get; set; }

                    /// <summary>
                    /// <para>The normalized score for the vector channel. This field is not returned if the vector channel is not involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.9</para>
                    /// </summary>
                    [NameInMap("vector")]
                    [Validation(Required=false)]
                    public double? Vector { get; set; }

                    /// <summary>
                    /// <para>The normalized score of the visual vector channel for the image-text model. This score is returned only when a visual vector match occurs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.85</para>
                    /// </summary>
                    [NameInMap("visual")]
                    [Validation(Required=false)]
                    public double? Visual { get; set; }

                }

                /// <summary>
                /// <para>The source location, such as p.3 for a PDF page, s.2 for a PPT slide, or a worksheet name. This field is not returned if the location cannot be mapped.</para>
                /// 
                /// <b>Example:</b>
                /// <para>p.3</para>
                /// </summary>
                [NameInMap("sourceLocation")]
                [Validation(Required=false)]
                public string SourceLocation { get; set; }

                /// <summary>
                /// <para>The title hierarchy to which the matched chunk belongs. This field is not returned if the hierarchy cannot be located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Product Guide &gt; Configuration</para>
                /// </summary>
                [NameInMap("titlePath")]
                [Validation(Required=false)]
                public string TitlePath { get; set; }

            }

            /// <summary>
            /// <para>The actual final ranking stage, such as keyword, vector, rrf, weighted, or rerank. This does not replace the detailed scores.</para>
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

    }

}
