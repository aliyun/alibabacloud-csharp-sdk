// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoCreativeGenerationJobRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio. Valid values: 16:9 (default), 9:16, 4:3, and 3:4.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4:3</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The digital human information. It is a JSON string and is required for the creator-talk, creator-sales, and avatar-broadcast scenes. It contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>AvatarPortrait: the digital human portrait. Required. String. The media asset ID of the portrait image or the image URL.</description></item>
        /// <item><description>AvatarVoice: the digital human voice. Optional. String. The audio ID of the human voice or the audio URL.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;AvatarPortrait&quot;:&quot;xxxxxxx&quot;,&quot;AvatarVoice&quot;:&quot;<a href="https://ice-ai-saas.oss-cn-shanghai.aliyuncs.com/ice-ai-saas-prd/xxxxxxx%5C%22%7D">https://ice-ai-saas.oss-cn-shanghai.aliyuncs.com/ice-ai-saas-prd/xxxxxxx\&quot;}</a></para>
        /// </summary>
        [NameInMap("AvatarData")]
        [Validation(Required=false)]
        public string AvatarData { get; set; }

        /// <summary>
        /// <para>The job parameters. It is a JSON string and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>TextType: Integer. Required. The text type. Valid values: 1 (original draft, such as product or news information, which the system automatically converts into a voiceover script) and 2 (voiceover script).</description></item>
        /// <item><description>TextContent: String. Required. The text content. Maximum length: 10,000 characters.</description></item>
        /// <item><description>VoiceDuration: Integer. Optional. The expected voiceover duration. Set this field when TextType is 1. Unit: seconds. Default value: 60. The final video will be slightly shorter than the expected duration.</description></item>
        /// <item><description>NarrationVoiceId: String. The narration voice ID. Only valid for briefing-voiceover.</description></item>
        /// <item><description>SceneImage: Object. Optional. The scene image. Only the three creator marketing scenes (creator-sales, creator-talk, and product-showcase) can carry effective fields. If effective fields are passed in other scenes, an InvalidParameter error is returned. If both fields are empty (including not passed or an empty object {}), it is equivalent to not being provided, and the behavior is consistent with the existing pipeline without rejecting the job. Prompt and BackgroundMediaId or BackgroundMediaUrl are both optional, can coexist, and are not mutually exclusive. If only Prompt is passed, the text mode is used to generate a scene image. If only the background image is passed, the background image mode is used to fuse based on the background image. If both are passed, the background image prevails. If both BackgroundMediaId and BackgroundMediaUrl are passed, BackgroundMediaUrl takes precedence. It contains the following sub-fields:<list type="bullet">
        /// <item><description>Prompt: String. Optional. The text description of the scene image. Maximum length: 2,000 characters. If the length exceeds the limit, an InvalidParameter error is returned. A blank string is considered as not provided.</description></item>
        /// <item><description>BackgroundMediaId: String. Optional. The media asset ID of the background image. It is parsed into a URL by ice-media during submission. If the parsing fails, the job is rejected immediately.</description></item>
        /// <item><description>BackgroundMediaUrl: String. Optional. The direct URL of the background image. It must be an HTTP or HTTPS URL. In this case, media asset parsing is not performed.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Watermark: Boolean. Optional. Specifies whether to enable the AI watermark. Valid values: true and false.</description></item>
        /// <item><description>SubtitleLayout: String. Optional. The subtitle layout strategy. Valid values: single-line (single line first) and auto-wrap (automatic line wrapping). Default value: auto-wrap. This field takes effect only when WithSubtitles is set to true.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TextType&quot;:2,&quot;TextContent&quot;:&quot;Today, Beijing held a press conference to announce plans to further optimize the city&quot;s transportation network, including adding three new subway lines within the next three years....&quot;,&quot;SceneImage&quot;:{&quot;Prompt&quot;:&quot;Real scene of a modern minimalist home kitchen, built-in steam oven and under-counter water purifier, warm white soft lighting, light gray marble countertop with white cabinets, clean and transparent image with a real-life atmosphere, vertical screen composition&quot;,&quot;BackgroundMediaId&quot;:&quot;<Media asset ID>&quot;,&quot;BackgroundMediaUrl&quot;:&quot;<a href="https://example.com/bg.jpg%22%7D%7D">https://example.com/bg.jpg&quot;}}</a></para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The output language. It is a JSON array string. Valid values: CN, EN, and YUE. avatar-broadcast and creator-sales only support Chinese.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;CN&quot;,&quot;EN&quot;,&quot;YUE&quot;]</para>
        /// </summary>
        [NameInMap("OutputLanguages")]
        [Validation(Required=false)]
        public string OutputLanguages { get; set; }

        /// <summary>
        /// <para>The resolution. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1080P</description></item>
        /// <item><description>720P (default)</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720P</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The scene type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>briefing-voiceover: News broadcast (supplements voiceover with B-roll footage or without a digital human).</description></item>
        /// <item><description>creator-talk: Creator explanation (multi-shot, news, science, or finance).</description></item>
        /// <item><description>creator-sales: Creator sales (three-part structure, sales, review, or store visit).</description></item>
        /// <item><description>avatar-broadcast: Digital human broadcast (fixed single shot, broadcast, announcement, or template).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>creator-sales</para>
        /// </summary>
        [NameInMap("SceneType")]
        [Validation(Required=false)]
        public string SceneType { get; set; }

        /// <summary>
        /// <para>The custom parameters. It is a JSON string and is returned as-is in query or callback results. Maximum length: 8,192 characters. System reserved words:</para>
        /// <list type="bullet">
        /// <item><description>NotifyAddress: the callback URL (must start with http(s)://, maximum length: 2,048 characters). The callback is triggered after the node reaches the desired state.</description></item>
        /// <item><description>UserId: the UID of the actual resource ownership. If missing, it falls back to CallerUid.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>12374214127312673137132</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The list of user materials. It is a JSON array string and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>MediaId: the media asset ID (images or videos uploaded to Wanjing Yike).</description></item>
        /// <item><description>Type: the media type.</description></item>
        /// <item><description>Action: the material usage method. Valid values: match (matches suitable clips from the video material based on the voiceover) and insert (inserts the video material before the CTA shot, which is intelligently analyzed after generating shots based on the voiceover, and is only valid for videos). Default value: match.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Type&quot;:&quot;video&quot;,&quot;MediaId&quot;:&quot;xxxxxxxx&quot;,&quot;Action&quot;:&quot;match&quot;}]</para>
        /// </summary>
        [NameInMap("UserMaterials")]
        [Validation(Required=false)]
        public string UserMaterials { get; set; }

        /// <summary>
        /// <para>Specifies whether to include subtitles. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("WithSubtitles")]
        [Validation(Required=false)]
        public bool? WithSubtitles { get; set; }

    }

}
