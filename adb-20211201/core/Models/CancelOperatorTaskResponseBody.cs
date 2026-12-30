// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CancelOperatorTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;Success&quot;: true,
        ///     &quot;TraceId&quot;: &quot;tr_1f2e3d4c5b6a&quot;,
        ///     &quot;TaskId&quot;: &quot;op_4d5e6f708192a3b4c5d6e7f89f1c2b3a&quot;,
        ///     &quot;Status&quot;: &quot;RUNNING&quot;,
        ///     &quot;Results&quot;: [
        ///       {&quot;Id&quot;:&quot;item_0&quot;,&quot;CancelResult&quot;:&quot;CANCELLED&quot;},
        ///       {&quot;Id&quot;:&quot;item_1&quot;,&quot;CancelResult&quot;:&quot;TOO_LATE&quot;},
        ///       {&quot;Id&quot;:&quot;item_2&quot;,&quot;CancelResult&quot;:&quot;ALREADY_TERMINAL&quot;}
        ///     ]
        ///   }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CancelOperatorTaskResponseBodyData Data { get; set; }
        public class CancelOperatorTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Code&quot;:&quot;INVALID_ARGUMENT&quot;,&quot;Message&quot;:&quot;unknown item_ids for task &quot;op_4d5e6f708192a3b4c5d6e7f89f1c2b3a&quot;&quot;}</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public object Error { get; set; }

            /// <summary>
            /// <para>The list of cancellation results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       {&quot;Id&quot;:&quot;item_0&quot;,&quot;CancelResult&quot;:&quot;CANCELLED&quot;},
            ///       {&quot;Id&quot;:&quot;item_1&quot;,&quot;CancelResult&quot;:&quot;TOO_LATE&quot;},
            ///       {&quot;Id&quot;:&quot;item_2&quot;,&quot;CancelResult&quot;:&quot;ALREADY_TERMINAL&quot;}
            ///     ]</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public object Results { get; set; }

            /// <summary>
            /// <para>The recalculated aggregated status of the task after cancellation. Valid values: PENDING, RUNNING, SUCCEEDED, PARTIAL, FAILED, and CANCELLED. If there are still pending or running items, the value is RUNNING. If all items are canceled, the value is CANCELLED. If there is a mix of terminal states, the value is PARTIAL. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PARTIAL</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Indicates whether the business operation is successful. If the value is true, the cancellation results for individual items are returned. If the value is false, a business error envelope is returned. In this case, Data contains only Success, TraceId, and Error, and the HTTP status code remains 200. The failure to cancel a single item does not count as a business failure and is indicated by Results[].CancelResult.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

            /// <summary>
            /// <para>The ID of the task, in the format of op_ followed by a 32-character hexadecimal string, totaling 35 characters. It is returned only when the operation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The backend Tracing Analysis ID, in the format of tr_ followed by a 12-character hexadecimal string. It is returned for both successful and failed business operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr_1a2b3c4d5e6f</para>
            /// </summary>
            [NameInMap("TraceId")]
            [Validation(Required=false)]
            public string TraceId { get; set; }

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
