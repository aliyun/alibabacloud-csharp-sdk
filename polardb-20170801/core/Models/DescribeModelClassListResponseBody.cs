// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeModelClassListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of available model specifications.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeModelClassListResponseBodyItems> Items { get; set; }
        public class DescribeModelClassListResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The code of the model deployment specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polar.pg.g8.2xlarge.gu2050</para>
            /// </summary>
            [NameInMap("ClassCode")]
            [Validation(Required=false)]
            public string ClassCode { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("Cpu")]
            [Validation(Required=false)]
            public int? Cpu { get; set; }

            /// <summary>
            /// <para>The default model capacity of the specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("DefaultCapacity")]
            [Validation(Required=false)]
            public long? DefaultCapacity { get; set; }

            /// <summary>
            /// <para>The default inference engine used for the specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sglang</para>
            /// </summary>
            [NameInMap("DefaultEngine")]
            [Validation(Required=false)]
            public string DefaultEngine { get; set; }

            /// <summary>
            /// <para>The startup configurations indexed by inference engine name.</para>
            /// </summary>
            [NameInMap("EngineConfigs")]
            [Validation(Required=false)]
            public Dictionary<string, ItemsEngineConfigsValue> EngineConfigs { get; set; }

            /// <summary>
            /// <para>The hourly price converted by dividing the discounted monthly subscription price by 720, in CNY. This parameter is an empty string if the price inquiry is unavailable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>28.75</para>
            /// </summary>
            [NameInMap("HourlyConvertedPrice")]
            [Validation(Required=false)]
            public string HourlyConvertedPrice { get; set; }

            /// <summary>
            /// <para>The memory size of the specification, in GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
            /// </summary>
            [NameInMap("MemoryClass")]
            [Validation(Required=false)]
            public int? MemoryClass { get; set; }

            /// <summary>
            /// <para>The discounted monthly subscription price of the specification for the customer, in CNY. This parameter is an empty string if the price inquiry is unavailable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20700.00</para>
            /// </summary>
            [NameInMap("MonthlyDiscountPrice")]
            [Validation(Required=false)]
            public string MonthlyDiscountPrice { get; set; }

            /// <summary>
            /// <para>The original monthly subscription price of the specification, in CNY. This parameter is an empty string if the price inquiry is unavailable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20700.00</para>
            /// </summary>
            [NameInMap("MonthlyOriginalPrice")]
            [Validation(Required=false)]
            public string MonthlyOriginalPrice { get; set; }

            /// <summary>
            /// <para>The list of inference engines supported by the specification.</para>
            /// </summary>
            [NameInMap("SupportedEngines")]
            [Validation(Required=false)]
            public List<string> SupportedEngines { get; set; }

        }

        /// <summary>
        /// <para>The ID of the queried region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E2E-REQUEST-ID</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
