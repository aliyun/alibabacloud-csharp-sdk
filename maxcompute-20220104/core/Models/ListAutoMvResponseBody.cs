// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoMvResponseBody : TeaModel {
        /// <summary>
        /// <para>The automatic materialized view benefit list and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoMvResponseBodyData Data { get; set; }
        public class ListAutoMvResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The automatic materialized view benefit records that meet the query conditions.</para>
            /// </summary>
            [NameInMap("autoMvInfoList")]
            [Validation(Required=false)]
            public List<ListAutoMvResponseBodyDataAutoMvInfoList> AutoMvInfoList { get; set; }
            public class ListAutoMvResponseBodyDataAutoMvInfoList : TeaModel {
                /// <summary>
                /// <para>The storage space occupied by the view. For the unit, see costStorageUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("costStorage")]
                [Validation(Required=false)]
                public double? CostStorage { get; set; }

                /// <summary>
                /// <para>The unit of the storage space occupied by the view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("costStorageUnit")]
                [Validation(Required=false)]
                public string CostStorageUnit { get; set; }

                /// <summary>
                /// <para>The number of times the automatic materialized view is used to accelerate jobs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The creation time of the view, represented as a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1764547200</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The name of the automatic materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mv_sales_daily</para>
                /// </summary>
                [NameInMap("mv")]
                [Validation(Required=false)]
                public string Mv { get; set; }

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
                /// <para>The amount of computed data saved. For the unit, see savedCalculationUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>180</para>
                /// </summary>
                [NameInMap("savedCalculation")]
                [Validation(Required=false)]
                public double? SavedCalculation { get; set; }

                /// <summary>
                /// <para>The unit of the saved computed data.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("savedCalculationUnit")]
                [Validation(Required=false)]
                public string SavedCalculationUnit { get; set; }

                /// <summary>
                /// <para>The amount of compute resources saved by the automatic materialized view, in CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>23.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The job computation time saved, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4800</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                public double? SavedTime { get; set; }

                /// <summary>
                /// <para>The name of the schema to which the view belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("schema")]
                [Validation(Required=false)]
                public string Schema { get; set; }

            }

            /// <summary>
            /// <para>The page number of the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that meet the query conditions.</para>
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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
