// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class BatchGetMediaInfosResponseBody : TeaModel {
        /// <summary>
        /// <para>The IDs of the media assets whose details are not returned in this request. The request can still be successful even if some IDs appear in this list.</para>
        /// </summary>
        [NameInMap("IgnoredList")]
        [Validation(Required=false)]
        public List<string> IgnoredList { get; set; }

        /// <summary>
        /// <para>The media assets whose details can be returned, arranged in the relative order of the request. If the same visible media asset is requested multiple times, the corresponding duplicates appear in the result.</para>
        /// </summary>
        [NameInMap("MediaInfos")]
        [Validation(Required=false)]
        public List<BatchGetMediaInfosResponseBodyMediaInfos> MediaInfos { get; set; }
        public class BatchGetMediaInfosResponseBodyMediaInfos : TeaModel {
            /// <summary>
            /// <para>The temporary access URL of the media asset cover. This is provided when the media asset status is Normal and a cover exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://cdn.example.com/previews/d493ec9b612371f1b3e6bb9d54926602.jpg">https://cdn.example.com/previews/d493ec9b612371f1b3e6bb9d54926602.jpg</a></para>
            /// </summary>
            [NameInMap("CoverUrl")]
            [Validation(Required=false)]
            public string CoverUrl { get; set; }

            /// <summary>
            /// <para>The creation time. It is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1894003200000</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public long? CreationTime { get; set; }

            /// <summary>
            /// <para>The duration of the media asset in milliseconds. This can be empty if no duration is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5000</para>
            /// </summary>
            [NameInMap("DurationMs")]
            [Validation(Required=false)]
            public long? DurationMs { get; set; }

            /// <summary>
            /// <para>The additional attributes of the media asset. You can read the asset type through MediaAssetType, such as Image or Video. If this attribute is missing, treat it as a null value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("DynamicMetadata")]
            [Validation(Required=false)]
            public Dictionary<string, string> DynamicMetadata { get; set; }

            /// <summary>
            /// <para>The recommended file name for downloading, which usually consists of the display title and the file extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Travel Mug New Product Display.mp4</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The file size in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2949120</para>
            /// </summary>
            [NameInMap("FileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The temporary access URL of the media asset file. This is provided only when the media asset status is Normal and an available URL exists. You can query it again after the URL expires.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://cdn.example.com/assets/d493ec9b612371f1b3e6bb9d54926602.mp4">https://cdn.example.com/assets/d493ec9b612371f1b3e6bb9d54926602.mp4</a></para>
            /// </summary>
            [NameInMap("FileUrl")]
            [Validation(Required=false)]
            public string FileUrl { get; set; }

            /// <summary>
            /// <para>The height in pixels. This may be empty if detection is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public long? Height { get; set; }

            /// <summary>
            /// <para>The business ID of the media asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d493ec9b612371f1b3e6bb9d54926602</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The media type, such as <c>image</c> or <c>video</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>video</para>
            /// </summary>
            [NameInMap("MediaType")]
            [Validation(Required=false)]
            public string MediaType { get; set; }

            /// <summary>
            /// <para>The source of the media asset. For example, LocalUpload indicates local upload, RemoteImport indicates import by URL, and Generation indicates output from a generation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Generation</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The current status of the media asset. For example, Normal indicates normal, Uploading indicates uploading, Processing indicates processing, and Blocked indicates restricted. For returned media assets that are not in the Normal status, the file URL, cover URL, and watermark information are unavailable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The display title. The extension is not included when the media asset is renamed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Travel Mug New Product Display</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>Returned when the original media asset is available and watermark processing information exists. If the status is PROCESSING, you can query it later. If the status is SUCCESS, you can read the watermarked version. If the status is FAILED, you can view the error message.</para>
            /// </summary>
            [NameInMap("Watermark")]
            [Validation(Required=false)]
            public BatchGetMediaInfosResponseBodyMediaInfosWatermark Watermark { get; set; }
            public class BatchGetMediaInfosResponseBodyMediaInfosWatermark : TeaModel {
                /// <summary>
                /// <para>The cover URL of the watermarked media asset. This may be omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/previews/fe3b2ee26aa271f1b3b1861cdce06002.jpg">https://cdn.example.com/previews/fe3b2ee26aa271f1b3b1861cdce06002.jpg</a></para>
                /// </summary>
                [NameInMap("CoverUrl")]
                [Validation(Required=false)]
                public string CoverUrl { get; set; }

                /// <summary>
                /// <para>The display error message for watermark failure.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Resource not found</para>
                /// </summary>
                [NameInMap("DisplayErrorMessage")]
                [Validation(Required=false)]
                public string DisplayErrorMessage { get; set; }

                /// <summary>
                /// <para>The duration of the watermarked version in milliseconds. This is returned when the watermark is available and the duration is obtained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5000</para>
                /// </summary>
                [NameInMap("DurationMs")]
                [Validation(Required=false)]
                public long? DurationMs { get; set; }

                /// <summary>
                /// <para>The common error code for watermark failure. This is returned only when the watermark processing fails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ResourceNotFound</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The common English error message for watermark failure.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The requested resource was not found</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The recommended download file name for the watermarked version. This is returned when the watermarked version is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Travel Mug New Product Display.mp4</para>
                /// </summary>
                [NameInMap("FileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The file size in bytes. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2814080</para>
                /// </summary>
                [NameInMap("FileSize")]
                [Validation(Required=false)]
                public long? FileSize { get; set; }

                /// <summary>
                /// <para>The temporary access URL of the watermarked file. This is returned only when it is available. Query it again after it expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/assets/fe3b2ee26aa271f1b3b1861cdce06002.mp4">https://cdn.example.com/assets/fe3b2ee26aa271f1b3b1861cdce06002.mp4</a></para>
                /// </summary>
                [NameInMap("FileUrl")]
                [Validation(Required=false)]
                public string FileUrl { get; set; }

                /// <summary>
                /// <para>The height in pixels. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>720</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public long? Height { get; set; }

                /// <summary>
                /// <para>The ID of the watermarked media asset. This is returned only when the watermark task is successful and both the original and watermarked media assets are available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fe3b2ee26aa271f1b3b1861cdce06002</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The media type of the watermarked version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>video</para>
                /// </summary>
                [NameInMap("MediaType")]
                [Validation(Required=false)]
                public string MediaType { get; set; }

                /// <summary>
                /// <para>The watermark status. <c>PROCESSING</c> indicates that the watermark is being processed, <c>SUCCESS</c> indicates that the watermark is available, and <c>FAILED</c> indicates that the watermark processing failed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The display title of the watermarked media asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Travel Mug New Product Display</para>
                /// </summary>
                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The width in pixels. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1280</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public long? Width { get; set; }

            }

            /// <summary>
            /// <para>The width in pixels. This may be empty if detection is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1280</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public long? Width { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C05EDF2-AC7B-5CD7-85D6-B8D8AD10A1D4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the query is successful. If the value is true, some media assets may still be listed in IgnoredList.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
