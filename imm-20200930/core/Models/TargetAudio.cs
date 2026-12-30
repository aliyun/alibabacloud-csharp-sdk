// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class TargetAudio : TeaModel {
        /// <summary>
        /// <para>Specifies whether to disable audio processing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Disables audio processing. The output file does not contain an audio stream.</description></item>
        /// <item><description>false: Does not disable audio processing.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DisableAudio")]
        [Validation(Required=false)]
        public bool? DisableAudio { get; set; }

        /// <summary>
        /// <para>The audio processing parameters. This parameter is invalid when the <b>TranscodeAudio</b> parameter is empty or <b>TranscodeAudio.Codec</b> is set to copy.</para>
        /// <remarks>
        /// <para>This parameter is not supported when the API is GenerateVideoPlaylist.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("FilterAudio")]
        [Validation(Required=false)]
        public TargetAudioFilterAudio FilterAudio { get; set; }
        public class TargetAudioFilterAudio : TeaModel {
            /// <summary>
            /// <para>Specifies whether to mix all audio tracks into a single track. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>false: No.</para>
            /// </description></item>
            /// <item><description><para>true: Yes.
            /// Default value: false.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Mixing")]
            [Validation(Required=false)]
            public bool? Mixing { get; set; }

        }

        /// <summary>
        /// <para>The list of audio stream index numbers in the source file to be processed. An empty value indicates that the audio stream with the smallest index number (the first audio stream) is processed. This is the default value. An index number greater than 100 indicates that all audio streams are processed.</para>
        /// <list type="bullet">
        /// <item><description>Example: <c>[0,1]</c> processes the audio streams with index numbers 0 and 1. <c>[1]</c> processes the audio stream with index number 1. <c>[101]</c> processes all audio streams.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only audio streams with existing index numbers are processed. If the audio stream corresponding to an index number does not exist, the index number is ignored.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Stream")]
        [Validation(Required=false)]
        public List<long?> Stream { get; set; }

        /// <summary>
        /// <para>The audio transcoding parameters. An empty value indicates that audio processing is disabled and the output file does not contain an audio stream.</para>
        /// <remarks>
        /// <para>Do not disable audio processing by setting this parameter to an empty value.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("TranscodeAudio")]
        [Validation(Required=false)]
        public TargetAudioTranscodeAudio TranscodeAudio { get; set; }
        public class TargetAudioTranscodeAudio : TeaModel {
            /// <summary>
            /// <para>The audio bitrate. This parameter is mutually exclusive with the <b>Quality</b> parameter. Unit: bits per second (bps). Valid values: 1000 to 10000000.</para>
            /// 
            /// <b>Example:</b>
            /// <para>64000</para>
            /// </summary>
            [NameInMap("Bitrate")]
            [Validation(Required=false)]
            public int? Bitrate { get; set; }

            /// <summary>
            /// <para>The audio bitrate option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>fixed: Always uses the specified target audio bitrate.</description></item>
            /// <item><description>adaptive: Uses the source audio bitrate if it is lower than the specified target audio bitrate.</description></item>
            /// <item><description>fall: Returns a failure if the source audio bitrate is lower than the specified target audio bitrate.</description></item>
            /// </list>
            /// <para>Default value:</para>
            /// <list type="bullet">
            /// <item><description>When the API is CreateMediaConvert, the default value is fixed.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist, the default value is adaptive.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter must be set together with the <b>Bitrate</b> parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("BitrateOption")]
            [Validation(Required=false)]
            public string BitrateOption { get; set; }

            /// <summary>
            /// <para>The audio sampling bit depth. Valid values: 16 and 24.</para>
            /// <remarks>
            /// <para>Notice: This parameter is valid only when <b>Codec</b> is set to flac.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("BitsPerSample")]
            [Validation(Required=false)]
            public int? BitsPerSample { get; set; }

            /// <summary>
            /// <para>The number of audio channels. By default, the number of channels in the source audio is retained. Valid values: 1 to 8.</para>
            /// <remarks>
            /// <para>The number of supported channels varies by format. mp3 supports only mono and stereo. ac3 supports up to 6 channels (5.1). amr supports only mono.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Channel")]
            [Validation(Required=false)]
            public int? Channel { get; set; }

            /// <summary>
            /// <para>The audio encoding format. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>When the API is CreateMediaConvert: copy (default), mp3, vorbis, aac, flac, ac3, opus, and amr.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist: aac (default).</description></item>
            /// </list>
            /// <remarks>
            /// <para>When this parameter is set to copy, the audio streams to be processed are directly copied to the output file. In this case, the other parameters under <b>TranscodeAudio</b> are invalid. The copy value cannot be used for audio concatenation and is typically used in remuxing scenarios.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>aac</para>
            /// </summary>
            [NameInMap("Codec")]
            [Validation(Required=false)]
            public string Codec { get; set; }

            /// <summary>
            /// <para>The audio quality. This parameter is mutually exclusive with the <b>Bitrate</b> parameter. Valid values: 0 to 100. A larger value indicates higher quality.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Quality")]
            [Validation(Required=false)]
            public int? Quality { get; set; }

            /// <summary>
            /// <para>The audio sampling rate. Unit: Hz. By default, the sampling rate of the source audio is retained. Valid values: 8000, 12025, 12000, 16000, 22050, 24000, 32000, 44100, 48000, 64000, 88200, and 96000.</para>
            /// <remarks>
            /// <para>The supported sampling rates vary by format. mp3 supports only 48 kHz and below. opus supports 8 kHz, 12 kHz, 16 kHz, 24 kHz, and 48 kHz. ac3 supports 32 kHz, 44.1 kHz, and 48 kHz. amr supports only 8 kHz and 16 kHz.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>12050</para>
            /// </summary>
            [NameInMap("SampleRate")]
            [Validation(Required=false)]
            public int? SampleRate { get; set; }

            /// <summary>
            /// <para>The audio sampling rate option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>fixed: Always uses the specified target audio sampling rate.</description></item>
            /// <item><description>adaptive: Uses the source audio sampling rate if it is lower than the specified target audio sampling rate.</description></item>
            /// <item><description>fall: Returns a failure if the source audio sampling rate is lower than the specified target audio sampling rate.</description></item>
            /// </list>
            /// <para>Default value:</para>
            /// <list type="bullet">
            /// <item><description>When the API is CreateMediaConvert, the default value is fixed.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist, the default value is adaptive.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter must be set together with the <b>SampleRate</b> parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("SampleRateOption")]
            [Validation(Required=false)]
            public string SampleRateOption { get; set; }

        }

    }

}
