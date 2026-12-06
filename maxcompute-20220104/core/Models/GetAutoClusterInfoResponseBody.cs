// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of querying the actual benefits of automatic clustering for the table.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAutoClusterInfoResponseBodyData Data { get; set; }
        public class GetAutoClusterInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of jobs that benefited from automatic clustering in the benefit statistics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("benefitJobCount")]
            [Validation(Required=false)]
            public int? BenefitJobCount { get; set; }

            /// <summary>
            /// <para>The number of buckets in the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
            /// </summary>
            [NameInMap("bucketNum")]
            [Validation(Required=false)]
            public long? BucketNum { get; set; }

            /// <summary>
            /// <para>The list of cluster key column names.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;customer_id&quot;]</para>
            /// </summary>
            [NameInMap("clusterKey")]
            [Validation(Required=false)]
            public List<string> ClusterKey { get; set; }

            /// <summary>
            /// <para>The clustering type. For example, hash indicates hash clustering.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hash</para>
            /// </summary>
            [NameInMap("clusterType")]
            [Validation(Required=false)]
            public string ClusterType { get; set; }

            /// <summary>
            /// <para>The date when the clustering configuration of the table was last adjusted, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20251123</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.5</para>
            /// </summary>
            [NameInMap("increasedWriteCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? IncreasedWriteCu { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4.5</para>
            /// </summary>
            [NameInMap("increasedWriteShuffle")]
            [Validation(Required=false)]
            [Obsolete]
            public double? IncreasedWriteShuffle { get; set; }

            /// <summary>
            /// <para>The name of the partition column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds</para>
            /// </summary>
            [NameInMap("partition")]
            [Validation(Required=false)]
            public string Partition { get; set; }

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
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it.</para>
            /// </summary>
            [NameInMap("readInstanceList")]
            [Validation(Required=false)]
            [Obsolete]
            public List<string> ReadInstanceList { get; set; }

            /// <summary>
            /// <para>The amount of computing resources saved by automatic clustering, in CU hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            public double? SavedCu { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12.5</para>
            /// </summary>
            [NameInMap("savedReadCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedReadCu { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>35.5</para>
            /// </summary>
            [NameInMap("savedReadShuffle")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedReadShuffle { get; set; }

            /// <summary>
            /// <para>The volume of shuffle data saved by automatic clustering, in GB.</para>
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
            /// <para>The list of sort key column names within the cluster.</para>
            /// </summary>
            [NameInMap("sortKey")]
            [Validation(Required=false)]
            public List<string> SortKey { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>64</para>
            /// </summary>
            [NameInMap("suggestBucketNum")]
            [Validation(Required=false)]
            [Obsolete]
            public long? SuggestBucketNum { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it.</para>
            /// </summary>
            [NameInMap("suggestClusterKey")]
            [Validation(Required=false)]
            [Obsolete]
            public List<string> SuggestClusterKey { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is provided only to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hash</para>
            /// </summary>
            [NameInMap("suggestClusterType")]
            [Validation(Required=false)]
            [Obsolete]
            public string SuggestClusterType { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it.</para>
            /// </summary>
            [NameInMap("suggestSortKey")]
            [Validation(Required=false)]
            [Obsolete]
            public List<string> SuggestSortKey { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order_detail</para>
            /// </summary>
            [NameInMap("table")]
            [Validation(Required=false)]
            public string Table { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it.</para>
            /// </summary>
            [NameInMap("writeInstanceList")]
            [Validation(Required=false)]
            [Obsolete]
            public List<string> WriteInstanceList { get; set; }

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
        /// <para>The unique identifier of the API request. You can provide this identifier when troubleshooting call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
