// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ListEdgeEvidenceResponseBody : TeaModel {
        /// <summary>
        /// <para>The lineage evidence and pagination cursor between the specified source object and target object.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListEdgeEvidenceResponseBodyData Data { get; set; }
        public class ListEdgeEvidenceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of evidence records on the current page, sorted in descending lexicographical order of ProcessId.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListEdgeEvidenceResponseBodyDataItems> Items { get; set; }
            public class ListEdgeEvidenceResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The inference confidence of the lineage relationship. HIGH indicates high confidence, and LOW indicates low confidence.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HIGH</para>
                /// </summary>
                [NameInMap("Confidence")]
                [Validation(Required=false)]
                public string Confidence { get; set; }

                /// <summary>
                /// <para>The level of the lineage relationship. TABLE indicates the table level, and COLUMN indicates the column level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE</para>
                /// </summary>
                [NameInMap("EdgeType")]
                [Validation(Required=false)]
                public string EdgeType { get; set; }

                /// <summary>
                /// <para>The time when the evidence was generated. The format is yyyy-MM-dd HH:mm:ss.SSS, accurate to milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-06 12:34:56.789</para>
                /// </summary>
                [NameInMap("EventTime")]
                [Validation(Required=false)]
                public string EventTime { get; set; }

                /// <summary>
                /// <para>The process ID of the lineage evidence. You can use this ID to call GetLineageEvidence to query the original SQL statement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>202608061234567890</para>
                /// </summary>
                [NameInMap("ProcessId")]
                [Validation(Required=false)]
                public string ProcessId { get; set; }

                /// <summary>
                /// <para>The type of SQL operation that generated the lineage relationship. For example, INSERT_SELECT indicates that query results are written to the target table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INSERT_SELECT</para>
                /// </summary>
                [NameInMap("SqlOperation")]
                [Validation(Required=false)]
                public string SqlOperation { get; set; }

                /// <summary>
                /// <para>The time when the record was last written. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1785990900000</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

            }

            /// <summary>
            /// <para>The cursor for the next page. Pass this value to AfterProcessId to continue the query. This field is empty when no more pages are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>202608061200000001</para>
            /// </summary>
            [NameInMap("NextProcessId")]
            [Validation(Required=false)]
            public string NextProcessId { get; set; }

            /// <summary>
            /// <para>The canonical physical identifier of the source object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE.adb.123456</para>
            /// </summary>
            [NameInMap("SourceObjectName")]
            [Validation(Required=false)]
            public string SourceObjectName { get; set; }

            /// <summary>
            /// <para>The canonical physical identifier of the target object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE.adb.654321</para>
            /// </summary>
            [NameInMap("TargetObjectName")]
            [Validation(Required=false)]
            public string TargetObjectName { get; set; }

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
