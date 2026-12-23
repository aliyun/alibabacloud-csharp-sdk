// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20221216.Models
{
    public class GetCommissionableProductsResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the returned result. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data list.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetCommissionableProductsResponseBodyData> Data { get; set; }
        public class GetCommissionableProductsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The actual start month in the yyyymm format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“202502”</para>
            /// </summary>
            [NameInMap("ActualStartMonth")]
            [Validation(Required=false)]
            public string ActualStartMonth { get; set; }

            /// <summary>
            /// <para>The commodity code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“oceanbase_obpre_public_intl”</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The commodity name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“ApsaraDB for OceanBase Pre”</para>
            /// </summary>
            [NameInMap("CommodityName")]
            [Validation(Required=false)]
            public string CommodityName { get; set; }

            /// <summary>
            /// <para>Indicates whether the product is eligible for commission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yes</para>
            /// </summary>
            [NameInMap("EligibleForCommission")]
            [Validation(Required=false)]
            public string EligibleForCommission { get; set; }

            /// <summary>
            /// <para>Indicates whether the product is eligible for a discount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yes</para>
            /// </summary>
            [NameInMap("EligibleForDiscount")]
            [Validation(Required=false)]
            public string EligibleForDiscount { get; set; }

            /// <summary>
            /// <para>Indicates whether the product counts towards performance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yes</para>
            /// </summary>
            [NameInMap("EligibleForPerformance")]
            [Validation(Required=false)]
            public string EligibleForPerformance { get; set; }

            /// <summary>
            /// <para>The actual end month in the yyyymm format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“202509”</para>
            /// </summary>
            [NameInMap("EndMonth")]
            [Validation(Required=false)]
            public string EndMonth { get; set; }

            /// <summary>
            /// <para>Indicates whether the product is a product line incentive commodity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yes</para>
            /// </summary>
            [NameInMap("ProductCampaign")]
            [Validation(Required=false)]
            public string ProductCampaign { get; set; }

            /// <summary>
            /// <para>The product code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“oceanbase”</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The product name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“ApsaraDB for OceanBase”</para>
            /// </summary>
            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public string ProductName { get; set; }

            /// <summary>
            /// <para>Indicates whether the product is a core product.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Yes</para>
            /// </summary>
            [NameInMap("SevenCoreProducts")]
            [Validation(Required=false)]
            public string SevenCoreProducts { get; set; }

            /// <summary>
            /// <para>The product display status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>“ONLINE”</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2103a30617045934095083027d88c5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. This does not indicate whether subsequent business operations are successful. Valid values: true and false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
