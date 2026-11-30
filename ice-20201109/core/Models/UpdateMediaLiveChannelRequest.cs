// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateMediaLiveChannelRequest : TeaModel {
        /// <summary>
        /// <para>The audio settings.</para>
        /// </summary>
        [NameInMap("AudioSettings")]
        [Validation(Required=false)]
        public List<UpdateMediaLiveChannelRequestAudioSettings> AudioSettings { get; set; }
        public class UpdateMediaLiveChannelRequestAudioSettings : TeaModel {
            /// <summary>
            /// <para>The audio codec type. If this parameter is left empty, the value is copy, which means the source codec is used.
            /// Valid values: aac and libfdk_aac.</para>
            /// 
            /// <b>Example:</b>
            /// <para>libfdk_aac</para>
            /// </summary>
            [NameInMap("AudioCodec")]
            [Validation(Required=false)]
            public string AudioCodec { get; set; }

            /// <summary>
            /// <para>The audio codec settings.</para>
            /// </summary>
            [NameInMap("AudioCodecSetting")]
            [Validation(Required=false)]
            public UpdateMediaLiveChannelRequestAudioSettingsAudioCodecSetting AudioCodecSetting { get; set; }
            public class UpdateMediaLiveChannelRequestAudioSettingsAudioCodecSetting : TeaModel {
                /// <summary>
                /// <para>The audio bitrate. Unit: bit/s. Valid values: 8000 to 1000000. The value must be divisible by 1000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200000</para>
                /// </summary>
                [NameInMap("Bitrate")]
                [Validation(Required=false)]
                public int? Bitrate { get; set; }

                /// <summary>
                /// <para>The audio codec profile.
                /// When the codec is aac, valid values are AAC-LOW and AAC-MAIN.
                /// When the codec is libfdk_aac, valid values are AAC-LOW, AAC-HE, and AAC-HEV2.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAC-LOW</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The audio sample rate. Unit: Hz. Valid values: 22050, 32000, 44100, 48000, and 96000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>44100</para>
                /// </summary>
                [NameInMap("SampleRate")]
                [Validation(Required=false)]
                public int? SampleRate { get; set; }

            }

            /// <summary>
            /// <para>The audio selector name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a1</para>
            /// </summary>
            [NameInMap("AudioSelectorName")]
            [Validation(Required=false)]
            public string AudioSelectorName { get; set; }

            /// <summary>
            /// <para>The ISO 639-2 language code. The code is 3 characters in length.
            /// If the output corresponding to the audio track selected by the selector has a language code, the language code of the selector takes precedence. If the audio track selected by the selector does not have a language code or no audio track matches the selector, this language code is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eng</para>
            /// </summary>
            [NameInMap("LanguageCode")]
            [Validation(Required=false)]
            public string LanguageCode { get; set; }

            /// <summary>
            /// <para>The language name. This parameter is valid only for RTMP inputs and specifies the Name tag used by the output.
            /// The value can be up to 32 characters in length and supports the following character types:</para>
            /// <list type="bullet">
            /// <item><description>Unicode letters of various languages: including Latin letters (such as English and French), Chinese, Arabic, and letters of other languages.</description></item>
            /// <item><description>Digits: 0 to 9. </description></item>
            /// <item><description>Underscores (_) </description></item>
            /// <item><description>Hyphens (-)</description></item>
            /// <item><description>Spaces: spaces can appear in the middle of the value, but not at the beginning or end.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>English</para>
            /// </summary>
            [NameInMap("LanguageName")]
            [Validation(Required=false)]
            public string LanguageName { get; set; }

            /// <summary>
            /// <para>The audio setting name. The name can contain letters, digits, hyphens (-), and underscores (_). The name can be up to 64 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audio1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The channel ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SEGK5KA6KYKAWQQH</para>
        /// </summary>
        [NameInMap("ChannelId")]
        [Validation(Required=false)]
        public string ChannelId { get; set; }

        /// <summary>
        /// <para>The input attachment settings.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("InputAttachments")]
        [Validation(Required=false)]
        public List<UpdateMediaLiveChannelRequestInputAttachments> InputAttachments { get; set; }
        public class UpdateMediaLiveChannelRequestInputAttachments : TeaModel {
            /// <summary>
            /// <para>The audio selector list.</para>
            /// </summary>
            [NameInMap("AudioSelectors")]
            [Validation(Required=false)]
            public List<UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectors> AudioSelectors { get; set; }
            public class UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectors : TeaModel {
                /// <summary>
                /// <para>The language selector.</para>
                /// </summary>
                [NameInMap("AudioLanguageSelection")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioLanguageSelection AudioLanguageSelection { get; set; }
                public class UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioLanguageSelection : TeaModel {
                    /// <summary>
                    /// <para>The ISO 639-2 language code. The code is 3 characters in length.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eng</para>
                    /// </summary>
                    [NameInMap("LanguageCode")]
                    [Validation(Required=false)]
                    public string LanguageCode { get; set; }

                }

                /// <summary>
                /// <para>The PID selector.</para>
                /// </summary>
                [NameInMap("AudioPidSelection")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioPidSelection AudioPidSelection { get; set; }
                public class UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioPidSelection : TeaModel {
                    /// <summary>
                    /// <para>The PID of the input source stream.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("Pid")]
                    [Validation(Required=false)]
                    public long? Pid { get; set; }

                }

                /// <summary>
                /// <para>The track selector.</para>
                /// </summary>
                [NameInMap("AudioTrackSelection")]
                [Validation(Required=false)]
                public List<UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioTrackSelection> AudioTrackSelection { get; set; }
                public class UpdateMediaLiveChannelRequestInputAttachmentsAudioSelectorsAudioTrackSelection : TeaModel {
                    /// <summary>
                    /// <para>The track ID of the input source stream. The value starts from 1.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("TrackId")]
                    [Validation(Required=false)]
                    public long? TrackId { get; set; }

                }

                /// <summary>
                /// <para>The audio selector name. The name can contain letters, digits, hyphens (-), and underscores (_). The name can be up to 64 characters in length.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>myselector</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The ID of the attached input.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>myinput</para>
            /// </summary>
            [NameInMap("InputId")]
            [Validation(Required=false)]
            public string InputId { get; set; }

            /// <summary>
            /// <para>The language name. This parameter is valid only for RTMP inputs and specifies the Name tag used by the output.
            /// The value can be up to 32 characters in length and supports the following character types:</para>
            /// <list type="bullet">
            /// <item><description>Unicode letters of various languages: including Latin letters (such as English and French), Chinese, Arabic, and letters of other languages.</description></item>
            /// <item><description>Digits: 0 to 9. </description></item>
            /// <item><description>Underscores (_) </description></item>
            /// <item><description>Hyphens (-)</description></item>
            /// <item><description>Spaces: spaces can appear in the middle of the value, but not at the beginning or end.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>English</para>
            /// </summary>
            [NameInMap("LanguageName")]
            [Validation(Required=false)]
            public string LanguageName { get; set; }

        }

        /// <summary>
        /// <para>The channel name. The name can contain letters, digits, hyphens (-), and underscores (_). The name can be up to 64 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mych</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The output group configuration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OutputGroups")]
        [Validation(Required=false)]
        public List<UpdateMediaLiveChannelRequestOutputGroups> OutputGroups { get; set; }
        public class UpdateMediaLiveChannelRequestOutputGroups : TeaModel {
            /// <summary>
            /// <para>The output group settings when the output group type is MediaPackage.</para>
            /// </summary>
            [NameInMap("MediaPackageGroupSetting")]
            [Validation(Required=false)]
            public UpdateMediaLiveChannelRequestOutputGroupsMediaPackageGroupSetting MediaPackageGroupSetting { get; set; }
            public class UpdateMediaLiveChannelRequestOutputGroupsMediaPackageGroupSetting : TeaModel {
                /// <summary>
                /// <para>The ChannelName of the referenced MediaPackage.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>myPackageChannel</para>
                /// </summary>
                [NameInMap("ChannelName")]
                [Validation(Required=false)]
                public string ChannelName { get; set; }

                /// <summary>
                /// <para>The GroupName of the referenced MediaPackage.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>myPackageGroup</para>
                /// </summary>
                [NameInMap("GroupName")]
                [Validation(Required=false)]
                public string GroupName { get; set; }

            }

            /// <summary>
            /// <para>The output group name. The name can contain letters, digits, hyphens (-), and underscores (_). The name can be up to 64 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>group1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The output list settings.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Outputs")]
            [Validation(Required=false)]
            public List<UpdateMediaLiveChannelRequestOutputGroupsOutputs> Outputs { get; set; }
            public class UpdateMediaLiveChannelRequestOutputGroupsOutputs : TeaModel {
                /// <summary>
                /// <para>The list of referenced audio setting names.</para>
                /// </summary>
                [NameInMap("AudioSettingNames")]
                [Validation(Required=false)]
                public List<string> AudioSettingNames { get; set; }

                /// <summary>
                /// <para>The output settings when the output group type is MediaPackage.</para>
                /// </summary>
                [NameInMap("MediaPackageOutputSetting")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestOutputGroupsOutputsMediaPackageOutputSetting MediaPackageOutputSetting { get; set; }
                public class UpdateMediaLiveChannelRequestOutputGroupsOutputsMediaPackageOutputSetting : TeaModel {
                    /// <summary>
                    /// <para>The manifest audio group ID settings. By specifying AudioGroupId, you can group multiple audio tracks into the same group to facilitate track selection during playback. The ID can contain letters, digits, hyphens (-), and underscores (_). The ID can be up to 40 characters in length.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>audiogroup</para>
                    /// </summary>
                    [NameInMap("AudioGroupId")]
                    [Validation(Required=false)]
                    public string AudioGroupId { get; set; }

                    /// <summary>
                    /// <para>The manifest suffix, which is generally used for naming child m3u8 files. The suffix can contain letters, digits, hyphens (-), and underscores (_). The suffix can be up to 40 characters in length.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>480p</para>
                    /// </summary>
                    [NameInMap("NameModifier")]
                    [Validation(Required=false)]
                    public string NameModifier { get; set; }

                }

                /// <summary>
                /// <para>The media type of the output. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: audio and video.</description></item>
                /// <item><description>1: audio only. If this value is set, you cannot reference video settings.</description></item>
                /// <item><description>2: video only. If this value is set, you cannot reference audio settings.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("MediaType")]
                [Validation(Required=false)]
                public int? MediaType { get; set; }

                /// <summary>
                /// <para>The output name. The name can contain letters, digits, hyphens (-), and underscores (_). The name can be up to 64 characters in length.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>output1</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The name of the referenced video setting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>myVideo1</para>
                /// </summary>
                [NameInMap("VideoSettingName")]
                [Validation(Required=false)]
                public string VideoSettingName { get; set; }

            }

            /// <summary>
            /// <para>The output group type. Currently, only MediaPackage is supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MediaPackage</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The video settings.</para>
        /// </summary>
        [NameInMap("VideoSettings")]
        [Validation(Required=false)]
        public List<UpdateMediaLiveChannelRequestVideoSettings> VideoSettings { get; set; }
        public class UpdateMediaLiveChannelRequestVideoSettings : TeaModel {
            /// <summary>
            /// <para>The height of the video resolution. If you do not specify this parameter or set it to 0, the height is automatically scaled based on the width.
            /// Valid values:</para>
            /// <list type="bullet">
            /// <item><description>For standard transcoding: max(Width, Height) &lt; 3840 and min(Width, Height) &lt; 2160.</description></item>
            /// <item><description>For Narrowband HD transcoding: max(Width, Height) &lt; 1920 and min(Width, Height) &lt; 1080.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>720</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public int? Height { get; set; }

            /// <summary>
            /// <para>The name of the video setting. The name can contain letters, digits, hyphens (-), and underscores (_). It can be up to 64 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>video1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The video codec. Valid values: H264 and H265.</para>
            /// 
            /// <b>Example:</b>
            /// <para>H264</para>
            /// </summary>
            [NameInMap("VideoCodec")]
            [Validation(Required=false)]
            public string VideoCodec { get; set; }

            /// <summary>
            /// <para>The video codec settings.</para>
            /// </summary>
            [NameInMap("VideoCodecSetting")]
            [Validation(Required=false)]
            public UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSetting VideoCodecSetting { get; set; }
            public class UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSetting : TeaModel {
                /// <summary>
                /// <para>The video codec detail settings.</para>
                /// </summary>
                [NameInMap("CodecDetail")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingCodecDetail CodecDetail { get; set; }
                public class UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingCodecDetail : TeaModel {
                    /// <summary>
                    /// <para>The video encoding level. This parameter is not supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>H264_LEVEL_AUTO</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                    /// <summary>
                    /// <para>The H.264 encoding profile. Valid values: BASELINE, HIGH, and MAIN. Default value: MAIN. This parameter takes effect only when the H.264 encoder is used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MAIN</para>
                    /// </summary>
                    [NameInMap("Profile")]
                    [Validation(Required=false)]
                    public string Profile { get; set; }

                }

                /// <summary>
                /// <para>The video frame rate settings. If you do not specify this parameter, the frame rate settings of the source video are used.</para>
                /// </summary>
                [NameInMap("Framerate")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingFramerate Framerate { get; set; }
                public class UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingFramerate : TeaModel {
                    /// <summary>
                    /// <para>The frame rate setting mode. Valid values: SPECIFIED (fixed frame rate) and FROM_SOURCE (same as the source video).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SPECIFIED</para>
                    /// </summary>
                    [NameInMap("FramerateControl")]
                    [Validation(Required=false)]
                    public string FramerateControl { get; set; }

                    /// <summary>
                    /// <para>The denominator of the fixed frame rate. This parameter is required when the frame rate setting mode is set to SPECIFIED. Valid values: 1 to 60. The value must be divisible by the numerator.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("FramerateDenominator")]
                    [Validation(Required=false)]
                    public int? FramerateDenominator { get; set; }

                    /// <summary>
                    /// <para>The numerator of the fixed frame rate. This parameter is required when the frame rate setting mode is set to SPECIFIED. Valid values: 1 to 60. The denominator must be divisible by the numerator.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>25</para>
                    /// </summary>
                    [NameInMap("FramerateNumerator")]
                    [Validation(Required=false)]
                    public int? FramerateNumerator { get; set; }

                }

                /// <summary>
                /// <para>The video group of pictures (GOP) settings. If you do not specify this parameter, the GOP settings of the source video are used.</para>
                /// </summary>
                [NameInMap("Gop")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingGop Gop { get; set; }
                public class UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingGop : TeaModel {
                    /// <summary>
                    /// <para>The number of B-frames. Valid values: 1 to 3.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("BframesNum")]
                    [Validation(Required=false)]
                    public int? BframesNum { get; set; }

                    /// <summary>
                    /// <para>The size of the video GOP. If the length unit is SECONDS, valid values are 1 to 20. If the length unit is FRAMES, valid values are 1 to 3000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>90</para>
                    /// </summary>
                    [NameInMap("GopSize")]
                    [Validation(Required=false)]
                    public int? GopSize { get; set; }

                    /// <summary>
                    /// <para>The unit of the video GOP length. Valid values: FRAMES (frames) and SECONDS (seconds).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FRAMES</para>
                    /// </summary>
                    [NameInMap("GopSizeUnits")]
                    [Validation(Required=false)]
                    public string GopSizeUnits { get; set; }

                }

                /// <summary>
                /// <para>The video encoding rate settings. If you do not specify this parameter, the rate settings of the source video are used.</para>
                /// </summary>
                [NameInMap("Rate")]
                [Validation(Required=false)]
                public UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingRate Rate { get; set; }
                public class UpdateMediaLiveChannelRequestVideoSettingsVideoCodecSettingRate : TeaModel {
                    /// <summary>
                    /// <para>The video bitrate. Unit: bit/s. If you do not specify this parameter or set it to 0, the bitrate of the source video is used. Valid values: 50000 to 6000000. The value must be a multiple of 1000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2500000</para>
                    /// </summary>
                    [NameInMap("Bitrate")]
                    [Validation(Required=false)]
                    public int? Bitrate { get; set; }

                    /// <summary>
                    /// <para>The buffer size for video encoding. Unit: bit/s. Valid values: 100000 to 6000000. The value must be a multiple of 1000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6000000</para>
                    /// </summary>
                    [NameInMap("BufferSize")]
                    [Validation(Required=false)]
                    public int? BufferSize { get; set; }

                    /// <summary>
                    /// <para>The maximum bitrate for video encoding. Unit: bit/s. Valid values: 100000 to 6000000. The value must be a multiple of 1000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6000000</para>
                    /// </summary>
                    [NameInMap("MaxBitrate")]
                    [Validation(Required=false)]
                    public int? MaxBitrate { get; set; }

                    /// <summary>
                    /// <para>The rate control mode for video encoding. Valid values: CBR, ABR, and VBR.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ABR</para>
                    /// </summary>
                    [NameInMap("RateControlMode")]
                    [Validation(Required=false)]
                    public string RateControlMode { get; set; }

                }

            }

            /// <summary>
            /// <para>The video transcoding method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL: standard transcoding.</description></item>
            /// <item><description>NBHD: Narrowband HD transcoding.
            /// Default value: NORMAL.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("VideoCodecType")]
            [Validation(Required=false)]
            public string VideoCodecType { get; set; }

            /// <summary>
            /// <para>The width of the video resolution. If you do not specify this parameter or set it to 0, the width is automatically scaled based on the height.
            /// Valid values:</para>
            /// <list type="bullet">
            /// <item><description>For standard transcoding: max(Width, Height) &lt; 3840 and min(Width, Height) &lt; 2160.</description></item>
            /// <item><description>For Narrowband HD transcoding: max(Width, Height) &lt; 1920 and min(Width, Height) &lt; 1080.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1280</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public int? Width { get; set; }

        }

    }

}
