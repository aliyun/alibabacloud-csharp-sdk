// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The audio stream configuration. It is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Audio details</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Codec&quot;:&quot;aac&quot;,&quot;Samplerate&quot;:&quot;44100&quot;,&quot;Bitrate&quot;:&quot;500&quot;,&quot;Channels&quot;:&quot;2&quot;}</para>
        /// </summary>
        [NameInMap("Audio")]
        [Validation(Required=false)]
        public string Audio { get; set; }

        /// <summary>
        /// <para>The container format. It is a JSON object. Default value: <b>mp4</b>.</para>
        /// <list type="bullet">
        /// <item><description><para>Video transcoding supports FLV, MP4, HLS (M3U8+TS), and MPEG-DASH (MPD+fMP4).</para>
        /// </description></item>
        /// <item><description><para>Audio transcoding supports MP3, MP4, OGG, FLAC, and M4A.</para>
        /// </description></item>
        /// <item><description><para>Image formats support GIF and WebP.</para>
        /// </description></item>
        /// </list>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Container details</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Format&quot;:&quot;mp4&quot;}</para>
        /// </summary>
        [NameInMap("Container")]
        [Validation(Required=false)]
        public string Container { get; set; }

        /// <summary>
        /// <para>The muxing configuration. It is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">MuxConfig details</a>.</para>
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
        /// <para>MPS-example</para>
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
        /// <para>The ID of the template. You can obtain the ID from the response parameters of <a href="https://help.aliyun.com/document_detail/213306.html">Create a custom transcoding template</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16f01ad6175e4230ac42bb5182cd****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The general transcoding configuration. It is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">TransConfig</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TransMode&quot;:&quot;onepass&quot;}</para>
        /// </summary>
        [NameInMap("TransConfig")]
        [Validation(Required=false)]
        public string TransConfig { get; set; }

        /// <summary>
        /// <para>The video stream configuration. It is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Video details</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Codec&quot;:&quot;H.264&quot;,&quot;Profile&quot;:&quot;high&quot;,&quot;Bitrate&quot;:&quot;500&quot;,&quot;Crf&quot;:&quot;15&quot;,&quot;Width&quot;:&quot;256&quot;,&quot;Height&quot;:&quot;800&quot;,&quot;Fps&quot;:&quot;25&quot;,&quot;Gop&quot;:&quot;10&quot;}</para>
        /// </summary>
        [NameInMap("Video")]
        [Validation(Required=false)]
        public string Video { get; set; }

    }

}
