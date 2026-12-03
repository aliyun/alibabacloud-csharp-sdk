// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SumDailyBillsByItemResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public SumDailyBillsByItemResponseBodyData Data { get; set; }
        public class SumDailyBillsByItemResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The summary information of billable items.</para>
            /// </summary>
            [NameInMap("itemSummaryBills")]
            [Validation(Required=false)]
            public List<SumDailyBillsByItemResponseBodyDataItemSummaryBills> ItemSummaryBills { get; set; }
            public class SumDailyBillsByItemResponseBodyDataItemSummaryBills : TeaModel {
                /// <summary>
                /// <para>The currency.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RMB</para>
                /// </summary>
                [NameInMap("currency")]
                [Validation(Required=false)]
                public string Currency { get; set; }

                /// <summary>
                /// <para>The summary information of daily bills.</para>
                /// </summary>
                [NameInMap("dailySumBills")]
                [Validation(Required=false)]
                public List<SumDailyBillsByItemResponseBodyDataItemSummaryBillsDailySumBills> DailySumBills { get; set; }
                public class SumDailyBillsByItemResponseBodyDataItemSummaryBillsDailySumBills : TeaModel {
                    /// <summary>
                    /// <para>The cost information.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>31</para>
                    /// </summary>
                    [NameInMap("cost")]
                    [Validation(Required=false)]
                    public string Cost { get; set; }

                    /// <summary>
                    /// <para>The currency.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>RMB</para>
                    /// </summary>
                    [NameInMap("currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <para>The statistics date. The format is yyyyMMdd.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20260409</para>
                    /// </summary>
                    [NameInMap("dateTime")]
                    [Validation(Required=false)]
                    public string DateTime { get; set; }

                    /// <summary>
                    /// <para>The list of billable items.</para>
                    /// </summary>
                    [NameInMap("itemBills")]
                    [Validation(Required=false)]
                    public List<SumDailyBillsByItemResponseBodyDataItemSummaryBillsDailySumBillsItemBills> ItemBills { get; set; }
                    public class SumDailyBillsByItemResponseBodyDataItemSummaryBillsDailySumBillsItemBills : TeaModel {
                        /// <summary>
                        /// <para>The cost.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>433</para>
                        /// </summary>
                        [NameInMap("cost")]
                        [Validation(Required=false)]
                        public string Cost { get; set; }

                        /// <summary>
                        /// <para>The currency.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>RMB</para>
                        /// </summary>
                        [NameInMap("currency")]
                        [Validation(Required=false)]
                        public string Currency { get; set; }

                        /// <summary>
                        /// <para>The value is empty.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>empty</para>
                        /// </summary>
                        [NameInMap("itemName")]
                        [Validation(Required=false)]
                        public string ItemName { get; set; }

                        /// <summary>
                        /// <para>The percentage of the cost in the current total cost. The value does not include the percent sign.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>60</para>
                        /// </summary>
                        [NameInMap("percentage")]
                        [Validation(Required=false)]
                        public double? Percentage { get; set; }

                    }

                }

                /// <summary>
                /// <para>The item name. If the billable item type is PROJECT, this parameter indicates the instance name. If the billable item type is FEE_ITEM, the value may be DRStorage, ComputationSql, Storage, or others. If the value represents the total sum, the default value $sum is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DRStorage</para>
                /// </summary>
                [NameInMap("itemName")]
                [Validation(Required=false)]
                public string ItemName { get; set; }

                /// <summary>
                /// <para>The percentage of the cost in the current total cost. The value does not include the percent sign.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("percentage")]
                [Validation(Required=false)]
                public double? Percentage { get; set; }

                /// <summary>
                /// <para>The specification type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OdpsStandard: pay-as-you-go Standard Edition</description></item>
                /// <item><description>OdpsPlusStandard: subscription</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>OdpsStandard</para>
                /// </summary>
                [NameInMap("specCode")]
                [Validation(Required=false)]
                public string SpecCode { get; set; }

                /// <summary>
                /// <para>The total cost of the following billable items.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("totalCost")]
                [Validation(Required=false)]
                public string TotalCost { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of records per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1xx: informational response. The request was received and is being processed.</description></item>
        /// <item><description>2xx: success. The request was successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: redirection. The request was redirected and further action is required to complete it.</description></item>
        /// <item><description>4xx: client error. The request contains bad syntax, invalid parameters, or cannot be fulfilled.</description></item>
        /// <item><description>5xx: server error. The server failed to fulfill the request due to other reasons.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc3b4ab17217876841756121e1349</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
