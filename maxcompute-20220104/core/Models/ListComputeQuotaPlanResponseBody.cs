// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListComputeQuotaPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListComputeQuotaPlanResponseBodyData Data { get; set; }
        public class ListComputeQuotaPlanResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of quota plans.</para>
            /// </summary>
            [NameInMap("planList")]
            [Validation(Required=false)]
            public List<ListComputeQuotaPlanResponseBodyDataPlanList> PlanList { get; set; }
            public class ListComputeQuotaPlanResponseBodyDataPlanList : TeaModel {
                /// <summary>
                /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1731394621890</para>
                /// </summary>
                [NameInMap("createTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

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
                /// <para>The quota properties.</para>
                /// </summary>
                [NameInMap("quota")]
                [Validation(Required=false)]
                public ListComputeQuotaPlanResponseBodyDataPlanListQuota Quota { get; set; }
                public class ListComputeQuotaPlanResponseBodyDataPlanListQuota : TeaModel {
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
                    /// <para>1730247361356</para>
                    /// </summary>
                    [NameInMap("createTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The UID of the Alibaba Cloud account that created the resource.</para>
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
                    /// <para>186</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the level-1 quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dp_cn_hangzhou_1717465943_p</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The nickname of the level-1 quota.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>os_MyQuota_p</para>
                    /// </summary>
                    [NameInMap("nickName")]
                    [Validation(Required=false)]
                    public string NickName { get; set; }

                    /// <summary>
                    /// <para>The quota configuration parameters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{
                    ///   &quot;enablePriority&quot;: false,
                    ///   &quot;minCU&quot;: 25,
                    ///   &quot;adhocCU&quot;: 0,
                    ///   &quot;elasticReservedCU&quot;: 0,
                    ///   &quot;forceReservedMin&quot;: false,
                    ///   &quot;maxCU&quot;: 50,
                    ///   &quot;schedulerType&quot;: &quot;Fifo&quot;
                    /// }</para>
                    /// </summary>
                    [NameInMap("parameter")]
                    [Validation(Required=false)]
                    public ListComputeQuotaPlanResponseBodyDataPlanListQuotaParameter Parameter { get; set; }
                    public class ListComputeQuotaPlanResponseBodyDataPlanListQuotaParameter : TeaModel {
                        /// <summary>
                        /// <para>The auto-scaling upper limit in compute units (CUs) for general-purpose CPU computing of the level-1 quota. The value must be a non-negative integer and cannot exceed the maxCU of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. When you call the UpdateComputeQuotaPlan operation, if you do not specify this parameter, the original value of the plan is retained. The auto-scaling upper limit for general-purpose CPU computing of a level-2 quota cannot exceed this value. During validation, an unconfigured upper limit is treated as 0. If you change the level-1 upper limit to 0, you must also explicitly set the upper limit to 0 in the same request for all level-2 quotas for general-purpose CPU computing that originally had a positive upper limit.</para>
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
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("elasticReservedCU")]
                        [Validation(Required=false)]
                        public long? ElasticReservedCU { get; set; }

                        /// <summary>
                        /// <para>The maximum number of CUs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("maxCU")]
                        [Validation(Required=false)]
                        public long? MaxCU { get; set; }

                        /// <summary>
                        /// <para>The minimum number of CUs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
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
                    public List<ListComputeQuotaPlanResponseBodyDataPlanListQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
                    public class ListComputeQuotaPlanResponseBodyDataPlanListQuotaSubQuotaInfoList : TeaModel {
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
                        /// <para>1730946421757</para>
                        /// </summary>
                        [NameInMap("createTime")]
                        [Validation(Required=false)]
                        public long? CreateTime { get; set; }

                        /// <summary>
                        /// <para>The UID of the Alibaba Cloud account that created the resource.</para>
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
                        /// <para>6790</para>
                        /// </summary>
                        [NameInMap("id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The name of the level-2 quota.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dp_cn_shanghai_1702627945_p</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The nickname of the level-2 quota.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>os_MyQuota</para>
                        /// </summary>
                        [NameInMap("nickName")]
                        [Validation(Required=false)]
                        public string NickName { get; set; }

                        /// <summary>
                        /// <para>The quota configuration parameters.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{
                        ///   &quot;enablePriority&quot;: false,
                        ///   &quot;minCU&quot;: 25,
                        ///   &quot;adhocCU&quot;: 0,
                        ///   &quot;elasticReservedCU&quot;: 0,
                        ///   &quot;forceReservedMin&quot;: false,
                        ///   &quot;maxCU&quot;: 50,
                        ///   &quot;schedulerType&quot;: &quot;Fifo&quot;
                        /// }</para>
                        /// </summary>
                        [NameInMap("parameter")]
                        [Validation(Required=false)]
                        public ListComputeQuotaPlanResponseBodyDataPlanListQuotaSubQuotaInfoListParameter Parameter { get; set; }
                        public class ListComputeQuotaPlanResponseBodyDataPlanListQuotaSubQuotaInfoListParameter : TeaModel {
                            /// <summary>
                            /// <para>The auto-scaling upper limit in CUs for general-purpose CPU computing of the level-2 quota. The value must be a non-negative integer and cannot exceed the auto-scaling upper limit of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. When you call the UpdateComputeQuotaPlan operation, if you do not specify this parameter, the original value of the plan is retained. During validation, an unconfigured upper limit is treated as 0. Therefore, if the level-1 upper limit is 0 or unconfigured, the upper limit for the level-2 quota for general-purpose CPU computing cannot be a positive number.</para>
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
                            /// <para>0</para>
                            /// </summary>
                            [NameInMap("elasticReservedCU")]
                            [Validation(Required=false)]
                            public long? ElasticReservedCU { get; set; }

                            /// <summary>
                            /// <para>The maximum number of CUs.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0</para>
                            /// </summary>
                            [NameInMap("maxCU")]
                            [Validation(Required=false)]
                            public long? MaxCU { get; set; }

                            /// <summary>
                            /// <para>The minimum number of CUs.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0</para>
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
                        /// <para>The tenant ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>478403690625249</para>
                        /// </summary>
                        [NameInMap("tenantId")]
                        [Validation(Required=false)]
                        public string TenantId { get; set; }

                        /// <summary>
                        /// <para>The quota type.</para>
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
                        /// <para>2056</para>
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
                    /// <para>The version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2056</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBJECT_NOT_EXIST</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This object does not exist.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned.</para>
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
        /// <para>0bc3b4ae16685836687916212e7850</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
