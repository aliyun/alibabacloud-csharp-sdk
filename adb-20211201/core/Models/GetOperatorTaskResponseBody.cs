// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetOperatorTaskResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetOperatorTaskResponseBodyData Data { get; set; }
        public class GetOperatorTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-12-22T11:15:00+08:00</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;Code&quot;:&quot;INVALID_ARGUMENT&quot;,&quot;Message&quot;:&quot;unknown item_ids for task &quot;op_4d5e6f708192a3b4c5d6e7f89f1c2b3a&quot;&quot;}</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public object Error { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[
            ///       {
            ///         &quot;Id&quot;: &quot;item_0&quot;, &quot;Status&quot;: &quot;SUCCEEDED&quot;, &quot;PolicyOutcome&quot;: &quot;ALLOW&quot;,
            ///         &quot;Artifacts&quot;: [{&quot;Kind&quot;:&quot;image&quot;,&quot;Uri&quot;:&quot;oss://bucket/mmkb-out/op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8/item_0.png&quot;,&quot;Format&quot;:&quot;png&quot;,&quot;Sha256&quot;:&quot;3b1f2c8d9e0a4b5c6d7e8f90a1b2c3d4e5f60718293a4b5c6d7e8f9012345678&quot;,&quot;SizeBytes&quot;:18432}],
            ///         &quot;Data&quot;: {&quot;width&quot;:150,&quot;height&quot;:100,&quot;format&quot;:&quot;png&quot;}, &quot;ElapsedMs&quot;: 1200
            ///       },
            ///       {
            ///         &quot;Id&quot;: &quot;item_b&quot;, &quot;Status&quot;: &quot;SUCCEEDED&quot;, &quot;PolicyOutcome&quot;: &quot;ALLOW&quot;,
            ///         &quot;Artifacts&quot;: [{&quot;Kind&quot;:&quot;image&quot;,&quot;Uri&quot;:&quot;oss://bucket/mmkb-out/op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8/item_b.png&quot;,&quot;Format&quot;:&quot;png&quot;,&quot;Sha256&quot;:&quot;a1b2c3d4e5f60718293a4b5c6d7e8f903b1f2c8d9e0a4b5c6d7e8f9012345678&quot;,&quot;SizeBytes&quot;:16200}],
            ///         &quot;Data&quot;: {&quot;width&quot;:150,&quot;height&quot;:90,&quot;format&quot;:&quot;png&quot;}, &quot;ElapsedMs&quot;: 1080
            ///       }
            ///     ]</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public object Items { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>resize_image</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;Total&quot;:2,&quot;Pending&quot;:0,&quot;Running&quot;:0,&quot;Succeeded&quot;:2,&quot;Failed&quot;:0,&quot;Cancelled&quot;:0,&quot;Held&quot;:0}</para>
            /// </summary>
            [NameInMap("Summary")]
            [Validation(Required=false)]
            public object Summary { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>tr_1a2b3c4d5e6f</para>
            /// </summary>
            [NameInMap("TraceId")]
            [Validation(Required=false)]
            public string TraceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-12-22T11:15:03+08:00</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;ModelCalls&quot;:0,&quot;PromptTokens&quot;:0,&quot;CompletionTokens&quot;:0}</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public object Usage { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>v1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
