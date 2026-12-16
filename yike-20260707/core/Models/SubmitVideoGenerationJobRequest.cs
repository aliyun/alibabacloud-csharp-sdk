// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoGenerationJobRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio. Valid values: 16:9 (default), 9:16, 4:3, 3:4, 1:1, 21:9, and adaptive. For Wonder-Select-*, adaptive is available only for video_edit and video_extend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9:16</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The idempotency parameter. A unique, case-sensitive, 32-character random string. This parameter ensures that the request is completed only once, preventing duplicate operations caused by multiple retries.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>3e761e9d11edba640c42a1b7</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The output duration. Valid values: 4 to 15 seconds. Default value: 5s.</para>
        /// <list type="bullet">
        /// <item><description>For the video_edit type, only -1 (adaptive) can be specified.</description></item>
        /// <item><description>For Wonder-Ultra-* models, the supported duration is 4 to 30 seconds.</description></item>
        /// <item><description>For Wonder-Select-* models, the supported duration is 2 to 45 seconds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public string Duration { get; set; }

        /// <summary>
        /// <para>The task input. Required. A JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>Prompt: String. Required. The prompt. For the Wonder-Select series, this field is required only for text-to-video and is optional for other job types.</description></item>
        /// <item><description>Medias: The media list.<list type="bullet">
        /// <item><description>When JobType is set to image_to_video, this field is required and only one media file is needed.</description></item>
        /// <item><description>When JobType is set to first_last_frame, this field is required and exactly two media files are needed.</description></item>
        /// <item><description>When JobType is set to last_frame, this field is required and only one media file is needed.</description></item>
        /// <item><description>When JobType is set to reference_to_video, this field is required. The maximum number of media files is 9 (up to 15 for Wonder-Pro and Wonder-Standard, up to 50 for Wonder-Ultra, up to 20 for Wonder-Ultra-Flash, and at least 1 for Wonder-Select-* with up to 50 images, 10 videos, and 10 audio files. The duration of a single video must be between 2 and 45 seconds).<remarks>
        /// <para>The Media structure contains the following fields: Type, the media type. String. Valid values: <c>image</c>, <c>video</c>, and <c>audio</c>. URL, the media download URL. String. MediaId, the media asset ID. String.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Prompt&quot;:&quot;Image 1 is on the basketball court, using Image 2 to perform a slam dunk&quot;,&quot;Medias&quot;:[{&quot;Type&quot;:&quot;image&quot;,&quot;Url&quot;:&quot;<a href="https://xxx/xxx.jpg%22%7D,%7B%22Type%22:%22image%22,%22Url%22:%22https://xxx/xxx.jpg%22%7D%5D%7D">https://xxx/xxx.jpg&quot;},{&quot;Type&quot;:&quot;image&quot;,&quot;Url&quot;:&quot;https://xxx/xxx.jpg&quot;}]}</a></para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The job feature parameters. A JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>EnableAudio: Boolean. Optional. Specifies whether to output audio. Valid values: true (yes) and false (no).</description></item>
        /// <item><description>Watermark: Boolean. Optional. Specifies whether to include a watermark. Valid values: true (includes an &quot;AI-generated&quot; watermark in the bottom right corner of the video) and false (no watermark).</description></item>
        /// <item><description>OutputFormat: String. Optional. Valid values: mov and mp4. Valid only for Wonder-Ultra-* and Wonder-Select-*.</description></item>
        /// <item><description>ReturnLastFrame: Boolean. Optional. Specifies whether to return the last frame. Valid values: true (yes) and false (no). Valid only for the Wonder series.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("JobParameters")]
        [Validation(Required=false)]
        public string JobParameters { get; set; }

        /// <summary>
        /// <para>The job type. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>text_to_video: text-to-video</description></item>
        /// <item><description>image_to_video: image-to-video</description></item>
        /// <item><description>first_last_frame: first and last frame-to-video</description></item>
        /// <item><description>reference_to_video: reference-to-video</description></item>
        /// <item><description>video_extend: video extension (valid only for Wonder-Ultra-* and Wonder-Select-*)</description></item>
        /// <item><description>video_edit: video editing (valid only for Wonder-Ultra-* and Wonder-Select-*)</description></item>
        /// <item><description>last_frame: last frame-to-video (valid only for Wonder-Select-*)</description></item>
        /// <item><description>auto: all-purpose reference model (valid only for Wonder-Select-*)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>text_to_video</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The media processing configuration. A JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>EnableSubtitleRemoval: Boolean. Specifies whether to remove subtitles. Valid values: true (yes) and false (no, default).</description></item>
        /// <item><description>EnableAudioRemoval: Array. Specifies whether to remove unexpected audio effects. Valid values: empty or <c>[]</c> (no processing), <c>[&quot;bgm&quot;]</c> (remove background music), and <c>[&quot;sfx&quot;]</c> (remove sound effects).</description></item>
        /// <item><description>EnableVideoEnhanced: Boolean. Specifies whether to enable image enhancement. Valid values: true (yes) and false (no, default). Valid only for Wonder-Select-*.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;EnableSubtitleRemoval&quot;:true}</para>
        /// </summary>
        [NameInMap("MediaProcessing")]
        [Validation(Required=false)]
        public string MediaProcessing { get; set; }

        /// <summary>
        /// <para>The model name. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Wonder-Ultra</description></item>
        /// <item><description>Wonder-Ultra-Flash</description></item>
        /// <item><description>Wonder-Pro</description></item>
        /// <item><description>Wonder-Standard</description></item>
        /// <item><description>Wonder-Select-Standard</description></item>
        /// <item><description>Wonder-Select-Prime</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Wonder-Ultra</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The number of outputs. Valid values: 1 to 4. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("N")]
        [Validation(Required=false)]
        public int? N { get; set; }

        /// <summary>
        /// <para>The output configuration JSON string. OssUri is the optional customer OSS output directory. If not specified, a signed URL for the service-generated artifact is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;OssUri&quot;:&quot;oss://example-bucket/video-translation/output/&quot;}</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The resolution. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1080P</description></item>
        /// <item><description>720P (default)</description></item>
        /// <item><description>480P</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>720P</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The scene type. Enumerated type. Currently, only <c>general</c> is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>general</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The user-defined parameters. A JSON string that is returned as-is in the callback result. The system reserved field NotifyAddress specifies the callback URL. The system calls back this URL after the task is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;: &quot;<a href="http://xxx.callback.url%22%7D">http://xxx.callback.url&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
