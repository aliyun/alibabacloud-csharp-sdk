// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetAgentUsageEntitlementResponseBody : TeaModel {
        /// <summary>
        /// <para>The current plan, free quota, and pay-as-you-go instances. If a subscription plan is active, the plan edition is returned. Otherwise, the free quota for the current month and available pay-as-you-go instances are returned. The credit value is returned as a string with one decimal place.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetAgentUsageEntitlementResponseBodyData Data { get; set; }
        public class GetAgentUsageEntitlementResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The deducted free quota for the current month, in credits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>162.4</para>
            /// </summary>
            [NameInMap("DeductedCredits")]
            [Validation(Required=false)]
            public string DeductedCredits { get; set; }

            /// <summary>
            /// <para>The list of available pay-as-you-go instance IDs.</para>
            /// </summary>
            [NameInMap("InstanceIds")]
            [Validation(Required=false)]
            public List<string> InstanceIds { get; set; }

            /// <summary>
            /// <para>The month to which the free quota belongs, in YYYY-MM format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12</para>
            /// </summary>
            [NameInMap("Period")]
            [Validation(Required=false)]
            public string Period { get; set; }

            /// <summary>
            /// <para>The edition of the currently active subscription plan. For example, PRO indicates the Professional Edition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRO</para>
            /// </summary>
            [NameInMap("Plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

            /// <summary>
            /// <para>Indicates whether available pay-as-you-go instances exist.</para>
            /// </summary>
            [NameInMap("PostpayAvailable")]
            [Validation(Required=false)]
            public bool? PostpayAvailable { get; set; }

            /// <summary>
            /// <para>The remaining available free quota for the current month, in credits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>837.6</para>
            /// </summary>
            [NameInMap("RemainingCredits")]
            [Validation(Required=false)]
            public string RemainingCredits { get; set; }

            /// <summary>
            /// <para>The date when the free quota is next reset, in YYYY-MM-DD format, calculated based on the time zone specified by Timezone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2027-01-01</para>
            /// </summary>
            [NameInMap("ResetDate")]
            [Validation(Required=false)]
            public string ResetDate { get; set; }

            /// <summary>
            /// <para>The time zone used to calculate the free quota cycle.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia/Shanghai</para>
            /// </summary>
            [NameInMap("Timezone")]
            [Validation(Required=false)]
            public string Timezone { get; set; }

            /// <summary>
            /// <para>The maximum free quota for the current month, in credits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000.0</para>
            /// </summary>
            [NameInMap("TotalCredits")]
            [Validation(Required=false)]
            public string TotalCredits { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20B57C06-AB61-4A87-9F43-D3AD4399319F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
