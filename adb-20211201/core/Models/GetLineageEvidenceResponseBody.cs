// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetLineageEvidenceResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the lineage evidence. If no corresponding evidence is found, the details are empty.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetLineageEvidenceResponseBodyData Data { get; set; }
        public class GetLineageEvidenceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The process ID of the lineage evidence, which corresponds to the ProcessId in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>202608061234567890</para>
            /// </summary>
            [NameInMap("ProcessId")]
            [Validation(Required=false)]
            public string ProcessId { get; set; }

            /// <summary>
            /// <para>The raw SQL recorded in the evidence, which may contain comments and literals. If the evidence originates from Spark, this field is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INSERT INTO sales.order_summary SELECT order_id, amount FROM sales.orders</para>
            /// </summary>
            [NameInMap("RawSql")]
            [Validation(Required=false)]
            public string RawSql { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
