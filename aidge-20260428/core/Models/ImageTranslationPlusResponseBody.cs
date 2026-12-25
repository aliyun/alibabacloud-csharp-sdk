// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class ImageTranslationPlusResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. This parameter is not returned for successful calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The submission result of the asynchronous task.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ImageTranslationPlusResponseBodyData Data { get; set; }
        public class ImageTranslationPlusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The editor protocol information. This parameter is returned only when UseImageEditor is set to true.</para>
            /// </summary>
            [NameInMap("GenFiles")]
            [Validation(Required=false)]
            public List<ImageTranslationPlusResponseBodyDataGenFiles> GenFiles { get; set; }
            public class ImageTranslationPlusResponseBodyDataGenFiles : TeaModel {
                /// <summary>
                /// <para>The editor details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Layer information</para>
                /// </summary>
                [NameInMap("EditInfo")]
                [Validation(Required=false)]
                public string EditInfo { get; set; }

                /// <summary>
                /// <para>The layer information result.</para>
                /// </summary>
                [NameInMap("ResultList")]
                [Validation(Required=false)]
                public List<ImageTranslationPlusResponseBodyDataGenFilesResultList> ResultList { get; set; }
                public class ImageTranslationPlusResponseBodyDataGenFilesResultList : TeaModel {
                    /// <summary>
                    /// <para>The URL of the translated image.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Image information</para>
                    /// </summary>
                    [NameInMap("FileUrl")]
                    [Validation(Required=false)]
                    public string FileUrl { get; set; }

                    /// <summary>
                    /// <para>The translation language.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>en</para>
                    /// </summary>
                    [NameInMap("Language")]
                    [Validation(Required=false)]
                    public string Language { get; set; }

                }

                /// <summary>
                /// <para>The URL of the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>image</para>
                /// </summary>
                [NameInMap("SrcImage")]
                [Validation(Required=false)]
                public string SrcImage { get; set; }

            }

            /// <summary>
            /// <para>The translated image result.</para>
            /// </summary>
            [NameInMap("ResultList")]
            [Validation(Required=false)]
            public List<ImageTranslationPlusResponseBodyDataResultList> ResultList { get; set; }
            public class ImageTranslationPlusResponseBodyDataResultList : TeaModel {
                /// <summary>
                /// <para>The file path.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://img.alicdn.com/example.png">https://img.alicdn.com/example.png</a></para>
                /// </summary>
                [NameInMap("FileUrl")]
                [Validation(Required=false)]
                public string FileUrl { get; set; }

            }

            /// <summary>
            /// <para>The ID of the asynchronous task. You can use this ID to poll the result by calling the queryTaskResult operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task-abc123</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The usage information, which includes the number of processed images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ProcessedImageCount&quot;:1}</para>
            /// </summary>
            [NameInMap("UsageMap")]
            [Validation(Required=false)]
            public ImageTranslationPlusResponseBodyDataUsageMap UsageMap { get; set; }
            public class ImageTranslationPlusResponseBodyDataUsageMap : TeaModel {
                /// <summary>
                /// <para>The number of processed images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ProcessedImageCount")]
                [Validation(Required=false)]
                public long? ProcessedImageCount { get; set; }

            }

        }

        /// <summary>
        /// <para>The error message. This parameter is not returned for successful calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>E1AD60F1-BAC7-546B-9533-E7AD02B16E3F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The call is successful.</description></item>
        /// <item><description>false: The call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
