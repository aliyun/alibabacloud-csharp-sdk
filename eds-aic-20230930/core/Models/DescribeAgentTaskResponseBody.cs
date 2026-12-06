// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_aic20230930.Models
{
    public class DescribeAgentTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The API status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>For example, &quot;200&quot; indicates success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The number of tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>310A783E-CC46-5452-A8A3-71AE5DB5****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of tasks.</para>
        /// </summary>
        [NameInMap("Tasks")]
        [Validation(Required=false)]
        public List<DescribeAgentTaskResponseBodyTasks> Tasks { get; set; }
        public class DescribeAgentTaskResponseBodyTasks : TeaModel {
            /// <summary>
            /// <para>The ID of the custom agent bound to the task. An empty string is returned if no binding record exists for existing tasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agt-0hbe4n5gm9uc*****</para>
            /// </summary>
            [NameInMap("AgentId")]
            [Validation(Required=false)]
            public string AgentId { get; set; }

            /// <summary>
            /// <para>The number of task artifacts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ArtifactCount")]
            [Validation(Required=false)]
            public int? ArtifactCount { get; set; }

            /// <summary>
            /// <para>The list of uploaded task artifacts.</para>
            /// </summary>
            [NameInMap("Artifacts")]
            [Validation(Required=false)]
            public List<DescribeAgentTaskResponseBodyTasksArtifacts> Artifacts { get; set; }
            public class DescribeAgentTaskResponseBodyTasksArtifacts : TeaModel {
                /// <summary>
                /// <para>The MIME type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>image/png</para>
                /// </summary>
                [NameInMap("ContentType")]
                [Validation(Required=false)]
                public string ContentType { get; set; }

                /// <summary>
                /// <para>The presigned OSS download URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://bucket.oss-cn-hangzhou.aliyuncs.com/">https://bucket.oss-cn-hangzhou.aliyuncs.com/</a>...</para>
                /// </summary>
                [NameInMap("DownloadUrl")]
                [Validation(Required=false)]
                public string DownloadUrl { get; set; }

                /// <summary>
                /// <para>The name of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>screenshot.png</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The size of the file, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public long? Size { get; set; }

                /// <summary>
                /// <para>The time when the artifact was uploaded, in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-05T10:00:00+08:00</para>
                /// </summary>
                [NameInMap("UpdatedTime")]
                [Validation(Required=false)]
                public string UpdatedTime { get; set; }

            }

            /// <summary>
            /// <para>The current status of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>PENDING: The task is being created.</para>
            /// </description></item>
            /// <item><description><para>RUNNING: The task is running.</para>
            /// </description></item>
            /// <item><description><para>COMPLETED: The task is completed.</para>
            /// </description></item>
            /// <item><description><para>FAILED: The task failed.</para>
            /// </description></item>
            /// <item><description><para>TIMEOUT: The task execution timed out.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("CurrentStatus")]
            [Validation(Required=false)]
            public string CurrentStatus { get; set; }

            /// <summary>
            /// <para>The source of the digest. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>PROMPT_AUTO: Automatically generated.</para>
            /// </description></item>
            /// <item><description><para>RESULT_AUTO: Refined from the result.</para>
            /// </description></item>
            /// <item><description><para>USER: Edited by the user.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PROMPT_AUTO</para>
            /// </summary>
            [NameInMap("DigestSource")]
            [Validation(Required=false)]
            public string DigestSource { get; set; }

            /// <summary>
            /// <para>The ID of the mobile node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acp-anzzuho371azi44xr</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The reason for the task status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The task is completed</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The time when the task was created, in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-04-13T17:42:19Z</para>
            /// </summary>
            [NameInMap("RunningAt")]
            [Validation(Required=false)]
            public string RunningAt { get; set; }

            /// <summary>
            /// <para>The number of executed steps.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("Steps")]
            [Validation(Required=false)]
            public string Steps { get; set; }

            /// <summary>
            /// <para>The digest text of the task, with a maximum of 25 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Download DingTalk</para>
            /// </summary>
            [NameInMap("TaskDigest")]
            [Validation(Required=false)]
            public string TaskDigest { get; set; }

            /// <summary>
            /// <para>The time consumed by the task. This field is returned only when CurrentStatus is FAILED or COMPLETED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("TaskDuration")]
            [Validation(Required=false)]
            public string TaskDuration { get; set; }

            /// <summary>
            /// <para>The globally unique task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t-imr0fufqd7cle****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The task result (desired state) of the node. This field is returned only when CurrentStatus is COMPLETED or FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DingTalk downloaded successfully</para>
            /// </summary>
            [NameInMap("TaskResult")]
            [Validation(Required=false)]
            public string TaskResult { get; set; }

            /// <summary>
            /// <para>The user instruction in natural language based on which the agent performs operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Download DingTalk from the app store</para>
            /// </summary>
            [NameInMap("UserPrompt")]
            [Validation(Required=false)]
            public string UserPrompt { get; set; }

        }

    }

}
