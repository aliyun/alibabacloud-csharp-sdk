// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ExecuteDashboardQueriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of execution receipts corresponding to each target query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;QueryId&quot;:&quot;q_revenue_daily&quot;,&quot;ExecutionId&quot;:&quot;dqe_exampleOpaqueExecutionToken01&quot;,&quot;Status&quot;:&quot;QUEUED&quot;}]</para>
        /// </summary>
        [NameInMap("Executions")]
        [Validation(Required=false)]
        public List<ExecuteDashboardQueriesResponseBodyExecutions> Executions { get; set; }
        public class ExecuteDashboardQueriesResponseBodyExecutions : TeaModel {
            /// <summary>
            /// <para>The query execution ID generated or reused for this submission. It is used to query the progress, read the results, or cancel the execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dqe_exampleOpaqueExecutionToken01</para>
            /// </summary>
            [NameInMap("ExecutionId")]
            [Validation(Required=false)]
            public string ExecutionId { get; set; }

            /// <summary>
            /// <para>The target logical query ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>q_revenue_daily</para>
            /// </summary>
            [NameInMap("QueryId")]
            [Validation(Required=false)]
            public string QueryId { get; set; }

            /// <summary>
            /// <para>The status of the submission receipt. Valid values: <c>QUEUED</c> (queued for execution) and <c>REUSED</c> (reuses an existing successful result, no waiting required).</para>
            /// 
            /// <b>Example:</b>
            /// <para>QUEUED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identity of the request. It is used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
