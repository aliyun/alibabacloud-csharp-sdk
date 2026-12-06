// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetCrossRegionReplicationTrendsResponseBody : TeaModel {
        /// <summary>
        /// <para>The query result, which contains a list of daily cross-region replication trends.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetCrossRegionReplicationTrendsResponseBodyData Data { get; set; }
        public class GetCrossRegionReplicationTrendsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of cross-region replication trend records. If no matching replication tasks exist, the list is empty.</para>
            /// </summary>
            [NameInMap("crossRegionReplicationTrends")]
            [Validation(Required=false)]
            public List<GetCrossRegionReplicationTrendsResponseBodyDataCrossRegionReplicationTrends> CrossRegionReplicationTrends { get; set; }
            public class GetCrossRegionReplicationTrendsResponseBodyDataCrossRegionReplicationTrends : TeaModel {
                /// <summary>
                /// <para>The statistical date to which the trend record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-04T00:00:00.000+08:00</para>
                /// </summary>
                [NameInMap("dateTime")]
                [Validation(Required=false)]
                public string DateTime { get; set; }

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
                /// <para>The amount of replicated data in the backup region on the statistical date.</para>
                /// 
                /// <b>Example:</b>
                /// <para>524288</para>
                /// </summary>
                [NameInMap("replicatedDataSize")]
                [Validation(Required=false)]
                public long? ReplicatedDataSize { get; set; }

                /// <summary>
                /// <para>The cross-region replication traffic corresponding to the trend record. If no transmission record is matched for the day within the query range, 0 is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>131072</para>
                /// </summary>
                [NameInMap("replicationFlowSize")]
                [Validation(Required=false)]
                public long? ReplicationFlowSize { get; set; }

                /// <summary>
                /// <para>The total data volume of the source project on the statistical date.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1048576</para>
                /// </summary>
                [NameInMap("totalDataSize")]
                [Validation(Required=false)]
                public long? TotalDataSize { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the request fails. If the date is not a valid yyyy-MM-dd date, ILLEGAL_ARGUMENT is returned.</para>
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
        /// <para>startDate must be a valid date in yyyy-MM-dd format</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request. The value is 200 if the query is successful, or 400 if the date format is invalid.</para>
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
