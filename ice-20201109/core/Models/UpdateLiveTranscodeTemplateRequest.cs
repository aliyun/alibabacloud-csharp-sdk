// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateLiveTranscodeTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The template 1130-2</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The template configuration.</para>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        public UpdateLiveTranscodeTemplateRequestTemplateConfig TemplateConfig { get; set; }
        public class UpdateLiveTranscodeTemplateRequestTemplateConfig : TeaModel {
            /// <summary>
            /// <para>The audio parameters.</para>
            /// </summary>
            [NameInMap("AudioParams")]
            [Validation(Required=false)]
            public UpdateLiveTranscodeTemplateRequestTemplateConfigAudioParams AudioParams { get; set; }
            public class UpdateLiveTranscodeTemplateRequestTemplateConfigAudioParams : TeaModel {
                /// <summary>
                /// <para>The bitrate of the transcoded audio. Unit: kbps. Valid values: 1 to 1000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public string Bitrate { get; set; }

                /// <summary>
                /// <para>The number of audio channels. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: mono.</description></item>
                /// <item><description>2: stereo.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Channels")]
                [Validation(Required=false)]
                public string Channels { get; set; }

                /// <summary>
                /// <para>The audio encoding format. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>AAC</description></item>
                /// <item><description>MP3</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>AAC</para>
                /// </summary>
                [NameInMap("Codec")]
                [Validation(Required=false)]
                public string Codec { get; set; }

                /// <summary>
                /// <para>The audio encoding profile. Valid values when Codec is set to AAC:</para>
                /// <list type="bullet">
                /// <item><description>aac_low</description></item>
                /// <item><description>aac_he</description></item>
                /// <item><description>aac_he_v2</description></item>
                /// <item><description>aac_ld</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>aac_low</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The audio sampling rate. Valid values: 22050 to 96000.</para>
                /// <para>Note: If AudioProfile is set to aac_ld, the sampling rate must not exceed 44100.</para>
                /// 
                /// <b>Example:</b>
                /// <para>44100</para>
                /// </summary>
                [NameInMap("Samplerate")]
                [Validation(Required=false)]
                public string Samplerate { get; set; }

            }

            /// <summary>
            /// <para>The video parameters.</para>
            /// </summary>
            [NameInMap("VideoParams")]
            [Validation(Required=false)]
            public UpdateLiveTranscodeTemplateRequestTemplateConfigVideoParams VideoParams { get; set; }
            public class UpdateLiveTranscodeTemplateRequestTemplateConfigVideoParams : TeaModel {
                /// <summary>
                /// <para>The bitrate of the transcoded video. Unit: kbps. Valid values: 1 to 6000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2500</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public string Bitrate { get; set; }

                /// <summary>
                /// <para>The encoding type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>H.264</description></item>
                /// <item><description>H.265</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>H.264</para>
                /// </summary>
                [NameInMap("Codec")]
                [Validation(Required=false)]
                public string Codec { get; set; }

                /// <summary>
                /// <para>The frame rate of the transcoded video. Unit: FPS. Valid values: 1 to 60.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("Fps")]
                [Validation(Required=false)]
                public string Fps { get; set; }

                /// <summary>
                /// <para>The group of pictures (GOP) of the video. Unit: frames. Valid values: 1 to 3000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("Gop")]
                [Validation(Required=false)]
                public string Gop { get; set; }

                /// <summary>
                /// <para>The height of the transcoded video. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Height ≥ 128</description></item>
                /// <item><description>max(Height, Width) ≤ 2560</description></item>
                /// <item><description>min(Height, Width) ≤ 1440</description></item>
                /// </list>
                /// <remarks>
                /// <para>The resolution of an H.265 Narrowband HD template must not exceed 1280×720.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>720</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

                /// <summary>
                /// <para>The encoding profile. A specific set of encoding features supported by the video. Generally, a larger value indicates better video quality but higher resource consumption for encoding and decoding. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: baseline. Suitable for mobile devices.</description></item>
                /// <item><description>2: main. Suitable for standard resolution devices.</description></item>
                /// <item><description>3: high. Suitable for high resolution devices.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The width of the transcoded video. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Width ≥ 128</description></item>
                /// <item><description>max(Height, Width) ≤ 2560</description></item>
                /// <item><description>min(Height, Width) ≤ 1440</description></item>
                /// </list>
                /// <remarks>
                /// <para>The resolution of an H.265 Narrowband HD template must not exceed 1280×720.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>1280</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public string Width { get; set; }

            }

        }

        /// <summary>
        /// <para>The template ID. You can obtain the ID from the <a href="https://ims.console.aliyun.com/summary">Intelligent Media Services console</a> by choosing Templates &gt; Real-time Transcoding Templates, or from the response parameters of the <a href="https://help.aliyun.com/document_detail/449217.html">Create a real-time transcoding template</a> API operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>96e8864746a0b6f3</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
