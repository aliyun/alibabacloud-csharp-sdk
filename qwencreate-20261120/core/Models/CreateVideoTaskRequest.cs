// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class CreateVideoTaskRequest : TeaModel {
        /// <summary>
        /// <para>The input for video generation. You must provide at least the prompt parameter, the media parameter, or both.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public CreateVideoTaskRequestInput Input { get; set; }
        public class CreateVideoTaskRequestInput : TeaModel {
            /// <summary>
            /// <para>The list of reference media. For each item, use the type parameter to specify the media purpose and the url parameter to specify the file address. This parameter can be omitted when using text-only generation.</para>
            /// </summary>
            [NameInMap("media")]
            [Validation(Required=false)]
            public List<CreateVideoTaskRequestInputMedia> Media { get; set; }
            public class CreateVideoTaskRequestInputMedia : TeaModel {
                /// <summary>
                /// <para>The purpose of the media. Valid values: <c>first_frame</c> for the first frame image, <c>last_frame</c> for the last frame image, <c>reference_image</c> for the reference image, <c>reference_video</c> for the reference video, and <c>reference_audio</c> for the reference audio.</para>
                /// 
                /// <b>Example:</b>
                /// <para>first_frame</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the reference media item. The file content must match the media purpose specified by the type parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/product.jpg">https://example.com/product.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The description of the desired scenes, actions, or shots to generate. The maximum length is 5,000 characters. This parameter is required if no reference media is provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Showcase product appearance</para>
            /// </summary>
            [NameInMap("prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

        }

        /// <summary>
        /// <para>The identifier of the video generation model. Valid values: <c>c_qwen_video</c>, <c>c_qwen_video_lite</c>, and <c>c_qwen_video_turbo</c>. You must also specify parameters.resolution.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c_qwen_video</para>
        /// </summary>
        [NameInMap("model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The optional video generation parameters used to set the target duration and the resolution supported by the model.</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public CreateVideoTaskRequestParameters Parameters { get; set; }
        public class CreateVideoTaskRequestParameters : TeaModel {
            /// <summary>
            /// <para>Specifies whether to add an AI watermark to the output video. Set to <c>true</c> to enable, or set to <c>false</c> or omit to disable. This can be enabled simultaneously with brandWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("aiWatermark")]
            [Validation(Required=false)]
            public bool? AiWatermark { get; set; }

            /// <summary>
            /// <para>Specifies whether to add a brand watermark to the output video. Set to <c>true</c> to enable, or set to <c>false</c> or omit to disable. This can be enabled simultaneously with aiWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("brandWatermark")]
            [Validation(Required=false)]
            public bool? BrandWatermark { get; set; }

            /// <summary>
            /// <para>The target video duration in seconds. Default value: 5. You can specify an integer from 2 to 30, or specify <c>-1</c> to let the model determine the duration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("duration")]
            [Validation(Required=false)]
            public int? Duration { get; set; }

            /// <summary>
            /// <para>The target video resolution. This parameter is required by the server. <c>c_qwen_video</c> and <c>c_qwen_video_turbo</c> support <c>480P</c>, <c>720P</c>, and <c>1080P</c>. <c>c_qwen_video_lite</c> supports <c>720P</c> and <c>1080P</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720P</para>
            /// </summary>
            [NameInMap("resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

        }

    }

}
