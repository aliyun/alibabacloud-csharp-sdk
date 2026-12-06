// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionEstimateSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The estimation summary for the specified project. If computation is in progress, a comment is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetStorageSuggestionEstimateSummaryResponseBodyData Data { get; set; }
        public class GetStorageSuggestionEstimateSummaryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The prompt returned when the estimation is incomplete. You can perform a parameter query later with the original parameters after receiving this prompt.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Storage cost estimation in progress</para>
            /// </summary>
            [NameInMap("comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The date to which the estimation result belongs, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260102</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The estimation results summarized by storage type and overall total.</para>
            /// </summary>
            [NameInMap("storageCostInfoList")]
            [Validation(Required=false)]
            public List<GetStorageSuggestionEstimateSummaryResponseBodyDataStorageCostInfoList> StorageCostInfoList { get; set; }
            public class GetStorageSuggestionEstimateSummaryResponseBodyDataStorageCostInfoList : TeaModel {
                /// <summary>
                /// <para>The difference in access cost caused by the plan change. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("costInputAmountPrice")]
                [Validation(Required=false)]
                public double? CostInputAmountPrice { get; set; }

                /// <summary>
                /// <para>The amount of accessed data in the current plan. The unit is specified by inputAmountUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24</para>
                /// </summary>
                [NameInMap("inputAmount")]
                [Validation(Required=false)]
                public double? InputAmount { get; set; }

                /// <summary>
                /// <para>The current access cost. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("inputAmountPrice")]
                [Validation(Required=false)]
                public double? InputAmountPrice { get; set; }

                /// <summary>
                /// <para>The unit of the current accessed data amount.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("inputAmountUnit")]
                [Validation(Required=false)]
                public string InputAmountUnit { get; set; }

                /// <summary>
                /// <para>The current storage cost. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("price")]
                [Validation(Required=false)]
                public double? Price { get; set; }

                /// <summary>
                /// <para>The currency of the cost. RMB indicates RMB. DOLLAR indicates USD.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RMB</para>
                /// </summary>
                [NameInMap("priceUnit")]
                [Validation(Required=false)]
                public string PriceUnit { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project to which the summary belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The estimated storage cost saved after the suggestion is applied. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>35</para>
                /// </summary>
                [NameInMap("savedPrice")]
                [Validation(Required=false)]
                public double? SavedPrice { get; set; }

                /// <summary>
                /// <para>The current storage capacity. The unit is specified by unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public double? Size { get; set; }

                /// <summary>
                /// <para>The estimated amount of accessed data attributed to this storage type under the suggested plan. The unit is specified by suggestedInputAmountUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("suggestedInputAmount")]
                [Validation(Required=false)]
                public double? SuggestedInputAmount { get; set; }

                /// <summary>
                /// <para>The estimated access cost under the suggested plan. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("suggestedInputAmountPrice")]
                [Validation(Required=false)]
                public double? SuggestedInputAmountPrice { get; set; }

                /// <summary>
                /// <para>The unit of the estimated accessed data amount.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("suggestedInputAmountUnit")]
                [Validation(Required=false)]
                public string SuggestedInputAmountUnit { get; set; }

                /// <summary>
                /// <para>The estimated storage cost after the suggested plan is applied. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65</para>
                /// </summary>
                [NameInMap("suggestedPrice")]
                [Validation(Required=false)]
                public double? SuggestedPrice { get; set; }

                /// <summary>
                /// <para>The estimated storage capacity of this storage type after the suggestion is implemented. The unit is specified by suggestedUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>75</para>
                /// </summary>
                [NameInMap("suggestedSize")]
                [Validation(Required=false)]
                public double? SuggestedSize { get; set; }

                /// <summary>
                /// <para>The unit of the estimated storage capacity after the plan is implemented.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GB</para>
                /// </summary>
                [NameInMap("suggestedUnit")]
                [Validation(Required=false)]
                public string SuggestedUnit { get; set; }

                /// <summary>
                /// <para>The summary dimension. standardStorage, lowFreqStorage, and longTermStorage indicate standard, infrequent access, and long-term storage respectively. totalStorage indicates the total.</para>
                /// 
                /// <b>Example:</b>
                /// <para>standardStorage</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The unit of the current storage capacity.</para>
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
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting API calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
