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
                /// <para>The OSS presigned download URL.</para>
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
                /// <para>The destination type of the artifact. Valid values: OSS, CLOUD_PHONE_LOCAL, and OSSFS_MOUNT. This field helps the frontend distinguish downloadable OSS artifacts from local or ossfs artifacts that only return device paths. Supported only in version 2612W1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CLOUD_PHONE_LOCAL</para>
                /// </summary>
                [NameInMap("StorageType")]
                [Validation(Required=false)]
                public string StorageType { get; set; }

                /// <summary>
                /// <para>The time when the artifact was uploaded, in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-05T10:00:00+08:00</para>
                /// </summary>
                [NameInMap("UpdatedTime")]
                [Validation(Required=false)]
                public string UpdatedTime { get; set; }

                /// <summary>
                /// <para>The actual address of the artifact. For OSS destinations, it returns the full OSS URI (oss://bucket/key). For CLOUD_PHONE_LOCAL or OSSFS_MOUNT destinations, it returns the absolute file path on the device and does not return DownloadUrl. Supported only in version 2612W1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://demo-bucket/tasks/task-1/output.pptx</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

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
            /// <para>The reason for the task failure. This field is empty if the task succeeds. It exposes task_info.failed_reason to display failure details to users. Supported only in version 2612W1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Command execution failed</para>
            /// </summary>
            [NameInMap("FailedReason")]
            [Validation(Required=false)]
            public string FailedReason { get; set; }

            /// <summary>
            /// <para>The list of task attachments. This list persists after a page refresh. The control plane stores stable references and returns freshly signed download URLs with the attachment role when this field is returned. This field is an empty array if no attachments exist. Supported only in version 2612W1.</para>
            /// </summary>
            [NameInMap("InputFiles")]
            [Validation(Required=false)]
            public List<DescribeAgentTaskResponseBodyTasksInputFiles> InputFiles { get; set; }
            public class DescribeAgentTaskResponseBodyTasksInputFiles : TeaModel {
                /// <summary>
                /// <para>The name of the OSS bucket. This field is not returned for device attachments.</para>
                /// 
                /// <b>Example:</b>
                /// <para>aic-task-input-hangzhou</para>
                /// </summary>
                [NameInMap("Bucket")]
                [Validation(Required=false)]
                public string Bucket { get; set; }

                /// <summary>
                /// <para>The freshly signed OSS GET download URL with an expiration time, issued by the control plane. This field is not returned for device attachments or when the signing process fails.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://aic-task-input-hangzhou.oss-cn-hangzhou.aliyuncs.com/...?x-oss-signature=">https://aic-task-input-hangzhou.oss-cn-hangzhou.aliyuncs.com/...?x-oss-signature=</a>...</para>
                /// </summary>
                [NameInMap("DownloadUrl")]
                [Validation(Required=false)]
                public string DownloadUrl { get; set; }

                /// <summary>
                /// <para>The display name of the attachment. It is provided by the frontend or derived by the control plane from the last segment of the address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-photo.png</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The key of the OSS object (the pure key after URL decoding). This field is not returned for device attachments.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456/task-input/req-abc/photo.png</para>
                /// </summary>
                [NameInMap("ObjectKey")]
                [Validation(Required=false)]
                public string ObjectKey { get; set; }

                /// <summary>
                /// <para>The source type of the attachment. Valid values: OSS, CLOUD_PHONE_LOCAL, and OSSFS_MOUNT.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("SourceType")]
                [Validation(Required=false)]
                public string SourceType { get; set; }

                /// <summary>
                /// <para>The ownership type of the attachment. Valid values: platform (attachments uploaded and managed by the platform, where DownloadUrl is issued by the system) and user (attachments provided by the caller, echoed as-is without DownloadUrl).</para>
                /// 
                /// <b>Example:</b>
                /// <para>platform</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The address of the attachment. For OSS destinations, it returns oss://bucket/objectKey. For CLOUD_PHONE_LOCAL or OSSFS_MOUNT destinations, it returns the absolute path on the device.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://aic-task-input-hangzhou/1234567890123456/task-input/req-abc/photo.png</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

            }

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
