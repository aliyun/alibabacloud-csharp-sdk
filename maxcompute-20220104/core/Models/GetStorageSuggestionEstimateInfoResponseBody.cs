// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionEstimateInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The estimation results for tables and partitions. If the calculation is in progress, the comment field is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetStorageSuggestionEstimateInfoResponseBodyData Data { get; set; }
        public class GetStorageSuggestionEstimateInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The prompt returned when the estimation is not yet complete. After receiving this prompt, you can perform a parameter query later with the original parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Storage cost estimation in progress</para>
            /// </summary>
            [NameInMap("comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The date to which the estimation results belong, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260102</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The actual page number of the current query. Pages start from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The page size used for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The list of estimated storage and access costs for tables or partitions.</para>
            /// </summary>
            [NameInMap("storageSuggestionInfoList")]
            [Validation(Required=false)]
            public List<GetStorageSuggestionEstimateInfoResponseBodyDataStorageSuggestionInfoList> StorageSuggestionInfoList { get; set; }
            public class GetStorageSuggestionEstimateInfoResponseBodyDataStorageSuggestionInfoList : TeaModel {
                /// <summary>
                /// <para>The creation time of the table or partition, represented as a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1764547200</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The difference in access cost caused by the plan change. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("inputAmountCostPrice")]
                [Validation(Required=false)]
                public double? InputAmountCostPrice { get; set; }

                /// <summary>
                /// <para>The access cost under the current plan. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("inputAmountPrice")]
                [Validation(Required=false)]
                public double? InputAmountPrice { get; set; }

                /// <summary>
                /// <para>The estimated access cost after the storage type is changed. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("inputAmountSuggestedPrice")]
                [Validation(Required=false)]
                public double? InputAmountSuggestedPrice { get; set; }

                /// <summary>
                /// <para>The most recent recorded access time, represented as a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1767225600</para>
                /// </summary>
                [NameInMap("lastAccessTime")]
                [Validation(Required=false)]
                public long? LastAccessTime { get; set; }

                /// <summary>
                /// <para>The partition expression. This field may not be returned for table-level records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds=20260101</para>
                /// </summary>
                [NameInMap("partition")]
                [Validation(Required=false)]
                public string Partition { get; set; }

                /// <summary>
                /// <para>The current storage cost. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("price")]
                [Validation(Required=false)]
                public double? Price { get; set; }

                /// <summary>
                /// <para>The currency of the cost. RMB indicates Chinese yuan, and DOLLAR indicates US dollar.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RMB</para>
                /// </summary>
                [NameInMap("priceUnit")]
                [Validation(Required=false)]
                public string PriceUnit { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The estimated storage cost savings after the recommendation is applied. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>35</para>
                /// </summary>
                [NameInMap("savedPrice")]
                [Validation(Required=false)]
                public double? SavedPrice { get; set; }

                /// <summary>
                /// <para>The name of the schema to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("schema")]
                [Validation(Required=false)]
                public string Schema { get; set; }

                /// <summary>
                /// <para>The current storage volume. The unit is specified by the unit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public double? Size { get; set; }

                /// <summary>
                /// <para>The estimated storage cost after the recommended plan is applied. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65</para>
                /// </summary>
                [NameInMap("suggestedPrice")]
                [Validation(Required=false)]
                public double? SuggestedPrice { get; set; }

                /// <summary>
                /// <para>The recommended storage type. The valid values are the same as those of the type field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>lowFreqStorage</para>
                /// </summary>
                [NameInMap("suggestedType")]
                [Validation(Required=false)]
                public string SuggestedType { get; set; }

                /// <summary>
                /// <para>The table name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales_detail</para>
                /// </summary>
                [NameInMap("table")]
                [Validation(Required=false)]
                public string Table { get; set; }

                /// <summary>
                /// <para>The number of accesses within the statistical window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("totalFrequency")]
                [Validation(Required=false)]
                public long? TotalFrequency { get; set; }

                /// <summary>
                /// <para>The volume of accessed data within the statistical window. The unit is specified by the totalInputAmountUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24</para>
                /// </summary>
                [NameInMap("totalInputAmount")]
                [Validation(Required=false)]
                public double? TotalInputAmount { get; set; }

                /// <summary>
                /// <para>The unit of the accessed data volume.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("totalInputAmountUnit")]
                [Validation(Required=false)]
                public string TotalInputAmountUnit { get; set; }

                /// <summary>
                /// <para>The estimated total cost savings after accounting for changes in both storage and access costs. The currency is specified by the priceUnit field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>31</para>
                /// </summary>
                [NameInMap("totalSavedPrice")]
                [Validation(Required=false)]
                public double? TotalSavedPrice { get; set; }

                /// <summary>
                /// <para>The current storage type. Valid values: standardStorage (standard storage), lowFreqStorage (infrequent access storage), and longTermStorage (long-term storage).</para>
                /// 
                /// <b>Example:</b>
                /// <para>standardStorage</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The unit of the current storage volume.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

            }

            /// <summary>
            /// <para>The total number of records that meet the filtering conditions.</para>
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
