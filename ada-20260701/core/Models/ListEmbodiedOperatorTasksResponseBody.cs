// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListEmbodiedOperatorTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of task summaries that match the filter conditions for the current tenant. For specific fields, refer to the additional response parameter descriptions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TaskId&quot;:&quot;opt_0123456789abcdef0123456789abcdef&quot;,&quot;Name&quot;:&quot;qc-demo-task&quot;,&quot;OperatorId&quot;:&quot;embodied_precheck_mc&quot;,&quot;ResolvedVersion&quot;:&quot;v1.0.0&quot;,&quot;State&quot;:&quot;succeeded&quot;,&quot;CancelRequested&quot;:false,&quot;CreatedAt&quot;:1797590000000,&quot;UpdatedAt&quot;:1797590120000,&quot;ResultStatus&quot;:&quot;available&quot;,&quot;ErrorCode&quot;:null}]</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<ListEmbodiedOperatorTasksResponseBodyItems> Items { get; set; }
        public class ListEmbodiedOperatorTasksResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>Indicates whether a cancellation request has been accepted. A value of <c>true</c> does not mean that the remote execution has stopped.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CancelRequested")]
            [Validation(Required=false)]
            public bool? CancelRequested { get; set; }

            /// <summary>
            /// <para>The acceptance time of the task. The value is a UNIX timestamp in milliseconds.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797590000000</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public long? CreatedAt { get; set; }

            /// <summary>
            /// <para>The public error code for the task failure reason. The value is <c>null</c> if no task error occurs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TaskTimeout</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The display name of the task. If Name is not specified during creation, TaskId is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qc-demo-task</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The unique identifier of the operator used by the task.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>embodied_precheck_mc</para>
            /// </summary>
            [NameInMap("OperatorId")]
            [Validation(Required=false)]
            public string OperatorId { get; set; }

            /// <summary>
            /// <para>The operator version fixed at the time of acceptance.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1.0.0</para>
            /// </summary>
            [NameInMap("ResolvedVersion")]
            [Validation(Required=false)]
            public string ResolvedVersion { get; set; }

            /// <summary>
            /// <para>The readiness status of the artifact, which is independent of the execution status. Valid values: <c>pending</c> (waiting for results), <c>available</c> (readable), <c>unavailable</c> (no available artifacts), and <c>failed</c> (archiving failed).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>available</para>
            /// </summary>
            [NameInMap("ResultStatus")]
            [Validation(Required=false)]
            public string ResultStatus { get; set; }

            /// <summary>
            /// <para>The execution status of the task. Valid values: <c>accepted</c>, <c>submitting</c>, <c>queued</c>, <c>running</c>, <c>cancelling</c>, <c>succeeded</c>, <c>failed</c>, <c>cancelled</c>, and <c>unknown</c>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>succeeded</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The unique identifier of the task. The format is <c>opt_</c> followed by 32 lowercase hexadecimal characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opt_0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The last update time of the task status. The value is a UNIX timestamp in milliseconds.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797590120000</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public long? UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The actual page size used for the current page. Valid values: <c>1</c> to <c>100</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. The value is <c>null</c> if the current page is the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ==</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID, which is used for Tracing Analysis and troubleshooting.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the operation is successful. A value of <c>true</c> indicates success. If the operation fails, an error response is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
