// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class CreateVideoTaskRequest : TeaModel {
        /// <summary>
        /// <para>The video generation input. You must provide at least one of the text prompt (prompt) or the reference media (media). You can also provide both.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public CreateVideoTaskRequestInput Input { get; set; }
        public class CreateVideoTaskRequestInput : TeaModel {
            /// <summary>
            /// <para>The list of reference media. For each item, use type to specify the media purpose and url to specify the file address. This parameter can be omitted when using text-only generation.</para>
            /// </summary>
            [NameInMap("media")]
            [Validation(Required=false)]
            public List<CreateVideoTaskRequestInputMedia> Media { get; set; }
            public class CreateVideoTaskRequestInputMedia : TeaModel {
                /// <summary>
                /// <para>The purpose of the media. Valid values: first_frame (first frame image), last_frame (last frame image), reference_image (reference image), reference_video (reference video), and reference_audio (reference audio).</para>
                /// 
                /// <b>Example:</b>
                /// <para>first_frame</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the reference media. The file content must match the media purpose specified by type.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/product.jpg">https://example.com/product.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The description of the desired scene, action, or camera shot to generate. This parameter is required when no reference media is provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Showcase product appearance</para>
            /// </summary>
            [NameInMap("prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

        }

        /// <summary>
        /// <para>The required model name. Valid values: c_qwen_video, c_qwen_video_lite, c_qwen_video_turbo, c_qwen_video_1.0, and c_qwen_video_turbo_1.0.</para>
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
            /// <para>Specifies whether to add an AI watermark to the output video. Set this parameter to true to enable the feature, or set it to false or leave it empty to disable the feature. This feature can be enabled simultaneously with brandWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("aiWatermark")]
            [Validation(Required=false)]
            public bool? AiWatermark { get; set; }

            /// <summary>
            /// <para>Specifies whether to generate audio. Default value: true. A value of true indicates that audio is generated, and a value of false indicates that audio is not generated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("audio")]
            [Validation(Required=false)]
            public bool? Audio { get; set; }

            /// <summary>
            /// <para>Specifies whether to add a brand watermark to the output video. Set this parameter to true to enable the feature, or set it to false or leave it empty to disable the feature. This feature can be enabled simultaneously with aiWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("brandWatermark")]
            [Validation(Required=false)]
            public bool? BrandWatermark { get; set; }

            /// <summary>
            /// <para>The video duration in seconds. For c_qwen_video, c_qwen_video_lite, and c_qwen_video_turbo, valid values are integers from 2 to 30, and the default value is 5. For c_qwen_video_1.0 and c_qwen_video_turbo_1.0, valid values are integers from 2 to 45, and the default value is -1. For all models, you can set this parameter to -1 to enable smart duration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("duration")]
            [Validation(Required=false)]
            public int? Duration { get; set; }

            /// <summary>
            /// <para>The video output format. Valid values: mp4 and mov. This parameter is supported only by c_qwen_video_1.0 and c_qwen_video_turbo_1.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mp4</para>
            /// </summary>
            [NameInMap("outputFormat")]
            [Validation(Required=false)]
            public string OutputFormat { get; set; }

            /// <summary>
            /// <para>The video aspect ratio. Valid values: adaptive, 16:9, 9:16, 4:3, 3:4, and 1:1. c_qwen_video_1.0 and c_qwen_video_turbo_1.0 also support 21:9.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16:9</para>
            /// </summary>
            [NameInMap("ratio")]
            [Validation(Required=false)]
            public string Ratio { get; set; }

            /// <summary>
            /// <para>The reference task type. Valid values: auto (default), reference (reference generation), edit (editing), and extend (extension). This parameter is supported only by c_qwen_video_1.0 and c_qwen_video_turbo_1.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>auto</para>
            /// </summary>
            [NameInMap("referenceTaskType")]
            [Validation(Required=false)]
            public string ReferenceTaskType { get; set; }

            /// <summary>
            /// <para>The output resolution. Default value: 1080P. c_qwen_video_lite supports 720P and 1080P. Other models support 480P, 720P, and 1080P.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720P</para>
            /// </summary>
            [NameInMap("resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

            /// <summary>
            /// <para>Specifies whether to return the last frame image. Default value: false. This parameter is supported only by c_qwen_video_1.0 and c_qwen_video_turbo_1.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("returnLastFrame")]
            [Validation(Required=false)]
            public bool? ReturnLastFrame { get; set; }

            /// <summary>
            /// <para>The random seed. Valid values are integers from 0 to 2147483647.</para>
            /// 
            /// <b>Example:</b>
            /// <para>42</para>
            /// </summary>
            [NameInMap("seed")]
            [Validation(Required=false)]
            public int? Seed { get; set; }

        }

    }

}
