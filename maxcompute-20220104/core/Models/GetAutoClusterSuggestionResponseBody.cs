// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterSuggestionResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of querying automatic clustering recommendations for the table.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAutoClusterSuggestionResponseBodyData Data { get; set; }
        public class GetAutoClusterSuggestionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The table modification SQL statement used to apply the recommendation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALTER TABLE order_detail CLUSTERED BY (customer_id) SORTED BY (customer_id) INTO 32 BUCKETS;</para>
            /// </summary>
            [NameInMap("alterTableSql")]
            [Validation(Required=false)]
            public string AlterTableSql { get; set; }

            /// <summary>
            /// <para>Specifies whether the current table configuration is consistent with the recommendation. The clustering type, number of buckets, cluster key, and sort key are compared.</para>
            /// </summary>
            [NameInMap("applied")]
            [Validation(Required=false)]
            public bool? Applied { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is only used to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("benefitJobCount")]
            [Validation(Required=false)]
            [Obsolete]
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

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is only used to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.5</para>
            /// </summary>
            [NameInMap("increasedWriteCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? IncreasedWriteCu { get; set; }

            /// <summary>
            /// <para>The estimated amount of write shuffle data increased after the recommendation is applied, in GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.75</para>
            /// </summary>
            [NameInMap("increasedWriteShuffle")]
            [Validation(Required=false)]
            public double? IncreasedWriteShuffle { get; set; }

            /// <summary>
            /// <para>The names of the partition columns of the table. Multiple column names are separated by commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds,region</para>
            /// </summary>
            [NameInMap("partition")]
            [Validation(Required=false)]
            public string Partition { get; set; }

            /// <summary>
            /// <para>The list of table partitions involved in the recommendation analysis.</para>
            /// </summary>
            [NameInMap("partitionScanList")]
            [Validation(Required=false)]
            public List<string> PartitionScanList { get; set; }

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
            /// <para>The list of read job instance IDs associated with the evaluation of this recommendation.</para>
            /// </summary>
            [NameInMap("readInstanceList")]
            [Validation(Required=false)]
            public List<string> ReadInstanceList { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is only used to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8.5</para>
            /// </summary>
            [NameInMap("savedCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedCu { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is only used to illustrate the data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12.5</para>
            /// </summary>
            [NameInMap("savedReadCu")]
            [Validation(Required=false)]
            [Obsolete]
            public double? SavedReadCu { get; set; }

            /// <summary>
            /// <para>The estimated amount of read shuffle data saved after the recommendation is applied, in GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.5</para>
            /// </summary>
            [NameInMap("savedReadShuffle")]
            [Validation(Required=false)]
            public double? SavedReadShuffle { get; set; }

            /// <summary>
            /// <para>The estimated net amount of shuffle data saved, in GB. This is calculated by subtracting the increased write shuffle data from the saved read shuffle data.</para>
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
            /// <para><b>[Deprecated]</b> This field is deprecated and is no longer returned. Do not rely on it. The example is only used to illustrate the data type.</para>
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
            /// <para>The list of sort column names within the cluster.</para>
            /// </summary>
            [NameInMap("sortKey")]
            [Validation(Required=false)]
            public List<string> SortKey { get; set; }

            /// <summary>
            /// <para>The recommended number of buckets in the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
            /// </summary>
            [NameInMap("suggestBucketNum")]
            [Validation(Required=false)]
            public long? SuggestBucketNum { get; set; }

            /// <summary>
            /// <para>The list of recommended cluster key column names.</para>
            /// </summary>
            [NameInMap("suggestClusterKey")]
            [Validation(Required=false)]
            public List<string> SuggestClusterKey { get; set; }

            /// <summary>
            /// <para>The recommended clustering type. hash indicates hash clustering.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hash</para>
            /// </summary>
            [NameInMap("suggestClusterType")]
            [Validation(Required=false)]
            public string SuggestClusterType { get; set; }

            /// <summary>
            /// <para>The list of recommended sort column names within the cluster.</para>
            /// </summary>
            [NameInMap("suggestSortKey")]
            [Validation(Required=false)]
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

            /// <summary>
            /// <para>The list of write job instance IDs associated with the evaluation of this recommendation.</para>
            /// </summary>
            [NameInMap("writeInstanceList")]
            [Validation(Required=false)]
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
