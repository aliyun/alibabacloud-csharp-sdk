// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMvRecommendationsByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The recommendation list and pagination information for the specified project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListMvRecommendationsByProjectResponseBodyData Data { get; set; }
        public class ListMvRecommendationsByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The materialized view recommendations that meet the query conditions.</para>
            /// </summary>
            [NameInMap("mvRecommendationList")]
            [Validation(Required=false)]
            public List<ListMvRecommendationsByProjectResponseBodyDataMvRecommendationList> MvRecommendationList { get; set; }
            public class ListMvRecommendationsByProjectResponseBodyDataMvRecommendationList : TeaModel {
                /// <summary>
                /// <para>The summary of the recommended query.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize sales by sales date</para>
                /// </summary>
                [NameInMap("abstractInfo")]
                [Validation(Required=false)]
                public string AbstractInfo { get; set; }

                /// <summary>
                /// <para>The estimated computing resources required to create the materialized view. This value is calculated by multiplying the scan size by the complexity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1610612736</para>
                /// </summary>
                [NameInMap("calculations")]
                [Validation(Required=false)]
                public long? Calculations { get; set; }

                /// <summary>
                /// <para>The computational complexity coefficient of the recommended query.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.5</para>
                /// </summary>
                [NameInMap("complexity")]
                [Validation(Required=false)]
                public double? Complexity { get; set; }

                /// <summary>
                /// <para>The ID of the materialized view recommendation. You can obtain the ID from the recommendation list.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a7b1d9e0f43c25a8</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>Indicates whether the materialized view corresponding to the recommendation has been created. This parameter is returned only when a creation record exists.</para>
                /// </summary>
                [NameInMap("isCreated")]
                [Validation(Required=false)]
                public bool? IsCreated { get; set; }

                /// <summary>
                /// <para>The recommendation level. You can use this level for sorting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("level")]
                [Validation(Required=false)]
                public int? Level { get; set; }

                /// <summary>
                /// <para>The project where the created materialized view resides. This parameter is returned only when a creation record exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("projectLocated")]
                [Validation(Required=false)]
                public string ProjectLocated { get; set; }

                /// <summary>
                /// <para>The list of projects involved in the recommendation.</para>
                /// </summary>
                [NameInMap("projects")]
                [Validation(Required=false)]
                public List<string> Projects { get; set; }

                /// <summary>
                /// <para>The query statement recommended for creating the materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT sales_date, SUM(amount) AS amount FROM sales GROUP BY sales_date</para>
                /// </summary>
                [NameInMap("query")]
                [Validation(Required=false)]
                public string Query { get; set; }

                /// <summary>
                /// <para>The date of the recommendation analysis. The format is yyyyMMdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20261120</para>
                /// </summary>
                [NameInMap("recommendDate")]
                [Validation(Required=false)]
                public string RecommendDate { get; set; }

                /// <summary>
                /// <para>The estimated amount of data to be scanned when the recommended materialized view is created. Unit: bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1073741824</para>
                /// </summary>
                [NameInMap("scanSize")]
                [Validation(Required=false)]
                public long? ScanSize { get; set; }

                /// <summary>
                /// <para>The recommendation score. You can use this score for sorting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("score")]
                [Validation(Required=false)]
                public long? Score { get; set; }

                /// <summary>
                /// <para>The list of source tables involved in the recommended query.</para>
                /// </summary>
                [NameInMap("tables")]
                [Validation(Required=false)]
                public List<string> Tables { get; set; }

                /// <summary>
                /// <para>The ID of the MaxCompute tenant to which the recommendation belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456</para>
                /// </summary>
                [NameInMap("tenantId")]
                [Validation(Required=false)]
                public string TenantId { get; set; }

                /// <summary>
                /// <para>The list of operation types included in the recommended query.</para>
                /// </summary>
                [NameInMap("types")]
                [Validation(Required=false)]
                public List<string> Types { get; set; }

                /// <summary>
                /// <para>The estimated number of job instances that can benefit from the materialized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("usedInstanceCount")]
                [Validation(Required=false)]
                public long? UsedInstanceCount { get; set; }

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
