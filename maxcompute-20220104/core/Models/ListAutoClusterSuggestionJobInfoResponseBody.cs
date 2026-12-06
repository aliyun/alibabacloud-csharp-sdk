// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoClusterSuggestionJobInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The results of listing jobs associated with auto-clustering recommendations for the table.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoClusterSuggestionJobInfoResponseBodyData Data { get; set; }
        public class ListAutoClusterSuggestionJobInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of job benefit records on the current page.</para>
            /// </summary>
            [NameInMap("autoClusterJobList")]
            [Validation(Required=false)]
            public List<ListAutoClusterSuggestionJobInfoResponseBodyDataAutoClusterJobList> AutoClusterJobList { get; set; }
            public class ListAutoClusterSuggestionJobInfoResponseBodyDataAutoClusterJobList : TeaModel {
                /// <summary>
                /// <para>The ID of the external scheduling node associated with the job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120045678</para>
                /// </summary>
                [NameInMap("extNodeId")]
                [Validation(Required=false)]
                public string ExtNodeId { get; set; }

                /// <summary>
                /// <para>The ID of the MaxCompute job instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20251123081031234g8x2p2m</para>
                /// </summary>
                [NameInMap("instId")]
                [Validation(Required=false)]
                public string InstId { get; set; }

                /// <summary>
                /// <para>The priority of the job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project where the job instance actually runs.</para>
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
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                [Obsolete]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The estimated volume of shuffle data that can be saved by the instance, in GB.</para>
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
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>15.5</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                [Obsolete]
                public double? SavedTime { get; set; }

                /// <summary>
                /// <para>The signature of the job, which is used to identify similar jobs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f3b45d318fa2c4fc6d25e167c2f48563</para>
                /// </summary>
                [NameInMap("signature")]
                [Validation(Required=false)]
                public string Signature { get; set; }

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
