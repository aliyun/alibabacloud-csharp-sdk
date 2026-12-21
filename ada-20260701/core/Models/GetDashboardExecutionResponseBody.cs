// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetDashboardExecutionResponseBody : TeaModel {
        /// <summary>
        /// <para>This parameter is returned only when the execution is submitted with <c>AutoPin=true</c> (strictly read-only computation). Valid values: <c>PENDING</c>, <c>PINNED</c>, <c>SUPERSEDED</c>, and <c>FAILED</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PINNED</para>
        /// </summary>
        [NameInMap("AutoPinStatus")]
        [Validation(Required=false)]
        public string AutoPinStatus { get; set; }

        /// <summary>
        /// <para>The latest time by which the execution must be completed. The value is a UNIX timestamp in milliseconds. If the execution is not completed within this time limit, the status is <c>EXPIRED</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795140540000</para>
        /// </summary>
        [NameInMap("DeadlineAt")]
        [Validation(Required=false)]
        public long? DeadlineAt { get; set; }

        /// <summary>
        /// <para>The error details when the execution fails, is canceled, or times out. This parameter is empty or not returned if no error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Code&quot;:&quot;EXECUTION_EXPIRED&quot;,&quot;Message&quot;:&quot;Dashboard Result execution deadline exceeded; run again to create a new Result&quot;,&quot;Retryable&quot;:false}</para>
        /// </summary>
        [NameInMap("Error")]
        [Validation(Required=false)]
        public GetDashboardExecutionResponseBodyError Error { get; set; }
        public class GetDashboardExecutionResponseBodyError : TeaModel {
            /// <summary>
            /// <para>The normalized diagnostic error code for the query execution failure. Valid values: <c>EXECUTION_EXPIRED</c>, <c>EXECUTION_CANCELLED</c>, <c>CONNECTOR_THROTTLED</c>, <c>CONNECTOR_TIMEOUT</c>, <c>CONNECTOR_ERROR</c>, <c>RESULT_SCHEMA_MISMATCH</c>, <c>RESULT_BUDGET_EXCEEDED</c>, and <c>EXECUTION_FAILED</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTION_EXPIRED</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The human-readable description of the failure cause.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Dashboard Result execution deadline exceeded; run again to create a new Result</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Indicates whether the error is a retryable fault. A value of <c>true</c> indicates that the error is retryable. A value of <c>false</c> indicates that you must modify the query or configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Retryable")]
            [Validation(Required=false)]
            public bool? Retryable { get; set; }

            /// <summary>
            /// <para>The raw error code from the upstream service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONNECTOR_QUERY_TIMEOUT</para>
            /// </summary>
            [NameInMap("UpstreamCode")]
            [Validation(Required=false)]
            public string UpstreamCode { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the query execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dqe_exampleOpaqueExecutionToken01</para>
        /// </summary>
        [NameInMap("ExecutionId")]
        [Validation(Required=false)]
        public string ExecutionId { get; set; }

        /// <summary>
        /// <para>The time when the execution reaches a terminal state. The value is a UNIX timestamp in milliseconds. This parameter is empty or not returned if the execution is not completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795140270000</para>
        /// </summary>
        [NameInMap("FinishedAt")]
        [Validation(Required=false)]
        public long? FinishedAt { get; set; }

        /// <summary>
        /// <para>The time when the execution record was created. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795140240000</para>
        /// </summary>
        [NameInMap("GmtCreate")]
        [Validation(Required=false)]
        public long? GmtCreate { get; set; }

        /// <summary>
        /// <para>The ID of the logical query that corresponds to the execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>q_revenue_daily</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>The unique identity of the request. It is used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The current execution status. Valid values: <c>QUEUED</c>, <c>RUNNING</c>, <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELLED</c>, and <c>EXPIRED</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The dashboard version number specified when the execution was submitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
