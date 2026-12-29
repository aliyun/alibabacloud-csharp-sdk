// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class RechargeGatewayQuotaRuleSubjectPackageResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The recharge operation record.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public RechargeGatewayQuotaRuleSubjectPackageResponseBodyData Data { get; set; }
        public class RechargeGatewayQuotaRuleSubjectPackageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The configured quota of the supplemental package after the operation, in credits. This value includes the used quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("afterQuota")]
            [Validation(Required=false)]
            public string AfterQuota { get; set; }

            /// <summary>
            /// <para>The configured quota of the supplemental package before the operation, in credits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("beforeQuota")]
            [Validation(Required=false)]
            public string BeforeQuota { get; set; }

            /// <summary>
            /// <para>The number of credits added in this operation. The value is 0 for a reset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("delta")]
            [Validation(Required=false)]
            public string Delta { get; set; }

            /// <summary>
            /// <para>The ID of the operation record. Idempotent retries return the same ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("operationId")]
            [Validation(Required=false)]
            public string OperationId { get; set; }

            /// <summary>
            /// <para>The time when the operation was accepted. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797314400</para>
            /// </summary>
            [NameInMap("operationTime")]
            [Validation(Required=false)]
            public long? OperationTime { get; set; }

            /// <summary>
            /// <para>The operation type. RECHARGE indicates a recharge. RESET indicates a reset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RECHARGE</para>
            /// </summary>
            [NameInMap("operationType")]
            [Validation(Required=false)]
            public string OperationType { get; set; }

            /// <summary>
            /// <para>The ID of the operator. For Alibaba Cloud accounts and RAM users, the caller UID is returned. For STS calls, the role ID is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000000000</para>
            /// </summary>
            [NameInMap("operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The period type to which this operation belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>day</para>
            /// </summary>
            [NameInMap("periodType")]
            [Validation(Required=false)]
            public string PeriodType { get; set; }

            /// <summary>
            /// <para>The period type before the reset. This field is related to resets and is not returned for normal recharges.</para>
            /// 
            /// <b>Example:</b>
            /// <para>day</para>
            /// </summary>
            [NameInMap("previousPeriodType")]
            [Validation(Required=false)]
            public string PreviousPeriodType { get; set; }

            /// <summary>
            /// <para>The end time of the period before the reset. The value is a UNIX timestamp in seconds. This field is related to resets and is not returned for normal recharges.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797350400</para>
            /// </summary>
            [NameInMap("previousWindowEnd")]
            [Validation(Required=false)]
            public long? PreviousWindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the period before the reset. The value is a UNIX timestamp in seconds. This field is related to resets and is not returned for normal recharges.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797264000</para>
            /// </summary>
            [NameInMap("previousWindowStart")]
            [Validation(Required=false)]
            public long? PreviousWindowStart { get; set; }

            /// <summary>
            /// <para>The remark for this recharge. The remark can be up to 100 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Temporarily increase test quota</para>
            /// </summary>
            [NameInMap("remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The source of the reset. MANUAL_RESET indicates a manual reset. ENABLE_CLEAR_HISTORY indicates that historical usage is cleared upon enabling. This field is related to resets and is not returned for normal recharges.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MANUAL_RESET</para>
            /// </summary>
            [NameInMap("resetReason")]
            [Validation(Required=false)]
            public string ResetReason { get; set; }

            /// <summary>
            /// <para>The delivery status. Pending indicates pending delivery. Unknown indicates that the result is pending verification. Effective indicates that the delivery is confirmed. ExpiredBeforeApply indicates that the operation expired before taking effect.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Effective</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The end time of the period to which the operation belongs. The value is a UNIX timestamp in seconds. After a reset changes the period, the original record still returns the original period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797350400</para>
            /// </summary>
            [NameInMap("windowEnd")]
            [Validation(Required=false)]
            public long? WindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the period to which the operation belongs. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797264000</para>
            /// </summary>
            [NameInMap("windowStart")]
            [Validation(Required=false)]
            public long? WindowStart { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B1E6DA5D-B4CC-57B2-A4D5-8E0900000000</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
