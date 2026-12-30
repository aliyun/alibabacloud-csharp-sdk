// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetLineageEdgesResponseBody : TeaModel {
        /// <summary>
        /// <para>The lineage relationships of the current object and its direct upstream and downstream objects.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetLineageEdgesResponseBodyData Data { get; set; }
        public class GetLineageEdgesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of direct downstream relationships. The source object of each relationship is the object queried in this request.</para>
            /// </summary>
            [NameInMap("Downstream")]
            [Validation(Required=false)]
            public List<GetLineageEdgesResponseBodyDataDownstream> Downstream { get; set; }
            public class GetLineageEdgesResponseBodyDataDownstream : TeaModel {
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
                /// <para>The estimated cumulative number of historical evidence records for the relationship. Retries or replays may cause duplicate counting. The RecentSeconds parameter does not affect this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("EvidenceCount")]
                [Validation(Required=false)]
                public long? EvidenceCount { get; set; }

                /// <summary>
                /// <para>The time when the last lineage event occurred for the relationship. The time is in the yyyy-MM-dd HH:mm:ss.SSS format, accurate to milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-06 12:34:56.789</para>
                /// </summary>
                [NameInMap("LastEventTime")]
                [Validation(Required=false)]
                public string LastEventTime { get; set; }

                /// <summary>
                /// <para>The name of the catalog to which the source object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>adb</para>
                /// </summary>
                [NameInMap("SourceCatalog")]
                [Validation(Required=false)]
                public string SourceCatalog { get; set; }

                /// <summary>
                /// <para>The canonical physical identifier of the source object. This value can be used as the SourceObjectName parameter in the ListEdgeEvidence operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE.adb.123456</para>
                /// </summary>
                [NameInMap("SourceObjectName")]
                [Validation(Required=false)]
                public string SourceObjectName { get; set; }

                /// <summary>
                /// <para>The name of the database to which the source object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("SourceSchema")]
                [Validation(Required=false)]
                public string SourceSchema { get; set; }

                /// <summary>
                /// <para>The name of the table or view corresponding to the source object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>orders</para>
                /// </summary>
                [NameInMap("SourceTable")]
                [Validation(Required=false)]
                public string SourceTable { get; set; }

                /// <summary>
                /// <para>The name of the catalog to which the target object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>adb</para>
                /// </summary>
                [NameInMap("TargetCatalog")]
                [Validation(Required=false)]
                public string TargetCatalog { get; set; }

                /// <summary>
                /// <para>The canonical physical identifier of the target object. This value can be used as the TargetObjectName parameter in the ListEdgeEvidence operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE.adb.654321</para>
                /// </summary>
                [NameInMap("TargetObjectName")]
                [Validation(Required=false)]
                public string TargetObjectName { get; set; }

                /// <summary>
                /// <para>The name of the database to which the target object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("TargetSchema")]
                [Validation(Required=false)]
                public string TargetSchema { get; set; }

                /// <summary>
                /// <para>The name of the table or view corresponding to the target object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order_summary</para>
                /// </summary>
                [NameInMap("TargetTable")]
                [Validation(Required=false)]
                public string TargetTable { get; set; }

                /// <summary>
                /// <para>The time when the record was last written. The time is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1785990900000</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

            }

            /// <summary>
            /// <para>The canonical physical identifier of the lineage object queried in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE.adb.123456</para>
            /// </summary>
            [NameInMap("ObjectName")]
            [Validation(Required=false)]
            public string ObjectName { get; set; }

            /// <summary>
            /// <para>The object type. TABLE indicates a table, TABLE_COLUMN indicates a column in a table, VIEW indicates a view, and VIEW_COLUMN indicates a column in a view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

            /// <summary>
            /// <para>The list of direct upstream relationships. The target object of each relationship is the object queried in this request.</para>
            /// </summary>
            [NameInMap("Upstream")]
            [Validation(Required=false)]
            public List<GetLineageEdgesResponseBodyDataUpstream> Upstream { get; set; }
            public class GetLineageEdgesResponseBodyDataUpstream : TeaModel {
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
                /// <para>The estimated cumulative number of historical evidence records for the relationship. Retries or replays may cause duplicate counting. The RecentSeconds parameter does not affect this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("EvidenceCount")]
                [Validation(Required=false)]
                public long? EvidenceCount { get; set; }

                /// <summary>
                /// <para>The time when the last lineage event occurred for the relationship. The time is in the yyyy-MM-dd HH:mm:ss.SSS format, accurate to milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-06 12:34:56.789</para>
                /// </summary>
                [NameInMap("LastEventTime")]
                [Validation(Required=false)]
                public string LastEventTime { get; set; }

                /// <summary>
                /// <para>The name of the catalog to which the source object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>adb</para>
                /// </summary>
                [NameInMap("SourceCatalog")]
                [Validation(Required=false)]
                public string SourceCatalog { get; set; }

                /// <summary>
                /// <para>The canonical physical identifier of the source object. This value can be used as the SourceObjectName parameter in the ListEdgeEvidence operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE.adb.100001</para>
                /// </summary>
                [NameInMap("SourceObjectName")]
                [Validation(Required=false)]
                public string SourceObjectName { get; set; }

                /// <summary>
                /// <para>The name of the database to which the source object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("SourceSchema")]
                [Validation(Required=false)]
                public string SourceSchema { get; set; }

                /// <summary>
                /// <para>The name of the table or view corresponding to the source object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order_events</para>
                /// </summary>
                [NameInMap("SourceTable")]
                [Validation(Required=false)]
                public string SourceTable { get; set; }

                /// <summary>
                /// <para>The name of the catalog to which the target object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>adb</para>
                /// </summary>
                [NameInMap("TargetCatalog")]
                [Validation(Required=false)]
                public string TargetCatalog { get; set; }

                /// <summary>
                /// <para>The canonical physical identifier of the target object. This value can be used as the TargetObjectName parameter in the ListEdgeEvidence operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE.adb.123456</para>
                /// </summary>
                [NameInMap("TargetObjectName")]
                [Validation(Required=false)]
                public string TargetObjectName { get; set; }

                /// <summary>
                /// <para>The name of the database to which the target object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("TargetSchema")]
                [Validation(Required=false)]
                public string TargetSchema { get; set; }

                /// <summary>
                /// <para>The name of the table or view corresponding to the target object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>orders</para>
                /// </summary>
                [NameInMap("TargetTable")]
                [Validation(Required=false)]
                public string TargetTable { get; set; }

                /// <summary>
                /// <para>The time when the record was last written. The time is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1785990900000</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public long? UpdateTime { get; set; }

            }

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
