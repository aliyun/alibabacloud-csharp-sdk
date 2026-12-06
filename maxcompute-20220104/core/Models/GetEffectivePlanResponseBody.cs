// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetEffectivePlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the currently active quota plan.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetEffectivePlanResponseBodyData Data { get; set; }
        public class GetEffectivePlanResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the plan was created, in the yyyy-MM-dd HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-01 08:00:00</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The name of the currently active quota plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>daytime_plan</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The quota groups and their configurations in the quota plan.</para>
            /// </summary>
            [NameInMap("quota")]
            [Validation(Required=false)]
            public GetEffectivePlanResponseBodyDataQuota Quota { get; set; }
            public class GetEffectivePlanResponseBodyDataQuota : TeaModel {
                /// <summary>
                /// <para>The billing configuration of the quota.</para>
                /// </summary>
                [NameInMap("billingPolicy")]
                [Validation(Required=false)]
                public GetEffectivePlanResponseBodyDataQuotaBillingPolicy BillingPolicy { get; set; }
                public class GetEffectivePlanResponseBodyDataQuotaBillingPolicy : TeaModel {
                    /// <summary>
                    /// <para>The billable methods of the quota. A value of PAYASYOUGO indicates the pay-as-you-go billing method.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PAYASYOUGO</para>
                    /// </summary>
                    [NameInMap("billingMethod")]
                    [Validation(Required=false)]
                    public string BillingMethod { get; set; }

                    /// <summary>
                    /// <para>The ID of the associated billing instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567890</para>
                    /// </summary>
                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    /// <summary>
                    /// <para>The specification code of the MaxCompute order.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_spec</para>
                    /// </summary>
                    [NameInMap("odpsSpecCode")]
                    [Validation(Required=false)]
                    public string OdpsSpecCode { get; set; }

                    /// <summary>
                    /// <para>The ID of the associated order.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567890</para>
                    /// </summary>
                    [NameInMap("orderId")]
                    [Validation(Required=false)]
                    public string OrderId { get; set; }

                }

                /// <summary>
                /// <para>The name of the compute cluster to which the quota belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_cluster</para>
                /// </summary>
                [NameInMap("cluster")]
                [Validation(Required=false)]
                public string Cluster { get; set; }

                /// <summary>
                /// <para>The UNIX timestamp when the quota was created, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The ID of the user who created the quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456</para>
                /// </summary>
                [NameInMap("creatorId")]
                [Validation(Required=false)]
                public string CreatorId { get; set; }

                /// <summary>
                /// <para>The name of the resource group to which the quota belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_group</para>
                /// </summary>
                [NameInMap("groupName")]
                [Validation(Required=false)]
                public string GroupName { get; set; }

                /// <summary>
                /// <para>The quota identifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>quota_example_001</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The quota name in the quota configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_quota</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_quota</para>
                /// </summary>
                [NameInMap("nickName")]
                [Validation(Required=false)]
                public string NickName { get; set; }

                /// <summary>
                /// <para>The extended configuration, which depends on the quota type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("parameter")]
                [Validation(Required=false)]
                public object Parameter { get; set; }

                /// <summary>
                /// <para>The ID of the parent quota to which the quota belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>quota_example_001</para>
                /// </summary>
                [NameInMap("parentId")]
                [Validation(Required=false)]
                public string ParentId { get; set; }

                /// <summary>
                /// <para>The ID of the region where the quota resides.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The sales tag information associated with the purchased resources.</para>
                /// </summary>
                [NameInMap("saleTag")]
                [Validation(Required=false)]
                public GetEffectivePlanResponseBodyDataQuotaSaleTag SaleTag { get; set; }
                public class GetEffectivePlanResponseBodyDataQuotaSaleTag : TeaModel {
                    /// <summary>
                    /// <para>The list of IDs of the associated purchased resources.</para>
                    /// </summary>
                    [NameInMap("resourceIds")]
                    [Validation(Required=false)]
                    public List<string> ResourceIds { get; set; }

                    /// <summary>
                    /// <para>The type of the purchased resource.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_resource_type</para>
                    /// </summary>
                    [NameInMap("resourceType")]
                    [Validation(Required=false)]
                    public string ResourceType { get; set; }

                }

                /// <summary>
                /// <para>The scheduling status of the quota plan, including the current plan and the next plan.</para>
                /// </summary>
                [NameInMap("scheduleInfo")]
                [Validation(Required=false)]
                public GetEffectivePlanResponseBodyDataQuotaScheduleInfo ScheduleInfo { get; set; }
                public class GetEffectivePlanResponseBodyDataQuotaScheduleInfo : TeaModel {
                    /// <summary>
                    /// <para>The name of the quota plan that is currently in effect based on the scheduling rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>daytime_plan</para>
                    /// </summary>
                    [NameInMap("currPlan")]
                    [Validation(Required=false)]
                    public string CurrPlan { get; set; }

                    /// <summary>
                    /// <para>The effective time of the current scheduling plan, in the 24-hour HH:mm:ss format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>08:00:00</para>
                    /// </summary>
                    [NameInMap("currTime")]
                    [Validation(Required=false)]
                    public string CurrTime { get; set; }

                    /// <summary>
                    /// <para>The name of the quota plan that will take effect in the next scheduling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>night_plan</para>
                    /// </summary>
                    [NameInMap("nextPlan")]
                    [Validation(Required=false)]
                    public string NextPlan { get; set; }

                    /// <summary>
                    /// <para>The effective time of the next scheduling plan, in the 24-hour HH:mm:ss format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20:00:00</para>
                    /// </summary>
                    [NameInMap("nextTime")]
                    [Validation(Required=false)]
                    public string NextTime { get; set; }

                    /// <summary>
                    /// <para>The name of the quota plan that is manually triggered to take effect.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>manual_plan</para>
                    /// </summary>
                    [NameInMap("oncePlan")]
                    [Validation(Required=false)]
                    public string OncePlan { get; set; }

                    /// <summary>
                    /// <para>The time when the quota plan is manually triggered to take effect, in the 24-hour HH:mm:ss format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12:00:00</para>
                    /// </summary>
                    [NameInMap("onceTime")]
                    [Validation(Required=false)]
                    public string OnceTime { get; set; }

                    /// <summary>
                    /// <para>The name of the operator who manually triggers the quota plan to take effect.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_operator</para>
                    /// </summary>
                    [NameInMap("operatorName")]
                    [Validation(Required=false)]
                    public string OperatorName { get; set; }

                    /// <summary>
                    /// <para>The time zone identifier used for the scheduling time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Asia/Shanghai</para>
                    /// </summary>
                    [NameInMap("timezone")]
                    [Validation(Required=false)]
                    public string Timezone { get; set; }

                }

                /// <summary>
                /// <para>The quota status. ON indicates that the quota is enabled, and OFF indicates that the quota is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ON</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The configurations of each sub-quota in the quota group.</para>
                /// </summary>
                [NameInMap("subQuotaInfoList")]
                [Validation(Required=false)]
                public List<GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
                public class GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoList : TeaModel {
                    /// <summary>
                    /// <para>The billing configuration of the quota.</para>
                    /// </summary>
                    [NameInMap("billingPolicy")]
                    [Validation(Required=false)]
                    public GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListBillingPolicy BillingPolicy { get; set; }
                    public class GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListBillingPolicy : TeaModel {
                        /// <summary>
                        /// <para>The billable methods of the quota. A value of PAYASYOUGO indicates the pay-as-you-go billing method.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PAYASYOUGO</para>
                        /// </summary>
                        [NameInMap("billingMethod")]
                        [Validation(Required=false)]
                        public string BillingMethod { get; set; }

                        /// <summary>
                        /// <para>The ID of the associated billing instance.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1234567890</para>
                        /// </summary>
                        [NameInMap("instanceId")]
                        [Validation(Required=false)]
                        public string InstanceId { get; set; }

                        /// <summary>
                        /// <para>The specification code of the MaxCompute order.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example_spec</para>
                        /// </summary>
                        [NameInMap("odpsSpecCode")]
                        [Validation(Required=false)]
                        public string OdpsSpecCode { get; set; }

                        /// <summary>
                        /// <para>The ID of the associated order.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1234567890</para>
                        /// </summary>
                        [NameInMap("orderId")]
                        [Validation(Required=false)]
                        public string OrderId { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the compute cluster to which the quota belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_cluster</para>
                    /// </summary>
                    [NameInMap("cluster")]
                    [Validation(Required=false)]
                    public string Cluster { get; set; }

                    /// <summary>
                    /// <para>The UNIX timestamp when the quota was created, in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1793520000000</para>
                    /// </summary>
                    [NameInMap("createTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The ID of the user who created the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567890123456</para>
                    /// </summary>
                    [NameInMap("creatorId")]
                    [Validation(Required=false)]
                    public string CreatorId { get; set; }

                    /// <summary>
                    /// <para>The name of the resource group to which the quota belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_group</para>
                    /// </summary>
                    [NameInMap("groupName")]
                    [Validation(Required=false)]
                    public string GroupName { get; set; }

                    /// <summary>
                    /// <para>The quota identifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>quota_example_001</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The quota name in the quota configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_quota</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The display name of the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_quota</para>
                    /// </summary>
                    [NameInMap("nickName")]
                    [Validation(Required=false)]
                    public string NickName { get; set; }

                    /// <summary>
                    /// <para>The extended configuration, which depends on the quota type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("parameter")]
                    [Validation(Required=false)]
                    public object Parameter { get; set; }

                    /// <summary>
                    /// <para>The ID of the parent quota to which the quota belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>quota_example_001</para>
                    /// </summary>
                    [NameInMap("parentId")]
                    [Validation(Required=false)]
                    public string ParentId { get; set; }

                    /// <summary>
                    /// <para>The ID of the region where the quota resides.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou</para>
                    /// </summary>
                    [NameInMap("regionId")]
                    [Validation(Required=false)]
                    public string RegionId { get; set; }

                    /// <summary>
                    /// <para>The sales tag information associated with the purchased resources.</para>
                    /// </summary>
                    [NameInMap("saleTag")]
                    [Validation(Required=false)]
                    public GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListSaleTag SaleTag { get; set; }
                    public class GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListSaleTag : TeaModel {
                        /// <summary>
                        /// <para>The list of IDs of the associated purchased resources.</para>
                        /// </summary>
                        [NameInMap("resourceIds")]
                        [Validation(Required=false)]
                        public List<string> ResourceIds { get; set; }

                        /// <summary>
                        /// <para>The type of the purchased resource.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example_resource_type</para>
                        /// </summary>
                        [NameInMap("resourceType")]
                        [Validation(Required=false)]
                        public string ResourceType { get; set; }

                    }

                    /// <summary>
                    /// <para>The scheduling status of the quota plan, including the current plan and the next plan.</para>
                    /// </summary>
                    [NameInMap("scheduleInfo")]
                    [Validation(Required=false)]
                    public GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListScheduleInfo ScheduleInfo { get; set; }
                    public class GetEffectivePlanResponseBodyDataQuotaSubQuotaInfoListScheduleInfo : TeaModel {
                        /// <summary>
                        /// <para>The name of the quota plan that is currently in effect based on the scheduling rule.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>daytime_plan</para>
                        /// </summary>
                        [NameInMap("currPlan")]
                        [Validation(Required=false)]
                        public string CurrPlan { get; set; }

                        /// <summary>
                        /// <para>The effective time of the current scheduling plan, in the 24-hour HH:mm:ss format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>08:00:00</para>
                        /// </summary>
                        [NameInMap("currTime")]
                        [Validation(Required=false)]
                        public string CurrTime { get; set; }

                        /// <summary>
                        /// <para>The name of the quota plan that will take effect in the next scheduling.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>night_plan</para>
                        /// </summary>
                        [NameInMap("nextPlan")]
                        [Validation(Required=false)]
                        public string NextPlan { get; set; }

                        /// <summary>
                        /// <para>The effective time of the next scheduling plan, in the 24-hour HH:mm:ss format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>20:00:00</para>
                        /// </summary>
                        [NameInMap("nextTime")]
                        [Validation(Required=false)]
                        public string NextTime { get; set; }

                        /// <summary>
                        /// <para>The name of the quota plan that is manually triggered to take effect.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>manual_plan</para>
                        /// </summary>
                        [NameInMap("oncePlan")]
                        [Validation(Required=false)]
                        public string OncePlan { get; set; }

                        /// <summary>
                        /// <para>The time when the quota plan is manually triggered to take effect, in the 24-hour HH:mm:ss format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>12:00:00</para>
                        /// </summary>
                        [NameInMap("onceTime")]
                        [Validation(Required=false)]
                        public string OnceTime { get; set; }

                        /// <summary>
                        /// <para>The name of the operator who manually triggers the quota plan to take effect.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example_operator</para>
                        /// </summary>
                        [NameInMap("operatorName")]
                        [Validation(Required=false)]
                        public string OperatorName { get; set; }

                        /// <summary>
                        /// <para>The time zone identifier used for the scheduling time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Asia/Shanghai</para>
                        /// </summary>
                        [NameInMap("timezone")]
                        [Validation(Required=false)]
                        public string Timezone { get; set; }

                    }

                    /// <summary>
                    /// <para>The quota status. ON indicates that the quota is enabled, and OFF indicates that the quota is disabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ON</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The quota preference tag of the scheduler.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_tag</para>
                    /// </summary>
                    [NameInMap("tag")]
                    [Validation(Required=false)]
                    public string Tag { get; set; }

                    /// <summary>
                    /// <para>The ID of the MaxCompute tenant to which the quota belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123456</para>
                    /// </summary>
                    [NameInMap("tenantId")]
                    [Validation(Required=false)]
                    public string TenantId { get; set; }

                    /// <summary>
                    /// <para>The compute resource system type corresponding to the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FUXI_OFFLINE</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The configuration version of the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

                /// <summary>
                /// <para>The quota preference tag of the scheduler.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_tag</para>
                /// </summary>
                [NameInMap("tag")]
                [Validation(Required=false)]
                public string Tag { get; set; }

                /// <summary>
                /// <para>The ID of the MaxCompute tenant to which the quota belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("tenantId")]
                [Validation(Required=false)]
                public string TenantId { get; set; }

                /// <summary>
                /// <para>The compute resource system type corresponding to the quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FUXI_OFFLINE</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The configuration version of the quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which can be used to locate server-side call logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EFAB5AA9-394A-5B28-81FB-A32F03C4DD13</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
