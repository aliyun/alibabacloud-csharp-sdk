// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoGenerationJobRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio. Valid values: 16:9 (default), 9:16, 4:3, 3:4, 1:1, 21:9, and adaptive.</para>
        /// <list type="bullet">
        /// <item><description>Wonder-Select-*: adaptive is available only for video_edit and video_extend.</description></item>
        /// <item><description>kling-4.5-preview: This parameter can be set only for text-to-video tasks.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>9:16</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The idempotency parameter. A unique, case-sensitive, 32-character random string. This parameter ensures that the request is completed only once and prevents duplicate operations caused by multiple retries.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>3e761e9d11edba640c42a1b7</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The output duration. Valid values: 4 to 15 seconds. Default value: 5 seconds.</para>
        /// <list type="bullet">
        /// <item><description>video_edit: Only -1 (adaptive) can be specified.</description></item>
        /// <item><description>Wonder-Ultra-*: Supports 4 to 30 seconds.</description></item>
        /// <item><description>Wonder-Select-*: Supports 2 to 45 seconds.</description></item>
        /// <item><description>kling-4.5-preview: Supports 3 to 45 seconds.</description></item>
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
        /// <item><description>Prompt: String. Required. The prompt.<list type="bullet">
        /// <item><description>For the Wonder-Select series, this field is required only for text-to-video tasks and optional for other tasks.</description></item>
        /// <item><description>For kling-4.5-preview, this field is required only for text-to-video tasks and optional for other tasks.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Medias: The media list.<list type="bullet">
        /// <item><description>When JobType is set to image_to_video, this field is required and only one media file is needed.</description></item>
        /// <item><description>When JobType is set to first_last_frame, this field is required and exactly two media files are needed.</description></item>
        /// <item><description>When JobType is set to last_frame, this field is required and only one media file is needed.</description></item>
        /// <item><description>When JobType is set to reference_to_video, this field is required. A maximum of 9 media files are supported. For Wonder-Pro and Wonder-Standard, a maximum of 15 files are supported. For Wonder-Ultra, a maximum of 50 files are supported. For Wonder-Ultra-Flash, a maximum of 20 files are supported. For Wonder-Select-*, at least 1 file is required, with a maximum of 50 images, 10 videos, and 10 audio files. The duration of a single video must be between 2 and 45 seconds.<remarks>
        /// <para>The Media structure contains the following fields: Type, the media type, String. Valid values: image, video, and audio. URL, the media download URL, String. MediaId, the media asset ID, String.</para>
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
        /// <para>The task feature parameters. A JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>EnableAudio: Bool. Optional. Specifies whether to output audio. Valid values: true and false.<list type="bullet">
        /// <item><description>kling-4.5-preview does not support the EnableAudio parameter.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Watermark: Bool. Optional. Specifies whether to include a watermark. Valid values: true (the generated video contains an &quot;AI-generated&quot; watermark in the lower-right corner) and false (the generated video does not contain a watermark).</description></item>
        /// <item><description>OutputFormat: String. Optional. The output format. Valid values: mov and mp4. Valid only for Wonder-Ultra-* and Wonder-Select-*.</description></item>
        /// <item><description>ReturnLastFrame: Bool. Optional. Specifies whether to return the last frame. Valid values: true and false. Valid only for the Wonder series.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("JobParameters")]
        [Validation(Required=false)]
        public string JobParameters { get; set; }

        /// <summary>
        /// <para>The task type. Required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>text_to_video: Text-to-video.</description></item>
        /// <item><description>image_to_video: Image-to-video.</description></item>
        /// <item><description>first_last_frame: First and last frame-to-video.</description></item>
        /// <item><description>reference_to_video: Reference-to-video.</description></item>
        /// <item><description>video_extend: Video extension. Valid only for Wonder-Ultra-* and Wonder-Select-*.</description></item>
        /// <item><description>video_edit: Video editing. Valid only for Wonder-Ultra-* and Wonder-Select-*.</description></item>
        /// <item><description>last_frame: Last frame-to-video. Valid only for Wonder-Select-*.</description></item>
        /// <item><description>auto: All-purpose reference model. Valid only for Wonder-Select-*.</description></item>
        /// <item><description>draft_to_master: Draft-to-master. The Model parameter is not required.</description></item>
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
        /// <item><description>EnableSubtitleRemoval: Bool. Specifies whether to remove subtitles. Valid values: true and false (default).</description></item>
        /// <item><description>EnableAudioRemoval: Array. Specifies whether to remove unexpected audio effects. Valid values: empty or <c>[]</c> (no processing), <c>[&quot;bgm&quot;]</c> (remove background music), and <c>[&quot;sfx&quot;]</c> (remove sound effects).</description></item>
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
        /// <item><description>kling-4.5-preview</description></item>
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
        /// <para>The output configuration JSON string. OssUri is the optional Object Storage Service (OSS) output directory of the customer. If this parameter is not specified, a signed URL for the service-generated artifact is returned.</para>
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
        /// <para><b>Note:</b> kling-4.5-preview supports only 480P and 1080P. The default value is 1080P.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720P</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The scene type. Valid values: general.</para>
        /// 
        /// <b>Example:</b>
        /// <para>general</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The custom user parameters. A JSON string. The callback result returns this parameter as is. The system reserves the NotifyAddress field, which is the callback URL. A callback is triggered after the task is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;: &quot;<a href="http://xxx.callback.url%22%7D">http://xxx.callback.url&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
