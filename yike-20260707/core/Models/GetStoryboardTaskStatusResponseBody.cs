// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetStoryboardTaskStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The output assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///   {
        ///     &quot;Status&quot;: &quot;failed&quot;,
        ///     &quot;Type&quot;&quot;: &quot;video&quot;,
        ///     &quot;Name&quot;: &quot;shot_001&quot;
        ///   }
        /// ]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<GetStoryboardTaskStatusResponseBodyArtifacts> Artifacts { get; set; }
        public class GetStoryboardTaskStatusResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The asset ID, which is the media asset ID obtained after registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx77i16crgqtn96ip914bmixxxx</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The asset name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_pre</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The asset status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>generating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The asset type. Valid values: image, audio, video, document, and text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8b3ea93b38634ac1a8eca40029a10f94</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A11E66-8738-5FA9-825A-31033C5B394C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///   &quot;SimpleTask&quot;: []
        /// }]</para>
        /// </summary>
        [NameInMap("Tasks")]
        [Validation(Required=false)]
        public List<GetStoryboardTaskStatusResponseBodyTasks> Tasks { get; set; }
        public class GetStoryboardTaskStatusResponseBodyTasks : TeaModel {
            /// <summary>
            /// <para>The batch job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("BatchJobId")]
            [Validation(Required=false)]
            public string BatchJobId { get; set; }

            /// <summary>
            /// <para>The business type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("BizType")]
            [Validation(Required=false)]
            public string BizType { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-04T10:16:36</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Message does not exist.</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The task object ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>130</para>
            /// </summary>
            [NameInMap("ObjectId")]
            [Validation(Required=false)]
            public string ObjectId { get; set; }

            /// <summary>
            /// <para>The download URL of the output media asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>http://*****</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public string Result { get; set; }

            /// <summary>
            /// <para>The pre-check status. Valid values: Success: The check passed. Failed: The check failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The storyboard ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8ee78060959871f1acd5e6e6c4586602</para>
            /// </summary>
            [NameInMap("StoryboardId")]
            [Validation(Required=false)]
            public string StoryboardId { get; set; }

            /// <summary>
            /// <para>The subtype.</para>
            /// 
            /// <b>Example:</b>
            /// <para>webApp</para>
            /// </summary>
            [NameInMap("SubType")]
            [Validation(Required=false)]
            public string SubType { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>96adefa2242ca97aefbd4cc1f643ea55</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-09T10:26:26</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

    }

}
