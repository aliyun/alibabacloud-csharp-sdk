// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMaterializedViewsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of materialized views and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListMaterializedViewsResponseBodyData Data { get; set; }
        public class ListMaterializedViewsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The materialized views that meet the query conditions and their benefits.</para>
            /// </summary>
            [NameInMap("materializedViewList")]
            [Validation(Required=false)]
            public List<ListMaterializedViewsResponseBodyDataMaterializedViewList> MaterializedViewList { get; set; }
            public class ListMaterializedViewsResponseBodyDataMaterializedViewList : TeaModel {
                /// <summary>
                /// <para>The creation time of the materialized view. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1795132800000</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// </summary>
                [NameInMap("enableAutoRefresh")]
                [Validation(Required=false)]
                public bool? EnableAutoRefresh { get; set; }

                /// <summary>
                /// <para>The recommendation ID corresponding to the materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a7b1d9e0f43c25a8</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("lastRefreshBeginTime")]
                [Validation(Required=false)]
                public long? LastRefreshBeginTime { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("lastRefreshEndTime")]
                [Validation(Required=false)]
                public long? LastRefreshEndTime { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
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
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("query")]
                [Validation(Required=false)]
                public string Query { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("refreshCron")]
                [Validation(Required=false)]
                public string RefreshCron { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// </summary>
                [NameInMap("refreshHistory")]
                [Validation(Required=false)]
                public List<ListMaterializedViewsResponseBodyDataMaterializedViewListRefreshHistory> RefreshHistory { get; set; }
                public class ListMaterializedViewsResponseBodyDataMaterializedViewListRefreshHistory : TeaModel {
                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("endTime")]
                    [Validation(Required=false)]
                    public long? EndTime { get; set; }

                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>null</para>
                    /// </summary>
                    [NameInMap("instId")]
                    [Validation(Required=false)]
                    public string InstId { get; set; }

                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("startTime")]
                    [Validation(Required=false)]
                    public long? StartTime { get; set; }

                    /// <summary>
                    /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>null</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("refreshIntervalMinutes")]
                [Validation(Required=false)]
                public long? RefreshIntervalMinutes { get; set; }

                /// <summary>
                /// <para>The cumulative saved computing volume, calculated by multiplying the scan volume by the complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5368709120</para>
                /// </summary>
                [NameInMap("savedCalculation")]
                [Validation(Required=false)]
                public long? SavedCalculation { get; set; }

                /// <summary>
                /// <para>The saved computing volume on the previous statistical day, calculated by multiplying the scan volume by the complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1073741824</para>
                /// </summary>
                [NameInMap("savedCalculationLastDay")]
                [Validation(Required=false)]
                public long? SavedCalculationLastDay { get; set; }

                /// <summary>
                /// <para>The cumulative saved compute resource usage. Unit: CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>14.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The saved compute resource usage on the previous statistical day. Unit: CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2.8</para>
                /// </summary>
                [NameInMap("savedCuLastDay")]
                [Validation(Required=false)]
                public double? SavedCuLastDay { get; set; }

                /// <summary>
                /// <para>The cumulative saved job computing duration. Unit: seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4800</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                public long? SavedTime { get; set; }

                /// <summary>
                /// <para>The saved job computing duration on the previous statistical day. Unit: seconds.</para>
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
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public long? Size { get; set; }

                /// <summary>
                /// <para>The creation status. Valid values: CREATED (the view is created), CREATING (the view is being created), NOT_CREATE (the view is not created), and UNKNOWN (the status is unknown).</para>
                /// 
                /// <b>Example:</b>
                /// <para>CREATED</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The cumulative number of times the materialized view is used by jobs.</para>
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
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that meet the conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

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
        /// <para>The unique ID of the API request. You can provide this ID to troubleshoot API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
