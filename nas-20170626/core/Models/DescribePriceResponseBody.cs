// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class DescribePriceResponseBody : TeaModel {
        /// <summary>
        /// <para>The pricing information, including the order price, commodity details, and discount rules.</para>
        /// </summary>
        [NameInMap("Price")]
        [Validation(Required=false)]
        public DescribePriceResponseBodyPrice Price { get; set; }
        public class DescribePriceResponseBodyPrice : TeaModel {
            /// <summary>
            /// <para>The order pricing information.</para>
            /// </summary>
            [NameInMap("Order")]
            [Validation(Required=false)]
            public DescribePriceResponseBodyPriceOrder Order { get; set; }
            public class DescribePriceResponseBodyPriceOrder : TeaModel {
                /// <summary>
                /// <para>The currency unit. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CNY: Chinese Yuan.</description></item>
                /// <item><description>USD: US Dollar.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CNY</para>
                /// </summary>
                [NameInMap("Currency")]
                [Validation(Required=false)]
                public string Currency { get; set; }

                [NameInMap("OrderLines")]
                [Validation(Required=false)]
                public DescribePriceResponseBodyPriceOrderOrderLines OrderLines { get; set; }
                public class DescribePriceResponseBodyPriceOrderOrderLines : TeaModel {
                    [NameInMap("OrderLines")]
                    [Validation(Required=false)]
                    public List<DescribePriceResponseBodyPriceOrderOrderLinesOrderLines> OrderLines { get; set; }
                    public class DescribePriceResponseBodyPriceOrderOrderLinesOrderLines : TeaModel {
                        [NameInMap("ChargeType")]
                        [Validation(Required=false)]
                        public string ChargeType { get; set; }

                        [NameInMap("CommodityCode")]
                        [Validation(Required=false)]
                        public string CommodityCode { get; set; }

                        [NameInMap("CommodityName")]
                        [Validation(Required=false)]
                        public string CommodityName { get; set; }

                        [NameInMap("DiscountPrice")]
                        [Validation(Required=false)]
                        public double? DiscountPrice { get; set; }

                        [NameInMap("ModuleInstance")]
                        [Validation(Required=false)]
                        public DescribePriceResponseBodyPriceOrderOrderLinesOrderLinesModuleInstance ModuleInstance { get; set; }
                        public class DescribePriceResponseBodyPriceOrderOrderLinesOrderLinesModuleInstance : TeaModel {
                            [NameInMap("ModuleInstance")]
                            [Validation(Required=false)]
                            public List<DescribePriceResponseBodyPriceOrderOrderLinesOrderLinesModuleInstanceModuleInstance> ModuleInstance { get; set; }
                            public class DescribePriceResponseBodyPriceOrderOrderLinesOrderLinesModuleInstanceModuleInstance : TeaModel {
                                [NameInMap("DiscountFee")]
                                [Validation(Required=false)]
                                public double? DiscountFee { get; set; }

                                [NameInMap("FinalUnitFee")]
                                [Validation(Required=false)]
                                public string FinalUnitFee { get; set; }

                                [NameInMap("ModuleCode")]
                                [Validation(Required=false)]
                                public string ModuleCode { get; set; }

                                [NameInMap("ModuleName")]
                                [Validation(Required=false)]
                                public string ModuleName { get; set; }

                                [NameInMap("OriginUnitFee")]
                                [Validation(Required=false)]
                                public string OriginUnitFee { get; set; }

                                [NameInMap("PayFee")]
                                [Validation(Required=false)]
                                public double? PayFee { get; set; }

                                [NameInMap("PriceUnit")]
                                [Validation(Required=false)]
                                public string PriceUnit { get; set; }

                                [NameInMap("TotalProductFee")]
                                [Validation(Required=false)]
                                public double? TotalProductFee { get; set; }

                            }

                        }

                        [NameInMap("TotalCostPrice")]
                        [Validation(Required=false)]
                        public double? TotalCostPrice { get; set; }

                        [NameInMap("TotalPrice")]
                        [Validation(Required=false)]
                        public double? TotalPrice { get; set; }

                    }

                }

            }

            [NameInMap("Rules")]
            [Validation(Required=false)]
            public DescribePriceResponseBodyPriceRules Rules { get; set; }
            public class DescribePriceResponseBodyPriceRules : TeaModel {
                [NameInMap("Rules")]
                [Validation(Required=false)]
                public List<DescribePriceResponseBodyPriceRulesRules> Rules { get; set; }
                public class DescribePriceResponseBodyPriceRulesRules : TeaModel {
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    [NameInMap("RuleDescId")]
                    [Validation(Required=false)]
                    public long? RuleDescId { get; set; }

                    [NameInMap("Title")]
                    [Validation(Required=false)]
                    public string Title { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D4E5F6A7-B8C9-0123-DEFA-234567890123</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
