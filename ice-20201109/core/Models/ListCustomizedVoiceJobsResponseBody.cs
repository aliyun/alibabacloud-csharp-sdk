// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListCustomizedVoiceJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListCustomizedVoiceJobsResponseBodyData Data { get; set; }
        public class ListCustomizedVoiceJobsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of voice cloning tasks.</para>
            /// </summary>
            [NameInMap("CustomizedVoiceJobList")]
            [Validation(Required=false)]
            public List<ListCustomizedVoiceJobsResponseBodyDataCustomizedVoiceJobList> CustomizedVoiceJobList { get; set; }
            public class ListCustomizedVoiceJobsResponseBodyDataCustomizedVoiceJobList : TeaModel {
                /// <summary>
                /// <para>The time when the task was created.</para>
                /// <list type="bullet">
                /// <item><description>The time is displayed in UTC.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2023-04-01T06:23:59Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The gender. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>female: Female.</description></item>
                /// <item><description>male: Male.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>female</para>
                /// </summary>
                [NameInMap("Gender")]
                [Validation(Required=false)]
                public string Gender { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2022-06-27T02:42:28Z</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The ID of the voice cloning task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2245ab99a7fd4116a4fd3f499b7a56c5</para>
                /// </summary>
                [NameInMap("JobId")]
                [Validation(Required=false)]
                public string JobId { get; set; }

                /// <summary>
                /// <para>The additional description of the status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Successful training</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The scenario. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>story: Story.</description></item>
                /// <item><description>interaction: Interaction.</description></item>
                /// <item><description>navigation: Navigation.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>story</para>
                /// </summary>
                [NameInMap("Scenario")]
                [Validation(Required=false)]
                public string Scenario { get; set; }

                /// <summary>
                /// <para>The status of the task. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Initialization: Initialized.</description></item>
                /// <item><description>AudioDetecting: Detecting audio.</description></item>
                /// <item><description>PreTraining: Submitted for training and pending.</description></item>
                /// <item><description>Training: Training.</description></item>
                /// <item><description>Success: Training succeeded.</description></item>
                /// <item><description>Fail: Training failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Success</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The type of the voice. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Basic: Basic Edition.</description></item>
                /// <item><description>Standard: Standard Edition.</description></item>
                /// <item><description>CosyVoice: CosyVoice Edition.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Standard</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The description of the voice.</para>
                /// <list type="bullet">
                /// <item><description>The description cannot exceed 256 characters in length.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>This is the description of this voice</para>
                /// </summary>
                [NameInMap("VoiceDesc")]
                [Validation(Required=false)]
                public string VoiceDesc { get; set; }

                /// <summary>
                /// <para>The ID of the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xiaozhuan</para>
                /// </summary>
                [NameInMap("VoiceId")]
                [Validation(Required=false)]
                public string VoiceId { get; set; }

                /// <summary>
                /// <para>The name of the voice, which is typically in Chinese.</para>
                /// <list type="bullet">
                /// <item><description>The name cannot exceed 32 characters in length.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Small Special</para>
                /// </summary>
                [NameInMap("VoiceName")]
                [Validation(Required=false)]
                public string VoiceName { get; set; }

            }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>271</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>3B-0E1A-586A-AC29-742247</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Successful.</description></item>
        /// <item><description>false: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
