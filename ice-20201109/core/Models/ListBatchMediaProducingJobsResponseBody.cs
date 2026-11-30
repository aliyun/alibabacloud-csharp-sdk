// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListBatchMediaProducingJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of one-click video production jobs.</para>
        /// </summary>
        [NameInMap("EditingBatchJobList")]
        [Validation(Required=false)]
        public List<ListBatchMediaProducingJobsResponseBodyEditingBatchJobList> EditingBatchJobList { get; set; }
        public class ListBatchMediaProducingJobsResponseBodyEditingBatchJobList : TeaModel {
            /// <summary>
            /// <para>The completion time. Format: <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-06-09T06:38:09Z</para>
            /// </summary>
            [NameInMap("CompleteTime")]
            [Validation(Required=false)]
            public string CompleteTime { get; set; }

            /// <summary>
            /// <para>The creation time. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-06-09T06:36:48Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The editing configurations. For more information about the structure, see <a href="~~2692547#1be9bba03b7qu~~">EditingConfig</a>.</para>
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
            /// <para>The extended information of the job.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Extend")]
            [Validation(Required=false)]
            public string Extend { get; set; }

            /// <summary>
            /// <para>The input configuration for user synthesis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;MediaGroupArray&quot;: [{
            ///       &quot;MediaArray&quot;: [
            ///         &quot;<b><b>9d46c886b45481030f6e</b></b>&quot;,
            ///         &quot;<b><b>6c886b4549d481030f6e</b></b>&quot; ]
            ///     }, {
            ///       &quot;MediaArray&quot;: [
            ///         &quot;<b><b>d46c886810b454930f6e</b></b>&quot;,
            ///         &quot;<b><b>4549d886810b46c30f6e</b></b>&quot; ]
            ///   }],
            ///   &quot;TitleArray&quot;: [
            ///       &quot;Hema Fresh in Huilongguan is now open&quot;],
            ///   &quot;SpeechTextArray&quot;: [
            ///       &quot;A new Hema Fresh store has opened in the nearby mall, and today is its first day of business&quot;]
            /// }</para>
            /// </summary>
            [NameInMap("InputConfig")]
            [Validation(Required=false)]
            public string InputConfig { get; set; }

            /// <summary>
            /// <para>The ID of the one-click video production job.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b><b>7ecbee4c6d9b8474498e</b></b></b></para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The job type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Script</para>
            /// </summary>
            [NameInMap("JobType")]
            [Validation(Required=false)]
            public string JobType { get; set; }

            /// <summary>
            /// <para>The last modification time. The time follows the ISO 8601 standard and is displayed in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-06-09T06:37:58Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The output configurations. For more information about the structure, see <a href="~~2692547#447b928fcbuoa~~">OutputConfig</a>.</para>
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
            /// <para>The job status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Finished</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The custom settings in JSON format. The maximum length is 512 bytes. You can configure a <a href="~~451631#section-fbd-xz2-xum~~">custom callback URL</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="http://xx.xx.xxx%22%7D">http://xx.xx.xxx&quot;}</a>, {&quot;NotifyAddress&quot;:&quot;<a href="https://xx.xx.xxx%22%7D">https://xx.xx.xxx&quot;}</a>, or {&quot;NotifyAddress&quot;:&quot;ice-callback-demo&quot;}</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>The number of entries per page. Maximum value: 100.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8EqYpQbZ6Eh7+Zz8DxVYoQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>3B-0E1A-586A-AC29-742247</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
