// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class SubmitAiGenerationWithSuperResolutionJobShrinkRequest : TeaModel {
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
        public string InputAssetsShrink { get; set; }

        /// <summary>
        /// <para>The generation parameters for the original video. The HappyWan series supports EnableAudio and Watermark. The Wan 3.0 series also supports Seed and PromptExtend.</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParamsShrink { get; set; }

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
        public string SuperResolutionShrink { get; set; }

    }

}
