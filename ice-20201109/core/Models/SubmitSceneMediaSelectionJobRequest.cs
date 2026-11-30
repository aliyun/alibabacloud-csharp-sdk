// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitSceneMediaSelectionJobRequest : TeaModel {
        /// <summary>
        /// <para>The editing configuration, which is the same as the EditingConfig parameter for the intelligent graphic matching and highlight mashup features of one-click video production.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Intelligent graphic matching parameter settings</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Highlight mashup parameter settings</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;MediaConfig&quot;: {
        ///       &quot;Volume&quot;: 0
        ///   },
        ///   &quot;SpeechConfig&quot;: {
        ///       &quot;Volume&quot;: 1
        ///   },
        ///  &quot;BackgroundMusicConfig&quot;: {
        ///       &quot;Volume&quot;: 0.3
        ///   }
        /// }</para>
        /// </summary>
        [NameInMap("EditingConfig")]
        [Validation(Required=false)]
        public string EditingConfig { get; set; }

        /// <summary>
        /// <para>The input configuration, which is the same as the InputConfig parameter for the intelligent graphic matching and highlight mashup features of one-click video production.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Intelligent graphic matching parameter settings</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Highlight mashup parameter settings</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;BackgroundMusic&quot;: &quot;<b><b>75c3936f3a8743850f2da942</b></b>&quot;,
        ///     &quot;MediaArray&quot;: [
        ///         &quot;<a href="https://test-bucket.oss-cn-shanghai.aliyuncs.com/test.mp4">https://test-bucket.oss-cn-shanghai.aliyuncs.com/test.mp4</a>&quot;
        ///     ],
        ///     &quot;SpeechTextArray&quot;: [
        ///         &quot;A new Hema Fresh store just opened at the mall nearby, and today is its grand opening.&quot;,
        ///         &quot;There are quite a few people in the mall, and snacks and drinks are pretty affordable—come check it out!&quot;
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("InputConfig")]
        [Validation(Required=false)]
        public string InputConfig { get; set; }

        /// <summary>
        /// <para>The task type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Smart_Mix_Media_Select: intelligent matching material selection.</description></item>
        /// <item><description>Screen_Media_Highlights_Media_Select: highlight mashup material selection.</description></item>
        /// </list>
        /// <para>Differences between the two scenarios:</para>
        /// <list type="bullet">
        /// <item><description>Intelligent matching: You input voiceover scripts along with video and image materials. The system selects the most matching video and image materials based on the voiceover script content and returns the matching results. This scenario includes two sub-scenarios: general edition and film and television highlight edition. The general edition is suitable for daily general-purpose materials such as lifestyle, travel, and marketing. The film and television highlight edition is more suitable for plot-driven materials such as TV series and movies.</description></item>
        /// <item><description>Highlight mashup: You input video materials (typically multi-episode short dramas). The system automatically selects appropriate highlight segments based on highlight definitions or storylines for subsequent mashup production.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Smart_Mix_Media_Select</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The output configuration, which is the same as the OutputConfig parameter for the intelligent graphic matching and highlight mashup features of one-click video production.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Intelligent graphic matching parameter settings</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Media_Select, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Highlight mashup parameter settings</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;MediaURL&quot;: &quot;<a href="http://test-bucket.oss-cn-shanghai.aliyuncs.com/xxx_%7Bindex%7D.mp4">http://test-bucket.oss-cn-shanghai.aliyuncs.com/xxx_{index}.mp4</a>&quot;,
        ///   &quot;Count&quot;: 1,
        ///   &quot;Width&quot;: 1080,
        ///   &quot;Height&quot;: 1920
        /// }</para>
        /// </summary>
        [NameInMap("OutputConfig")]
        [Validation(Required=false)]
        public string OutputConfig { get; set; }

        /// <summary>
        /// <para>The user business and callback configurations. For more information about the structure, see <a href="~~357745#section-urj-v3f-0s1~~">UserData configuration</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="http://xx.xx.xxx%22%7D">http://xx.xx.xxx&quot;}</a> or {&quot;NotifyAddress&quot;:&quot;<a href="https://xx.xx.xxx%22%7D">https://xx.xx.xxx&quot;}</a> or {&quot;NotifyAddress&quot;:&quot;ice-callback-demo&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
