// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListQuotasPlansResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of plans for the specified quota.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListQuotasPlansResponseBodyData Data { get; set; }
        public class ListQuotasPlansResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The existing plans under the quota. Each item includes the plan name, creation time, and corresponding quota configuration.</para>
            /// </summary>
            [NameInMap("planList")]
            [Validation(Required=false)]
            public List<ListQuotasPlansResponseBodyDataPlanList> PlanList { get; set; }
            public class ListQuotasPlansResponseBodyDataPlanList : TeaModel {
                /// <summary>
                /// <para>The time when the plan was created. The time is in RFC 3339 format, with the time zone indicated by a trailing Z (UTC) or an offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2022-05-16T06:07:45Z</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The plan name that can be used in UpdateQuotaPlan or UpdateQuotaSchedule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>planA</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The quota details.</para>
                /// </summary>
                [NameInMap("quota")]
                [Validation(Required=false)]
                public ListQuotasPlansResponseBodyDataPlanListQuota Quota { get; set; }
                public class ListQuotasPlansResponseBodyDataPlanListQuota : TeaModel {
                    /// <summary>
                    /// <para>The billing policy.</para>
                    /// </summary>
                    [NameInMap("billingPolicy")]
                    [Validation(Required=false)]
                    public ListQuotasPlansResponseBodyDataPlanListQuotaBillingPolicy BillingPolicy { get; set; }
                    public class ListQuotasPlansResponseBodyDataPlanListQuotaBillingPolicy : TeaModel {
                        /// <summary>
                        /// <para>The billing method. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>subscription: The quota is billed on a subscription basis.</description></item>
                        /// <item><description>payasyougo: The quota is billed on a pay-as-you-go basis.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>subscription</para>
                        /// </summary>
                        [NameInMap("billingMethod")]
                        [Validation(Required=false)]
                        public string BillingMethod { get; set; }

                        /// <summary>
                        /// <para>The order specification.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>OdpsStandard</para>
                        /// </summary>
                        [NameInMap("odpsSpecCode")]
                        [Validation(Required=false)]
                        public string OdpsSpecCode { get; set; }

                        /// <summary>
                        /// <para>The order ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>45245678</para>
                        /// </summary>
                        [NameInMap("orderId")]
                        [Validation(Required=false)]
                        public string OrderId { get; set; }

                    }

                    /// <summary>
                    /// <para>The cluster ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AT-120N</para>
                    /// </summary>
                    [NameInMap("cluster")]
                    [Validation(Required=false)]
                    public string Cluster { get; set; }

                    /// <summary>
                    /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1792724550831</para>
                    /// </summary>
                    [NameInMap("createTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The ID of the resource creator, which is the Alibaba Cloud account UID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>672863518</para>
                    /// </summary>
                    [NameInMap("creatorId")]
                    [Validation(Required=false)]
                    public string CreatorId { get; set; }

                    /// <summary>
                    /// <para>quota ID</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The quota name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>quota_a</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The quota nickname.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>quota_nickname</para>
                    /// </summary>
                    [NameInMap("nickName")]
                    [Validation(Required=false)]
                    public string NickName { get; set; }

                    /// <summary>
                    /// <para>The description of the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;minCU&quot;:100,&quot;maxCU&quot;:100,&quot;adhocCU&quot;:0,&quot;schedulerType&quot;:&quot;Fifo&quot;}</para>
                    /// </summary>
                    [NameInMap("parameter")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Parameter { get; set; }

                    /// <summary>
                    /// <para>The parent resource ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>null</para>
                    /// </summary>
                    [NameInMap("parentId")]
                    [Validation(Required=false)]
                    public string ParentId { get; set; }

                    /// <summary>
                    /// <para>The region ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-beijing</para>
                    /// </summary>
                    [NameInMap("regionId")]
                    [Validation(Required=false)]
                    public string RegionId { get; set; }

                    /// <summary>
                    /// <para>The scheduling information.</para>
                    /// </summary>
                    [NameInMap("scheduleInfo")]
                    [Validation(Required=false)]
                    public ListQuotasPlansResponseBodyDataPlanListQuotaScheduleInfo ScheduleInfo { get; set; }
                    public class ListQuotasPlansResponseBodyDataPlanListQuotaScheduleInfo : TeaModel {
                        /// <summary>
                        /// <para>The quota plan that is currently in effect according to the schedule.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>planA</para>
                        /// </summary>
                        [NameInMap("currPlan")]
                        [Validation(Required=false)]
                        public string CurrPlan { get; set; }

                        /// <summary>
                        /// <para>The scheduling time of the current plan. The time is in the 24-hour format (HH:mm:ss).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>08:00:00</para>
                        /// </summary>
                        [NameInMap("currTime")]
                        [Validation(Required=false)]
                        public string CurrTime { get; set; }

                        /// <summary>
                        /// <para>The quota plan that will take effect next according to the schedule.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>planB</para>
                        /// </summary>
                        [NameInMap("nextPlan")]
                        [Validation(Required=false)]
                        public string NextPlan { get; set; }

                        /// <summary>
                        /// <para>The scheduling time of the next plan. The time is in the 24-hour format (HH:mm:ss).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>17:00:00</para>
                        /// </summary>
                        [NameInMap("nextTime")]
                        [Validation(Required=false)]
                        public string NextTime { get; set; }

                        /// <summary>
                        /// <para>The one-time plan. This field is not empty if a user triggers a plan to take effect immediately and the plan is different from the current plan.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>planC</para>
                        /// </summary>
                        [NameInMap("oncePlan")]
                        [Validation(Required=false)]
                        public string OncePlan { get; set; }

                        /// <summary>
                        /// <para>The trigger time of the immediate plan. The time is in the 24-hour format (HH:mm:ss).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>15:00:00</para>
                        /// </summary>
                        [NameInMap("onceTime")]
                        [Validation(Required=false)]
                        public string OnceTime { get; set; }

                        /// <summary>
                        /// <para>The name of the operator.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>userA</para>
                        /// </summary>
                        [NameInMap("operatorName")]
                        [Validation(Required=false)]
                        public string OperatorName { get; set; }

                    }

                    /// <summary>
                    /// <para>The resource status.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ON</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The sub-quota information.</para>
                    /// </summary>
                    [NameInMap("subQuotaInfoList")]
                    [Validation(Required=false)]
                    public List<ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
                    public class ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoList : TeaModel {
                        /// <summary>
                        /// <para>The billing policy.</para>
                        /// </summary>
                        [NameInMap("billingPolicy")]
                        [Validation(Required=false)]
                        public ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoListBillingPolicy BillingPolicy { get; set; }
                        public class ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoListBillingPolicy : TeaModel {
                            /// <summary>
                            /// <para>The billing method. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>subscription: The quota is billed on a subscription basis.</description></item>
                            /// <item><description>payasyougo: The quota is billed on a pay-as-you-go basis.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>subscription</para>
                            /// </summary>
                            [NameInMap("billingMethod")]
                            [Validation(Required=false)]
                            public string BillingMethod { get; set; }

                            /// <summary>
                            /// <para>The order specification.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>OdpsStandard</para>
                            /// </summary>
                            [NameInMap("odpsSpecCode")]
                            [Validation(Required=false)]
                            public string OdpsSpecCode { get; set; }

                            /// <summary>
                            /// <para>The order ID.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>45245678</para>
                            /// </summary>
                            [NameInMap("orderId")]
                            [Validation(Required=false)]
                            public string OrderId { get; set; }

                        }

                        /// <summary>
                        /// <para>The cluster ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>AT-120N</para>
                        /// </summary>
                        [NameInMap("cluster")]
                        [Validation(Required=false)]
                        public string Cluster { get; set; }

                        /// <summary>
                        /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1792724550831</para>
                        /// </summary>
                        [NameInMap("createTime")]
                        [Validation(Required=false)]
                        public long? CreateTime { get; set; }

                        /// <summary>
                        /// <para>The ID of the resource creator, which is the Alibaba Cloud account UID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>672863518</para>
                        /// </summary>
                        [NameInMap("creatorId")]
                        [Validation(Required=false)]
                        public string CreatorId { get; set; }

                        /// <summary>
                        /// <para>The sub-quota ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1000048</para>
                        /// </summary>
                        [NameInMap("id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The sub-quota name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>subquotaA</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The sub-quota nickname.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>subquotaA</para>
                        /// </summary>
                        [NameInMap("nickName")]
                        [Validation(Required=false)]
                        public string NickName { get; set; }

                        /// <summary>
                        /// <para>The description of the quota.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;minCU&quot;:100,&quot;maxCU&quot;:100,&quot;adhocCU&quot;:0,&quot;schedulerType&quot;:&quot;Fifo&quot;}</para>
                        /// </summary>
                        [NameInMap("parameter")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Parameter { get; set; }

                        /// <summary>
                        /// <para>The parent resource ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("parentId")]
                        [Validation(Required=false)]
                        public string ParentId { get; set; }

                        /// <summary>
                        /// <para>The region ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>cn-beijing</para>
                        /// </summary>
                        [NameInMap("regionId")]
                        [Validation(Required=false)]
                        public string RegionId { get; set; }

                        /// <summary>
                        /// <para>The scheduling information.</para>
                        /// </summary>
                        [NameInMap("scheduleInfo")]
                        [Validation(Required=false)]
                        public ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoListScheduleInfo ScheduleInfo { get; set; }
                        public class ListQuotasPlansResponseBodyDataPlanListQuotaSubQuotaInfoListScheduleInfo : TeaModel {
                            /// <summary>
                            /// <para>The quota plan that is currently in effect according to the schedule.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>planA</para>
                            /// </summary>
                            [NameInMap("currPlan")]
                            [Validation(Required=false)]
                            public string CurrPlan { get; set; }

                            /// <summary>
                            /// <para>The scheduling time of the current plan. The time is in the 24-hour format (HH:mm:ss).</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>08:00:00</para>
                            /// </summary>
                            [NameInMap("currTime")]
                            [Validation(Required=false)]
                            public string CurrTime { get; set; }

                            /// <summary>
                            /// <para>The quota plan that will take effect next according to the schedule.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>planB</para>
                            /// </summary>
                            [NameInMap("nextPlan")]
                            [Validation(Required=false)]
                            public string NextPlan { get; set; }

                            /// <summary>
                            /// <para>The scheduling time of the next plan. The time is in the 24-hour format (HH:mm:ss).</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>17:00:00</para>
                            /// </summary>
                            [NameInMap("nextTime")]
                            [Validation(Required=false)]
                            public string NextTime { get; set; }

                            /// <summary>
                            /// <para>The one-time plan. This field is not empty if a user triggers a plan to take effect immediately and the plan is different from the current plan.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>planC</para>
                            /// </summary>
                            [NameInMap("oncePlan")]
                            [Validation(Required=false)]
                            public string OncePlan { get; set; }

                            /// <summary>
                            /// <para>The trigger time of the immediate plan. The time is in the 24-hour format (HH:mm:ss).</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>15:00:00</para>
                            /// </summary>
                            [NameInMap("onceTime")]
                            [Validation(Required=false)]
                            public string OnceTime { get; set; }

                            /// <summary>
                            /// <para>The name of the operator.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>userA</para>
                            /// </summary>
                            [NameInMap("operatorName")]
                            [Validation(Required=false)]
                            public string OperatorName { get; set; }

                        }

                        /// <summary>
                        /// <para>The resource status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ON</para>
                        /// </summary>
                        [NameInMap("status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                        /// <summary>
                        /// <para>The resource tags of the quota.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>abc</para>
                        /// </summary>
                        [NameInMap("tag")]
                        [Validation(Required=false)]
                        public string Tag { get; set; }

                        /// <summary>
                        /// <para>The tenant ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>478403690625249</para>
                        /// </summary>
                        [NameInMap("tenantId")]
                        [Validation(Required=false)]
                        public string TenantId { get; set; }

                        /// <summary>
                        /// <para>The resource system type of the corresponding control cluster.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>FUXI_ONLINE</para>
                        /// </summary>
                        [NameInMap("type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                        /// <summary>
                        /// <para>The version number.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("version")]
                        [Validation(Required=false)]
                        public string Version { get; set; }

                    }

                    /// <summary>
                    /// <para>The resource tags of the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>abc</para>
                    /// </summary>
                    [NameInMap("tag")]
                    [Validation(Required=false)]
                    public string Tag { get; set; }

                    /// <summary>
                    /// <para>The tenant ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>478403690625249</para>
                    /// </summary>
                    [NameInMap("tenantId")]
                    [Validation(Required=false)]
                    public string TenantId { get; set; }

                    /// <summary>
                    /// <para>The resource system type of the corresponding control cluster.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FUXI_ONLINE</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0bd16661643917136451ebf55</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
