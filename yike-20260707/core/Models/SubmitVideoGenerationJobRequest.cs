// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoGenerationJobRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio. Valid values: 16:9 (default), 9:16, 4:3, 3:4, and 1:1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9:16</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The idempotency parameter. A unique, case-sensitive, 32-character random string. This parameter ensures that the request is completed no more than once, preventing duplicate operations caused by multiple retries.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>3e761e9d11edba640c42a1b7</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The output duration. Valid values: 4 to 30 seconds. Default value: 5 seconds.</para>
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
        /// <item><description>Prompt: string. Required. The prompt.</description></item>
        /// <item><description>Medias: The media list.<list type="bullet">
        /// <item><description>When JobType is set to image_to_video, this parameter is required and only one media item is needed.</description></item>
        /// <item><description>When JobType is set to first_last_frame, this parameter is required and exactly two media items are needed.</description></item>
        /// <item><description>When JobType is set to reference_to_video, this parameter is required and up to 9 media items are allowed (Wonder-Pro/Wonder-Standard: up to 15; Wonder-Ultra: up to 50; Wonder-Ultra: up to 20).<remarks>
        /// <para>The Media structure contains the following fields: Type, the media type, string, valid values are <c>image</c>, <c>video</c>, and <c>audio</c>; URL, the media download URL, string; MediaId, the media asset ID, string.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Prompt&quot;:&quot;Image 1 is on a basketball court, and Image 2 performs a slam dunk&quot;,&quot;Medias&quot;:[{&quot;Type&quot;:&quot;image&quot;,&quot;Url&quot;:&quot;<a href="https://xxx/xxx.jpg%22%7D,%7B%22Type%22:%22image%22,%22Url%22:%22https://xxx/xxx.jpg%22%7D%5D%7D">https://xxx/xxx.jpg&quot;},{&quot;Type&quot;:&quot;image&quot;,&quot;Url&quot;:&quot;https://xxx/xxx.jpg&quot;}]}</a></para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The task feature parameters. A JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>EnableAudio: boolean. Optional. Specifies whether to output audio. Valid values: true and false.</description></item>
        /// <item><description>Watermark: boolean. Optional. Specifies whether to include a watermark. Valid values: true (the generated video contains an &quot;AI-generated&quot; watermark in the lower-right corner) and false (the generated video does not contain a watermark).</description></item>
        /// <item><description>PostProcessing: object. The post-processing feature switch. This object contains the EnableSubtitleRemoval field, which is a boolean. Valid values for EnableSubtitleRemoval: true (enable subtitle removal) and false (disable subtitle removal).</description></item>
        /// <item><description>OutputFormat: string. Optional. The output format. Valid values: mov and mp4 (valid only for Wonder-Ultra and Wonder-Ultra-Flash).</description></item>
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
        /// <item><description>text_to_video: text-to-video</description></item>
        /// <item><description>image_to_video: image-to-video</description></item>
        /// <item><description>first_last_frame: video generation from first and last frames</description></item>
        /// <item><description>reference_to_video: reference-to-video</description></item>
        /// <item><description>video_extend: video extension (valid only for Wonder-Ultra and Wonder-Ultra-Flash)</description></item>
        /// <item><description>video_edit: video editing (valid only for Wonder-Ultra and Wonder-Ultra-Flash)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>text_to_video</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The media processing configuration.</para>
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
        /// <para>The output configuration as a JSON string. OssUri specifies the optional OSS output directory for the customer. If this parameter is not specified, a signed URL for the service-generated artifact is returned.</para>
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
        /// <para>The scene type. Valid values: <c>general</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>general</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The user-defined parameter. A JSON-formatted string that is returned as-is in the callback result. The system reserves the NotifyAddress field, which specifies the callback URL. The system sends a callback to this URL after the task is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;: &quot;<a href="http://xxx.callback.url%22%7D">http://xxx.callback.url&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
