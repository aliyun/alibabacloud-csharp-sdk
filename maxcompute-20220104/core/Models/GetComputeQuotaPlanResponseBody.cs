// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetComputeQuotaPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetComputeQuotaPlanResponseBodyData Data { get; set; }
        public class GetComputeQuotaPlanResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1730946421757</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>Specifies whether the quota plan is currently in effect.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>An effective quota plan cannot be deleted, meaning isEffective is true.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true/false</para>
            /// </summary>
            [NameInMap("isEffective")]
            [Validation(Required=false)]
            public bool? IsEffective { get; set; }

            /// <summary>
            /// <para>The name of the quota plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>planA</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The quota attributes.</para>
            /// </summary>
            [NameInMap("quota")]
            [Validation(Required=false)]
            public GetComputeQuotaPlanResponseBodyDataQuota Quota { get; set; }
            public class GetComputeQuotaPlanResponseBodyDataQuota : TeaModel {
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
                /// <para>1719886322347</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The UID of the Alibaba Cloud account that created the quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>672863518</para>
                /// </summary>
                [NameInMap("creatorId")]
                [Validation(Required=false)]
                public string CreatorId { get; set; }

                /// <summary>
                /// <para>The ID of the level-1 quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2413</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the level-1 quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>quota_a</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The nickname of the level-1 quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>quota_nickname</para>
                /// </summary>
                [NameInMap("nickName")]
                [Validation(Required=false)]
                public string NickName { get; set; }

                /// <summary>
                /// <para>The compute unit (CU) parameters of the level-1 quota.</para>
                /// </summary>
                [NameInMap("parameter")]
                [Validation(Required=false)]
                public GetComputeQuotaPlanResponseBodyDataQuotaParameter Parameter { get; set; }
                public class GetComputeQuotaPlanResponseBodyDataQuotaParameter : TeaModel {
                    /// <summary>
                    /// <para>The auto-scaling upper limit for general-purpose CPU compute level-1 quotas, in CUs. The value must be a non-negative integer and cannot exceed the maxCU of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. When you call UpdateComputeQuotaPlan, if you do not specify this parameter, the original value of the plan is retained. The auto-scaling upper limit of a general-purpose CPU compute level-2 quota cannot exceed this value. During validation, an unconfigured upper limit is treated as 0. If you change the level-1 upper limit to 0, you must also explicitly set the upper limit to 0 in the same request for all general-purpose CPU compute level-2 quotas that originally had a positive upper limit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("autoScaleCPULimit")]
                    [Validation(Required=false)]
                    public long? AutoScaleCPULimit { get; set; }

                    /// <summary>
                    /// <para>The number of elastic reserved CUs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("elasticReservedCU")]
                    [Validation(Required=false)]
                    public long? ElasticReservedCU { get; set; }

                    /// <summary>
                    /// <para>The upper limit of reserved CUs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("maxCU")]
                    [Validation(Required=false)]
                    public long? MaxCU { get; set; }

                    /// <summary>
                    /// <para>The minimum number of reserved CUs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("minCU")]
                    [Validation(Required=false)]
                    public long? MinCU { get; set; }

                }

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
                /// <para>The resource status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ON</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The list of level-2 quotas.</para>
                /// </summary>
                [NameInMap("subQuotaInfoList")]
                [Validation(Required=false)]
                public List<GetComputeQuotaPlanResponseBodyDataQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
                public class GetComputeQuotaPlanResponseBodyDataQuotaSubQuotaInfoList : TeaModel {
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
                    /// <para>1718155201628</para>
                    /// </summary>
                    [NameInMap("createTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The UID of the Alibaba Cloud account that created the quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>672863518</para>
                    /// </summary>
                    [NameInMap("creatorId")]
                    [Validation(Required=false)]
                    public string CreatorId { get; set; }

                    /// <summary>
                    /// <para>The ID of the level-2 quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10940</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the level-2 quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dp_cn_shanghai_1696659792_p</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The nickname of the level-2 quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>subquotaA</para>
                    /// </summary>
                    [NameInMap("nickName")]
                    [Validation(Required=false)]
                    public string NickName { get; set; }

                    /// <summary>
                    /// <para>The CU parameters.</para>
                    /// </summary>
                    [NameInMap("parameter")]
                    [Validation(Required=false)]
                    public GetComputeQuotaPlanResponseBodyDataQuotaSubQuotaInfoListParameter Parameter { get; set; }
                    public class GetComputeQuotaPlanResponseBodyDataQuotaSubQuotaInfoListParameter : TeaModel {
                        /// <summary>
                        /// <para>The auto-scaling upper limit for general-purpose CPU compute level-2 quotas, in CUs. The value must be a non-negative integer and cannot exceed the auto-scaling upper limit of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. When you call UpdateComputeQuotaPlan, if you do not specify this parameter, the original value of the plan is retained. During validation, an unconfigured upper limit is treated as 0. Therefore, if the level-1 upper limit is 0 or unconfigured, the upper limit of a general-purpose CPU compute level-2 quota cannot be a positive number.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5</para>
                        /// </summary>
                        [NameInMap("autoScaleCPULimit")]
                        [Validation(Required=false)]
                        public long? AutoScaleCPULimit { get; set; }

                        /// <summary>
                        /// <para>The number of elastic reserved CUs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>50</para>
                        /// </summary>
                        [NameInMap("elasticReservedCU")]
                        [Validation(Required=false)]
                        public long? ElasticReservedCU { get; set; }

                        /// <summary>
                        /// <para>Specifies whether priority is enabled.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true/false</para>
                        /// </summary>
                        [NameInMap("enablePriority")]
                        [Validation(Required=false)]
                        public bool? EnablePriority { get; set; }

                        /// <summary>
                        /// <para>Specifies whether the quota is exclusive.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true/false</para>
                        /// </summary>
                        [NameInMap("forceReservedMin")]
                        [Validation(Required=false)]
                        public bool? ForceReservedMin { get; set; }

                        /// <summary>
                        /// <para>The upper limit of reserved CUs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>50</para>
                        /// </summary>
                        [NameInMap("maxCU")]
                        [Validation(Required=false)]
                        public long? MaxCU { get; set; }

                        /// <summary>
                        /// <para>The minimum number of reserved CUs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>50</para>
                        /// </summary>
                        [NameInMap("minCU")]
                        [Validation(Required=false)]
                        public long? MinCU { get; set; }

                        /// <summary>
                        /// <para>The scheduling policy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Fifo/Fair</para>
                        /// </summary>
                        [NameInMap("schedulerType")]
                        [Validation(Required=false)]
                        public string SchedulerType { get; set; }

                        /// <summary>
                        /// <para>The CU upper limit for a single job.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>50</para>
                        /// </summary>
                        [NameInMap("singleJobCULimit")]
                        [Validation(Required=false)]
                        public long? SingleJobCULimit { get; set; }

                    }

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
                    /// <para>The resource status.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ON</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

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
                    /// <para>The resourceSystemType field of the corresponding control cluster.</para>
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
                    /// <para>1386</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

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
                /// <para>The resourceSystemType field of the corresponding control cluster.</para>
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
                /// <para>1964</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QUOTA_PLAN_NOT_FOUND</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>plan &quot;***&quot; does not exist</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// <list type="bullet">
        /// <item><description>1xx: Informational - The request has been received and is being processed.</description></item>
        /// <item><description>2xx: Success - The request action has been successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: Redirection - The request has been redirected, and further action is required to complete the request.</description></item>
        /// <item><description>4xx: Client error - The request contains invalid parameters, bad syntax, or specific request conditions cannot be met.</description></item>
        /// <item><description>5xx: Server error - The server failed to fulfill the request due to other reasons.</description></item>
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
        /// <para>EA1320AB-7766-5EC7-B0F6-8B20E2298567</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
