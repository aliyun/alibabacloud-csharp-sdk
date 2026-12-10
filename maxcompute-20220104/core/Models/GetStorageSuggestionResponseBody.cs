// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionResponseBody : TeaModel {
        /// <summary>
        /// <para>The project-level tiered storage suggestions and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetStorageSuggestionResponseBodyData Data { get; set; }
        public class GetStorageSuggestionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The date corresponding to the statistical data, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260101</para>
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
            /// <para>The list of suggestions aggregated by project. Each record corresponds to a project.</para>
            /// </summary>
            [NameInMap("storageSuggestionInfoList")]
            [Validation(Required=false)]
            public List<GetStorageSuggestionResponseBodyDataStorageSuggestionInfoList> StorageSuggestionInfoList { get; set; }
            public class GetStorageSuggestionResponseBodyDataStorageSuggestionInfoList : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                [Obsolete]
                public long? CreateTime { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("lastAccessTime")]
                [Validation(Required=false)]
                [Obsolete]
                public long? LastAccessTime { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("partition")]
                [Validation(Required=false)]
                [Obsolete]
                public string Partition { get; set; }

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
                /// <para>The currency of the cost. RMB indicates Chinese yuan, and DOLLAR indicates US dollars.</para>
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
                /// <para>The estimated storage cost saved after the suggestion is applied. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>35</para>
                /// </summary>
                [NameInMap("savedPrice")]
                [Validation(Required=false)]
                public double? SavedPrice { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("schema")]
                [Validation(Required=false)]
                [Obsolete]
                public string Schema { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                [Obsolete]
                public double? Size { get; set; }

                /// <summary>
                /// <para>The estimated storage cost after the suggested plan is applied. The currency is specified by priceUnit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65</para>
                /// </summary>
                [NameInMap("suggestedPrice")]
                [Validation(Required=false)]
                public double? SuggestedPrice { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("suggestedType")]
                [Validation(Required=false)]
                [Obsolete]
                public string SuggestedType { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("table")]
                [Validation(Required=false)]
                [Obsolete]
                public string Table { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                [Obsolete]
                public string Type { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This API operation does not populate this field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("unit")]
                [Validation(Required=false)]
                [Obsolete]
                public string Unit { get; set; }

            }

            /// <summary>
            /// <para>The total number of records that meet the filter conditions.</para>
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
