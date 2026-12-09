// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeDiagnosisTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F0983B43-B2EC-536A-8791-142B5CF1E9B6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The subtask list.</para>
        /// </summary>
        [NameInMap("TaskList")]
        [Validation(Required=false)]
        public List<DescribeDiagnosisTasksResponseBodyTaskList> TaskList { get; set; }
        public class DescribeDiagnosisTasksResponseBodyTaskList : TeaModel {
            /// <summary>
            /// <para>The ratio of the accumulated time consumed by all operators of the task divided by the task parallelism to the ElapsedTime. This ratio can be used to determine whether the task is genuinely time-consuming. A larger ratio indicates that the task spends most of its time actually executing computing tasks. A smaller ratio indicates that the task spends most of its time waiting to be scheduled or being blocked for other reasons.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.89</para>
            /// </summary>
            [NameInMap("ComputeTimeRatio")]
            [Validation(Required=false)]
            public string ComputeTimeRatio { get; set; }

            /// <summary>
            /// <para>The parallelism of the task execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("Drivers")]
            [Validation(Required=false)]
            public string Drivers { get; set; }

            /// <summary>
            /// <para>The duration from the creation to the completion of the task. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>456</para>
            /// </summary>
            [NameInMap("ElapsedTime")]
            [Validation(Required=false)]
            public long? ElapsedTime { get; set; }

            /// <summary>
            /// <para>The amount of input data for the task. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("InputDataSize")]
            [Validation(Required=false)]
            public long? InputDataSize { get; set; }

            /// <summary>
            /// <para>The number of input data rows for the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>105</para>
            /// </summary>
            [NameInMap("InputRows")]
            [Validation(Required=false)]
            public long? InputRows { get; set; }

            /// <summary>
            /// <para>The total time consumed by operators of the task on a specific node. This is the accumulated value across multiple threads and can be used to determine whether long-tail computing exists. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("OperatorCost")]
            [Validation(Required=false)]
            public long? OperatorCost { get; set; }

            /// <summary>
            /// <para>The amount of output data for the task. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("OutputDataSize")]
            [Validation(Required=false)]
            public long? OutputDataSize { get; set; }

            /// <summary>
            /// <para>The number of output data rows for the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>105</para>
            /// </summary>
            [NameInMap("OutputRows")]
            [Validation(Required=false)]
            public long? OutputRows { get; set; }

            /// <summary>
            /// <para>The peak memory usage of the task. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>234</para>
            /// </summary>
            [NameInMap("PeakMemory")]
            [Validation(Required=false)]
            public long? PeakMemory { get; set; }

            /// <summary>
            /// <para>The queuing time before the task is executed. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("QueuedTime")]
            [Validation(Required=false)]
            public string QueuedTime { get; set; }

            /// <summary>
            /// <para>The time consumed to scan data for tasks with data sources. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanCost")]
            [Validation(Required=false)]
            public long? ScanCost { get; set; }

            /// <summary>
            /// <para>The amount of scanned data for the task. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("ScanDataSize")]
            [Validation(Required=false)]
            public long? ScanDataSize { get; set; }

            /// <summary>
            /// <para>The number of scanned data rows for tasks with data sources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanRows")]
            [Validation(Required=false)]
            public long? ScanRows { get; set; }

            /// <summary>
            /// <para>The final execution status of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>FINISHED: The task is completed.</description></item>
            /// <item><description>CANCELED: The task is canceled.</description></item>
            /// <item><description>ABORTED: The task is aborted.</description></item>
            /// <item><description>FAILED: The task failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The timestamp when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-12 00:00:12</para>
            /// </summary>
            [NameInMap("TaskCreateTime")]
            [Validation(Required=false)]
            public long? TaskCreateTime { get; set; }

            /// <summary>
            /// <para>The timestamp when the task actually ended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-22 00:00:00</para>
            /// </summary>
            [NameInMap("TaskEndTime")]
            [Validation(Required=false)]
            public long? TaskEndTime { get; set; }

            /// <summary>
            /// <para>The IP address of the machine where the task is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.XX.XX</para>
            /// </summary>
            [NameInMap("TaskHost")]
            [Validation(Required=false)]
            public string TaskHost { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22568****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The total number of tasks in a specific stage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>33</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
