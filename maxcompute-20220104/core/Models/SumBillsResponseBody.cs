// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SumBillsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public SumBillsResponseBodyData Data { get; set; }
        public class SumBillsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The currency. This is a fixed value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RMB</para>
            /// </summary>
            [NameInMap("currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <para>The list of billable items.</para>
            /// </summary>
            [NameInMap("itemBills")]
            [Validation(Required=false)]
            public List<SumBillsResponseBodyDataItemBills> ItemBills { get; set; }
            public class SumBillsResponseBodyDataItemBills : TeaModel {
                /// <summary>
                /// <para>The cost.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123.56</para>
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
                /// <para>The item name. If the billable item type is PROJECT, this field indicates the instance name. If the billable item type is FEE_ITEM, the value can be DRStorage, ComputationSql, Storage, or other values.</para>
                /// 
                /// <b>Example:</b>
                /// <para>projectName</para>
                /// </summary>
                [NameInMap("itemName")]
                [Validation(Required=false)]
                public string ItemName { get; set; }

                /// <summary>
                /// <para>The percentage of the cost relative to the total cost. The value does not include the percent sign.</para>
                /// 
                /// <b>Example:</b>
                /// <para>56.12</para>
                /// </summary>
                [NameInMap("percentage")]
                [Validation(Required=false)]
                public double? Percentage { get; set; }

            }

            /// <summary>
            /// <para>The total cost of the billable items.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123.56</para>
            /// </summary>
            [NameInMap("totalCost")]
            [Validation(Required=false)]
            public string TotalCost { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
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
        /// <para>BB66A390-4EF7-557E-9489-7F98D6F44002</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
