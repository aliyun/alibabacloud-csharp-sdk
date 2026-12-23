// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class TargetAudio : TeaModel {
        /// <summary>
        /// <para>DisableAudio</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DisableAudio")]
        [Validation(Required=false)]
        public bool? DisableAudio { get; set; }

        /// <summary>
        /// <para>FilterAudio</para>
        /// </summary>
        [NameInMap("FilterAudio")]
        [Validation(Required=false)]
        public TargetAudioFilterAudio FilterAudio { get; set; }
        public class TargetAudioFilterAudio : TeaModel {
            /// <summary>
            /// <para>Mixing</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Mixing")]
            [Validation(Required=false)]
            public bool? Mixing { get; set; }

        }

        /// <summary>
        /// <para>Stream</para>
        /// </summary>
        [NameInMap("Stream")]
        [Validation(Required=false)]
        public List<long?> Stream { get; set; }

        /// <summary>
        /// <para>TranscodeAudio</para>
        /// </summary>
        [NameInMap("TranscodeAudio")]
        [Validation(Required=false)]
        public TargetAudioTranscodeAudio TranscodeAudio { get; set; }
        public class TargetAudioTranscodeAudio : TeaModel {
            /// <summary>
            /// <para>Bitrate</para>
            /// 
            /// <b>Example:</b>
            /// <para>64000</para>
            /// </summary>
            [NameInMap("Bitrate")]
            [Validation(Required=false)]
            public int? Bitrate { get; set; }

            /// <summary>
            /// <para>BitrateOption</para>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("BitrateOption")]
            [Validation(Required=false)]
            public string BitrateOption { get; set; }

            /// <summary>
            /// <para>BitsPerSample</para>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("BitsPerSample")]
            [Validation(Required=false)]
            public int? BitsPerSample { get; set; }

            /// <summary>
            /// <para>Channel</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Channel")]
            [Validation(Required=false)]
            public int? Channel { get; set; }

            /// <summary>
            /// <para>Codec</para>
            /// 
            /// <b>Example:</b>
            /// <para>aac</para>
            /// </summary>
            [NameInMap("Codec")]
            [Validation(Required=false)]
            public string Codec { get; set; }

            /// <summary>
            /// <para>Quality</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Quality")]
            [Validation(Required=false)]
            public int? Quality { get; set; }

            /// <summary>
            /// <para>SampleRate</para>
            /// 
            /// <b>Example:</b>
            /// <para>12050</para>
            /// </summary>
            [NameInMap("SampleRate")]
            [Validation(Required=false)]
            public int? SampleRate { get; set; }

            /// <summary>
            /// <para>SampleRateOption</para>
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
