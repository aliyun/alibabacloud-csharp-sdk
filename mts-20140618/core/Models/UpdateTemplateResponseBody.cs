// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5E4FB22E-B9EA-4E24-8FFC-B407EA71QW21</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The transcoding template type.</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public UpdateTemplateResponseBodyTemplate Template { get; set; }
        public class UpdateTemplateResponseBodyTemplate : TeaModel {
            /// <summary>
            /// <para>The audio codec configuration.</para>
            /// </summary>
            [NameInMap("Audio")]
            [Validation(Required=false)]
            public UpdateTemplateResponseBodyTemplateAudio Audio { get; set; }
            public class UpdateTemplateResponseBodyTemplateAudio : TeaModel {
                /// <summary>
                /// <para>The audio bitrate of the output file.</para>
                /// <list type="bullet">
                /// <item><description>Valid values: <b>[8,1000]</b>.</description></item>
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
                /// <para>The audio encoding preset. Valid values when <b>Codec</b> is set to <b>aac</b>:</para>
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
                /// <para>The intensity of the independent denoising algorithm.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Qscale")]
                [Validation(Required=false)]
                public string Qscale { get; set; }

                /// <summary>
                /// <para>Specifies whether to delete the audio stream.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Deletes the audio stream.</description></item>
                /// <item><description><b>false</b>: Retains the audio stream.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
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
                /// <para>The volume control settings.</para>
                /// </summary>
                [NameInMap("Volume")]
                [Validation(Required=false)]
                public UpdateTemplateResponseBodyTemplateAudioVolume Volume { get; set; }
                public class UpdateTemplateResponseBodyTemplateAudioVolume : TeaModel {
                    /// <summary>
                    /// <para>The target integrated loudness.</para>
                    /// <list type="bullet">
                    /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
                    /// <item><description>Unit: dB.</description></item>
                    /// <item><description>Valid values: [-70,-5].</description></item>
                    /// <item><description>Default value: -6.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-6</para>
                    /// </summary>
                    [NameInMap("IntegratedLoudnessTarget")]
                    [Validation(Required=false)]
                    public string IntegratedLoudnessTarget { get; set; }

                    /// <summary>
                    /// <para>The volume increase relative to the input audio.</para>
                    /// <list type="bullet">
                    /// <item><description>This parameter takes effect only when Method is set to linear.</description></item>
                    /// <item><description>Unit: dB.</description></item>
                    /// <item><description>Valid values: up to 20 dB.</description></item>
                    /// <item><description>Default value: -20 dB.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-20</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                    /// <summary>
                    /// <para>The loudness range relative to the target volume.</para>
                    /// <list type="bullet">
                    /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
                    /// <item><description>Unit: dB.</description></item>
                    /// <item><description>Valid values: [1,20].</description></item>
                    /// <item><description>Default value: 8.</description></item>
                    /// </list>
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
                    /// <item><description><para><b>auto</b>: automatic adjustment.</para>
                    /// </description></item>
                    /// <item><description><para><b>dynamic</b>: dynamic adjustment.</para>
                    /// </description></item>
                    /// <item><description><para><b>linear</b>: linear adjustment.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>auto</para>
                    /// </summary>
                    [NameInMap("Method")]
                    [Validation(Required=false)]
                    public string Method { get; set; }

                    /// <summary>
                    /// <para>The volume adjustment coefficient.</para>
                    /// <para>This parameter takes effect only when Method is set to adaptive.</para>
                    /// <para>Valid values: [0,1].</para>
                    /// <para>Default value: 0.9.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.9</para>
                    /// </summary>
                    [NameInMap("PeakLevel")]
                    [Validation(Required=false)]
                    public string PeakLevel { get; set; }

                    /// <summary>
                    /// <para>The peak volume.</para>
                    /// <list type="bullet">
                    /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
                    /// <item><description>Unit: dB.</description></item>
                    /// <item><description>Valid values: [-9,0].</description></item>
                    /// <item><description>Default value: -1.</description></item>
                    /// </list>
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
            public UpdateTemplateResponseBodyTemplateContainer Container { get; set; }
            public class UpdateTemplateResponseBodyTemplateContainer : TeaModel {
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
            /// <para>The transcoding template ID.</para>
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
            public UpdateTemplateResponseBodyTemplateMuxConfig MuxConfig { get; set; }
            public class UpdateTemplateResponseBodyTemplateMuxConfig : TeaModel {
                /// <summary>
                /// <para>The muxing configuration for GIF.</para>
                /// </summary>
                [NameInMap("Gif")]
                [Validation(Required=false)]
                public UpdateTemplateResponseBodyTemplateMuxConfigGif Gif { get; set; }
                public class UpdateTemplateResponseBodyTemplateMuxConfigGif : TeaModel {
                    /// <summary>
                    /// <para>The palette color dithering method. Valid values for the dithering algorithm: sierra and bayer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bayer</para>
                    /// </summary>
                    [NameInMap("DitherMode")]
                    [Validation(Required=false)]
                    public string DitherMode { get; set; }

                    /// <summary>
                    /// <para>The pause duration of the last frame. Unit: milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("FinalDelay")]
                    [Validation(Required=false)]
                    public string FinalDelay { get; set; }

                    /// <summary>
                    /// <para>The custom palette feature.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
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
                public UpdateTemplateResponseBodyTemplateMuxConfigSegment Segment { get; set; }
                public class UpdateTemplateResponseBodyTemplateMuxConfigSegment : TeaModel {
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
                public UpdateTemplateResponseBodyTemplateMuxConfigWebp Webp { get; set; }
                public class UpdateTemplateResponseBodyTemplateMuxConfigWebp : TeaModel {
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
            /// <para>The template name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MPS-example</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the template.</para>
            /// <list type="bullet">
            /// <item><description><para><b>Normal</b>: Normal.</para>
            /// </description></item>
            /// <item><description><para><b>Deleted</b>: Deleted.</para>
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
            public UpdateTemplateResponseBodyTemplateTransConfig TransConfig { get; set; }
            public class UpdateTemplateResponseBodyTemplateTransConfig : TeaModel {
                /// <summary>
                /// <para>The resolution rewriting method. Default value: <b>none</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>rescale: range stretching</para>
                /// </description></item>
                /// <item><description><para>crop: batch cropping</para>
                /// </description></item>
                /// <item><description><para>none: no change.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>none</para>
                /// </summary>
                [NameInMap("AdjDarMethod")]
                [Validation(Required=false)]
                public string AdjDarMethod { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the audio bitrate. If the output audio bitrate is greater than the source audio bitrate, the output audio bitrate is considered equal to the source audio bitrate, and the specified audio bitrate parameter does not take effect. The priority of this parameter is lower than that of IsCheckAudioBitrateFail.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the audio bitrate.</description></item>
                /// <item><description><b>false</b>: Does not check the audio bitrate.</description></item>
                /// <item><description>Default value:<list type="bullet">
                /// <item><description>If the parameter is empty and the codec is different from that of the input source: false.</description></item>
                /// <item><description>If the parameter is empty and the codec is the same as that of the input source: true.</description></item>
                /// </list>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckAudioBitrate")]
                [Validation(Required=false)]
                public string IsCheckAudioBitrate { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the audio bitrate. The priority of this parameter is higher than that of IsCheckAudioBitrate.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the audio bitrate.</description></item>
                /// <item><description><b>false</b>: Does not check the audio bitrate.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckAudioBitrateFail")]
                [Validation(Required=false)]
                public string IsCheckAudioBitrateFail { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the resolution. If the output resolution is greater than the input resolution (based on width or height), the output resolution is set to the input resolution.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the resolution.</description></item>
                /// <item><description><b>false</b>: Does not check the resolution.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckReso")]
                [Validation(Required=false)]
                public string IsCheckReso { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the resolution. If the output resolution is greater than the input resolution (based on width or height), a transcoding failure is returned.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the resolution.</description></item>
                /// <item><description><b>false</b>: Does not check the resolution.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckResoFail")]
                [Validation(Required=false)]
                public string IsCheckResoFail { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the video bitrate. If the output video bitrate is greater than the input video bitrate, the output video bitrate is set to the input video bitrate.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the video bitrate.</description></item>
                /// <item><description><b>false</b>: Does not check the video bitrate.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckVideoBitrate")]
                [Validation(Required=false)]
                public string IsCheckVideoBitrate { get; set; }

                /// <summary>
                /// <para>Specifies whether to check the video bitrate. The priority of this parameter is higher than that of IsCheckVideoBitrate.</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Checks the video bitrate.</description></item>
                /// <item><description><b>false</b>: Does not check the video bitrate.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCheckVideoBitrateFail")]
                [Validation(Required=false)]
                public string IsCheckVideoBitrateFail { get; set; }

                /// <summary>
                /// <para>The transcoding mode. Default value: <b>onepass</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>onepass</b></para>
                /// </description></item>
                /// <item><description><para><b>twopass</b></para>
                /// </description></item>
                /// <item><description><para><b>CBR</b></para>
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
            public UpdateTemplateResponseBodyTemplateVideo Video { get; set; }
            public class UpdateTemplateResponseBodyTemplateVideo : TeaModel {
                /// <summary>
                /// <para>The average video bitrate. Unit: Kbps.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public string Bitrate { get; set; }

                /// <summary>
                /// <para>The average video bitrate range.</para>
                /// </summary>
                [NameInMap("BitrateBnd")]
                [Validation(Required=false)]
                public UpdateTemplateResponseBodyTemplateVideoBitrateBnd BitrateBnd { get; set; }
                public class UpdateTemplateResponseBodyTemplateVideoBitrateBnd : TeaModel {
                    /// <summary>
                    /// <para>The maximum total bitrate. Unit: Kbps.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>500</para>
                    /// </summary>
                    [NameInMap("Max")]
                    [Validation(Required=false)]
                    public string Max { get; set; }

                    /// <summary>
                    /// <para>The minimum total bitrate. Unit: Kbps.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("Min")]
                    [Validation(Required=false)]
                    public string Min { get; set; }

                }

                /// <summary>
                /// <para>The buffer size.</para>
                /// <list type="bullet">
                /// <item><description>Unit: Kb.</description></item>
                /// <item><description>Default value: <b>6000</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>6000</para>
                /// </summary>
                [NameInMap("Bufsize")]
                [Validation(Required=false)]
                public string Bufsize { get; set; }

                /// <summary>
                /// <para>The codec format. Default value: <b>H.264</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>H.264</para>
                /// </summary>
                [NameInMap("Codec")]
                [Validation(Required=false)]
                public string Codec { get; set; }

                /// <summary>
                /// <para>The constant rate factor (CRF) for bitrate and quality control.</para>
                /// <list type="bullet">
                /// <item><description>Default value: If the encoding format is H.264, the default value is <b>23</b>. If the encoding format is H.265, the default value is <b>26</b>.</description></item>
                /// <item><description>If Crf is specified, the Bitrate parameter becomes invalid.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>15</para>
                /// </summary>
                [NameInMap("Crf")]
                [Validation(Required=false)]
                public string Crf { get; set; }

                /// <summary>
                /// <para>The video cropping mode. Two modes are supported:</para>
                /// <list type="bullet">
                /// <item><description><b>Automatic black border detection and cropping</b>: Set the value to &quot;border&quot;.</description></item>
                /// <item><description><b>Custom cropping</b>: Crop the video by using a custom format. Parameter format: width:height:left:top. Example: 1280:800:0:140.</description></item>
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
                /// <para>The frame rate.</para>
                /// <list type="bullet">
                /// <item><description>If the frame rate of the input file exceeds 60, the value 60 is used.</description></item>
                /// <item><description>Default value: <b>the frame rate of the input file</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>25</para>
                /// </summary>
                [NameInMap("Fps")]
                [Validation(Required=false)]
                public string Fps { get; set; }

                /// <summary>
                /// <para>The maximum number of frames between keyframes. Default value: <b>250</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Gop")]
                [Validation(Required=false)]
                public string Gop { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the HDR to SDR conversion feature. When enabled, HDR videos are converted to SDR videos.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Hdr2sdr")]
                [Validation(Required=false)]
                public string Hdr2sdr { get; set; }

                /// <summary>
                /// <para>The height.</para>
                /// <list type="bullet">
                /// <item><description>Unit: px.</description></item>
                /// <item><description>Default value: <b>the original height of the video</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>800</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the adaptive landscape and portrait mode (long and short edge mode).</para>
                /// <list type="bullet">
                /// <item><description>The width of the transcoded output corresponds to the long edge of the input video (the height for portrait videos), and the height corresponds to the short edge (the width for portrait videos).</description></item>
                /// <item><description><b>true</b>: Enabled.</description></item>
                /// <item><description><b>false</b>: Disabled.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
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
                /// <para>The Narrowband HD settings.</para>
                /// </summary>
                [NameInMap("NarrowBand")]
                [Validation(Required=false)]
                public UpdateTemplateResponseBodyTemplateVideoNarrowBand NarrowBand { get; set; }
                public class UpdateTemplateResponseBodyTemplateVideoNarrowBand : TeaModel {
                    /// <summary>
                    /// <para>The maximum dynamic bitrate. After this parameter is specified, the average bitrate ranges within (0, 1000000].</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3000</para>
                    /// </summary>
                    [NameInMap("Abrmax")]
                    [Validation(Required=false)]
                    public float? Abrmax { get; set; }

                    /// <summary>
                    /// <para>The maximum multiplier for the upper bitrate limit. After this parameter is specified, the abrmax value does not exceed X times the bitrate of the source video. Valid values: (0, 1.0].</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("MaxAbrRatio")]
                    [Validation(Required=false)]
                    public float? MaxAbrRatio { get; set; }

                    /// <summary>
                    /// <para>The Narrowband HD version. Valid values: 1.0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("Version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

                /// <summary>
                /// <para>The black border padding for the video.  </para>
                /// <list type="bullet">
                /// <item><description><para>Parameter format: width:height:left:top.</para>
                /// </description></item>
                /// <item><description><para>Example: 1280:800:0:140.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1280:800:0:140</para>
                /// </summary>
                [NameInMap("Pad")]
                [Validation(Required=false)]
                public string Pad { get; set; }

                /// <summary>
                /// <para>The video color format. Valid values: standard color formats such as yuv420p and yuvj420p.</para>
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
                /// <item><description><para><b>veryfast</b>: ultra fast.</para>
                /// </description></item>
                /// <item><description><para><b>fast</b>: fast.</para>
                /// </description></item>
                /// <item><description><para><b>medium</b>: medium.</para>
                /// </description></item>
                /// <item><description><para><b>slow</b>: slow.</para>
                /// </description></item>
                /// <item><description><para><b>slower</b>: ultra slow.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("Preset")]
                [Validation(Required=false)]
                public string Preset { get; set; }

                /// <summary>
                /// <para>The encoding profile.</para>
                /// <list type="bullet">
                /// <item><description><b>baseline</b>: For mobile devices.</description></item>
                /// <item><description><b>main</b>: For standard-resolution devices.</description></item>
                /// <item><description><b>high</b>: For high-resolution devices.</description></item>
                /// <item><description>Default value: <b>high</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>high</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The intensity of the independent denoising algorithm.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Qscale")]
                [Validation(Required=false)]
                public string Qscale { get; set; }

                /// <summary>
                /// <para>Specifies whether to delete the video stream.	</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Deletes the video stream.</description></item>
                /// <item><description><b>false</b>: Retains the video stream.</description></item>
                /// <item><description>Default value: <b>false</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Remove")]
                [Validation(Required=false)]
                public string Remove { get; set; }

                /// <summary>
                /// <para>The resolution adjustment priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ResoPriority")]
                [Validation(Required=false)]
                public string ResoPriority { get; set; }

                /// <summary>
                /// <para>The scan mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>interlaced</b>: interlaced scan.</para>
                /// </description></item>
                /// <item><description><para><b>progressive</b>: progressive scan.</para>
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
                /// <item><description>Unit: px.</description></item>
                /// <item><description>Default value: <b>the original width of the video</b>.</description></item>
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
