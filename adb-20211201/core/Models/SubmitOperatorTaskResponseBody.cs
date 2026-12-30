// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class SubmitOperatorTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;Success&quot;: true,
        ///     &quot;TraceId&quot;: &quot;tr_1a2b3c4d5e6f&quot;,
        ///     &quot;TaskId&quot;: &quot;op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8&quot;,
        ///     &quot;Operator&quot;: &quot;resize_image&quot;,
        ///     &quot;Version&quot;: &quot;v1&quot;,
        ///     &quot;Status&quot;: &quot;PENDING&quot;,
        ///     &quot;Summary&quot;: {&quot;Total&quot;:2,&quot;Pending&quot;:2,&quot;Running&quot;:0,&quot;Succeeded&quot;:0,&quot;Failed&quot;:0,&quot;Cancelled&quot;:0,&quot;Held&quot;:0},
        ///     &quot;Items&quot;: [{&quot;Id&quot;:&quot;item_0&quot;,&quot;Status&quot;:&quot;PENDING&quot;},{&quot;Id&quot;:&quot;item_b&quot;,&quot;Status&quot;:&quot;PENDING&quot;}],
        ///     &quot;Usage&quot;: {&quot;ModelCalls&quot;:0,&quot;PromptTokens&quot;:0,&quot;CompletionTokens&quot;:0},
        ///     &quot;CreatedAt&quot;: &quot;2026-12-24T11:15:00+08:00&quot;,
        ///     &quot;UpdatedAt&quot;: &quot;2026-12-24T11:15:00+08:00&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public SubmitOperatorTaskResponseBodyData Data { get; set; }
        public class SubmitOperatorTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the task was created. The time is in ISO 8601 format with second precision and in the UTC+8 time zone. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-22T11:15:00+08:00</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///       &quot;Code&quot;: &quot;OPERATOR_DISABLED&quot;,
            ///       &quot;Message&quot;: &quot;operator &quot;render_sensitive_image@v1&quot; is not enabled on the current cluster version&quot;,
            ///       &quot;Retryable&quot;: false
            ///     }</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public object Error { get; set; }

            /// <summary>
            /// <para>The list data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Id&quot;:&quot;item_0&quot;,&quot;Status&quot;:&quot;PENDING&quot;},{&quot;Id&quot;:&quot;item_b&quot;,&quot;Status&quot;:&quot;PENDING&quot;}]</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public object Items { get; set; }

            /// <summary>
            /// <para>The name of the operator accepted for the task. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>resize_image</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The aggregated status of the task. PENDING indicates that all items are waiting to be processed. RUNNING indicates that there are still items waiting to be processed or running. SUCCEEDED, FAILED, and CANCELLED indicate that all items are successful, failed, and canceled, respectively. PARTIAL indicates other mixed terminal states. The terminal states are SUCCEEDED, PARTIAL, FAILED, and CANCELLED. The acceptance response is usually PENDING.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Indicates whether the business operation is successful. If the value is true, the task snapshot is returned. If the value is false, a business error envelope is returned, and Data only contains Success, TraceId, and Error. The HTTP status code remains 200.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

            /// <summary>
            /// <para>The summary.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Total&quot;:2,&quot;Pending&quot;:2,&quot;Running&quot;:0,&quot;Succeeded&quot;:0,&quot;Failed&quot;:0,&quot;Cancelled&quot;:0,&quot;Held&quot;:0}</para>
            /// </summary>
            [NameInMap("Summary")]
            [Validation(Required=false)]
            public object Summary { get; set; }

            /// <summary>
            /// <para>The task ID. The format is an opaque random value of op_ followed by 32 hexadecimal characters (35 characters in total). This ID is used for subsequent progress queries and cancellations. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The backend Tracing Analysis ID. The format is tr_ followed by 12 hexadecimal characters. It is returned for both successful and failed business operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr_1a2b3c4d5e6f</para>
            /// </summary>
            [NameInMap("TraceId")]
            [Validation(Required=false)]
            public string TraceId { get; set; }

            /// <summary>
            /// <para>The time when the task was last updated. The value is the maximum update time of the task and all items. The time is in ISO 8601 format with second precision and in the UTC+8 time zone. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-22T11:15:00+08:00</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The usage statistics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ModelCalls&quot;:0,&quot;PromptTokens&quot;:0,&quot;CompletionTokens&quot;:0}</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public object Usage { get; set; }

            /// <summary>
            /// <para>The version of the operator accepted for the task. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
