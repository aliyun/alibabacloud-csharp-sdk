// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListSessionScanExecutionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. If the request fails, a backend error code such as ERR.* or InvalidParameter.* is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of execution records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;taskKey&quot;:&quot;SCAN-20261214-0123456789ab&quot;,&quot;name&quot;:&quot;Weekly feedback analysis&quot;,&quot;analysisType&quot;:&quot;CUSTOM_ANALYSIS&quot;,&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;status&quot;:&quot;SUCCESS&quot;}]</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListSessionScanExecutionsResponseBodyItems> Items { get; set; }
        public class ListSessionScanExecutionsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The analysis type. Valid values: SEMANTIC for semantic optimization, and CUSTOM_ANALYSIS for custom analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CUSTOM_ANALYSIS</para>
            /// </summary>
            [NameInMap("analysisType")]
            [Validation(Required=false)]
            public string AnalysisType { get; set; }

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
            /// <para>The task definition ID, which is returned by the create operation or the task list. The value is a string representing a positive integer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("definitionId")]
            [Validation(Required=false)]
            public string DefinitionId { get; set; }

            /// <summary>
            /// <para>The scheduling and delivery status. This status changes asynchronously after the task is accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBMITTED</para>
            /// </summary>
            [NameInMap("dispatchStatus")]
            [Validation(Required=false)]
            public string DispatchStatus { get; set; }

            /// <summary>
            /// <para>The execution end time. The time is displayed in UTC. This parameter is empty if the task has not ended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-14T01:01:00Z</para>
            /// </summary>
            [NameInMap("endedAt")]
            [Validation(Required=false)]
            public string EndedAt { get; set; }

            /// <summary>
            /// <para>The execution mode. Valid values: MANUAL for manual execution, and SCHEDULED for scheduled execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MANUAL</para>
            /// </summary>
            [NameInMap("executionMode")]
            [Validation(Required=false)]
            public string ExecutionMode { get; set; }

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
            /// <para>The analysis scenario. Valid values: GENERAL for general analysis (default), FEEDBACK for like and dislike analysis, and CREDIT for actual deduction analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FEEDBACK</para>
            /// </summary>
            [NameInMap("scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The actual start time. The time is displayed in UTC. This parameter is empty if the task has not started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-14T01:00:01Z</para>
            /// </summary>
            [NameInMap("startedAt")]
            [Validation(Required=false)]
            public string StartedAt { get; set; }

            /// <summary>
            /// <para>The scan status. Valid values: QUEUED for queued, RUNNING for running, SUCCESS for successful, FAILED for failed, and CANCELLED for canceled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The execution ID of a scan. This ID is returned by the run operation or the execution record list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SCAN-20261214-0123456789ab</para>
            /// </summary>
            [NameInMap("taskKey")]
            [Validation(Required=false)]
            public string TaskKey { get; set; }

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

        /// <summary>
        /// <para>The error message. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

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
        /// <para>The total number of records that are visible based on the current permissions and filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
