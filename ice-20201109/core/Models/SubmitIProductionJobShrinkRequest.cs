// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitIProductionJobShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The name of the algorithm feature to be used. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Cover</b>: intelligent cover</description></item>
        /// <item><description><b>VideoClip</b>: video synopsis</description></item>
        /// <item><description><b>VideoDelogo</b>: video icon removal</description></item>
        /// <item><description><b>VideoDetext</b>: video subtitle removal</description></item>
        /// <item><description><b>CaptionExtraction</b>: subtitle fetch</description></item>
        /// <item><description><b>VideoGreenScreenMatting</b>: image matting</description></item>
        /// <item><description><b>FaceBeauty</b>: video face beautification</description></item>
        /// <item><description><b>VideoH2V</b>: video horizontal-to-vertical conversion</description></item>
        /// <item><description><b>MusicSegmentDetect</b>: chorus detection</description></item>
        /// <item><description><b>AudioBeatDetection</b>: audio beat detection</description></item>
        /// <item><description><b>AudioQualityAssessment</b>: audio quality assessment</description></item>
        /// <item><description><b>SpeechDenoise</b>: speech denoising</description></item>
        /// <item><description><b>AudioMixing</b>: audio mixing</description></item>
        /// <item><description><b>MusicDemix</b>: vocal and accompaniment separation</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cover</para>
        /// </summary>
        [NameInMap("FunctionName")]
        [Validation(Required=false)]
        public string FunctionName { get; set; }

        /// <summary>
        /// <para>The input media. OSS paths and media asset IDs are supported.</para>
        /// <para>The file requirements for the Input parameter vary based on the algorithm feature. For more information, see the supplementary instructions below.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string InputShrink { get; set; }

        /// <summary>
        /// <para>The algorithm job parameters. The value is a JSON object. The parameters vary based on the algorithm. For more information, see the supplementary instructions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Model&quot;:&quot;gif&quot;}</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The algorithm model ID. If this parameter is left empty, the default model for the corresponding feature is selected. You can leave this parameter empty and use the default model.</para>
        /// <para>Currently, the following algorithm features support non-default models:</para>
        /// <list type="bullet">
        /// <item><description>VideoDetext<list type="bullet">
        /// <item><description>ModelId = algo-video-detext-new: a subtitle removal algorithm with better effects. It is slower and more expensive than the default algorithm.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>algo-video-detext-new</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public string ModelId { get; set; }

        /// <summary>
        /// <para>The name of the job. The name can be up to 100 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test job</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The output media. OSS paths and media asset IDs are supported.</para>
        /// <para>The output files for the Output parameter vary based on the algorithm feature. For more information, see the supplementary instructions below.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string OutputShrink { get; set; }

        /// <summary>
        /// <para>The job scheduling configuration.</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public string ScheduleConfigShrink { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The custom user data. The data is returned as is when the result is obtained. The value can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;:1}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
