// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class QueryIProductionJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The creation time in GMT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-07-07T07:16:11Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The completion time in GMT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-11-26T14:50:25Z</para>
        /// </summary>
        [NameInMap("FinishTime")]
        [Validation(Required=false)]
        public string FinishTime { get; set; }

        /// <summary>
        /// <para>The name of the algorithm feature to use. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Cover</b>: Intelligent cover</description></item>
        /// <item><description><b>VideoClip</b>: Video synopsis</description></item>
        /// <item><description><b>VideoDelogo</b>: Video icon removal</description></item>
        /// <item><description><b>VideoDetext</b>: Video subtitle removal</description></item>
        /// <item><description><b>CaptionExtraction</b>: Subtitle fetch</description></item>
        /// <item><description><b>VideoGreenScreenMatting</b>: Image matting</description></item>
        /// <item><description><b>FaceBeauty</b>: Video face beautification</description></item>
        /// <item><description><b>VideoH2V</b>: Video landscape-to-portrait conversion</description></item>
        /// <item><description><b>MusicSegmentDetect</b>: Chorus detection</description></item>
        /// <item><description><b>AudioBeatDetection</b>: Beat detection</description></item>
        /// <item><description><b>AudioQualityAssessment</b>: Audio quality assessment</description></item>
        /// <item><description><b>SpeechDenoise</b>: Speech noise reduction</description></item>
        /// <item><description><b>AudioMixing</b>: Audio mixing</description></item>
        /// <item><description><b>MusicDemix</b>: Vocal and accompaniment separation</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Cover</para>
        /// </summary>
        [NameInMap("FunctionName")]
        [Validation(Required=false)]
        public string FunctionName { get; set; }

        /// <summary>
        /// <para>The input media.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public QueryIProductionJobResponseBodyInput Input { get; set; }
        public class QueryIProductionJobResponseBodyInput : TeaModel {
            /// <summary>
            /// <para>The input media. If Type is set to OSS, enter the OSS URL. If Type is set to Media, enter the media asset ID.
            /// The OSS URL must be in one of the following formats:</para>
            /// <list type="bullet">
            /// <item><description>oss://bucket/object</description></item>
            /// <item><description>http(s)://bucket.oss-[RegionId].aliyuncs.com/object
            /// where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/object</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The input type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OSS: OSS file URL.</description></item>
            /// <item><description>Media: media asset ID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The algorithm job parameters. This is a JSON object. The parameters vary based on the algorithm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Model&quot;:&quot;gif&quot;}</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The job name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test task</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The output media.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public QueryIProductionJobResponseBodyOutput Output { get; set; }
        public class QueryIProductionJobResponseBodyOutput : TeaModel {
            /// <summary>
            /// <para>The business to which the media asset belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IMS</para>
            /// </summary>
            [NameInMap("Biz")]
            [Validation(Required=false)]
            public string Biz { get; set; }

            /// <summary>
            /// <para>The output media. If Type is set to OSS, the OSS URL is returned. If Type is set to Media, the specified media asset ID or a newly generated media asset ID is returned.</para>
            /// <para>The OSS URL must be in one of the following formats:</para>
            /// <list type="bullet">
            /// <item><description>oss://bucket/object</description></item>
            /// <item><description>http(s)://bucket.oss-[RegionId].aliyuncs.com/object
            /// where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/object</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The OSS URL of the specified output file when Type is set to Media.</para>
            /// 
            /// <b>Example:</b>
            /// <para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object</para>
            /// </summary>
            [NameInMap("OutputUrl")]
            [Validation(Required=false)]
            public string OutputUrl { get; set; }

            /// <summary>
            /// <para>The media type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OSS: OSS path.</description></item>
            /// <item><description>Media: media asset ID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The output file array.</para>
        /// </summary>
        [NameInMap("OutputFiles")]
        [Validation(Required=false)]
        public List<string> OutputFiles { get; set; }

        /// <summary>
        /// <para>The list of media asset IDs output by the job.</para>
        /// </summary>
        [NameInMap("OutputMediaIds")]
        [Validation(Required=false)]
        public List<string> OutputMediaIds { get; set; }

        /// <summary>
        /// <para>The output file URL array.</para>
        /// </summary>
        [NameInMap("OutputUrls")]
        [Validation(Required=false)]
        public List<string> OutputUrls { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A0E5D1-4B3C-599D-8017-2DA186EA1053</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result information output by the algorithm. The output varies based on FunctionName and is in JSON format. For more information, see the following sections.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public string Result { get; set; }

        /// <summary>
        /// <para>The job configuration information.</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public QueryIProductionJobResponseBodyScheduleConfig ScheduleConfig { get; set; }
        public class QueryIProductionJobResponseBodyScheduleConfig : TeaModel {
            /// <summary>
            /// <para>The pipeline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a54fdc9c9aab413caef0d1150f565e86</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The priority of the job in its corresponding pipeline.</para>
            /// <list type="bullet">
            /// <item><description><para>Highest priority: 10.</para>
            /// </description></item>
            /// <item><description><para>Default value: <b>6</b>.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

        }

        /// <summary>
        /// <para>The job status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Queuing: The job is queued.</description></item>
        /// <item><description>Analysing: The job is being analyzed.</description></item>
        /// <item><description>Fail: The job failed.</description></item>
        /// <item><description>Success: The job succeeded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>96e8864746a0b6f3</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The user-defined data. This data is returned as-is when the result is retrieved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;:1}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
