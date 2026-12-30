// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GetGatewayQuotaRuleSubjectUsageResponseBody : TeaModel {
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
        /// <para>The response data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;usedAmount&quot;:500}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetGatewayQuotaRuleSubjectUsageResponseBodyData Data { get; set; }
        public class GetGatewayQuotaRuleSubjectUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The total consumption of cached tokens.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("cachedAmount")]
            [Validation(Required=false)]
            public long? CachedAmount { get; set; }

            /// <summary>
            /// <para>The exact total consumption of cached tokens. Decimals are supported in credit scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20.5</para>
            /// </summary>
            [NameInMap("cachedAmountDecimal")]
            [Validation(Required=false)]
            public double? CachedAmountDecimal { get; set; }

            /// <summary>
            /// <para>The pagination of usage details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;totalSize&quot;:100}</para>
            /// </summary>
            [NameInMap("details")]
            [Validation(Required=false)]
            public GetGatewayQuotaRuleSubjectUsageResponseBodyDataDetails Details { get; set; }
            public class GetGatewayQuotaRuleSubjectUsageResponseBodyDataDetails : TeaModel {
                /// <summary>
                /// <para>The list of usage details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;model&quot;:&quot;qwen-plus&quot;,&quot;usedAmount&quot;:210}]</para>
                /// </summary>
                [NameInMap("items")]
                [Validation(Required=false)]
                public List<GetGatewayQuotaRuleSubjectUsageResponseBodyDataDetailsItems> Items { get; set; }
                public class GetGatewayQuotaRuleSubjectUsageResponseBodyDataDetailsItems : TeaModel {
                    /// <summary>
                    /// <para>The consumption of cached tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("cachedAmount")]
                    [Validation(Required=false)]
                    public long? CachedAmount { get; set; }

                    /// <summary>
                    /// <para>The exact consumption of cached tokens. Decimals are supported in credit scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10.5</para>
                    /// </summary>
                    [NameInMap("cachedAmountDecimal")]
                    [Validation(Required=false)]
                    public double? CachedAmountDecimal { get; set; }

                    /// <summary>
                    /// <para>The name of the consumer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>consumer-a</para>
                    /// </summary>
                    [NameInMap("consumer")]
                    [Validation(Required=false)]
                    public string Consumer { get; set; }

                    /// <summary>
                    /// <para>The consumption of input tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120</para>
                    /// </summary>
                    [NameInMap("inputAmount")]
                    [Validation(Required=false)]
                    public long? InputAmount { get; set; }

                    /// <summary>
                    /// <para>The exact consumption of input tokens. Decimals are supported in credit scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120.5</para>
                    /// </summary>
                    [NameInMap("inputAmountDecimal")]
                    [Validation(Required=false)]
                    public double? InputAmountDecimal { get; set; }

                    /// <summary>
                    /// <para>The name of the model.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>qwen-plus</para>
                    /// </summary>
                    [NameInMap("model")]
                    [Validation(Required=false)]
                    public string Model { get; set; }

                    /// <summary>
                    /// <para>The ID of the executed model card.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>msc-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("modelCardId")]
                    [Validation(Required=false)]
                    public string ModelCardId { get; set; }

                    /// <summary>
                    /// <para>The ID of the model source during execution. This field is empty for legacy records.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ms-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("modelSourceId")]
                    [Validation(Required=false)]
                    public string ModelSourceId { get; set; }

                    /// <summary>
                    /// <para>The snapshot of the model source name during execution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Model Studio model source</para>
                    /// </summary>
                    [NameInMap("modelSourceName")]
                    [Validation(Required=false)]
                    public string ModelSourceName { get; set; }

                    /// <summary>
                    /// <para>The consumption of output tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80</para>
                    /// </summary>
                    [NameInMap("outputAmount")]
                    [Validation(Required=false)]
                    public long? OutputAmount { get; set; }

                    /// <summary>
                    /// <para>The exact consumption of output tokens. Decimals are supported in credit scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80.5</para>
                    /// </summary>
                    [NameInMap("outputAmountDecimal")]
                    [Validation(Required=false)]
                    public double? OutputAmountDecimal { get; set; }

                    /// <summary>
                    /// <para>The request ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>req-123456</para>
                    /// </summary>
                    [NameInMap("requestId")]
                    [Validation(Required=false)]
                    public string RequestId { get; set; }

                    /// <summary>
                    /// <para>The ID of the executed service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>svc-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("serviceId")]
                    [Validation(Required=false)]
                    public string ServiceId { get; set; }

                    /// <summary>
                    /// <para>The consumption or request time in YYYY-MM-DD format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-06-05</para>
                    /// </summary>
                    [NameInMap("startTime")]
                    [Validation(Required=false)]
                    public string StartTime { get; set; }

                    /// <summary>
                    /// <para>The total consumption.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>210</para>
                    /// </summary>
                    [NameInMap("usedAmount")]
                    [Validation(Required=false)]
                    public long? UsedAmount { get; set; }

                    /// <summary>
                    /// <para>The exact total consumption. Decimals are supported in credit scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>210.5</para>
                    /// </summary>
                    [NameInMap("usedAmountDecimal")]
                    [Validation(Required=false)]
                    public double? UsedAmountDecimal { get; set; }

                }

                /// <summary>
                /// <para>The current page number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("pageNumber")]
                [Validation(Required=false)]
                public int? PageNumber { get; set; }

                /// <summary>
                /// <para>The current page size.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("pageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <para>The total number of entries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("totalSize")]
                [Validation(Required=false)]
                public int? TotalSize { get; set; }

            }

            /// <summary>
            /// <para>The total consumption of input tokens.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("inputAmount")]
            [Validation(Required=false)]
            public long? InputAmount { get; set; }

            /// <summary>
            /// <para>The exact total consumption of input tokens. Decimals are supported in credit scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300.5</para>
            /// </summary>
            [NameInMap("inputAmountDecimal")]
            [Validation(Required=false)]
            public double? InputAmountDecimal { get; set; }

            /// <summary>
            /// <para>The total consumption of output tokens.</para>
            /// 
            /// <b>Example:</b>
            /// <para>180</para>
            /// </summary>
            [NameInMap("outputAmount")]
            [Validation(Required=false)]
            public long? OutputAmount { get; set; }

            /// <summary>
            /// <para>The exact total consumption of output tokens. Decimals are supported in credit scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>180.5</para>
            /// </summary>
            [NameInMap("outputAmountDecimal")]
            [Validation(Required=false)]
            public double? OutputAmountDecimal { get; set; }

            /// <summary>
            /// <para>Indicates whether the limit is exceeded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("overLimit")]
            [Validation(Required=false)]
            public bool? OverLimit { get; set; }

            /// <summary>
            /// <para>The current bound period credit usage and one-time top-up conditions. This field is not returned for token rules.</para>
            /// </summary>
            [NameInMap("periodCredit")]
            [Validation(Required=false)]
            public GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCredit PeriodCredit { get; set; }
            public class GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCredit : TeaModel {
                /// <summary>
                /// <para>The sum of the remaining base quota and the remaining top-up package quota for this rule, in credits. This field is not returned when it cannot be confirmed. A missing value does not indicate 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11.6</para>
                /// </summary>
                [NameInMap("available")]
                [Validation(Required=false)]
                public string Available { get; set; }

                /// <summary>
                /// <para>The base quota and its usage for the current period, excluding the usage covered by the top-up package.</para>
                /// </summary>
                [NameInMap("base")]
                [Validation(Required=false)]
                public GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCreditBase Base { get; set; }
                public class GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCreditBase : TeaModel {
                    /// <summary>
                    /// <para>The amount by which the base usage exceeds the base quota, in credits. The value is 0 if there is no overage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("overage")]
                    [Validation(Required=false)]
                    public string Overage { get; set; }

                    /// <summary>
                    /// <para>The base quota configured for the period rule, in credits, excluding the top-up package quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("quota")]
                    [Validation(Required=false)]
                    public string Quota { get; set; }

                    /// <summary>
                    /// <para>The remaining amount of the base quota, in credits. The value is 0 if the quota is exhausted or exceeded.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("remaining")]
                    [Validation(Required=false)]
                    public string Remaining { get; set; }

                    /// <summary>
                    /// <para>The actual credit usage covered by the base quota in the current period, including the overage of the base quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("used")]
                    [Validation(Required=false)]
                    public string Used { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether the current gateway and binding are eligible for a top-up.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("canRecharge")]
                [Validation(Required=false)]
                public bool? CanRecharge { get; set; }

                /// <summary>
                /// <para>The configuration and usage of the top-up package for the current period. This field is not returned when there is no active package.</para>
                /// </summary>
                [NameInMap("packageBalance")]
                [Validation(Required=false)]
                public GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCreditPackageBalance PackageBalance { get; set; }
                public class GetGatewayQuotaRuleSubjectUsageResponseBodyDataPeriodCreditPackageBalance : TeaModel {
                    /// <summary>
                    /// <para>The cumulative configured quota of the top-up package that has been accepted, which may include top-ups that have not yet been confirmed and delivered.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>70</para>
                    /// </summary>
                    [NameInMap("configuredQuota")]
                    [Validation(Required=false)]
                    public string ConfiguredQuota { get; set; }

                    /// <summary>
                    /// <para>The amount by which the top-up package usage exceeds the confirmed quota, in credits. The value is 0 if there is no overage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("overage")]
                    [Validation(Required=false)]
                    public string Overage { get; set; }

                    /// <summary>
                    /// <para>The confirmed and delivered quota of the top-up package, in credits. When a renewal top-up is pending confirmation, the previously confirmed quota is still displayed. This field may not be returned if the initial top-up or reset has not been confirmed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("quota")]
                    [Validation(Required=false)]
                    public string Quota { get; set; }

                    /// <summary>
                    /// <para>The remaining quota of the top-up package, in credits. The value is 0 if the quota is exhausted or exceeded.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>11.6</para>
                    /// </summary>
                    [NameInMap("remaining")]
                    [Validation(Required=false)]
                    public string Remaining { get; set; }

                    /// <summary>
                    /// <para>The start time of the top-up package. It is a UNIX timestamp in seconds. It is recorded during the initial top-up, remains unchanged during renewal top-ups, and is updated to the reset time when the period is reset and switched.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1797314400</para>
                    /// </summary>
                    [NameInMap("startTime")]
                    [Validation(Required=false)]
                    public long? StartTime { get; set; }

                    /// <summary>
                    /// <para>The delivery status of the top-up package configuration. Pending indicates to be delivered, Unknown indicates the result is to be verified, and Effective indicates confirmed and delivered.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Pending</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The actual credit usage covered by the top-up package in the current period, including the amount that exceeds the top-up package quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>38.4</para>
                    /// </summary>
                    [NameInMap("used")]
                    [Validation(Required=false)]
                    public string Used { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether the current top-up package has an accepted but unconfirmed top-up operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("pendingRecharge")]
                [Validation(Required=false)]
                public bool? PendingRecharge { get; set; }

                /// <summary>
                /// <para>The period type. Valid values: day, week, and month.</para>
                /// 
                /// <b>Example:</b>
                /// <para>day</para>
                /// </summary>
                [NameInMap("periodType")]
                [Validation(Required=false)]
                public string PeriodType { get; set; }

                /// <summary>
                /// <para>The verification value that identifies the current binding and metering period. Pass this value as is in the top-up request to lock the top-up target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>opaque-window-context</para>
                /// </summary>
                [NameInMap("rechargeContext")]
                [Validation(Required=false)]
                public string RechargeContext { get; set; }

                /// <summary>
                /// <para>The time zone used by the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>UTC+8</para>
                /// </summary>
                [NameInMap("timezone")]
                [Validation(Required=false)]
                public string Timezone { get; set; }

                /// <summary>
                /// <para>The total amount of credits actually consumed in the current period, including the usage covered by the base quota and the top-up package, as well as the overage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>88.4</para>
                /// </summary>
                [NameInMap("totalUsed")]
                [Validation(Required=false)]
                public string TotalUsed { get; set; }

                /// <summary>
                /// <para>The usage status. If the usage data is abnormal, such as a format error, Invalid is returned. In this case, available is not returned, and canRecharge is false. This field is not returned when the usage is normal.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Invalid</para>
                /// </summary>
                [NameInMap("usageStatus")]
                [Validation(Required=false)]
                public string UsageStatus { get; set; }

                /// <summary>
                /// <para>The window alignment method. Valid values: calendar (natural period), epoch (custom period).</para>
                /// 
                /// <b>Example:</b>
                /// <para>calendar</para>
                /// </summary>
                [NameInMap("windowAlignment")]
                [Validation(Required=false)]
                public string WindowAlignment { get; set; }

                /// <summary>
                /// <para>The end time of the metering period. It is a UNIX timestamp in seconds. The top-up package expires at this time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1797350400</para>
                /// </summary>
                [NameInMap("windowEnd")]
                [Validation(Required=false)]
                public long? WindowEnd { get; set; }

                /// <summary>
                /// <para>The start time of the metering period. It is a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1797264000</para>
                /// </summary>
                [NameInMap("windowStart")]
                [Validation(Required=false)]
                public long? WindowStart { get; set; }

            }

            /// <summary>
            /// <para>The quota dimension. Valid values: token, credit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>token</para>
            /// </summary>
            [NameInMap("quotaDimension")]
            [Validation(Required=false)]
            public string QuotaDimension { get; set; }

            /// <summary>
            /// <para>The subject type. Valid values: consumer, consumer_group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>consumer_group</para>
            /// </summary>
            [NameInMap("subjectType")]
            [Validation(Required=false)]
            public string SubjectType { get; set; }

            /// <summary>
            /// <para>The total quota of the subject.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("totalQuota")]
            [Validation(Required=false)]
            public long? TotalQuota { get; set; }

            /// <summary>
            /// <para>The total used quota of the subject.</para>
            /// 
            /// <b>Example:</b>
            /// <para>500</para>
            /// </summary>
            [NameInMap("usedAmount")]
            [Validation(Required=false)]
            public long? UsedAmount { get; set; }

            /// <summary>
            /// <para>The exact total used quota of the subject. Decimals are supported in credit scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>500.5</para>
            /// </summary>
            [NameInMap("usedAmountDecimal")]
            [Validation(Required=false)]
            public double? UsedAmountDecimal { get; set; }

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
        /// <para>1234567890</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
