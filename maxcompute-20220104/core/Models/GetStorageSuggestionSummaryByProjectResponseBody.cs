// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionSummaryByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The tiered storage summary for the specified project.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetStorageSuggestionSummaryByProjectResponseBodyData Data { get; set; }
        public class GetStorageSuggestionSummaryByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The date corresponding to the statistics, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260101</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The storage volume and costs aggregated by storage type and overall total.</para>
            /// </summary>
            [NameInMap("storageCostInfoList")]
            [Validation(Required=false)]
            public List<GetStorageSuggestionSummaryByProjectResponseBodyDataStorageCostInfoList> StorageCostInfoList { get; set; }
            public class GetStorageSuggestionSummaryByProjectResponseBodyDataStorageCostInfoList : TeaModel {
                /// <summary>
                /// <para>The current storage cost. The currency is indicated by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("price")]
                [Validation(Required=false)]
                public double? Price { get; set; }

                /// <summary>
                /// <para>The currency of the cost. RMB indicates Chinese yuan, and DOLLAR indicates US dollars.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RMB</para>
                /// </summary>
                [NameInMap("priceUnit")]
                [Validation(Required=false)]
                public string PriceUnit { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project to which this summary belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The estimated storage cost saved after applying the suggestion. The currency is indicated by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>35</para>
                /// </summary>
                [NameInMap("savedPrice")]
                [Validation(Required=false)]
                public double? SavedPrice { get; set; }

                /// <summary>
                /// <para>The current storage volume. The unit is indicated by unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public double? Size { get; set; }

                /// <summary>
                /// <para>The estimated storage cost after applying the suggested plan. The currency is indicated by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65</para>
                /// </summary>
                [NameInMap("suggestedPrice")]
                [Validation(Required=false)]
                public double? SuggestedPrice { get; set; }

                /// <summary>
                /// <para>The estimated storage volume of this storage type after implementing the suggestion. The unit is indicated by suggestedUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>75</para>
                /// </summary>
                [NameInMap("suggestedSize")]
                [Validation(Required=false)]
                public double? SuggestedSize { get; set; }

                /// <summary>
                /// <para>The unit of the estimated storage volume after the plan is implemented.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("suggestedUnit")]
                [Validation(Required=false)]
                public string SuggestedUnit { get; set; }

                /// <summary>
                /// <para>The aggregation dimension. standardStorage, lowFreqStorage, and longTermStorage indicate standard, low-frequency, and long-term storage respectively, and totalStorage indicates the total.</para>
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
