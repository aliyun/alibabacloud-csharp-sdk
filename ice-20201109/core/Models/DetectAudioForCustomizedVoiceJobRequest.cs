// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DetectAudioForCustomizedVoiceJobRequest : TeaModel {
        /// <summary>
        /// <para>The audio sequence number corresponding to the RecordUrl parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AudioRecordId")]
        [Validation(Required=false)]
        public int? AudioRecordId { get; set; }

        /// <summary>
        /// <para>The URL of the recording file.</para>
        /// <remarks>
        /// <para>Notice: The URL must point to an Object Storage Service (OSS) object in your account, and the region of the OSS bucket must be the same as the region where the service is deployed when you call this operation.</notice>
        /// Notice: Audio format requirements: The audio file must be in WAV or PCM format, and must be a mono audio file with a 16-bit sample depth and a sample rate of 48,000 Hz.</notice></para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://your-bucket.oss-cn-hangzhou.aliyuncs.com/record1.wav">https://your-bucket.oss-cn-hangzhou.aliyuncs.com/record1.wav</a></para>
        /// </summary>
        [NameInMap("RecordUrl")]
        [Validation(Required=false)]
        public string RecordUrl { get; set; }

        /// <summary>
        /// <para>The voice ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xiaozhuan</para>
        /// </summary>
        [NameInMap("VoiceId")]
        [Validation(Required=false)]
        public string VoiceId { get; set; }

    }

}
