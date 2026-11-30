// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitSceneTimelineOrganizationJobRequest : TeaModel {
        /// <summary>
        /// <para>The editing configuration. This parameter is the same as the EditingConfig parameter for the one-click video generation intelligent graphic matching and high-energy mashup features.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Parameter settings for intelligent graphic matching</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Parameter settings for high-energy mashup</a>.</description></item>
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
        /// <para>The input configuration. This parameter is the same as the InputConfig parameter for the one-click video generation intelligent graphic matching and high-energy mashup features.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Parameter settings for intelligent graphic matching</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Parameter settings for high-energy mashup</a>.</description></item>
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
        ///         &quot;A new Hema Fresh store just opened at the mall nearby, and today is its grand opening.&quot;
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("InputConfig")]
        [Validation(Required=false)]
        public string InputConfig { get; set; }

        /// <summary>
        /// <para>The task type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Smart_Mix_Timeline_Organize: intelligent matching timeline orchestration.</description></item>
        /// <item><description>Screen_Media_Highlights_Timeline_Organize: high-energy mashup timeline orchestration.</description></item>
        /// </list>
        /// <para>Differences between the two scenarios:</para>
        /// <list type="bullet">
        /// <item><description>Intelligent matching: automatically organizes one or more timelines for final videos based on the material selection results of the intelligent matching scenario (the matching results of voiceover scripts and materials). This scenario is mostly applicable to batch marketing and general mashup scenarios.</description></item>
        /// <item><description>High-energy mashup: automatically organizes one or more timelines for final videos based on the material selection results of the high-energy mashup scenario (the selection results of high-energy clips). This scenario is mostly applicable to high-energy mashup scenarios for short dramas.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Smart_Mix_Timeline_Organize</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The material selection results. You can call SubmitSceneMediaSelectionJob to submit a material selection task and call GetBatchMediaProducingJob to obtain the selection results.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;textMatchMediaOutputList&quot;: [{
        ///         &quot;textMatchMediaSentenceOutputList&quot;: [{
        ///                 &quot;duration&quot;: 3.366667,
        ///                 &quot;matchClipList&quot;: [{
        ///                     &quot;endTime&quot;: 11.16,
        ///                     &quot;mediaId&quot;: &quot;<b><b>a0900f5071efbf1ce7e6c66a</b></b>&quot;,
        ///                     &quot;startTime&quot;: 8.04
        ///                 }],
        ///                 &quot;text&quot;: &quot;A new Hema Fresh store just opened at the mall nearby&quot;
        ///             },
        ///             {
        ///                 &quot;duration&quot;: 1.566667,
        ///                 &quot;matchClipList&quot;: [{
        ///                     &quot;endTime&quot;: 1.54,
        ///                     &quot;mediaId&quot;: &quot;<b><b>a0900f5071efbf1ce7e6c66a</b></b>&quot;,
        ///                     &quot;startTime&quot;: 0
        ///                 }],
        ///                 &quot;text&quot;: &quot;and today is its grand opening&quot;
        ///             }
        ///         ]
        ///     }]
        /// }</para>
        /// </summary>
        [NameInMap("MediaSelectResult")]
        [Validation(Required=false)]
        public string MediaSelectResult { get; set; }

        /// <summary>
        /// <para>The output configuration. This parameter is the same as the OutputConfig parameter for the one-click video generation intelligent graphic matching and high-energy mashup features.</para>
        /// <list type="bullet">
        /// <item><description>When JobType is set to Smart_Mix_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/intelligent-graphic-matching-into-a-piece/">Parameter settings for intelligent graphic matching</a>.</description></item>
        /// <item><description>When JobType is set to Screen_Media_Highlights_Timeline_Organize, see <a href="https://www.alibabacloud.com/help/en/ims/use-cases/create-highlight-videos">Parameter settings for high-energy mashup</a>.</description></item>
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
        /// <para>The user business and callback configurations. For more information about the structure, see <a href="~~357745#section-urj-v3f-0s1~~">UserData configuration instructions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="http://xx.xx.xxx%22%7D">http://xx.xx.xxx&quot;}</a> or {&quot;NotifyAddress&quot;:&quot;<a href="https://xx.xx.xxx%22%7D">https://xx.xx.xxx&quot;}</a> or {&quot;NotifyAddress&quot;:&quot;ice-callback-demo&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
