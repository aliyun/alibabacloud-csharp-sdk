// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_aic20230930.Models
{
    public class DescribeScheduledTaskExecutionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of task execution records.</para>
        /// </summary>
        [NameInMap("Executions")]
        [Validation(Required=false)]
        public List<DescribeScheduledTaskExecutionsResponseBodyExecutions> Executions { get; set; }
        public class DescribeScheduledTaskExecutionsResponseBodyExecutions : TeaModel {
            /// <summary>
            /// <para>The ID of the agent pinned for the current execution. This value is an empty string for historical records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ag-260612-001</para>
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
            public List<DescribeScheduledTaskExecutionsResponseBodyExecutionsArtifacts> Artifacts { get; set; }
            public class DescribeScheduledTaskExecutionsResponseBodyExecutionsArtifacts : TeaModel {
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
                /// <para>The size of the file in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public long? Size { get; set; }

                /// <summary>
                /// <para>The upload time in ISO-8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-05T10:00:00+08:00</para>
                /// </summary>
                [NameInMap("UpdatedTime")]
                [Validation(Required=false)]
                public string UpdatedTime { get; set; }

            }

            /// <summary>
            /// <para>The end time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-12T00:05:30</para>
            /// </summary>
            [NameInMap("CompletedAt")]
            [Validation(Required=false)]
            public string CompletedAt { get; set; }

            /// <summary>
            /// <para>The configuration snapshot in JSON format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;maxSteps&quot;:10}</para>
            /// </summary>
            [NameInMap("ConfigSnapshot")]
            [Validation(Required=false)]
            public string ConfigSnapshot { get; set; }

            /// <summary>
            /// <para>The execution duration in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>330000</para>
            /// </summary>
            [NameInMap("DurationMs")]
            [Validation(Required=false)]
            public long? DurationMs { get; set; }

            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TaskTimeout</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task timeout after 600s</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acp-axxkuuxahbu1*****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The execution output in JSON format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;result&quot;:&quot;ok&quot;}</para>
            /// </summary>
            [NameInMap("Output")]
            [Validation(Required=false)]
            public string Output { get; set; }

            /// <summary>
            /// <para>The ID of the scheduled task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sch-260705-agb*****</para>
            /// </summary>
            [NameInMap("ScheduledId")]
            [Validation(Required=false)]
            public string ScheduledId { get; set; }

            /// <summary>
            /// <para>The ID of the session. Multiple executions within the same session share the context.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ses-260612-001</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The start time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-12T00:00:00</para>
            /// </summary>
            [NameInMap("StartedAt")]
            [Validation(Required=false)]
            public string StartedAt { get; set; }

            /// <summary>
            /// <para>The execution status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The task digest.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Open the album and delete two screenshots</para>
            /// </summary>
            [NameInMap("TaskDigest")]
            [Validation(Required=false)]
            public string TaskDigest { get; set; }

            /// <summary>
            /// <para>The ID of the scheduled task execution record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t-260703-gby*****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries read in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The message returned by the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The token for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAV3MpHK1AP0pfERHZN5pu6kU****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9A51B1DF-96FF-3BCC-B08C-783161D3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The number of entries returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
