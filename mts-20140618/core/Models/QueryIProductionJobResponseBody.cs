// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryIProductionJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The algorithm name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VideoH2V</b>: intelligent landscape-to-portrait.</para>
        /// </description></item>
        /// <item><description><para><b>VideoDelogo</b>: video logo removal.</para>
        /// </description></item>
        /// <item><description><para><b>Cover</b>: intelligent cover.</para>
        /// </description></item>
        /// <item><description><para><b>VideoClip</b>: video synopsis.</para>
        /// </description></item>
        /// <item><description><para><b>ImageH2V</b>: landscape-to-portrait.</para>
        /// </description></item>
        /// <item><description><para><b>ImageDelogo</b>: image logo removal.</para>
        /// </description></item>
        /// <item><description><para><b>CaptionExtraction</b>: caption extraction.</para>
        /// </description></item>
        /// <item><description><para><b>VideoDetext</b>: video caption removal.</para>
        /// </description></item>
        /// <item><description><para><b>VideoGreenScreenMatting</b>: image matting.</para>
        /// </description></item>
        /// <item><description><para><b>MusicSegmentDetect</b>: chorus detection.</para>
        /// </description></item>
        /// <item><description><para><b>AudioMixing</b>: audio mixing.</para>
        /// </description></item>
        /// <item><description><para><b>AudioBeatDetection</b>: beat detection.</para>
        /// </description></item>
        /// <item><description><para><b>ImageCartoonize</b>: 3D style and face stylization. To use the face stylization feature, contact the DingTalk account yuanzhigao1209.</para>
        /// </description></item>
        /// <item><description><para><b>AudioQualityAssessment</b>: audio quality assessment.</para>
        /// <remarks>
        /// <para>Audio quality assessment supports 16-bit quantized WAV audio files with mono or stereo channels and a sampling rate range of 8000 to 48000 Hz.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ImageCartoonize</para>
        /// </summary>
        [NameInMap("FunctionName")]
        [Validation(Required=false)]
        public string FunctionName { get; set; }

        /// <summary>
        /// <para>The OSS bucket of the input file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-****.oss-cn-hangzhou.aliyuncs.com/example.mp4</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e432bbf5b665e2a15****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The algorithm job parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{mode:&quot;gif&quot;}</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The OSS bucket of the output file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-****.oss-cn-hangzhou.aliyuncs.com/iproduction/{source}-{timestamp}-{sequenceId}.srt</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The MPS queue ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D127C68E-F1A1-4CE5-A874-8FF724881A12</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The detailed information about the job result. For more information, see <a href="https://help.aliyun.com/document_detail/352026.html">Supplementary description of intelligent production operation parameters</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Code&quot;:&quot;Success&quot;,&quot;Data&quot;:&quot;{&quot;result&quot;:[{&quot;file&quot;:&quot;iproduction/test-result.jpg&quot;},{&quot;file&quot;:&quot;iproduction/test-origin.jpg&quot;}]}&quot;,&quot;Message&quot;:&quot;Successful.&quot;}</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public string Result { get; set; }

        /// <summary>
        /// <para>The job status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Queuing: The job is queued.</para>
        /// </description></item>
        /// <item><description><para>Analysing: The job is being analyzed.</para>
        /// </description></item>
        /// <item><description><para>Fail: The job failed.</para>
        /// </description></item>
        /// <item><description><para>Success: The job succeeded.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The user business data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
