// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewResponseBody : TeaModel {
        /// <summary>
        /// <para>The details and benefits of the materialized view.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMaterializedViewResponseBodyData Data { get; set; }
        public class GetMaterializedViewResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time of the materialized view, represented as a Unix timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795132800000</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>Indicates whether automatic refresh is enabled.</para>
            /// </summary>
            [NameInMap("enableAutoRefresh")]
            [Validation(Required=false)]
            public bool? EnableAutoRefresh { get; set; }

            /// <summary>
            /// <para>The recommendation identifier corresponding to the materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a7b1d9e0f43c25a8</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>Indicates whether the materialized view is a partitioned table.</para>
            /// </summary>
            [NameInMap("isPartitioned")]
            [Validation(Required=false)]
            public bool? IsPartitioned { get; set; }

            /// <summary>
            /// <para>The most recent modification time of the materialized view table schema, represented as a Unix timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795132800000</para>
            /// </summary>
            [NameInMap("lastDDLTime")]
            [Validation(Required=false)]
            public long? LastDDLTime { get; set; }

            /// <summary>
            /// <para>The most recent modification time of the materialized view data, represented as a Unix timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795132800000</para>
            /// </summary>
            [NameInMap("lastModifyTime")]
            [Validation(Required=false)]
            public long? LastModifyTime { get; set; }

            /// <summary>
            /// <para>The start time of the most recent refresh, represented as a Unix timestamp in seconds. The value is 0 if no refresh record exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795132800</para>
            /// </summary>
            [NameInMap("lastRefreshBeginTime")]
            [Validation(Required=false)]
            public long? LastRefreshBeginTime { get; set; }

            /// <summary>
            /// <para>The end time of the most recent refresh, represented as a Unix timestamp in seconds. The value is 0 if no refresh record exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795132800</para>
            /// </summary>
            [NameInMap("lastRefreshEndTime")]
            [Validation(Required=false)]
            public long? LastRefreshEndTime { get; set; }

            /// <summary>
            /// <para>The lifecycle of the materialized view, in days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("lifeCycle")]
            [Validation(Required=false)]
            public string LifeCycle { get; set; }

            /// <summary>
            /// <para>The name of the materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mv_sales_daily</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The owner of the materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_owner</para>
            /// </summary>
            [NameInMap("owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_project</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The query statement in the definition of the materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT sales_date, SUM(amount) AS amount FROM sales GROUP BY sales_date</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public string Query { get; set; }

            /// <summary>
            /// <para>The cron expression for automatic refresh.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0 0 * * * ?</para>
            /// </summary>
            [NameInMap("refreshCron")]
            [Validation(Required=false)]
            public string RefreshCron { get; set; }

            /// <summary>
            /// <para>The refresh history of the materialized view.</para>
            /// </summary>
            [NameInMap("refreshHistory")]
            [Validation(Required=false)]
            public List<GetMaterializedViewResponseBodyDataRefreshHistory> RefreshHistory { get; set; }
            public class GetMaterializedViewResponseBodyDataRefreshHistory : TeaModel {
                /// <summary>
                /// <para>The end time of the refresh, represented as a Unix timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1795132800</para>
                /// </summary>
                [NameInMap("endTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>The instance ID of the refresh job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20261120000000000g1a2b3c4</para>
                /// </summary>
                [NameInMap("instId")]
                [Validation(Required=false)]
                public string InstId { get; set; }

                /// <summary>
                /// <para>The start time of the refresh, represented as a Unix timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1795132800</para>
                /// </summary>
                [NameInMap("startTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

                /// <summary>
                /// <para>The execution status of the refresh job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Success</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The automatic refresh interval, in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("refreshIntervalMinutes")]
            [Validation(Required=false)]
            public long? RefreshIntervalMinutes { get; set; }

            /// <summary>
            /// <para>The number of rows recorded in the view. This field is omitted if no statistical result is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("rowCount")]
            [Validation(Required=false)]
            public long? RowCount { get; set; }

            /// <summary>
            /// <para>The cumulative amount of saved calculations, calculated by multiplying the scan volume by the complexity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5368709120</para>
            /// </summary>
            [NameInMap("savedCalculation")]
            [Validation(Required=false)]
            public long? SavedCalculation { get; set; }

            /// <summary>
            /// <para>The amount of saved calculations on the previous statistical day, calculated by multiplying the scan volume by the complexity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1073741824</para>
            /// </summary>
            [NameInMap("savedCalculationLastDay")]
            [Validation(Required=false)]
            public long? SavedCalculationLastDay { get; set; }

            /// <summary>
            /// <para>The cumulative saved compute resource usage, measured in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            public double? SavedCu { get; set; }

            /// <summary>
            /// <para>The saved compute resource usage on the previous statistical day, measured in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.8</para>
            /// </summary>
            [NameInMap("savedCuLastDay")]
            [Validation(Required=false)]
            public double? SavedCuLastDay { get; set; }

            /// <summary>
            /// <para>The cumulative job computing time saved, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4800</para>
            /// </summary>
            [NameInMap("savedTime")]
            [Validation(Required=false)]
            public long? SavedTime { get; set; }

            /// <summary>
            /// <para>The job computing time saved on the previous statistical day, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>900</para>
            /// </summary>
            [NameInMap("savedTimeLastDay")]
            [Validation(Required=false)]
            public long? SavedTimeLastDay { get; set; }

            /// <summary>
            /// <para>The name of the schema to which the materialized view belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("schema")]
            [Validation(Required=false)]
            public string Schema { get; set; }

            /// <summary>
            /// <para>The storage space occupied by the materialized view, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1048576</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

            /// <summary>
            /// <para>The creation status. Valid values: CREATED: Created. CREATING: Creating. NOT_CREATE: Not created. UNKNOWN: Unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CREATED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The cumulative number of times the materialized view has been used by jobs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36</para>
            /// </summary>
            [NameInMap("usedCount")]
            [Validation(Required=false)]
            public long? UsedCount { get; set; }

            /// <summary>
            /// <para>The number of times the materialized view was used by jobs on the previous statistical day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("usedCountLastDay")]
            [Validation(Required=false)]
            public long? UsedCountLastDay { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
