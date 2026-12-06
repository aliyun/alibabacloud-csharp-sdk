// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoClusterInfoByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The results of listing tables that have actual benefit records of auto-clustering in the project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoClusterInfoByProjectResponseBodyData Data { get; set; }
        public class ListAutoClusterInfoByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of auto-clustering records on the current page.</para>
            /// </summary>
            [NameInMap("autoClusterList")]
            [Validation(Required=false)]
            public List<ListAutoClusterInfoByProjectResponseBodyDataAutoClusterList> AutoClusterList { get; set; }
            public class ListAutoClusterInfoByProjectResponseBodyDataAutoClusterList : TeaModel {
                /// <summary>
                /// <para>The number of jobs that benefit from auto-clustering in the benefit statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("benefitJobCount")]
                [Validation(Required=false)]
                public int? BenefitJobCount { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>64</para>
                /// </summary>
                [NameInMap("bucketNum")]
                [Validation(Required=false)]
                [Obsolete]
                public long? BucketNum { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field.</para>
                /// </summary>
                [NameInMap("clusterKey")]
                [Validation(Required=false)]
                [Obsolete]
                public List<string> ClusterKey { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hash</para>
                /// </summary>
                [NameInMap("clusterType")]
                [Validation(Required=false)]
                [Obsolete]
                public string ClusterType { get; set; }

                /// <summary>
                /// <para>The date when the clustering configuration of the table was last adjusted. The format is yyyyMMdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20251123</para>
                /// </summary>
                [NameInMap("date")]
                [Validation(Required=false)]
                public string Date { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analytics_prod</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The amount of computing resources saved by auto-clustering, in CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The amount of shuffle data saved by auto-clustering, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9.75</para>
                /// </summary>
                [NameInMap("savedShuffle")]
                [Validation(Required=false)]
                public double? SavedShuffle { get; set; }

                /// <summary>
                /// <para>The job execution time saved by auto-clustering, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>18.25</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                public double? SavedTime { get; set; }

                /// <summary>
                /// <para>The name of the schema to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("schema")]
                [Validation(Required=false)]
                public string Schema { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("score")]
                [Validation(Required=false)]
                [Obsolete]
                public int? Score { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field.</para>
                /// </summary>
                [NameInMap("sortKey")]
                [Validation(Required=false)]
                [Obsolete]
                public List<string> SortKey { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order_detail</para>
                /// </summary>
                [NameInMap("table")]
                [Validation(Required=false)]
                public string Table { get; set; }

            }

            /// <summary>
            /// <para>The page number. Pages start from 1. Default value: 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that match the current query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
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
        /// <para>The unique identifier of the API request. You can provide this identifier when you troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
