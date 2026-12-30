// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class PriceInfo : TeaModel {
        [NameInMap("currency")]
        [Validation(Required=false)]
        public string Currency { get; set; }

        [NameInMap("discountAmount")]
        [Validation(Required=false)]
        public string DiscountAmount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>52</para>
        /// </summary>
        [NameInMap("maxCu")]
        [Validation(Required=false)]
        public int? MaxCu { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0.0000</para>
        /// </summary>
        [NameInMap("maxDiscountAmount")]
        [Validation(Required=false)]
        public string MaxDiscountAmount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>17.0144</para>
        /// </summary>
        [NameInMap("maxOriginalAmount")]
        [Validation(Required=false)]
        public string MaxOriginalAmount { get; set; }

        [NameInMap("maxPriceModules")]
        [Validation(Required=false)]
        public List<PriceInfoMaxPriceModules> MaxPriceModules { get; set; }
        public class PriceInfoMaxPriceModules : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>17.0144</para>
            /// </summary>
            [NameInMap("originalAmount")]
            [Validation(Required=false)]
            public string OriginalAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>compute</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0.0000</para>
        /// </summary>
        [NameInMap("maxTaxAmount")]
        [Validation(Required=false)]
        public string MaxTaxAmount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>17.0144</para>
        /// </summary>
        [NameInMap("maxTradeAmount")]
        [Validation(Required=false)]
        public string MaxTradeAmount { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>24</para>
        /// </summary>
        [NameInMap("minCu")]
        [Validation(Required=false)]
        public int? MinCu { get; set; }

        [NameInMap("optionalPromotions")]
        [Validation(Required=false)]
        public List<PromotionInfo> OptionalPromotions { get; set; }

        [NameInMap("originalAmount")]
        [Validation(Required=false)]
        public string OriginalAmount { get; set; }

        [NameInMap("priceModules")]
        [Validation(Required=false)]
        public List<PriceInfoPriceModules> PriceModules { get; set; }
        public class PriceInfoPriceModules : TeaModel {
            [NameInMap("originalAmount")]
            [Validation(Required=false)]
            public string OriginalAmount { get; set; }

            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>自动询价返回 UPGRADE、DOWNGRADE、MIXED、EQUAL_PRICE 或 NO_CHANGE。混合升降需拆分提交。</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPGRADE</para>
        /// </summary>
        [NameInMap("resizeDirection")]
        [Validation(Required=false)]
        public string ResizeDirection { get; set; }

        /// <summary>
        /// <para>按组件或计费项返回方向，例如 query 表示 Query Node。</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;:&quot;UPGRADE&quot;}</para>
        /// </summary>
        [NameInMap("resizeItems")]
        [Validation(Required=false)]
        public Dictionary<string, string> ResizeItems { get; set; }

        /// <summary>
        /// <para>仅在自动询价可提交时返回。提交相同变配方案时传给 UpdateInstance。</para>
        /// 
        /// <b>Example:</b>
        /// <para>68ae2188-35ca-44a5-8a08-1caecf789d31</para>
        /// </summary>
        [NameInMap("resizePreviewId")]
        [Validation(Required=false)]
        public string ResizePreviewId { get; set; }

        [NameInMap("rules")]
        [Validation(Required=false)]
        public List<PriceInfoRules> Rules { get; set; }
        public class PriceInfoRules : TeaModel {
            [NameInMap("amount")]
            [Validation(Required=false)]
            public string Amount { get; set; }

            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            [NameInMap("ruleId")]
            [Validation(Required=false)]
            public string RuleId { get; set; }

        }

        [NameInMap("taxAmount")]
        [Validation(Required=false)]
        public string TaxAmount { get; set; }

        [NameInMap("tradeAmount")]
        [Validation(Required=false)]
        public string TradeAmount { get; set; }

    }

}
