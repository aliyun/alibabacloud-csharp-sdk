// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class PriceInfo : TeaModel {
        /// <summary>
        /// <para>The currency of the price.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CNY</para>
        /// </summary>
        [NameInMap("currency")]
        [Validation(Required=false)]
        public string Currency { get; set; }

        /// <summary>
        /// <para>The discount amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20.0000</para>
        /// </summary>
        [NameInMap("discountAmount")]
        [Validation(Required=false)]
        public string DiscountAmount { get; set; }

        /// <summary>
        /// <para>The list of optional promotions.</para>
        /// </summary>
        [NameInMap("optionalPromotions")]
        [Validation(Required=false)]
        public List<PromotionInfo> OptionalPromotions { get; set; }

        /// <summary>
        /// <para>The original amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100.0000</para>
        /// </summary>
        [NameInMap("originalAmount")]
        [Validation(Required=false)]
        public string OriginalAmount { get; set; }

        /// <summary>
        /// <para>The pricing details by module.</para>
        /// </summary>
        [NameInMap("priceModules")]
        [Validation(Required=false)]
        public List<PriceInfoPriceModules> PriceModules { get; set; }
        public class PriceInfoPriceModules : TeaModel {
            /// <summary>
            /// <para>The original amount of the module.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100.0000</para>
            /// </summary>
            [NameInMap("originalAmount")]
            [Validation(Required=false)]
            public string OriginalAmount { get; set; }

            /// <summary>
            /// <para>The type of the pricing module.</para>
            /// 
            /// <b>Example:</b>
            /// <para>worker</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The list of discount rules.</para>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public List<PriceInfoRules> Rules { get; set; }
        public class PriceInfoRules : TeaModel {
            /// <summary>
            /// <para>The discount amount for the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20.0000</para>
            /// </summary>
            [NameInMap("amount")]
            [Validation(Required=false)]
            public string Amount { get; set; }

            /// <summary>
            /// <para>The name of the discount rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample discount rule</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the discount rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("ruleId")]
            [Validation(Required=false)]
            public string RuleId { get; set; }

        }

        /// <summary>
        /// <para>The tax amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.0000</para>
        /// </summary>
        [NameInMap("taxAmount")]
        [Validation(Required=false)]
        public string TaxAmount { get; set; }

        /// <summary>
        /// <para>The final transaction amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80.0000</para>
        /// </summary>
        [NameInMap("tradeAmount")]
        [Validation(Required=false)]
        public string TradeAmount { get; set; }

    }

}
