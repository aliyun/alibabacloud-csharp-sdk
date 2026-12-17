// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The audio stream configurations. The value is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Audio details</a>.</para>
        /// <remarks>
        /// <para>If you do not configure the Audio parameter, the transcoded output does not include the audio stream. To retain the audio stream, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Codec&quot;:&quot;H.264&quot;,&quot;Samplerate&quot;:&quot;44100&quot;,&quot;Bitrate&quot;:&quot;500&quot;,&quot;Channels&quot;:&quot;2&quot;}</para>
        /// </summary>
        [NameInMap("Audio")]
        [Validation(Required=false)]
        public string Audio { get; set; }

        /// <summary>
        /// <para>The container. The value is a JSON object that contains the Format parameter, which specifies the container format. If you do not configure the Container parameter, the default output format is MP4. To use other formats, you must configure this parameter. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Container details</a>.</para>
        /// <list type="bullet">
        /// <item><description><para>Default value: MP4.</para>
        /// </description></item>
        /// <item><description><para>Video transcoding supports FLV, MP4, HLS (M3U8+TS), and MPEG-DASH (MPD+fMP4).</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If the container format is FLV, the video codec cannot be set to H.265.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>Audio transcoding supports MP3, MP4, OGG, FLAC, and M4A.</para>
        /// </description></item>
        /// <item><description><para>Images support GIF and WebP.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If the container format is GIF, the video codec can only be set to GIF. If the container format is WebP, the video codec can only be set to WebP.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Format&quot;:&quot;mp4&quot;}</para>
        /// </summary>
        [NameInMap("Container")]
        [Validation(Required=false)]
        public string Container { get; set; }

        /// <summary>
        /// <para>The segment configurations. The value is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">MuxConfig details</a>. If you do not configure the MuxConfig parameter, the transcoded output is not segmented. To segment the output, you must configure this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Segment&quot;:{&quot;Duration&quot;:&quot;10&quot;}}</para>
        /// </summary>
        [NameInMap("MuxConfig")]
        [Validation(Required=false)]
        public string MuxConfig { get; set; }

        /// <summary>
        /// <para>The name of the template. The maximum length is 128 bytes.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mps-example</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The general transcoding configurations. The value is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">TransConfig details</a>. If you do not configure the TransConfig parameter, all transcoding configurations use default values. If the default values do not meet your transcoding requirements, you must configure this parameter as needed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TransMode&quot;:&quot;onepass&quot;}</para>
        /// </summary>
        [NameInMap("TransConfig")]
        [Validation(Required=false)]
        public string TransConfig { get; set; }

        /// <summary>
        /// <para>The video stream configurations. The value is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Video details</a>.</para>
        /// <remarks>
        /// <para>If you do not configure the Video parameter, the transcoded output does not include the video stream. To retain the video stream, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Codec&quot;:&quot;H.264&quot;,&quot;Profile&quot;:&quot;high&quot;,&quot;Bitrate&quot;:&quot;500&quot;,&quot;Crf&quot;:&quot;15&quot;,&quot;Width&quot;:&quot;256&quot;,&quot;Height&quot;:&quot;800&quot;,&quot;Fps&quot;:&quot;25&quot;,&quot;Gop&quot;:&quot;10s&quot;}</para>
        /// </summary>
        [NameInMap("Video")]
        [Validation(Required=false)]
        public string Video { get; set; }

    }

}
