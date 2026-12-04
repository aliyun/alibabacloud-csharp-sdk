// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wss20211221.Models
{
    public class DescribeMultiPriceResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed pricing information.</para>
        /// </summary>
        [NameInMap("PriceInfo")]
        [Validation(Required=false)]
        public DescribeMultiPriceResponseBodyPriceInfo PriceInfo { get; set; }
        public class DescribeMultiPriceResponseBodyPriceInfo : TeaModel {
            /// <summary>
            /// <para>The pricing information.</para>
            /// </summary>
            [NameInMap("Price")]
            [Validation(Required=false)]
            public DescribeMultiPriceResponseBodyPriceInfoPrice Price { get; set; }
            public class DescribeMultiPriceResponseBodyPriceInfoPrice : TeaModel {
                /// <summary>
                /// <para>The currency unit. CNY for the Chinese site and USD for the international site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CNY</para>
                /// </summary>
                [NameInMap("Currency")]
                [Validation(Required=false)]
                public string Currency { get; set; }

                /// <summary>
                /// <para>The discounted price.</para>
                /// 
                /// <b>Example:</b>
                /// <para>534.6</para>
                /// </summary>
                [NameInMap("DiscountPrice")]
                [Validation(Required=false)]
                public float? DiscountPrice { get; set; }

                /// <summary>
                /// <para>The original price.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6800</para>
                /// </summary>
                [NameInMap("OriginalPrice")]
                [Validation(Required=false)]
                public float? OriginalPrice { get; set; }

                /// <summary>
                /// <para>The pricing details.</para>
                /// </summary>
                [NameInMap("PriceDetails")]
                [Validation(Required=false)]
                public List<DescribeMultiPriceResponseBodyPriceInfoPricePriceDetails> PriceDetails { get; set; }
                public class DescribeMultiPriceResponseBodyPriceInfoPricePriceDetails : TeaModel {
                    /// <summary>
                    /// <para>The pricing details of the billing module.</para>
                    /// </summary>
                    [NameInMap("ModuleDetails")]
                    [Validation(Required=false)]
                    public List<DescribeMultiPriceResponseBodyPriceInfoPricePriceDetailsModuleDetails> ModuleDetails { get; set; }
                    public class DescribeMultiPriceResponseBodyPriceInfoPricePriceDetailsModuleDetails : TeaModel {
                        /// <summary>
                        /// <para>The discounted price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>734.65</para>
                        /// </summary>
                        [NameInMap("DiscountPrice")]
                        [Validation(Required=false)]
                        public float? DiscountPrice { get; set; }

                        /// <summary>
                        /// <para>The code of the module.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>DesktopType</para>
                        /// </summary>
                        [NameInMap("ModuleCode")]
                        [Validation(Required=false)]
                        public string ModuleCode { get; set; }

                        /// <summary>
                        /// <para>The name of the module.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Enterprise Office-8C32G</para>
                        /// </summary>
                        [NameInMap("ModuleName")]
                        [Validation(Required=false)]
                        public string ModuleName { get; set; }

                        /// <summary>
                        /// <para>The value of the module.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>eds.enterprise_office.8c32g</para>
                        /// </summary>
                        [NameInMap("ModuleValue")]
                        [Validation(Required=false)]
                        public string ModuleValue { get; set; }

                        /// <summary>
                        /// <para>The original price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10900</para>
                        /// </summary>
                        [NameInMap("OriginalPrice")]
                        [Validation(Required=false)]
                        public float? OriginalPrice { get; set; }

                        /// <summary>
                        /// <para>The discount price of the savings plan.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("SavingPlanDiscountPrice")]
                        [Validation(Required=false)]
                        public float? SavingPlanDiscountPrice { get; set; }

                        /// <summary>
                        /// <para>The actual payment price. The value is the original price minus the discount.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>292.2</para>
                        /// </summary>
                        [NameInMap("TradePrice")]
                        [Validation(Required=false)]
                        public float? TradePrice { get; set; }

                    }

                    /// <summary>
                    /// <para>The sorting attribute.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("OrderItem")]
                    [Validation(Required=false)]
                    public int? OrderItem { get; set; }

                    /// <summary>
                    /// <para>The pricing details.</para>
                    /// </summary>
                    [NameInMap("PriceDetail")]
                    [Validation(Required=false)]
                    public DescribeMultiPriceResponseBodyPriceInfoPricePriceDetailsPriceDetail PriceDetail { get; set; }
                    public class DescribeMultiPriceResponseBodyPriceInfoPricePriceDetailsPriceDetail : TeaModel {
                        /// <summary>
                        /// <para>The discounted price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>20.00</para>
                        /// </summary>
                        [NameInMap("DiscountPrice")]
                        [Validation(Required=false)]
                        public float? DiscountPrice { get; set; }

                        /// <summary>
                        /// <para>The original price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100.00</para>
                        /// </summary>
                        [NameInMap("OriginalPrice")]
                        [Validation(Required=false)]
                        public float? OriginalPrice { get; set; }

                        /// <summary>
                        /// <para>The resource type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>DurationPackage</para>
                        /// </summary>
                        [NameInMap("ResourceType")]
                        [Validation(Required=false)]
                        public string ResourceType { get; set; }

                        /// <summary>
                        /// <para>The recommended price of the savings plan.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("SavingPlanRecommendPrice")]
                        [Validation(Required=false)]
                        public float? SavingPlanRecommendPrice { get; set; }

                        /// <summary>
                        /// <para>The actual payment price. The value is the original price minus the discount.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>80.00</para>
                        /// </summary>
                        [NameInMap("TradePrice")]
                        [Validation(Required=false)]
                        public float? TradePrice { get; set; }

                    }

                }

                /// <summary>
                /// <para>The promotion information.</para>
                /// </summary>
                [NameInMap("Promotions")]
                [Validation(Required=false)]
                public List<DescribeMultiPriceResponseBodyPriceInfoPricePromotions> Promotions { get; set; }
                public class DescribeMultiPriceResponseBodyPriceInfoPricePromotions : TeaModel {
                    /// <summary>
                    /// <para>The ID of the promotion activity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123456****</para>
                    /// </summary>
                    [NameInMap("ActivityId")]
                    [Validation(Required=false)]
                    public string ActivityId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the promotion activity is in effect.</para>
                    /// </summary>
                    [NameInMap("Effective")]
                    [Validation(Required=false)]
                    public bool? Effective { get; set; }

                    /// <summary>
                    /// <para>The end time of the promotion activity. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1790784000000</para>
                    /// </summary>
                    [NameInMap("EndTimestamp")]
                    [Validation(Required=false)]
                    public string EndTimestamp { get; set; }

                    /// <summary>
                    /// <para>The description of the promotion rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>new</para>
                    /// </summary>
                    [NameInMap("OptionCode")]
                    [Validation(Required=false)]
                    public string OptionCode { get; set; }

                    /// <summary>
                    /// <para>The discounted amount after the threshold for the spend-and-save promotion is reached. The unit is CNY, and the value is accurate to two decimal places.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10.00</para>
                    /// </summary>
                    [NameInMap("PriceBreakReduceValue")]
                    [Validation(Required=false)]
                    public string PriceBreakReduceValue { get; set; }

                    /// <summary>
                    /// <para>The threshold amount for the spend-and-save promotion. The unit is CNY, and the value is accurate to two decimal places.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100.00</para>
                    /// </summary>
                    [NameInMap("PriceBreakThreshold")]
                    [Validation(Required=false)]
                    public string PriceBreakThreshold { get; set; }

                    /// <summary>
                    /// <para>The description of the promotion information.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Promotion</para>
                    /// </summary>
                    [NameInMap("PromotionDesc")]
                    [Validation(Required=false)]
                    public string PromotionDesc { get; set; }

                    /// <summary>
                    /// <para>The ID of the promotion activity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>youhuiquan_promotion_option_id_for_blank</para>
                    /// </summary>
                    [NameInMap("PromotionId")]
                    [Validation(Required=false)]
                    public string PromotionId { get; set; }

                    /// <summary>
                    /// <para>The name of the promotion activity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Promotion activity name</para>
                    /// </summary>
                    [NameInMap("PromotionName")]
                    [Validation(Required=false)]
                    public string PromotionName { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the promotion activity is selected.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Selected")]
                    [Validation(Required=false)]
                    public bool? Selected { get; set; }

                    /// <summary>
                    /// <para>The start time of the promotion activity. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1788192000000</para>
                    /// </summary>
                    [NameInMap("StartTimestamp")]
                    [Validation(Required=false)]
                    public string StartTimestamp { get; set; }

                }

                /// <summary>
                /// <para>The unsubscribed instances and pricing details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;ecd-1234567890abcdefg&quot;:100}</para>
                /// </summary>
                [NameInMap("RefundInstanceIdPriceMap")]
                [Validation(Required=false)]
                public Dictionary<string, float?> RefundInstanceIdPriceMap { get; set; }

                /// <summary>
                /// <para>The refund price.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60.00</para>
                /// </summary>
                [NameInMap("RefundPrice")]
                [Validation(Required=false)]
                public float? RefundPrice { get; set; }

                /// <summary>
                /// <para>The actual payment price. The value is the original price minus the discount.</para>
                /// 
                /// <b>Example:</b>
                /// <para>82.6</para>
                /// </summary>
                [NameInMap("TradePrice")]
                [Validation(Required=false)]
                public float? TradePrice { get; set; }

            }

            /// <summary>
            /// <para>The promotion rule information.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<DescribeMultiPriceResponseBodyPriceInfoRules> Rules { get; set; }
            public class DescribeMultiPriceResponseBodyPriceInfoRules : TeaModel {
                /// <summary>
                /// <para>The description of the promotion rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>accounts_suspect_users</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The ID of the pricing rule. The value is an integer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1001</para>
                /// </summary>
                [NameInMap("RuleId")]
                [Validation(Required=false)]
                public long? RuleId { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>833C4D2C-09C7-5CE6-8159-06758B964970</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
