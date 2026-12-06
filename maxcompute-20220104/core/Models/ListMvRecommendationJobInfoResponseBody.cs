// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMvRecommendationJobInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The jobs that may benefit from the recommendation and the pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListMvRecommendationJobInfoResponseBodyData Data { get; set; }
        public class ListMvRecommendationJobInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The details of the jobs associated with the materialized view recommendation.</para>
            /// </summary>
            [NameInMap("mvRecommendationJobInfoList")]
            [Validation(Required=false)]
            public List<ListMvRecommendationJobInfoResponseBodyDataMvRecommendationJobInfoList> MvRecommendationJobInfoList { get; set; }
            public class ListMvRecommendationJobInfoResponseBodyDataMvRecommendationJobInfoList : TeaModel {
                /// <summary>
                /// <para>The execution duration of the job, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("executeSeconds")]
                [Validation(Required=false)]
                public long? ExecuteSeconds { get; set; }

                /// <summary>
                /// <para>The node ID in the external scheduling system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678</para>
                /// </summary>
                [NameInMap("extNodeId")]
                [Validation(Required=false)]
                public string ExtNodeId { get; set; }

                /// <summary>
                /// <para>The task ID in the external scheduling system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>87654321</para>
                /// </summary>
                [NameInMap("extTaskId")]
                [Validation(Required=false)]
                public string ExtTaskId { get; set; }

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
                /// <para>The ID of the job instance associated with the recommendation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20261120000000000g1a2b3c4</para>
                /// </summary>
                [NameInMap("instId")]
                [Validation(Required=false)]
                public string InstId { get; set; }

                /// <summary>
                /// <para>The name of the user to whom the job belongs.</para>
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
                /// <para>The SQL statement executed by the job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT SUM(amount) FROM sales</para>
                /// </summary>
                [NameInMap("query")]
                [Validation(Required=false)]
                public string Query { get; set; }

                /// <summary>
                /// <para>The start time of the job. The time is returned in the yyyy-MM-dd HH:mm:ss format and can include fractional seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-20 08:30:12.0</para>
                /// </summary>
                [NameInMap("startTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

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
        /// <para>The unique ID of the API request. You can use this ID to troubleshoot API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
