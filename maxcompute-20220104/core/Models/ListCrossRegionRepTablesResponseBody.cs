// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListCrossRegionRepTablesResponseBody : TeaModel {
        /// <summary>
        /// <para>The query result, which includes the table replication details on the current page. If matching replication tasks are found, pagination information is also returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListCrossRegionRepTablesResponseBodyData Data { get; set; }
        public class ListCrossRegionRepTablesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of table replication details on the current page. If no matching replication tasks are found or no matching tables exist on the current page, an empty list is returned.</para>
            /// </summary>
            [NameInMap("crossRegionRepTables")]
            [Validation(Required=false)]
            public List<ListCrossRegionRepTablesResponseBodyDataCrossRegionRepTables> CrossRegionRepTables { get; set; }
            public class ListCrossRegionRepTablesResponseBodyDataCrossRegionRepTables : TeaModel {
                /// <summary>
                /// <para>The data version time in the backup region. For partitioned tables with partition statistics, the backup version time of the same partition mentioned above is used. The format is yyyy-MM-dd HH:mm:ss, and the time zone is UTC+8.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-03 16:19:30</para>
                /// </summary>
                [NameInMap("backupDataVersionTime")]
                [Validation(Required=false)]
                public string BackupDataVersionTime { get; set; }

                /// <summary>
                /// <para>The number of partitions with identical primary and secondary data versions among the partitions involved in the statistics. This field applies to partitioned tables.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("consistentPartitionCnt")]
                [Validation(Required=false)]
                public int? ConsistentPartitionCnt { get; set; }

                /// <summary>
                /// <para>The difference between the data version time in the primary region and the corresponding backup version time, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30000</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public long? Delay { get; set; }

                /// <summary>
                /// <para>Indicates whether the primary and secondary data versions are consistent. For non-partitioned tables, the primary and secondary versions of the table are compared. For partitioned tables, true is returned only when partition statistics are obtained and all partitions involved in the statistics are consistent.</para>
                /// </summary>
                [NameInMap("isConsistent")]
                [Validation(Required=false)]
                public bool? IsConsistent { get; set; }

                /// <summary>
                /// <para>Indicates whether the table is a partitioned table. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The table is a partitioned table.</description></item>
                /// <item><description>false: The table is a non-partitioned table.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("isPartitioned")]
                [Validation(Required=false)]
                public bool? IsPartitioned { get; set; }

                /// <summary>
                /// <para>The number of partitions involved in consistency statistics. Only partitions whose data versions can be read on both the primary and secondary sides are counted. This field applies to partitioned tables.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("partitionCnt")]
                [Validation(Required=false)]
                public int? PartitionCnt { get; set; }

                /// <summary>
                /// <para>The data version time in the primary region. For partitioned tables with partition statistics, the latest primary region version time among the partitions involved in the statistics is used. The format is yyyy-MM-dd HH:mm:ss, and the time zone is UTC+8.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-03 16:20:00</para>
                /// </summary>
                [NameInMap("primaryDataVersionTime")]
                [Validation(Required=false)]
                public string PrimaryDataVersionTime { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project that serves as the replication source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The name of the schema to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("schemaName")]
                [Validation(Required=false)]
                public string SchemaName { get; set; }

                /// <summary>
                /// <para>The table ID. This field is not returned in the current API implementation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tableId-xxx</para>
                /// </summary>
                [NameInMap("tableId")]
                [Validation(Required=false)]
                public string TableId { get; set; }

                /// <summary>
                /// <para>The name of the table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales_detail</para>
                /// </summary>
                [NameInMap("tableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

            }

            /// <summary>
            /// <para>The page number used for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The actual maximum number of entries per page used for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of internal tables that match the query conditions. Only tables that have a cluster storage path are counted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails. For example, if the page number is less than 1, ILLEGAL_ARGUMENT is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ILLEGAL_ARGUMENT</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pageNumber should be bigger than 0</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request. A value of 200 indicates that the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can provide this value for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
