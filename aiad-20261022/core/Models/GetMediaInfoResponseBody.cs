// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class GetMediaInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the media asset.</para>
        /// </summary>
        [NameInMap("MediaInfo")]
        [Validation(Required=false)]
        public GetMediaInfoResponseBodyMediaInfo MediaInfo { get; set; }
        public class GetMediaInfoResponseBodyMediaInfo : TeaModel {
            /// <summary>
            /// <para>The temporary access URL of the cover image.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://cdn.example.com/previews/d493ec9b612371f1b3e6bb9d5492a201/cover.jpg">https://cdn.example.com/previews/d493ec9b612371f1b3e6bb9d5492a201/cover.jpg</a></para>
            /// </summary>
            [NameInMap("CoverUrl")]
            [Validation(Required=false)]
            public string CoverUrl { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1894003200000</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public long? CreationTime { get; set; }

            /// <summary>
            /// <para>The duration of the media or inspiration, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5000</para>
            /// </summary>
            [NameInMap("DurationMs")]
            [Validation(Required=false)]
            public long? DurationMs { get; set; }

            /// <summary>
            /// <para>The additional attributes of the media asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("DynamicMetadata")]
            [Validation(Required=false)]
            public Dictionary<string, string> DynamicMetadata { get; set; }

            /// <summary>
            /// <para>The file name. In the media asset query result, this is the downloadable name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>travel-cup.png</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The size of the file, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>245760</para>
            /// </summary>
            [NameInMap("FileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The temporary access URL of the file. Do not treat this as a permanent URL. Query it again after it expires.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://cdn.example.com/assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png">https://cdn.example.com/assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png</a></para>
            /// </summary>
            [NameInMap("FileUrl")]
            [Validation(Required=false)]
            public string FileUrl { get; set; }

            /// <summary>
            /// <para>The height in pixels. This value may be empty if media probing is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public long? Height { get; set; }

            /// <summary>
            /// <para>The business ID of the media asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d493ec9b612371f1b3e6bb9d5492a201</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The media type, such as <c>image</c> or <c>video</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image</para>
            /// </summary>
            [NameInMap("MediaType")]
            [Validation(Required=false)]
            public string MediaType { get; set; }

            /// <summary>
            /// <para>The source type. Valid values are defined by the corresponding module.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LocalUpload</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The current status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The display title. The file name extension is not included when the media asset is renamed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>New travel mug product display</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The watermark processing status and available watermark version information. This is provided when watermark information is available. The outer <c>MediaId</c> identifies the original media asset.</para>
            /// </summary>
            [NameInMap("Watermark")]
            [Validation(Required=false)]
            public GetMediaInfoResponseBodyMediaInfoWatermark Watermark { get; set; }
            public class GetMediaInfoResponseBodyMediaInfoWatermark : TeaModel {
                /// <summary>
                /// <para>The cover URL of the watermarked media asset. This may be omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/previews/fe3b2ee26aa271f1b3b1861cdce01201/cover.jpg">https://cdn.example.com/previews/fe3b2ee26aa271f1b3b1861cdce01201/cover.jpg</a></para>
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
                /// <para>The duration, in milliseconds. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5000</para>
                /// </summary>
                [NameInMap("DurationMs")]
                [Validation(Required=false)]
                public long? DurationMs { get; set; }

                /// <summary>
                /// <para>The common error code for watermark failure. This is returned only when the processing fails.</para>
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
                /// <para>The file name of the watermarked media asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>travel-cup.png</para>
                /// </summary>
                [NameInMap("FileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The size of the file, in bytes. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>245760</para>
                /// </summary>
                [NameInMap("FileSize")]
                [Validation(Required=false)]
                public long? FileSize { get; set; }

                /// <summary>
                /// <para>The temporary access URL of the watermarked file. This is returned only when the file is available. Query it again after it expires.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/assets/2030/01/07/08/image/fe3b2ee26aa271f1b3b1861cdce01201.png">https://cdn.example.com/assets/2030/01/07/08/image/fe3b2ee26aa271f1b3b1861cdce01201.png</a></para>
                /// </summary>
                [NameInMap("FileUrl")]
                [Validation(Required=false)]
                public string FileUrl { get; set; }

                /// <summary>
                /// <para>The height in pixels. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public long? Height { get; set; }

                /// <summary>
                /// <para>The ID of the watermarked media asset. This is returned only when the watermark task is successful and both the original and watermarked media assets are available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fe3b2ee26aa271f1b3b1861cdce01201</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The media type of the watermarked version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>image</para>
                /// </summary>
                [NameInMap("MediaType")]
                [Validation(Required=false)]
                public string MediaType { get; set; }

                /// <summary>
                /// <para>The watermark processing status. PROCESSING indicates that the watermark is being processed. SUCCESS indicates that the watermark is ready. FAILED indicates that the processing failed.</para>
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
                /// <para>New travel mug product display</para>
                /// </summary>
                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The width in pixels. This is returned when the watermarked media asset is available and the corresponding information exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public long? Width { get; set; }

            }

            /// <summary>
            /// <para>The width in pixels. This value may be empty if media probing is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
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
        /// <para>A799AB26-A957-53AB-8ECE-3EE8365A9759</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. The value is <c>true</c> if the request is successful.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
