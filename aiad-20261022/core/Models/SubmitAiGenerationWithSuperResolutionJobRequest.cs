// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class SubmitAiGenerationWithSuperResolutionJobRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio of the original video. A value of adaptive indicates an adaptive aspect ratio. If omitted, the default value of the selected model is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16:9</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The idempotency token. It can contain up to 128 characters and cannot contain control characters. Reuse the original value when retrying. Even if other parameters change, the same token still returns the job ID of the first submission. Use a new value when creating a new job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e82480b0-a497-4c8c-a156-a96f44484ee1</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The duration of the original video, in seconds. The HappyWan series supports 2 to 45 seconds, and the Wan 3.0 series supports 2 to 30 seconds. The specific value range and default value depend on the selected model and generation method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public int? Duration { get; set; }

        /// <summary>
        /// <para>The list of input materials. Do not pass this parameter for text_to_video. Pass one first-frame image for image_to_video. Pass one first-frame image and one last-frame image for first_last_frame. Pass 1 to 20 reference materials in total for reference_to_video. The maximum number of each type depends on the model.</para>
        /// </summary>
        [NameInMap("InputAssets")]
        [Validation(Required=false)]
        public List<SubmitAiGenerationWithSuperResolutionJobRequestInputAssets> InputAssets { get; set; }
        public class SubmitAiGenerationWithSuperResolutionJobRequestInputAssets : TeaModel {
            /// <summary>
            /// <para>The serial number of the material, which must be a non-negative integer. Serial numbers under the same Slot cannot be duplicated.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Index")]
            [Validation(Required=false)]
            public int? Index { get; set; }

            /// <summary>
            /// <para>The ID of the registered and accessible material. Pass the media asset ID. Do not use a URL instead.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d4eb4610c6f271f1a20de6e6c4586301</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The purpose of the material. Use first_frame and last_frame for the first and last frames, respectively. Use reference_image, reference_video, and reference_audio for reference images, videos, and audio, respectively.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>first_frame</para>
            /// </summary>
            [NameInMap("Slot")]
            [Validation(Required=false)]
            public string Slot { get; set; }

            /// <summary>
            /// <para>The upload record ID. If specified, it must correspond to the MediaId of this item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>upl_ed0a64b584be4f97911a252435e4f3aa</para>
            /// </summary>
            [NameInMap("UploadRecordId")]
            [Validation(Required=false)]
            public string UploadRecordId { get; set; }

        }

        /// <summary>
        /// <para>The generation parameters for the original video. The HappyWan series supports EnableAudio and Watermark. The Wan 3.0 series also supports Seed and PromptExtend.</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public SubmitAiGenerationWithSuperResolutionJobRequestJobParams JobParams { get; set; }
        public class SubmitAiGenerationWithSuperResolutionJobRequestJobParams : TeaModel {
            /// <summary>
            /// <para>Specifies whether to generate audio.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAudio")]
            [Validation(Required=false)]
            public bool? EnableAudio { get; set; }

            /// <summary>
            /// <para>Specifies whether to automatically expand the prompt. This parameter applies only to the Wan 3.0 series and is enabled by default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PromptExtend")]
            [Validation(Required=false)]
            public bool? PromptExtend { get; set; }

            /// <summary>
            /// <para>The random seed. This parameter applies only to the Wan 3.0 series.</para>
            /// 
            /// <b>Example:</b>
            /// <para>58342031</para>
            /// </summary>
            [NameInMap("Seed")]
            [Validation(Required=false)]
            public long? Seed { get; set; }

            /// <summary>
            /// <para>Specifies whether to add the watermark of the generation model. This setting does not change the watermark rules of the platform.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Watermark")]
            [Validation(Required=false)]
            public bool? Watermark { get; set; }

        }

        /// <summary>
        /// <para>The generation method for the original video. Provide the corresponding InputAssets materials based on the selected method.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>image_to_video</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The model used to generate the original video. Valid values: happywan, happywan-prime, wan3.0-video, and wan3.0-video-prime. The available models and their supported generation methods depend on the current environment.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wan3.0-video-prime</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The prompt used to generate the video. It cannot be entirely blank and can contain up to 10,000 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A blue paper boat drifts slowly on the water surface, with the camera moving steadily forward</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>The resolution of the original video. Valid values: 480P, 720P, and 1080P. If omitted, the default value for the selected model and generation method is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720P</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The parameters for performing super-resolution on the generated video. TargetResolution must be specified.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("SuperResolution")]
        [Validation(Required=false)]
        public SubmitAiGenerationWithSuperResolutionJobRequestSuperResolution SuperResolution { get; set; }
        public class SubmitAiGenerationWithSuperResolutionJobRequestSuperResolution : TeaModel {
            /// <summary>
            /// <para>The super-resolution algorithm. A value of standard indicates the standard algorithm, and pro indicates the professional enhancement algorithm. Default value: pro.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pro</para>
            /// </summary>
            [NameInMap("AlgoType")]
            [Validation(Required=false)]
            public string AlgoType { get; set; }

            /// <summary>
            /// <para>The enhancement strength. This parameter is optional only when AlgoType is set to pro. Valid values: low, mid, and high. Default value: mid. Omit this parameter when standard is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mid</para>
            /// </summary>
            [NameInMap("Strength")]
            [Validation(Required=false)]
            public string Strength { get; set; }

            /// <summary>
            /// <para>The number of pixels for the short side of the final video. This parameter is required. Valid values: 720, 1080, 1440, 2160, and 4320. For example, pass 2160 for a 16:9 4K video.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2160</para>
            /// </summary>
            [NameInMap("TargetResolution")]
            [Validation(Required=false)]
            public int? TargetResolution { get; set; }

        }

    }

}
