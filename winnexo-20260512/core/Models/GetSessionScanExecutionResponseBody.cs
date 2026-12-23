// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetSessionScanExecutionResponseBody : TeaModel {
        /// <summary>
        /// <para>The analysis type. Valid values: SEMANTIC (semantic optimization) and CUSTOM_ANALYSIS (custom analysis).</para>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM_ANALYSIS</para>
        /// </summary>
        [NameInMap("analysisType")]
        [Validation(Required=false)]
        public string AnalysisType { get; set; }

        /// <summary>
        /// <para>The identifier of the reason why the operation cannot be executed. This parameter is empty if the operation can be executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_RESULT_NOT_READY</para>
        /// </summary>
        [NameInMap("blockedReason")]
        [Validation(Required=false)]
        public string BlockedReason { get; set; }

        /// <summary>
        /// <para>Specifies whether the current execution allows a new round of follow-up questions. This value is always false for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canContinue")]
        [Validation(Required=false)]
        public bool? CanContinue { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code such as ERR.* or InvalidParameter.* indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The count unit. Valid values: TURN (Q&amp;A turn) and CONVERSATION (conversation).</para>
        /// 
        /// <b>Example:</b>
        /// <para>TURN</para>
        /// </summary>
        [NameInMap("countUnit")]
        [Validation(Required=false)]
        public string CountUnit { get; set; }

        /// <summary>
        /// <para>The time when the record was created. The time is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T01:00:00Z</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The task definition ID, which is returned by the create operation or the task list. The value is a positive integer in text format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("definitionId")]
        [Validation(Required=false)]
        public string DefinitionId { get; set; }

        /// <summary>
        /// <para>The task definition version used for the current execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("definitionVersion")]
        [Validation(Required=false)]
        public int? DefinitionVersion { get; set; }

        /// <summary>
        /// <para>The scheduling and delivery status. The status changes asynchronously after the request is accepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUBMITTED</para>
        /// </summary>
        [NameInMap("dispatchStatus")]
        [Validation(Required=false)]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// <para>The execution end time. The time is displayed in UTC. This parameter is empty if the execution has not ended.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T01:01:00Z</para>
        /// </summary>
        [NameInMap("endedAt")]
        [Validation(Required=false)]
        public string EndedAt { get; set; }

        /// <summary>
        /// <para>The execution mode. Valid values: MANUAL (manual) and SCHEDULED (scheduled).</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("executionMode")]
        [Validation(Required=false)]
        public string ExecutionMode { get; set; }

        /// <summary>
        /// <para>The public failure reason. This parameter is empty if the execution is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analysis materials are unavailable</para>
        /// </summary>
        [NameInMap("failureReason")]
        [Validation(Required=false)]
        public string FailureReason { get; set; }

        /// <summary>
        /// <para>The error description. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The task name. The name must be 1 to 30 characters in length after leading and trailing spaces are removed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weekly feedback analysis</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The current processing phase of the scan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS</para>
        /// </summary>
        [NameInMap("progressPhase")]
        [Validation(Required=false)]
        public string ProgressPhase { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The artifact type. Valid values: NONE (no artifact), SEMANTIC_SUGGESTIONS (suggestions), and ANALYSIS_CONVERSATION (analysis conversation).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_CONVERSATION</para>
        /// </summary>
        [NameInMap("resultType")]
        [Validation(Required=false)]
        public string ResultType { get; set; }

        /// <summary>
        /// <para>The description of the scan coverage and skipped records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Skipped 1 unassociated Q&amp;A turn</para>
        /// </summary>
        [NameInMap("scanNotice")]
        [Validation(Required=false)]
        public string ScanNotice { get; set; }

        /// <summary>
        /// <para>The number of scanned records. For the unit, see countUnit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("scannedCount")]
        [Validation(Required=false)]
        public int? ScannedCount { get; set; }

        /// <summary>
        /// <para>The analysis scenario. Valid values: GENERAL (general analysis, default), FEEDBACK (upvote and downvote analysis), and CREDIT (actual deduction analysis).</para>
        /// 
        /// <b>Example:</b>
        /// <para>FEEDBACK</para>
        /// </summary>
        [NameInMap("scenario")]
        [Validation(Required=false)]
        public string Scenario { get; set; }

        /// <summary>
        /// <para>The actual start time. The time is displayed in UTC. This parameter is empty if the execution has not started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T01:00:01Z</para>
        /// </summary>
        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public string StartedAt { get; set; }

        /// <summary>
        /// <para>The scan status. Valid values: QUEUED (queued), RUNNING (running), SUCCESS (successful), FAILED (failed), and CANCELLED (canceled).</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The execution ID of a scan, which is returned by the run operation or the execution record list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCAN-20261214-0123456789ab</para>
        /// </summary>
        [NameInMap("taskKey")]
        [Validation(Required=false)]
        public string TaskKey { get; set; }

        /// <summary>
        /// <para>The target number of records for the current scan. This parameter is empty if the number is unknown.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The trigger source of the current execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL_START</para>
        /// </summary>
        [NameInMap("triggerType")]
        [Validation(Required=false)]
        public string TriggerType { get; set; }

        /// <summary>
        /// <para>The end time of the current scan window, exclusive. The time is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-13T00:00:00Z</para>
        /// </summary>
        [NameInMap("windowEnd")]
        [Validation(Required=false)]
        public string WindowEnd { get; set; }

        /// <summary>
        /// <para>The start time of the current scan window, inclusive. The time is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-12T00:00:00Z</para>
        /// </summary>
        [NameInMap("windowStart")]
        [Validation(Required=false)]
        public string WindowStart { get; set; }

    }

}
