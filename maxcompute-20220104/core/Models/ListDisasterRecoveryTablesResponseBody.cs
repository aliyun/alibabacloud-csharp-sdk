// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListDisasterRecoveryTablesResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results of zone-disaster recovery tables in the project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListDisasterRecoveryTablesResponseBodyData Data { get; set; }
        public class ListDisasterRecoveryTablesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of tables on the current page. If no records exist on the current page, the list is [] and the pagination fields are omitted in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("disasterRecoveriesTables")]
            [Validation(Required=false)]
            public List<ListDisasterRecoveryTablesResponseBodyDataDisasterRecoveriesTables> DisasterRecoveriesTables { get; set; }
            public class ListDisasterRecoveryTablesResponseBodyDataDisasterRecoveriesTables : TeaModel {
                /// <summary>
                /// <para>The key is the zone ID, and the value is the disaster recovery coverage percentage of the table. For partitioned tables, this value is calculated based on the proportion of partitions included in the statistics that meet the disaster recovery storage conditions. For non-partitioned tables, the value is 0 or 100. The same percentage is returned for the same table across all configured zones.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;cn-hangzhou-h&quot;:75.0,&quot;cn-hangzhou-i&quot;:75.0}</para>
                /// </summary>
                [NameInMap("azStatus")]
                [Validation(Required=false)]
                public Dictionary<string, float?> AzStatus { get; set; }

                /// <summary>
                /// <para>The logical data size of the table, in bytes. For partitioned tables, this value is the sum of the data sizes of the partitions included in the statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("dataSize")]
                [Validation(Required=false)]
                public long? DataSize { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether the table is a partitioned table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("isPartitioned")]
                [Validation(Required=false)]
                public bool? IsPartitioned { get; set; }

                /// <summary>
                /// <para>The last modification time, represented as a UNIX timestamp in milliseconds. For partitioned tables, this value is the most recent modification time among the partitions included in the statistics. If the time is missing, 0 is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1735689600000</para>
                /// </summary>
                [NameInMap("lastModifiedTime")]
                [Validation(Required=false)]
                public long? LastModifiedTime { get; set; }

                /// <summary>
                /// <para>The name of the project to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo_project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>This field is not returned by the current API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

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
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The actual page size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of tables that meet the filtering conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
