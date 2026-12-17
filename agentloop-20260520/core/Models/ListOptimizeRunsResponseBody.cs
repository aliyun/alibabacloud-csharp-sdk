// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListOptimizeRunsResponseBody : TeaModel {
        /// <summary>
        /// <para>The summary content is determined by the task type and is not affected by the filter conditions on the current page. For example, BenchmarkRegression can return the run ID and summary of the most recent valid full backtest.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;latestFullRunId&quot;:&quot;or-20261215-0001&quot;}</para>
        /// </summary>
        [NameInMap("extra")]
        [Validation(Required=false)]
        public Dictionary<string, object> Extra { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg5MA==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of run instances.</para>
        /// </summary>
        [NameInMap("optimizeRuns")]
        [Validation(Required=false)]
        public List<ListOptimizeRunsResponseBodyOptimizeRuns> OptimizeRuns { get; set; }
        public class ListOptimizeRunsResponseBodyOptimizeRuns : TeaModel {
            /// <summary>
            /// <para>The number of executed attempts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("attemptCount")]
            [Validation(Required=false)]
            public int? AttemptCount { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-12T10:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The current run stage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>attribution</para>
            /// </summary>
            [NameInMap("currentStage")]
            [Validation(Required=false)]
            public string CurrentStage { get; set; }

            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InternalError</para>
            /// </summary>
            [NameInMap("errorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The optimize run failed.</para>
            /// </summary>
            [NameInMap("errorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The run overview and finite state information. Full result references, frozen outputs, and publish receipts are read by calling GetOptimizeRun.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;inputSelection&quot;: &quot;trigger-re&quot;,
            ///     &quot;inputSelectorHash&quot;: &quot;sha256:43cfdbfc0260d11d3491c4987478a1a0e9966dda88*************&quot;,
            ///     &quot;sourceTrajectoryScanSkipped&quot;: true,
            ///     &quot;featureTriggerTrajectoryCount&quot;: 1011,
            ///     &quot;incompleteTriggerTrajectoryCount&quot;: 0
            /// }</para>
            /// </summary>
            [NameInMap("extra")]
            [Validation(Required=false)]
            public Dictionary<string, object> Extra { get; set; }

            /// <summary>
            /// <para>The completion time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-12T10:01:00Z</para>
            /// </summary>
            [NameInMap("finishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The maximum number of attempts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("maxAttempts")]
            [Validation(Required=false)]
            public int? MaxAttempts { get; set; }

            /// <summary>
            /// <para>The ID of the run instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>or-20260812-0001</para>
            /// </summary>
            [NameInMap("optimizeRunId")]
            [Validation(Required=false)]
            public string OptimizeRunId { get; set; }

            /// <summary>
            /// <para>The name of the optimization task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>efficiency-analysis</para>
            /// </summary>
            [NameInMap("optimizeTaskName")]
            [Validation(Required=false)]
            public string OptimizeTaskName { get; set; }

            /// <summary>
            /// <para>The current run progress. The fields are defined by the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;total&quot;: 1469,
            ///     &quot;skipped&quot;: 2,
            ///     &quot;processed&quot;: 370,
            ///     &quot;succeeded&quot;: 368
            /// }</para>
            /// </summary>
            [NameInMap("progress")]
            [Validation(Required=false)]
            public Dictionary<string, object> Progress { get; set; }

            /// <summary>
            /// <para>The first start time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-12T10:00:01Z</para>
            /// </summary>
            [NameInMap("startTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The run status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Succeeded</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The number of analysis trajectories.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("trajectoryCount")]
            [Validation(Required=false)]
            public long? TrajectoryCount { get; set; }

            /// <summary>
            /// <para>The trigger type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Scheduled</para>
            /// </summary>
            [NameInMap("triggerType")]
            [Validation(Required=false)]
            public string TriggerType { get; set; }

            /// <summary>
            /// <para>The snapshot of the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EfficiencyAnalysis</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The end time of the analysis window, in UNIX seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786432690</para>
            /// </summary>
            [NameInMap("windowEndTime")]
            [Validation(Required=false)]
            public long? WindowEndTime { get; set; }

            /// <summary>
            /// <para>The start time of the analysis window, in UNIX seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786432688</para>
            /// </summary>
            [NameInMap("windowStartTime")]
            [Validation(Required=false)]
            public long? WindowStartTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-3D4E-5F6G-7H8I9J0K1L2M</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
