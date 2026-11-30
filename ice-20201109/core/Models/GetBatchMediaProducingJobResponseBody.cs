// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetBatchMediaProducingJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The batch intelligent one-click video production task information.</para>
        /// </summary>
        [NameInMap("EditingBatchJob")]
        [Validation(Required=false)]
        public GetBatchMediaProducingJobResponseBodyEditingBatchJob EditingBatchJob { get; set; }
        public class GetBatchMediaProducingJobResponseBodyEditingBatchJob : TeaModel {
            /// <summary>
            /// <para>The time when the task was completed. The time is displayed in UTC.</para>
            /// <para>Format: &quot;YYYY-MM-DD&quot;T&quot;hh:mm:ss&quot;Z&quot;&quot;.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-13T08:57:07Z</para>
            /// </summary>
            [NameInMap("CompleteTime")]
            [Validation(Required=false)]
            public string CompleteTime { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-13T08:47:07Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The editing-related configuration. For more information about the structure, see <a href="~~2692547#1be9bba03b7qu~~">EditingConfig</a>.</para>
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
            /// <para>The extended information. Field details:</para>
            /// <list type="bullet">
            /// <item><description><para>ErrorCode: the error code of the main task</para>
            /// </description></item>
            /// <item><description><para>ErrorMessage: the error message of the main task</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;ErrorCode&quot;: &quot;InvalidMaterial.NotFound&quot;,
            ///     &quot;ErrorMessage&quot;: &quot;The specified clips id not found:[&quot;<b><b>30d0b5e871eebb2ff7f6c75a</b></b>&quot;]&quot;
            /// }</para>
            /// </summary>
            [NameInMap("Extend")]
            [Validation(Required=false)]
            public string Extend { get; set; }

            /// <summary>
            /// <para>The additional input.</para>
            /// <list type="bullet">
            /// <item><description>If JobType is set to Smart_Mix_Timeline_Organize or Screen_Media_Highlights_Timeline_Organize, the additional input is the media selection result.</description></item>
            /// <item><description>If JobType is set to Scene_Batch_Editing, the additional input is the list of editing project IDs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;<b><b>7cc47fe04eaa81bd853acb6a</b></b>&quot;, &quot;<b><b>04eaa7cc47fe81bd853acb6a</b></b>&quot;]</para>
            /// </summary>
            [NameInMap("ExtendInput")]
            [Validation(Required=false)]
            public string ExtendInput { get; set; }

            /// <summary>
            /// <para>The additional output.</para>
            /// <list type="bullet">
            /// <item><description>If JobType is set to Smart_Mix_Media_Select or Screen_Media_Highlights_Media_Select, the media selection result is additionally returned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;textMatchMediaOutputList&quot;: [{
            ///         &quot;textMatchMediaSentenceOutputList&quot;: [{
            ///                 &quot;duration&quot;: 3.366667,
            ///                 &quot;matchClipList&quot;: [{
            ///                     &quot;clipId&quot;: &quot;null-2&quot;,
            ///                     &quot;endTime&quot;: 11.16,
            ///                     &quot;mediaId&quot;: &quot;<b><b>a0900f5071efbf1ce7e6c66a</b></b>&quot;,
            ///                     &quot;score&quot;: -0.253,
            ///                     &quot;startTime&quot;: 8.04
            ///                 }],
            ///                 &quot;text&quot;: &quot;A new box of fresh horses has been opened in the nearby shopping mall.&quot;,
            ///                 &quot;textId&quot;: &quot;0&quot;
            ///             },
            ///             {
            ///                 &quot;duration&quot;: 1.566667,
            ///                 &quot;matchClipList&quot;: [{
            ///                     &quot;clipId&quot;: &quot;null-1&quot;,
            ///                     &quot;endTime&quot;: 1.54,
            ///                     &quot;mediaId&quot;: &quot;<b><b>a0900f5071efbf1ce7e6c66a</b></b>&quot;,
            ///                     &quot;score&quot;: -0.2326,
            ///                     &quot;startTime&quot;: 0
            ///                 }],
            ///                 &quot;text&quot;: &quot;Today is the first day of opening&quot;,
            ///                 &quot;textId&quot;: &quot;0&quot;
            ///             }
            ///         ]
            ///     }]
            /// }</para>
            /// </summary>
            [NameInMap("ExtendOutput")]
            [Validation(Required=false)]
            public string ExtendOutput { get; set; }

            /// <summary>
            /// <para>The user synthesis output configuration. For more information about the structure, see <a href="~~2692547#2faed1559549n~~">InputConfig</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;MediaGroupArray&quot;: [{
            ///       &quot;GroupName&quot;: &quot;MediaGroup1&quot;,
            ///       &quot;MediaArray&quot;: [
            ///         &quot;<b><b>9d46c886b45481030f6e</b></b>&quot;,
            ///         &quot;<b><b>6c886b4549d481030f6e</b></b>&quot; ]
            ///     }, {
            ///       &quot;GroupName&quot;: &quot;MediaGroup2&quot;,
            ///       &quot;MediaArray&quot;: [
            ///         &quot;<b><b>d46c886810b454930f6e</b></b>&quot;,
            ///         &quot;<b><b>4549d886810b46c30f6e</b></b>&quot; ]
            ///   }],
            ///   &quot;TitleArray&quot;: [
            ///       &quot;Huilongguan Box Ma Xiansheng Opened&quot;,
            ///       &quot;Box of Ma Xiansheng has opened&quot; ],
            ///   &quot;SpeechTextArray&quot;: [
            ///       &quot;A new box of fresh horses has been opened in a nearby shopping mall. Today is the first day of opening.&quot;
            ///       &quot;There are a lot of people in the shopping mall. Snacks and drinks are relatively cheap. Come and have a look.&quot; ]
            /// }</para>
            /// </summary>
            [NameInMap("InputConfig")]
            [Validation(Required=false)]
            public string InputConfig { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>b6b2750d4308892ac3330238</b></b></para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The task type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Script: scripted automatic video production</description></item>
            /// <item><description>Smart_Mix: intelligent image and text matching video production</description></item>
            /// <item><description>Sports_Highlights: sports event highlights video production</description></item>
            /// <item><description>Screen_Media_Highlights: high-energy mashup video production</description></item>
            /// <item><description>Smart_Mix_Media_Select: intelligent matching - media selection</description></item>
            /// <item><description>Smart_Mix_Timeline_Organize: intelligent matching - timeline arrangement</description></item>
            /// <item><description>Screen_Media_Highlights_Media_Select: high-energy mashup - media selection</description></item>
            /// <item><description>Screen_Media_Highlights_Timeline_Organize: high-energy mashup - timeline arrangement</description></item>
            /// <item><description>Scene_Batch_Editing: multi-timeline batch synthesis</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Script</para>
            /// </summary>
            [NameInMap("JobType")]
            [Validation(Required=false)]
            public string JobType { get; set; }

            /// <summary>
            /// <para>The time when the task was modified. The time is displayed in UTC.</para>
            /// <para>Format: &quot;YYYY-MM-DD&quot;T&quot;hh:mm:ss&quot;Z&quot;&quot;.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-13T08:57:07Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The output configuration. For more information about the structure, see <a href="~~2692547#447b928fcbuoa~~">OutputConfig</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;MediaURL&quot;: &quot;<a href="http://xxx.oss-cn-shanghai.aliyuncs.com/xxx_%7Bindex%7D.mp4">http://xxx.oss-cn-shanghai.aliyuncs.com/xxx_{index}.mp4</a>&quot;,
            ///   &quot;Count&quot;: 20,
            ///   &quot;MaxDuration&quot;: 15,
            ///   &quot;Width&quot;: 1080,
            ///   &quot;Height&quot;: 1920,
            ///   &quot;Video&quot;: {&quot;Crf&quot;: 27}
            /// }</para>
            /// </summary>
            [NameInMap("OutputConfig")]
            [Validation(Required=false)]
            public string OutputConfig { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>Init: initialized</para>
            /// </description></item>
            /// <item><description><para>Processing: processing</para>
            /// </description></item>
            /// <item><description><para>Finished: finished</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Finished</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of one-click video production subtasks.</para>
            /// </summary>
            [NameInMap("SubJobList")]
            [Validation(Required=false)]
            public List<GetBatchMediaProducingJobResponseBodyEditingBatchJobSubJobList> SubJobList { get; set; }
            public class GetBatchMediaProducingJobResponseBodyEditingBatchJobSubJobList : TeaModel {
                /// <summary>
                /// <para>The duration of the produced video. Unit: seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24.5</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public float? Duration { get; set; }

                /// <summary>
                /// <para>The error code returned when the subtask fails. This parameter is not returned if the subtask is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>InvalidMaterial.NotFound</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The error message returned when the subtask fails. This parameter is not returned if the subtask is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The specified clips id not found:[&quot;<b><b>30d0b5e871eebb2ff7f6c75a</b></b>&quot;]</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The subtask ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>8e81933d44e3ae69e2f81485</b></b></para>
                /// </summary>
                [NameInMap("JobId")]
                [Validation(Required=false)]
                public string JobId { get; set; }

                /// <summary>
                /// <para>The ID of the produced media asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>1470b11171ee9d19e7e6c66a</b></b></para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The URL of the output video file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>http:/xxx.oss-cn-shanghai.aliyuncs.com/xxx_0.mp4</para>
                /// </summary>
                [NameInMap("MediaURL")]
                [Validation(Required=false)]
                public string MediaURL { get; set; }

                /// <summary>
                /// <para>The ID of the cloud editing project.</para>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>7cc47fe04eaa81bd853acb6a</b></b></para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public string ProjectId { get; set; }

                /// <summary>
                /// <para>The subtask status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>Init: initialized</para>
                /// </description></item>
                /// <item><description><para>Processing: processing</para>
                /// </description></item>
                /// <item><description><para>Success: successful</para>
                /// </description></item>
                /// <item><description><para>Failed: failed</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Success</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The user business and callback configurations. For more information about the structure, see <a href="~~357745#section-urj-v3f-0s1~~">UserData</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="http://xx.xx.xxx%22%7D">http://xx.xx.xxx&quot;}</a></para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>36-3C1E-4417-BDB2-1E034F</b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
