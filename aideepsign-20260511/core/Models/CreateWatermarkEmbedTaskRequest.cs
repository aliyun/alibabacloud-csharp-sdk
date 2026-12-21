// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class CreateWatermarkEmbedTaskRequest : TeaModel {
        /// <summary>
        /// <para>The reserved idempotency field. This field is not supported yet. Passing this field does not cause an error, but it does not produce an idempotency effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF3898</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The file type. Valid values: image, video, and audio. The value must match the actual file type. When the input is audio, the output is always in WAV format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("FileType")]
        [Validation(Required=false)]
        public string FileType { get; set; }

        /// <summary>
        /// <para>The URL must be publicly accessible. <b>Provide a presigned URL of an Alibaba Cloud OSS object in the same region as the called site (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1).</b> For more information, see the request description.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/demo.mp4">https://example.com/demo.mp4</a></para>
        /// </summary>
        [NameInMap("FileUrl")]
        [Validation(Required=false)]
        public string FileUrl { get; set; }

        /// <summary>
        /// <para>The embedding strength. Valid values: integers from 0 to 3. A higher strength indicates better robustness but lower visual quality.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;1&quot;</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public string Level { get; set; }

        /// <summary>
        /// <para>The extended parameters in the &quot;key:value&quot; string format.
        /// Supported keys:</para>
        /// <list type="bullet">
        /// <item><description>embed_frame_step (integer ≥ 1): the frame sampling interval. A value of N indicates that a watermark is embedded in one out of every N frames. The default value is 1, which means watermarks are embedded in all frames.</description></item>
        /// </list>
        /// <para>Precautions:</para>
        /// <ol>
        /// <item><description>embed_frame_step is valid only for videos. If this key is passed for non-video files, an InvalidParam error is reported.</description></item>
        /// <item><description>Unknown keys are ignored. If the key-value format is invalid, an InvalidParam error is reported. This parameter is not required for extraction.</description></item>
        /// </ol>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;embed_frame_step:2&quot;</para>
        /// </summary>
        [NameInMap("Reserved")]
        [Validation(Required=false)]
        public string Reserved { get; set; }

        /// <summary>
        /// <para>The watermark content. The embedded output can be used by the extraction operation to restore this text.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wm-e2e-85970647</para>
        /// </summary>
        [NameInMap("WatermarkContent")]
        [Validation(Required=false)]
        public string WatermarkContent { get; set; }

    }

}
