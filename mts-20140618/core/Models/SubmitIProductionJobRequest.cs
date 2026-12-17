// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitIProductionJobRequest : TeaModel {
        /// <summary>
        /// <para>The name of the algorithm. For the regions supported by each algorithm, see <a href="https://help.aliyun.com/document_detail/43248.html">Regions</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VideoH2V</b>: intelligent landscape-to-portrait for video</para>
        /// </description></item>
        /// <item><description><para><b>VideoDelogo</b>: video logo removal</para>
        /// </description></item>
        /// <item><description><para><b>Cover</b>: intelligent cover</para>
        /// </description></item>
        /// <item><description><para><b>VideoClip</b>: video synopsis</para>
        /// </description></item>
        /// <item><description><para><b>ImageH2V</b>: intelligent landscape-to-portrait for image</para>
        /// </description></item>
        /// <item><description><para><b>ImageDelogo</b>: image logo removal</para>
        /// </description></item>
        /// <item><description><para><b>CaptionExtraction</b>: caption extraction (the algorithm takes the URL of the video to be processed as input and outputs the extracted caption file)</para>
        /// </description></item>
        /// <item><description><para><b>VideoDetext</b>: video caption removal</para>
        /// </description></item>
        /// <item><description><para><b>VideoGreenScreenMatting</b>: image matting (the algorithm takes the URL of the video to be matted and the URL of the replacement background image as input, and outputs the composited video)</para>
        /// </description></item>
        /// <item><description><para><b>MusicSegmentDetect</b>: chorus detection (takes the URL of the audio or video to be processed as input, and outputs the start and end times of each detected chorus segment. If no chorus is detected, an empty result is returned)</para>
        /// </description></item>
        /// <item><description><para><b>AudioMixing</b>: audio mixing</para>
        /// </description></item>
        /// <item><description><para><b>AudioBeatDetection</b>: beat detection (takes the URL of the audio or video to be processed as input, and outputs the detected beat time list BeatList and downbeat time list DownBeatList)</para>
        /// </description></item>
        /// <item><description><para><b>ImageCartoonize</b>: 3D style and face stylization (to use the face stylization feature, contact the DingTalk account yuanzhigao1209)</para>
        /// </description></item>
        /// <item><description><para><b>AudioQualityAssessment</b>: audio quality assessment</para>
        /// </description></item>
        /// <item><description><para><b>FaceBeauty</b>: video face beautification</para>
        /// </description></item>
        /// <item><description><para><b>SpeechDenoise</b>: intelligent noise reduction</para>
        /// <remarks>
        /// <para>Audio quality assessment supports 16-bit quantized WAV audio files, mono or stereo channels, and sampling rates ranging from 8000 to 48000 Hz.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ImageCartoonize</para>
        /// </summary>
        [NameInMap("FunctionName")]
        [Validation(Required=false)]
        public string FunctionName { get; set; }

        /// <summary>
        /// <para>The OSS Bucket of the input file. Currently, only OSS paths are supported, and the region of the OSS bucket must be the same as the region of the current MPS service. You can obtain the path from the <b>MPS console</b> &gt; <b>Media Management</b> &gt; <b>Media Library</b> or by selecting the corresponding bucket in the OSS console.</para>
        /// <remarks>
        /// <para>Depending on the algorithm, Input may be required in certain scenarios. Specify this parameter based on your business requirements.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-****.oss-cn-shanghai.aliyuncs.com/example.mp4</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The algorithm job parameters. This is a JSON object, and the content varies depending on the algorithm. For more information, see <a href="https://help.aliyun.com/document_detail/352026.html">Supplementary description of intelligent production operation parameters</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Model&quot;:&quot;gif&quot;}</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The algorithm model ID. If this parameter is left empty, the default model for the corresponding algorithm is used. In most cases, leave this parameter empty to use the default model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public string ModelId { get; set; }

        /// <summary>
        /// <para>The callback URL. Currently, only MNS MSMQ are supported. You can view the MSMQ path in the <b>MNS console</b> &gt; <b>Queue List</b> &gt; <b>Details</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mns://125340688170****.mns.cn-beijing.aliyuncs.com/queues/example-pipeline</para>
        /// </summary>
        [NameInMap("NotifyUrl")]
        [Validation(Required=false)]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// <para>The OSS Bucket of the output file. Currently, only OSS paths are supported. You can obtain the path from the <b>MPS console</b> &gt; <b>Media Management</b> &gt; <b>Media Library</b> or by selecting the corresponding bucket in the OSS console. The region of the OSS bucket must be the same as the region of the current MPS service.</para>
        /// <remarks>
        /// <para>The format is <c>oss://example-****.oss-cn-shanghai.aliyuncs.com/iproduction/{source}-{timestamp}-{sequenceId}.srt</c>, where <c>{source}</c>, <c>{timestamp}</c>, and <c>{sequenceId}</c> are placeholders that are populated with the input file name, UNIX timestamp, and sequence number, respectively. The placeholders are not mandatory. However, for algorithms that produce multiple outputs, such as intelligent cover, include the sequence number placeholder to ensure unique output file paths. The file extension is user-defined.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-****.oss-cn-shanghai.aliyuncs.com/iproduction/{source}-{timestamp}-{sequenceId}.srt</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the MPS queue. You can obtain the ID from the <b>MPS console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queue</b>. This parameter is used to determine the job callback queue and provide tenant isolation. If this parameter is not specified, the default MPS queue is used, which supports a maximum of 10 concurrent jobs and is not bound to message notifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The job scheduling parameters for configuring task scheduling. This parameter is optional. Leave it empty if not needed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("ScheduleParams")]
        [Validation(Required=false)]
        public string ScheduleParams { get; set; }

        /// <summary>
        /// <para>The custom business data that is returned in the callback message to the callback URL. This parameter is optional. Leave it empty if not needed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;:&quot;value&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
