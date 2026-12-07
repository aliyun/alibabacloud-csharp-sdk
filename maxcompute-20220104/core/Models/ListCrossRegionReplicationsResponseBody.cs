// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListCrossRegionReplicationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The paging query results, which include the list of replication tasks on the current page and the paging information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListCrossRegionReplicationsResponseBodyData Data { get; set; }
        public class ListCrossRegionReplicationsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of cross-region replication tasks on the current page. An empty list is returned if no matching tasks are found on the current page.</para>
            /// </summary>
            [NameInMap("crossRegionReplications")]
            [Validation(Required=false)]
            public List<ListCrossRegionReplicationsResponseBodyDataCrossRegionReplications> CrossRegionReplications { get; set; }
            public class ListCrossRegionReplicationsResponseBodyDataCrossRegionReplications : TeaModel {
                /// <summary>
                /// <para>The ID of the backup region for the replication task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("backupRegion")]
                [Validation(Required=false)]
                public string BackupRegion { get; set; }

                /// <summary>
                /// <para>The creation time of the replication task. The time is displayed in UTC+8 in the yyyy-MM-dd HH:mm:ss format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-01 09:30:00</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The ID of the cross-region replication task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The time of the most recent backup security snapshot. The time is displayed in UTC+8 in the yyyy-MM-dd HH:mm:ss format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-03 16:20:00</para>
                /// </summary>
                [NameInMap("lastBackupTime")]
                [Validation(Required=false)]
                public string LastBackupTime { get; set; }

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
                /// <para>The ID of the region where the source project resides.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The cross-region replication transfer volume of the task on the current day.</para>
                /// 
                /// <b>Example:</b>
                /// <para>131072</para>
                /// </summary>
                [NameInMap("repFlowDataSize")]
                [Validation(Required=false)]
                public long? RepFlowDataSize { get; set; }

                /// <summary>
                /// <para>The amount of data replicated in the backup region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>524288</para>
                /// </summary>
                [NameInMap("replicatedDataSize")]
                [Validation(Required=false)]
                public long? ReplicatedDataSize { get; set; }

                /// <summary>
                /// <para>The total amount of data in the source project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("totalDataSize")]
                [Validation(Required=false)]
                public long? TotalDataSize { get; set; }

                /// <summary>
                /// <para>The estimated cumulative cross-region replication traffic. Currently, this value is the amount of data replicated in the backup region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>524288</para>
                /// </summary>
                [NameInMap("totalRepDataSize")]
                [Validation(Required=false)]
                public long? TotalRepDataSize { get; set; }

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
            /// <para>The total number of tasks that meet the filter conditions across all pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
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
