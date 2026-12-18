// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ListJobStepResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The task step information.</para>
        /// </summary>
        [NameInMap("JobSteps")]
        [Validation(Required=false)]
        public List<ListJobStepResponseBodyJobSteps> JobSteps { get; set; }
        public class ListJobStepResponseBodyJobSteps : TeaModel {
            /// <summary>
            /// <para>The time when the task was started. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-04-11T09:33:23Z</para>
            /// </summary>
            [NameInMap("BootTime")]
            [Validation(Required=false)]
            public string BootTime { get; set; }

            /// <summary>
            /// <para>The identifier of the task step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>01</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-11-28T17:13:51Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The destination connection information.</para>
            /// </summary>
            [NameInMap("DestConnForUser")]
            [Validation(Required=false)]
            public List<ListJobStepResponseBodyJobStepsDestConnForUser> DestConnForUser { get; set; }
            public class ListJobStepResponseBodyJobStepsDestConnForUser : TeaModel {
                /// <summary>
                /// <para>The IP address of the elastic network interface controller (NIC) used for the destination connection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.5.20</para>
                /// </summary>
                [NameInMap("EniIp")]
                [Validation(Required=false)]
                public string EniIp { get; set; }

            }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fullcheck find different records : 2372</para>
            /// </summary>
            [NameInMap("ErrMsg")]
            [Validation(Required=false)]
            public string ErrMsg { get; set; }

            /// <summary>
            /// <para>The fault information.</para>
            /// </summary>
            [NameInMap("ErrorDetails")]
            [Validation(Required=false)]
            public List<ListJobStepResponseBodyJobStepsErrorDetails> ErrorDetails { get; set; }
            public class ListJobStepResponseBodyJobStepsErrorDetails : TeaModel {
                /// <summary>
                /// <para>The error code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The URL of the help document.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://www.alibabacloud.com/help/en/dts/">https://www.alibabacloud.com/help/en/dts/</a></para>
                /// </summary>
                [NameInMap("HelpUrl")]
                [Validation(Required=false)]
                public string HelpUrl { get; set; }

            }

            /// <summary>
            /// <para>The time when the task was finished. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-03-15T02:15:14Z</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The latency of incremental data, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IncLatencyMilliseconds")]
            [Validation(Required=false)]
            public long? IncLatencyMilliseconds { get; set; }

            /// <summary>
            /// <para>The latency of incremental data, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("IncLatencySeconds")]
            [Validation(Required=false)]
            public long? IncLatencySeconds { get; set; }

            /// <summary>
            /// <para>The ID of the task step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>l02c1f7h179****</para>
            /// </summary>
            [NameInMap("JobStepId")]
            [Validation(Required=false)]
            public string JobStepId { get; set; }

            /// <summary>
            /// <para>The name of the task step. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Precheck: the precheck phase.</description></item>
            /// <item><description>Incremental data service: the incremental data collection phase.</description></item>
            /// <item><description>dts.step.struct.load: the schema migration phase.</description></item>
            /// <item><description>dts.step.data.load: the full data migration phase.</description></item>
            /// <item><description>etl-check: the ETL phase.</description></item>
            /// <item><description>Consistency check: the data validation phase.</description></item>
            /// <item><description>Synchronization: the incremental data synchronization phase.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Precheck</para>
            /// </summary>
            [NameInMap("JobStepName")]
            [Validation(Required=false)]
            public string JobStepName { get; set; }

            /// <summary>
            /// <para>The time when the task was modified. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-01-03T02:26:14Z</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public string ModifyTime { get; set; }

            /// <summary>
            /// <para>Indicates whether the acceleration feature is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NeedAcceleration")]
            [Validation(Required=false)]
            public bool? NeedAcceleration { get; set; }

            /// <summary>
            /// <para>The progress of the task step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Progress")]
            [Validation(Required=false)]
            public int? Progress { get; set; }

            /// <summary>
            /// <para>The sequence number of the task step. A smaller value indicates an earlier execution order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Serial")]
            [Validation(Required=false)]
            public int? Serial { get; set; }

            /// <summary>
            /// <para>The source connection information.</para>
            /// </summary>
            [NameInMap("SrcConnForUser")]
            [Validation(Required=false)]
            public List<ListJobStepResponseBodyJobStepsSrcConnForUser> SrcConnForUser { get; set; }
            public class ListJobStepResponseBodyJobStepsSrcConnForUser : TeaModel {
                /// <summary>
                /// <para>The IP address of the elastic network interface controller (NIC) used for the source connection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.5.10</para>
                /// </summary>
                [NameInMap("EniIp")]
                [Validation(Required=false)]
                public string EniIp { get; set; }

            }

            /// <summary>
            /// <para>The status of the task step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>○ Finished</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The number of subtasks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SubJobCount")]
            [Validation(Required=false)]
            public int? SubJobCount { get; set; }

            /// <summary>
            /// <para>The step information of the subtask.</para>
            /// </summary>
            [NameInMap("SubJobSteps")]
            [Validation(Required=false)]
            public List<ListJobStepResponseBodyJobStepsSubJobSteps> SubJobSteps { get; set; }
            public class ListJobStepResponseBodyJobStepsSubJobSteps : TeaModel {
                /// <summary>
                /// <para>The time when the subtask was started. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-01-02T02:00:21Z</para>
                /// </summary>
                [NameInMap("BootTime")]
                [Validation(Required=false)]
                public string BootTime { get; set; }

                /// <summary>
                /// <para>The identifier of the subtask step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>03</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The time when the subtask was created. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-09-20T02:13:12Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>UncaughtException:java.lang.NullPointerException</para>
                /// </summary>
                [NameInMap("ErrMsg")]
                [Validation(Required=false)]
                public string ErrMsg { get; set; }

                /// <summary>
                /// <para>The fault information.</para>
                /// </summary>
                [NameInMap("ErrorDetails")]
                [Validation(Required=false)]
                public List<ListJobStepResponseBodyJobStepsSubJobStepsErrorDetails> ErrorDetails { get; set; }
                public class ListJobStepResponseBodyJobStepsSubJobStepsErrorDetails : TeaModel {
                    /// <summary>
                    /// <para>The error code.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Success</para>
                    /// </summary>
                    [NameInMap("ErrorCode")]
                    [Validation(Required=false)]
                    public string ErrorCode { get; set; }

                    /// <summary>
                    /// <para>The URL of the help document.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://www.alibabacloud.com/help/en/dts/">https://www.alibabacloud.com/help/en/dts/</a></para>
                    /// </summary>
                    [NameInMap("HelpUrl")]
                    [Validation(Required=false)]
                    public string HelpUrl { get; set; }

                }

                /// <summary>
                /// <para>The time when the subtask was finished. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-03-15T02:15:14Z</para>
                /// </summary>
                [NameInMap("FinishTime")]
                [Validation(Required=false)]
                public string FinishTime { get; set; }

                /// <summary>
                /// <para>The latency of incremental data, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("IncLatencyMilliseconds")]
                [Validation(Required=false)]
                public string IncLatencyMilliseconds { get; set; }

                /// <summary>
                /// <para>The latency of incremental data, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("IncLatencySeconds")]
                [Validation(Required=false)]
                public long? IncLatencySeconds { get; set; }

                /// <summary>
                /// <para>The ID of the task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mj3z9w9s10am68o_0004_0000</para>
                /// </summary>
                [NameInMap("JobStepId")]
                [Validation(Required=false)]
                public string JobStepId { get; set; }

                /// <summary>
                /// <para>The name of the subtask step. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Precheck: the precheck phase.</description></item>
                /// <item><description>Incremental data service: the incremental data collection phase.</description></item>
                /// <item><description>dts.step.struct.load: the schema migration phase.</description></item>
                /// <item><description>dts.step.data.load: the full data migration phase.</description></item>
                /// <item><description>etl-check: the ETL phase.</description></item>
                /// <item><description>Consistency check: the data validation phase.</description></item>
                /// <item><description>Synchronization: the incremental data synchronization phase.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("JobStepName")]
                [Validation(Required=false)]
                public string JobStepName { get; set; }

                /// <summary>
                /// <para>The time when the subtask was modified. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-08-22T02:04:35Z</para>
                /// </summary>
                [NameInMap("ModifyTime")]
                [Validation(Required=false)]
                public string ModifyTime { get; set; }

                /// <summary>
                /// <para>Indicates whether the acceleration feature is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("NeedAcceleration")]
                [Validation(Required=false)]
                public bool? NeedAcceleration { get; set; }

                /// <summary>
                /// <para>The progress of the subtask step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Progress")]
                [Validation(Required=false)]
                public int? Progress { get; set; }

                /// <summary>
                /// <para>The sequence number of the subtask step. A smaller value indicates an earlier execution order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("Serial")]
                [Validation(Required=false)]
                public int? Serial { get; set; }

                /// <summary>
                /// <para>The status of the subtask step. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Failed: The subtask failed.</description></item>
                /// <item><description>Pause: The subtask is paused.</description></item>
                /// <item><description>Schedule: The subtask is scheduled.</description></item>
                /// <item><description>Init: The subtask is initialized.</description></item>
                /// <item><description>Running: The subtask is running.</description></item>
                /// <item><description>Catched: The subtask is waiting for synchronization.</description></item>
                /// <item><description>Finished: The subtask is finished.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>running</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

            }

            /// <summary>
            /// <para>The phase type used to distinguish between the full data and incremental data phases for Redis. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>full: the full data phase.</description></item>
            /// <item><description>inc: the incremental data phase.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>full</para>
            /// </summary>
            [NameInMap("redisPhaseType")]
            [Validation(Required=false)]
            public string RedisPhaseType { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>621BB4F8-3016-4FAA-8D5A-5D3163CC****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>Indicates whether the Console 2.0 API is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("UseV2API")]
        [Validation(Required=false)]
        public bool? UseV2API { get; set; }

    }

}
