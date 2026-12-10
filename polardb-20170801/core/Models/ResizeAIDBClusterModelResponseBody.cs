// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class ResizeAIDBClusterModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The current measured capacity of the instance. This parameter is returned only when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000</para>
        /// </summary>
        [NameInMap("CurrentCapacity")]
        [Validation(Required=false)]
        public long? CurrentCapacity { get; set; }

        /// <summary>
        /// <para>The ID of the PolarDB AI 3.0 logical instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pm-2ze4x2mwo81knj08a</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Indicates whether the current request performs a capacity trial run only.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The total planned capacity. This parameter may be returned for both trial runs and formal submissions. A null value indicates that planning is unavailable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12500</para>
        /// </summary>
        [NameInMap("PlannedCapacity")]
        [Validation(Required=false)]
        public long? PlannedCapacity { get; set; }

        /// <summary>
        /// <para>The capacity that can be directly borrowed from the resource pool without reshaping. This parameter is returned only when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3000</para>
        /// </summary>
        [NameInMap("PoolHitCapacity")]
        [Validation(Required=false)]
        public long? PoolHitCapacity { get; set; }

        /// <summary>
        /// <para>The direct hit ratio of the resource pool. Valid values: 0 to 1. This parameter is returned only when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.75</para>
        /// </summary>
        [NameInMap("PoolHitRatio")]
        [Validation(Required=false)]
        public double? PoolHitRatio { get; set; }

        /// <summary>
        /// <para>The monthly pricing preview for the current and planned capacities. This parameter is returned only when DryRun is set to true and a reliable quote is available.</para>
        /// </summary>
        [NameInMap("PricingPreview")]
        [Validation(Required=false)]
        public ResizeAIDBClusterModelResponseBodyPricingPreview PricingPreview { get; set; }
        public class ResizeAIDBClusterModelResponseBodyPricingPreview : TeaModel {
            /// <summary>
            /// <para>The currency of the quote.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("Currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <para>The discounted monthly price for the current capacity, in CNY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20700.00</para>
            /// </summary>
            [NameInMap("CurrentPrice")]
            [Validation(Required=false)]
            public string CurrentPrice { get; set; }

            /// <summary>
            /// <para>The discounted monthly price for the planned capacity, in CNY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20700.00</para>
            /// </summary>
            [NameInMap("PlannedPrice")]
            [Validation(Required=false)]
            public string PlannedPrice { get; set; }

            /// <summary>
            /// <para>The pricing cycle.</para>
            /// 
            /// <b>Example:</b>
            /// <para>month</para>
            /// </summary>
            [NameInMap("PricingCycle")]
            [Validation(Required=false)]
            public string PricingCycle { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3AA6E0E4-1234-5678-90AB-1234567890AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The positive difference between the target capacity and the current capacity. This parameter is returned only when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4000</para>
        /// </summary>
        [NameInMap("RequiredDelta")]
        [Validation(Required=false)]
        public long? RequiredDelta { get; set; }

        /// <summary>
        /// <para>The target total capacity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12000</para>
        /// </summary>
        [NameInMap("TargetCapacity")]
        [Validation(Required=false)]
        public long? TargetCapacity { get; set; }

    }

}
