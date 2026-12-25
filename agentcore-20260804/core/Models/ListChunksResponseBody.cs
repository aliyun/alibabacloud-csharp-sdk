// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListChunksResponseBody : TeaModel {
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
        /// <para>The currently published chunks. Chunks are sorted by chunkSeq within a single asset, and by assetId and chunkSeq across multiple assets.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListChunksResponseBodyItems> Items { get; set; }
        public class ListChunksResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The asset to which the chunk belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The logical sequence number starting from 1 within the published asset. Re-chunking may change the sequence number. You must pass back the chunkToken of this item when editing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("chunkSeq")]
            [Validation(Required=false)]
            public int? ChunkSeq { get; set; }

            /// <summary>
            /// <para>The number of UTF-16 code units in the chunk content, following the ChunkSize metric of EB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>512</para>
            /// </summary>
            [NameInMap("chunkSize")]
            [Validation(Required=false)]
            public int? ChunkSize { get; set; }

            /// <summary>
            /// <para>The opaque token that must be passed back exactly as received during updates. The token is validated against the current published results at the beginning of the request. An error is returned if the token has expired. The token does not track new concurrently published results after a simple start or stop operation. Do not parse or generate this token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ct-0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("chunkToken")]
            [Validation(Required=false)]
            public string ChunkToken { get; set; }

            /// <summary>
            /// <para>TEXT indicates body text, IMAGE indicates a standalone image or an image in a document, and AUDIO and VIDEO indicate audio and video clips.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IMAGE</para>
            /// </summary>
            [NameInMap("chunkType")]
            [Validation(Required=false)]
            public string ChunkType { get; set; }

            /// <summary>
            /// <para>The content of the currently published chunk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Welcome to the product</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>OCR indicates recognized text, CAPTION indicates an image caption, OCR_AND_CAPTION indicates a combination of both, ASR indicates transcription, SUBTITLE indicates a subtitle, MIXED indicates multiple sources, and NONE indicates no text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OCR</para>
            /// </summary>
            [NameInMap("contentSource")]
            [Validation(Required=false)]
            public string ContentSource { get; set; }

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
            /// <para>Disabled chunks are not included in searches. Administrative permissions are still required for chunk O&amp;M queries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The name of the original file corresponding to the published chunk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>guide.pdf</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The document page number, paragraph, full image, or the start and end time of the audio or video.</para>
            /// </summary>
            [NameInMap("location")]
            [Validation(Required=false)]
            public ListChunksResponseBodyItemsLocation Location { get; set; }
            public class ListChunksResponseBodyItemsLocation : TeaModel {
                /// <summary>
                /// <para>The left, top, right, and bottom boundaries relative to the upper-left corner of the page. This parameter is omitted if the image cannot be located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[50,80,850,620]</para>
                /// </summary>
                [NameInMap("boxPx")]
                [Validation(Required=false)]
                public List<int?> BoxPx { get; set; }

                /// <summary>
                /// <para>The start time in milliseconds relative to the beginning of the original media.</para>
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
                /// <para>page indicates a page, slide indicates a slide, paragraph indicates a paragraph, image indicates a full image, and time indicates a time interval.</para>
                /// 
                /// <b>Example:</b>
                /// <para>page</para>
                /// </summary>
                [NameInMap("kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para>The time in milliseconds of the video frame matched by visual search.</para>
                /// 
                /// <b>Example:</b>
                /// <para>754000</para>
                /// </summary>
                [NameInMap("matchedFrameMs")]
                [Validation(Required=false)]
                public long? MatchedFrameMs { get; set; }

                /// <summary>
                /// <para>The page number starting from 1. This parameter is returned only when kind is set to page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

                /// <summary>
                /// <para>The width and height of the page in pixels. This parameter is omitted if the page cannot be located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[1200,1600]</para>
                /// </summary>
                [NameInMap("pageSizePx")]
                [Validation(Required=false)]
                public List<int?> PageSizePx { get; set; }

                /// <summary>
                /// <para>The paragraph number starting from 1. This parameter is returned only when kind is set to paragraph.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("paragraph")]
                [Validation(Required=false)]
                public int? Paragraph { get; set; }

                /// <summary>
                /// <para>The slide number starting from 1. This parameter is returned only when kind is set to slide.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("slide")]
                [Validation(Required=false)]
                public int? Slide { get; set; }

                /// <summary>
                /// <para>The start time in milliseconds relative to the beginning of the original media.</para>
                /// 
                /// <b>Example:</b>
                /// <para>750000</para>
                /// </summary>
                [NameInMap("startMs")]
                [Validation(Required=false)]
                public long? StartMs { get; set; }

            }

            /// <summary>
            /// <para>The token is valid for 15 minutes. Users with the agentcore:GetChunkMediaUrl permission on the target knowledge base can pass this token exactly as received to GetChunkMediaUrl to obtain the signed media URL for the chunk. Query again if the token expires.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mt-example</para>
            /// </summary>
            [NameInMap("mediaToken")]
            [Validation(Required=false)]
            public string MediaToken { get; set; }

            /// <summary>
            /// <para>The location in the original file, following the EB format, such as p.3 for PDF, s.2 for PPT, or the worksheet name for spreadsheets. The old location is not returned if manual editing invalidates the mapping.</para>
            /// 
            /// <b>Example:</b>
            /// <para>p.3</para>
            /// </summary>
            [NameInMap("sourceLocation")]
            [Validation(Required=false)]
            public string SourceLocation { get; set; }

            /// <summary>
            /// <para>The hierarchical title path where the chunk is located. This parameter is not returned if the location cannot be determined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product Guide &gt; Configuration</para>
            /// </summary>
            [NameInMap("titlePath")]
            [Validation(Required=false)]
            public string TitlePath { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-27T02:05:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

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
        /// <para>The description of the masking result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. Pass the nextToken value from the previous response to continue pagination. If the value is empty, all results have been returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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

        /// <summary>
        /// <para>The total number of chunks that match the filter conditions in the currently published generation of the asset. This parameter is returned only when assetId is specified and is not returned for cross-asset queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
