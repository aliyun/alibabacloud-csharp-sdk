// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FA258E67-09B8-4EAA-8F33-BA567834A2C3</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the transcoding template.</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public AddTemplateResponseBodyTemplate Template { get; set; }
        public class AddTemplateResponseBodyTemplate : TeaModel {
            /// <summary>
            /// <para>The audio codec configuration.</para>
            /// </summary>
            [NameInMap("Audio")]
            [Validation(Required=false)]
            public AddTemplateResponseBodyTemplateAudio Audio { get; set; }
            public class AddTemplateResponseBodyTemplateAudio : TeaModel {
                /// <summary>
                /// <para>The audio bitrate of the output file.</para>
                /// <list type="bullet">
                /// <item><description>Unit: Kbps.</description></item>
                /// <item><description>Default value: <b>128</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>500</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public string Bitrate { get; set; }

                /// <summary>
                /// <para>The number of audio channels. Default value: <b>2</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Channels")]
                [Validation(Required=false)]
                public string Channels { get; set; }

                /// <summary>
                /// <para>The audio codec format. Default value: <b>aac</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>aac</b></para>
                /// </description></item>
                /// <item><description><para><b>mp3</b></para>
                /// </description></item>
                /// <item><description><para><b>vorbis</b></para>
                /// </description></item>
                /// <item><description><para><b>flac</b></para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>aac</para>
                /// </summary>
                [NameInMap("Codec")]
                [Validation(Required=false)]
                public string Codec { get; set; }

                /// <summary>
                /// <para>The audio encoding profile. When <b>Codec</b> is set to <b>aac</b>, valid values are:</para>
                /// <list type="bullet">
                /// <item><description><para><b>aac_low</b></para>
                /// </description></item>
                /// <item><description><para><b>aac_he</b></para>
                /// </description></item>
                /// <item><description><para><b>aac_he_v2</b></para>
                /// </description></item>
                /// <item><description><para><b>aac_ld</b></para>
                /// </description></item>
                /// <item><description><para><b>aac_eld</b></para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>aac_low</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The strength of the independent denoising algorithm.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("Qscale")]
                [Validation(Required=false)]
                public string Qscale { get; set; }

                /// <summary>
                /// <para>Specifies whether to remove the audio stream.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: removes the audio stream.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: retains the audio stream.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Remove")]
                [Validation(Required=false)]
                public string Remove { get; set; }

                /// <summary>
                /// <para>The sampling rate.</para>
                /// <list type="bullet">
                /// <item><description>Unit: Hz.</description></item>
                /// <item><description>Default value: <b>44100</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>44100</para>
                /// </summary>
                [NameInMap("Samplerate")]
                [Validation(Required=false)]
                public string Samplerate { get; set; }

                /// <summary>
                /// <para>The volume details.</para>
                /// </summary>
                [NameInMap("Volume")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateAudioVolume Volume { get; set; }
                public class AddTemplateResponseBodyTemplateAudioVolume : TeaModel {
                    /// <summary>
                    /// <para>The target volume. This parameter takes effect only when Method is set to dynamic. Unit: dB. Valid values: [-70, -5]. Default value: -6.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-6</para>
                    /// </summary>
                    [NameInMap("IntegratedLoudnessTarget")]
                    [Validation(Required=false)]
                    public string IntegratedLoudnessTarget { get; set; }

                    /// <summary>
                    /// <para>The volume adjustment level.</para>
                    /// <list type="bullet">
                    /// <item><description><para>Default value: <b>-20</b>.</para>
                    /// </description></item>
                    /// <item><description><para>Unit: dB.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-20</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                    /// <summary>
                    /// <para>The fluctuation range relative to the target volume. This parameter takes effect only when Method is set to dynamic. Unit: dB. Valid values: [1, 20]. Default value: 8.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8</para>
                    /// </summary>
                    [NameInMap("LoudnessRangeTarget")]
                    [Validation(Required=false)]
                    public string LoudnessRangeTarget { get; set; }

                    /// <summary>
                    /// <para>The volume adjustment method. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>auto</b>: automatic adjustment</description></item>
                    /// <item><description><b>dynamic</b>: dynamic adjustment</description></item>
                    /// <item><description><b>linear</b>: linear adjustment</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>auto</para>
                    /// </summary>
                    [NameInMap("Method")]
                    [Validation(Required=false)]
                    public string Method { get; set; }

                    /// <summary>
                    /// <para>The volume adjustment coefficient. This parameter takes effect only when Method is set to adaptive. Valid values: [0, 1]. Default value: 0.9.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.9</para>
                    /// </summary>
                    [NameInMap("PeakLevel")]
                    [Validation(Required=false)]
                    public string PeakLevel { get; set; }

                    /// <summary>
                    /// <para>The Peak Volume. This parameter takes effect only when Method is set to dynamic. Unit: dB. Valid values: [-9, 0]. Default value: -1.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-1</para>
                    /// </summary>
                    [NameInMap("TruePeak")]
                    [Validation(Required=false)]
                    public string TruePeak { get; set; }

                }

            }

            /// <summary>
            /// <para>The container.</para>
            /// </summary>
            [NameInMap("Container")]
            [Validation(Required=false)]
            public AddTemplateResponseBodyTemplateContainer Container { get; set; }
            public class AddTemplateResponseBodyTemplateContainer : TeaModel {
                /// <summary>
                /// <para>The container format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mp4</para>
                /// </summary>
                [NameInMap("Format")]
                [Validation(Required=false)]
                public string Format { get; set; }

            }

            /// <summary>
            /// <para>The ID of the transcoding template. Save this ID for subsequent calls to other related API operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16f01ad6175e4230ac42bb5182cd****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The transcoding muxing configuration.</para>
            /// </summary>
            [NameInMap("MuxConfig")]
            [Validation(Required=false)]
            public AddTemplateResponseBodyTemplateMuxConfig MuxConfig { get; set; }
            public class AddTemplateResponseBodyTemplateMuxConfig : TeaModel {
                /// <summary>
                /// <para>The muxing configuration for GIF.</para>
                /// </summary>
                [NameInMap("Gif")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateMuxConfigGif Gif { get; set; }
                public class AddTemplateResponseBodyTemplateMuxConfigGif : TeaModel {
                    /// <summary>
                    /// <para>The color dithering method for the palette. Valid values: sierra and bayer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sierra</para>
                    /// </summary>
                    [NameInMap("DitherMode")]
                    [Validation(Required=false)]
                    public string DitherMode { get; set; }

                    /// <summary>
                    /// <para>The pause duration of the last frame. Unit: centiseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("FinalDelay")]
                    [Validation(Required=false)]
                    public string FinalDelay { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to use a custom palette.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsCustomPalette")]
                    [Validation(Required=false)]
                    public string IsCustomPalette { get; set; }

                    /// <summary>
                    /// <para>The number of loops.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("Loop")]
                    [Validation(Required=false)]
                    public string Loop { get; set; }

                }

                /// <summary>
                /// <para>The segment configuration.</para>
                /// </summary>
                [NameInMap("Segment")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateMuxConfigSegment Segment { get; set; }
                public class AddTemplateResponseBodyTemplateMuxConfigSegment : TeaModel {
                    /// <summary>
                    /// <para>The segment duration. Unit: seconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Duration")]
                    [Validation(Required=false)]
                    public string Duration { get; set; }

                }

                /// <summary>
                /// <para>The muxing configuration for WebP.</para>
                /// </summary>
                [NameInMap("Webp")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateMuxConfigWebp Webp { get; set; }
                public class AddTemplateResponseBodyTemplateMuxConfigWebp : TeaModel {
                    /// <summary>
                    /// <para>The number of loops.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("Loop")]
                    [Validation(Required=false)]
                    public string Loop { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mps-example</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the template.</para>
            /// <list type="bullet">
            /// <item><description><para><b>Normal</b>: The template is normal.</para>
            /// </description></item>
            /// <item><description><para><b>Deleted</b>: The template is deleted.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The general transcoding configuration.</para>
            /// </summary>
            [NameInMap("TransConfig")]
            [Validation(Required=false)]
            public AddTemplateResponseBodyTemplateTransConfig TransConfig { get; set; }
            public class AddTemplateResponseBodyTemplateTransConfig : TeaModel {
                /// <summary>
                /// <para>The resolution adjustment method. Default value: <b>none</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>rescale</b>: stretches the video to fit the resolution.</para>
                /// </description></item>
                /// <item><description><para><b>crop</b>: crops the video in batches.</para>
                /// </description></item>
                /// <item><description><para><b>none</b>: makes no changes.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>rescale</para>
                /// </summary>
                [NameInMap("AdjDarMethod")]
                [Validation(Required=false)]
                public string AdjDarMethod { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the audio bitrate. If the output audio bitrate is greater than the source audio bitrate, the output audio bitrate is considered equal to the source audio bitrate, and the specified audio bitrate parameter does not take effect. The priority of this parameter is lower than that of IsCheckAudioBitrateFail.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: checks the audio bitrate.</description></item>
                /// <item><description><b>false</b>: does not check the audio bitrate.</description></item>
                /// <item><description>Default value:<list type="bullet">
                /// <item><description>false if the parameter is empty and the codec is different from that of the input source.</description></item>
                /// <item><description>true if the parameter is empty and the codec is the same as that of the input source.</description></item>
                /// </list>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckAudioBitrate")]
                [Validation(Required=false)]
                public string IsCheckAudioBitrate { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the audio bitrate. If the output audio bitrate is greater than the source audio bitrate, the priority of this parameter is higher than that of <b>IsCheckAudioBitrate</b>.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: skips transcoding.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: does not check the audio bitrate.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckAudioBitrateFail")]
                [Validation(Required=false)]
                public string IsCheckAudioBitrateFail { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the resolution. If the output resolution is greater than the input resolution in width or height, the output resolution is set to the input resolution.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: checks the resolution.</description></item>
                /// <item><description><b>false</b>: does not check the resolution.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckReso")]
                [Validation(Required=false)]
                public string IsCheckReso { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the resolution. If the output resolution is greater than the input resolution in width or height, a transcoding failure is returned.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: checks the resolution.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: does not check the resolution.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckResoFail")]
                [Validation(Required=false)]
                public string IsCheckResoFail { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the video bitrate. If the output video bitrate is greater than the input video bitrate, the output video bitrate is set to the input video bitrate.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: checks the video bitrate.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: does not check the video bitrate.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckVideoBitrate")]
                [Validation(Required=false)]
                public string IsCheckVideoBitrate { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the video bitrate. If the output video bitrate is greater than the source video bitrate, the priority of this parameter is higher than that of IsCheckVideoBitrate.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: skips transcoding.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: does not check the video bitrate.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCheckVideoBitrateFail")]
                [Validation(Required=false)]
                public string IsCheckVideoBitrateFail { get; set; }

                /// <summary>
                /// <para>The transcoding mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>onepass</b></para>
                /// </description></item>
                /// <item><description><para><b>twopass</b></para>
                /// </description></item>
                /// <item><description><para><b>CBR</b></para>
                /// </description></item>
                /// <item><description><para>Default value: <b>onepass</b></para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>onepass</para>
                /// </summary>
                [NameInMap("TransMode")]
                [Validation(Required=false)]
                public string TransMode { get; set; }

            }

            /// <summary>
            /// <para>The video codec configuration.</para>
            /// </summary>
            [NameInMap("Video")]
            [Validation(Required=false)]
            public AddTemplateResponseBodyTemplateVideo Video { get; set; }
            public class AddTemplateResponseBodyTemplateVideo : TeaModel {
                /// <summary>
                /// <para>The bitrate of the output file. Unit: Kbps.</para>
                /// 
                /// <b>Example:</b>
                /// <para>500</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public string Bitrate { get; set; }

                /// <summary>
                /// <para>The video bitrate range.</para>
                /// </summary>
                [NameInMap("BitrateBnd")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateVideoBitrateBnd BitrateBnd { get; set; }
                public class AddTemplateResponseBodyTemplateVideoBitrateBnd : TeaModel {
                    /// <summary>
                    /// <para>The maximum bitrate.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1500</para>
                    /// </summary>
                    [NameInMap("Max")]
                    [Validation(Required=false)]
                    public string Max { get; set; }

                    /// <summary>
                    /// <para>The minimum bitrate.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>800</para>
                    /// </summary>
                    [NameInMap("Min")]
                    [Validation(Required=false)]
                    public string Min { get; set; }

                }

                /// <summary>
                /// <para>The buffer size.</para>
                /// <list type="bullet">
                /// <item><description>Default value: <b>6000</b>.</description></item>
                /// <item><description>Unit: KB.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>6000</para>
                /// </summary>
                [NameInMap("Bufsize")]
                [Validation(Required=false)]
                public string Bufsize { get; set; }

                /// <summary>
                /// <para>The codec format. Valid values: H.264, H.265, GIF, and WEBP. Default value: <b>H.264</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>H.264</para>
                /// </summary>
                [NameInMap("Codec")]
                [Validation(Required=false)]
                public string Codec { get; set; }

                /// <summary>
                /// <para>The constant rate factor (CRF) for bitrate and quality control. Default value: When the encoding format is H.264, the default value is <b>23</b>. When the encoding format is H.265, the default value is <b>26</b>.</para>
                /// <remarks>
                /// <para>If Crf is set, the Bitrate Settings become invalid.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>15</para>
                /// </summary>
                [NameInMap("Crf")]
                [Validation(Required=false)]
                public string Crf { get; set; }

                /// <summary>
                /// <para>The video cropping configuration. Two methods are supported:</para>
                /// <list type="bullet">
                /// <item><description><b>Automatic detection and cropping of black bars</b>: Set the value to border.</description></item>
                /// <item><description><b>Custom cropping</b>: Specify custom parameters for cropping. Parameter format: width:height:left:top. Example: 1280:800:0:140.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>border</para>
                /// </summary>
                [NameInMap("Crop")]
                [Validation(Required=false)]
                public string Crop { get; set; }

                /// <summary>
                /// <para>The video quality control level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Degrain")]
                [Validation(Required=false)]
                public string Degrain { get; set; }

                /// <summary>
                /// <para>The frame rate. Default value: the frame rate of the input file. If the frame rate of the input file exceeds 60, the value 60 is used. Unit: FPS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>25</para>
                /// </summary>
                [NameInMap("Fps")]
                [Validation(Required=false)]
                public string Fps { get; set; }

                /// <summary>
                /// <para>The maximum time interval or maximum number of frames between keyframes. When specifying the maximum time interval, the unit must be seconds. When specifying the maximum number of frames, no unit is required. Default value: <b>10s</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10s</para>
                /// </summary>
                [NameInMap("Gop")]
                [Validation(Required=false)]
                public string Gop { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the HDR to SDR conversion feature. When enabled, HDR videos are converted to SDR.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Hdr2sdr")]
                [Validation(Required=false)]
                public string Hdr2sdr { get; set; }

                /// <summary>
                /// <para>The video height.</para>
                /// <list type="bullet">
                /// <item><description>Unit: pixels.</description></item>
                /// <item><description>Default value: <b>the original video height</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>800</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable adaptive landscape and portrait mode (long and short side mode). Default value: <b>false</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: enables adaptive landscape and portrait mode.</description></item>
                /// <item><description><b>false</b>: disables adaptive landscape and portrait mode.</description></item>
                /// </list>
                /// <remarks>
                /// <para>The width of the transcoded output corresponds to the long side of the input video (the height for portrait videos), and the height corresponds to the short side of the input video (the width for portrait videos).</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("LongShortMode")]
                [Validation(Required=false)]
                public string LongShortMode { get; set; }

                /// <summary>
                /// <para>The maximum frame rate.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("MaxFps")]
                [Validation(Required=false)]
                public string MaxFps { get; set; }

                /// <summary>
                /// <para>The peak video bitrate. Unit: Kbps.</para>
                /// 
                /// <b>Example:</b>
                /// <para>500</para>
                /// </summary>
                [NameInMap("Maxrate")]
                [Validation(Required=false)]
                public string Maxrate { get; set; }

                /// <summary>
                /// <para>The Narrowband HD configuration parameters.</para>
                /// </summary>
                [NameInMap("NarrowBand")]
                [Validation(Required=false)]
                public AddTemplateResponseBodyTemplateVideoNarrowBand NarrowBand { get; set; }
                public class AddTemplateResponseBodyTemplateVideoNarrowBand : TeaModel {
                    /// <summary>
                    /// <para>The upper limit of the dynamic bitrate. After this parameter is set, the average bitrate falls within the range of (0, 1000000].</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3000</para>
                    /// </summary>
                    [NameInMap("Abrmax")]
                    [Validation(Required=false)]
                    public float? Abrmax { get; set; }

                    /// <summary>
                    /// <para>The maximum multiplier for the upper bitrate limit. After this parameter is set, abrmax does not exceed x times the bitrate of the source video. Valid values: (0, 1.0].</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("MaxAbrRatio")]
                    [Validation(Required=false)]
                    public float? MaxAbrRatio { get; set; }

                    /// <summary>
                    /// <para>The Narrowband HD version. Valid value: 1.0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("Version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

                /// <summary>
                /// <para>The video padding configuration. Parameter format: width:height:left:top.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1280:800:0:140</para>
                /// </summary>
                [NameInMap("Pad")]
                [Validation(Required=false)]
                public string Pad { get; set; }

                /// <summary>
                /// <para>The video pixel format. Valid values include standard pixel formats such as yuv420p and yuvj420p. Default value: <b>yuv420p</b> or <b>the original pixel format</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yuv420p</para>
                /// </summary>
                [NameInMap("PixFmt")]
                [Validation(Required=false)]
                public string PixFmt { get; set; }

                /// <summary>
                /// <para>The video algorithm preset. Default value: <b>medium</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>veryfast</b>: ultra-fast</para>
                /// </description></item>
                /// <item><description><para><b>fast</b>: fast</para>
                /// </description></item>
                /// <item><description><para><b>medium</b>: medium</para>
                /// </description></item>
                /// <item><description><para><b>slow</b>: slow</para>
                /// </description></item>
                /// <item><description><para><b>slower</b>: ultra-slow</para>
                /// </description></item>
                /// </list>
                /// <remarks>
                /// <para>This parameter is supported only by H.264.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>fast</para>
                /// </summary>
                [NameInMap("Preset")]
                [Validation(Required=false)]
                public string Preset { get; set; }

                /// <summary>
                /// <para>The encoding profile.</para>
                /// <list type="bullet">
                /// <item><description><para><b>baseline</b>: suitable for mobile devices.</para>
                /// </description></item>
                /// <item><description><para><b>main</b>: suitable for standard-definition devices.</para>
                /// </description></item>
                /// <item><description><para><b>high</b>: suitable for high resolution devices.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>high</b>.</para>
                /// </description></item>
                /// </list>
                /// <para>Best Practices: If you have multiple resolutions, set the lowest resolution to baseline to ensure playback on low-end devices. Set other resolutions to main or high.</para>
                /// <remarks>
                /// <para>This parameter is supported only by H.264.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>high</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The strength of the independent denoising algorithm.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Qscale")]
                [Validation(Required=false)]
                public string Qscale { get; set; }

                /// <summary>
                /// <para>Specifies whether to remove the video stream.</para>
                /// <list type="bullet">
                /// <item><description><para><b>true</b>: removes the video stream.</para>
                /// </description></item>
                /// <item><description><para><b>false</b>: retains the video stream.</para>
                /// </description></item>
                /// <item><description><para>Default value: <b>false</b>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Remove")]
                [Validation(Required=false)]
                public string Remove { get; set; }

                /// <summary>
                /// <para>The priority of resolution adjustment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ResoPriority")]
                [Validation(Required=false)]
                public string ResoPriority { get; set; }

                /// <summary>
                /// <para>The scan mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>interlaced</b>: interlaced scanning</para>
                /// </description></item>
                /// <item><description><para><b>progressive</b>: progressive scanning</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>interlaced</para>
                /// </summary>
                [NameInMap("ScanMode")]
                [Validation(Required=false)]
                public string ScanMode { get; set; }

                /// <summary>
                /// <para>The video width.</para>
                /// <list type="bullet">
                /// <item><description>Default value: <b>the original video width</b>.</description></item>
                /// <item><description>Unit: pixels.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>256</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public string Width { get; set; }

            }

        }

    }

}
