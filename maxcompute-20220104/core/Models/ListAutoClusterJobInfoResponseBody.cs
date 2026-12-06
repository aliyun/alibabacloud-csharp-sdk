// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoClusterJobInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results of the actual benefits of auto-clustering by job signature.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoClusterJobInfoResponseBodyData Data { get; set; }
        public class ListAutoClusterJobInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of job benefit records on the current page.</para>
            /// </summary>
            [NameInMap("autoClusterJobList")]
            [Validation(Required=false)]
            public List<ListAutoClusterJobInfoResponseBodyDataAutoClusterJobList> AutoClusterJobList { get; set; }
            public class ListAutoClusterJobInfoResponseBodyDataAutoClusterJobList : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10293847</para>
                /// </summary>
                [NameInMap("extNodeId")]
                [Validation(Required=false)]
                [Obsolete]
                public string ExtNodeId { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20261014010101234a1b2c3d4</para>
                /// </summary>
                [NameInMap("instId")]
                [Validation(Required=false)]
                [Obsolete]
                public string InstId { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                [Obsolete]
                public int? Priority { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on this field. The example is provided only to illustrate the data type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analytics_prod</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                [Obsolete]
                public string Project { get; set; }

                /// <summary>
                /// <para>The compute resources saved by auto-clustering, in CU hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12.5</para>
                /// </summary>
                [NameInMap("savedCu")]
                [Validation(Required=false)]
                public double? SavedCu { get; set; }

                /// <summary>
                /// <para>The shuffle data volume saved by auto-clustering, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9.75</para>
                /// </summary>
                [NameInMap("savedShuffle")]
                [Validation(Required=false)]
                public double? SavedShuffle { get; set; }

                /// <summary>
                /// <para>The job duration saved by auto-clustering, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>18.25</para>
                /// </summary>
                [NameInMap("savedTime")]
                [Validation(Required=false)]
                public double? SavedTime { get; set; }

                /// <summary>
                /// <para>The job signature, which is used to identify similar jobs.</para>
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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
