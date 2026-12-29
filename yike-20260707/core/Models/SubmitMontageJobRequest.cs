// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitMontageJobRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass a JSON string. To use the default configuration, specify <c>{}</c>.</para>
        /// <list type="bullet">
        /// <item><description>DurationTarget specifies the target duration in seconds. Valid values: 1.5 to 600. AspectRatio specifies the aspect ratio. Valid values: <c>9:16</c> (default), <c>16:9</c>, or <c>1:1</c>.</description></item>
        /// <item><description>Voiceover configures the voiceover settings. SubtitleEnabled specifies whether to enable voiceover subtitles. PreserveOriginalAudio specifies whether to preserve the original audio of the source materials. By default, voiceover is enabled, while automatic subtitles and original audio preservation are disabled.</description></item>
        /// <item><description>OutputMediaConfig specifies the width, height, and frame rate. AutoRepair configures the automatic repair settings.</description></item>
        /// <item><description>Shots, Supplement, and Assemble configure the storyboard, supplementary materials, and editing, respectively. To retrieve only the timeline, specify <c>{&quot;Assemble&quot;:{&quot;RenderEnabled&quot;:false}}</c>. For reference editing, use ReferenceEditing.</description></item>
        /// </list>
        /// <para>For the default values, conditions, and examples of each subfield, refer to the operation description.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DurationTarget&quot;:30,&quot;AspectRatio&quot;:&quot;9:16&quot;,&quot;Voiceover&quot;:{&quot;VoiceId&quot;:&quot;long****yue&quot;},&quot;SubtitleEnabled&quot;:false}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>Required. A JSON string that contains at least <c>Media</c> and <c>Prompt</c>.</para>
        /// <list type="bullet">
        /// <item><description><c>Media</c> is an array of 1 to 50 media assets. For each asset, specify <c>MediaId</c> or <c>MediaUrl</c>. You cannot specify both. If you specify a URL, you must set <c>Type</c> to <c>video</c> or <c>image</c>. You can use <c>Description</c> to describe the asset.</description></item>
        /// <item><description><c>Prompt</c> specifies the editing requirements and must be 1 to 20,000 characters in length. You must specify this parameter even if a voiceover script is provided.</description></item>
        /// <item><description><c>CreativeScript</c> specifies the voiceover script. If you specify this parameter, only one storyboard is generated.</description></item>
        /// <item><description>You can use <c>Products</c> to provide products and selling points, use <c>StructureDescription</c> to describe the narrative structure, and use <c>ReferenceMedia</c> to specify an independent reference video.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Media&quot;:[{&quot;MediaId&quot;:&quot;4a5f<b><b>e297&quot;,&quot;Type&quot;:&quot;video&quot;},{&quot;MediaId&quot;:&quot;c196</b></b>80fa&quot;,&quot;Type&quot;:&quot;video&quot;}],&quot;Prompt&quot;:&quot;Edit a hoodie showcase video. First show the upper-body fit, then show the fabric and cuff details, and add a Chinese voiceover.&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>Optional. The ID of an existing editing project. The ID must be 1 to 64 characters in length. You can omit this parameter for the first use. The system automatically creates a project and returns the ProjectId. To query the task progress, use the returned JobId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6f2d****42aa</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

    }

}
