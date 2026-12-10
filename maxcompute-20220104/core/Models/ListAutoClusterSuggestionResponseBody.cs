// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoClusterSuggestionResponseBody : TeaModel {
        /// <summary>
        /// <para>The automatic clustering suggestions for the tenant.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoClusterSuggestionResponseBodyData Data { get; set; }
        public class ListAutoClusterSuggestionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of automatic clustering records on the current page.</para>
            /// </summary>
            [NameInMap("autoClusterList")]
            [Validation(Required=false)]
            public List<ListAutoClusterSuggestionResponseBodyDataAutoClusterList> AutoClusterList { get; set; }
            public class ListAutoClusterSuggestionResponseBodyDataAutoClusterList : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24</para>
                /// </summary>
                [NameInMap("benefitJobCount")]
                [Validation(Required=false)]
                [Obsolete]
                public int? BenefitJobCount { get; set; }

                /// <summary>
                /// <para>The number of buckets for the cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>32</para>
                /// </summary>
                [NameInMap("bucketNum")]
                [Validation(Required=false)]
                public long? BucketNum { get; set; }

                /// <summary>
                /// <para>The list of cluster key column names.</para>
                /// </summary>
                [NameInMap("clusterKey")]
                [Validation(Required=false)]
                public List<string> ClusterKey { get; set; }

                /// <summary>
                /// <para>The recommended clustering type. A value of hash indicates hash clustering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hash</para>
                /// </summary>
                [NameInMap("clusterType")]
                [Validation(Required=false)]
                public string ClusterType { get; set; }

                /// <summary>
                /// <para>The observation interval used to generate the suggestion. The returned value starts with the number of observation days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>14 days in 20261001 - 20261014</para>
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

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                [Obsolete]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The estimated net shuffle data volume saved, in GB. This value is calculated by subtracting the increased data volume on the write side from the saved data volume on the read side.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9.75</para>
                /// </summary>
                [NameInMap("savedShuffle")]
                [Validation(Required=false)]
                public double? SavedShuffle { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>15.5</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                [Obsolete]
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

                /// <summary>
                /// <para>The recommendation score. The baseline score is 5, and points are deducted based on related jobs and observation data. A higher score indicates that the suggestion should be reviewed with higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("score")]
                [Validation(Required=false)]
                public int? Score { get; set; }

                /// <summary>
                /// <para>The list of sort key column names within the cluster.</para>
                /// </summary>
                [NameInMap("sortKey")]
                [Validation(Required=false)]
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
