// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoRemakeRenderJobRequest : TeaModel {
        /// <summary>
        /// <para>Required. The input materials. This is a JSON string with the following structure:</para>
        /// <list type="bullet">
        /// <item><description>Medias (Array<Object>, required): The list of media assets. It must contain exactly one video object. This is not the entry point for batch remakes. It includes:<list type="bullet">
        /// <item><description>Type (String, required): The media asset type. Valid value: video (case-insensitive).</description></item>
        /// <item><description>Url (String, mutually exclusive with MediaId): The URL of the original video. It must start with http:// or https:// and be up to 2,048 characters in length. Unregistered URLs are automatically registered as media assets.</description></item>
        /// <item><description>MediaId (String, mutually exclusive with Url): The ID of the registered video media asset. If both Url and MediaId are provided, MediaId takes precedence.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;Medias&quot;: [
        ///     {
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Url&quot;: &quot;<a href="https://example.com/source.mp4">https://example.com/source.mp4</a>&quot;
        ///     }
        ///   ]
        /// }</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>Required. The remake parameters. This is a JSON string up to 65,536 characters in length. It has the following structure:</para>
        /// <list type="bullet">
        /// <item><description>Product (Object, conditionally required): The product replacement information. Required for structure-remake. For element-remake, at least one of Product, a non-empty AvatarList, or BackgroundImage must be provided.<list type="bullet">
        /// <item><description>OriginalProductName (String, required): The name of the product or brand in the original video.</description></item>
        /// <item><description>NewProduct (Object, required): The new product information. ProductName, Description, and ProductImages are required. ProductImages is a non-empty array of HTTP(S) image URLs. ProductKnowledge, SellingPoints, OriginalPrice, CurrentPrice, and Discount are optional.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>AvatarList (Array<Object>, optional): The list of avatars to replace. Up to 5 items. For each item, NewAvatarImages is required and non-empty, supporting HTTP(S) URLs or image MediaIds. OriginalAvatarImage is optional for a single avatar and required for multiple avatars, and must be unique within the list. AvatarName is optional, up to 64 characters, and cannot contain leading or trailing spaces, line breaks, tabs, or parentheses.</description></item>
        /// <item><description>BackgroundImage (String, optional): Supported only for element-remake. The HTTP(S) URL of the background replacement image. Up to 2,048 characters in length.</description></item>
        /// <item><description>ReferenceAudio (String, optional): The HTTP(S) URL of the reference audio for resynthesizing the voiceover. Up to 2,048 characters in length. If provided along with RenderParams.TTS.VoiceUrl, the two values must be identical.</description></item>
        /// <item><description>VoiceoverLanguage (String, optional): The voiceover language. Valid values: zh, en, es, pt, fr, de, ja, ko, and ar. Default value: zh.</description></item>
        /// <item><description>AdditionalRequirements (String, optional): Additional remake requirements or the scope of element replacement. Up to 2,000 characters in length.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;Product&quot;: {
        ///     &quot;OriginalProductName&quot;: &quot;Original product name&quot;,
        ///     &quot;NewProduct&quot;: {
        ///       &quot;ProductName&quot;: &quot;New product name&quot;,
        ///       &quot;Description&quot;: &quot;New product description&quot;,
        ///       &quot;ProductImages&quot;: [
        ///         &quot;<a href="https://example.com/product-front.png">https://example.com/product-front.png</a>&quot;,
        ///         &quot;<a href="https://example.com/product-side.png">https://example.com/product-side.png</a>&quot;
        ///       ],
        ///       &quot;ProductKnowledge&quot;: &quot;Physical knowledge such as product material and usage instructions&quot;
        ///     }
        ///   },
        ///   &quot;AvatarList&quot;: [
        ///     {
        ///       &quot;OriginalAvatarImage&quot;: &quot;<a href="https://example.com/original-avatar-a.png">https://example.com/original-avatar-a.png</a>&quot;,
        ///       &quot;NewAvatarImages&quot;: [
        ///         &quot;<a href="https://example.com/new-avatar-a.png">https://example.com/new-avatar-a.png</a>&quot;
        ///       ],
        ///       &quot;AvatarName&quot;: &quot;New avatar A&quot;
        ///     },
        ///     {
        ///       &quot;OriginalAvatarImage&quot;: &quot;<a href="https://example.com/original-avatar-b.png">https://example.com/original-avatar-b.png</a>&quot;,
        ///       &quot;NewAvatarImages&quot;: [
        ///         &quot;<a href="https://example.com/new-avatar-b.png">https://example.com/new-avatar-b.png</a>&quot;
        ///       ],
        ///       &quot;AvatarName&quot;: &quot;New avatar B&quot;
        ///     }
        ///   ],
        ///   &quot;VoiceoverLanguage&quot;: &quot;zh&quot;,
        ///   &quot;AdditionalRequirements&quot;: &quot;Preserve the narrative and shot pacing, and do not add unverified selling points.&quot;
        /// }</para>
        /// </summary>
        [NameInMap("RemakeParams")]
        [Validation(Required=false)]
        public string RemakeParams { get; set; }

        /// <summary>
        /// <para>Required. The remake type. No default value. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>structure-remake: Structure remake. Regenerates content based on the narrative, shot sequence, and pacing of the original video.</description></item>
        /// <item><description>element-remake: Element remake. Replaces specified products, avatars, or backgrounds while preserving unspecified content as much as possible.
        /// If this parameter is missing or an invalid value is provided, InvalidParameter is returned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>element-remake</para>
        /// </summary>
        [NameInMap("RemakeType")]
        [Validation(Required=false)]
        public string RemakeType { get; set; }

        /// <summary>
        /// <para>Required. The rendering parameters. This is a JSON string with the following structure:</para>
        /// <list type="bullet">
        /// <item><description>Resolution (String, required): The output resolution. Valid values: 720P and 1080P.</description></item>
        /// <item><description>AspectRatio (String, optional): The video aspect ratio. Valid values: 9:16, 16:9, and 1:1. Default value: 9:16.</description></item>
        /// <item><description>WithSubtitles (Boolean, optional): Specifies whether to additionally generate voiceover subtitles. Default value: shutdown.</description></item>
        /// <item><description>Lite (Boolean, optional): The lightweight rendering switch. A value of true enables the lightweight pattern. Default value: standard pattern.</description></item>
        /// <item><description>TTS (Object, optional): The speech synthesis configuration.<list type="bullet">
        /// <item><description>VoiceUrl (String, optional): The HTTP(S) URL of the reference voice. If specified, this voice is used for the voiceover throughout the entire video.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Bgm (String, optional): The HTTP(S) URL or media asset ID of the background music.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;Resolution&quot;: &quot;1080P&quot;,
        ///   &quot;AspectRatio&quot;: &quot;9:16&quot;,
        ///   &quot;WithSubtitles&quot;: false,
        ///   &quot;Lite&quot;: false,
        ///   &quot;TTS&quot;: {
        ///     &quot;VoiceUrl&quot;: &quot;<a href="https://example.com/voice.mp3">https://example.com/voice.mp3</a>&quot;
        ///   },
        ///   &quot;Bgm&quot;: &quot;<a href="https://example.com/bgm.mp3">https://example.com/bgm.mp3</a>&quot;
        /// }</para>
        /// </summary>
        [NameInMap("RenderParams")]
        [Validation(Required=false)]
        public string RenderParams { get; set; }

        /// <summary>
        /// <para>The custom parameters. This is a JSON string that is passed through as-is in query and final-state callback results. The system reserves the NotifyAddress field for the callback URL, which is invoked after the task reaches its final state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;NotifyAddress&quot;: &quot;<a href="https://example.com/callback">https://example.com/callback</a>&quot;
        /// }</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
