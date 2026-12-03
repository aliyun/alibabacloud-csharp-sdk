// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateComputeQuotaPlanRequest : TeaModel {
        /// <summary>
        /// <para>The name of the quota plan.</para>
        /// <para>This parameter is required.</para>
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
        public UpdateComputeQuotaPlanRequestQuota Quota { get; set; }
        public class UpdateComputeQuotaPlanRequestQuota : TeaModel {
            /// <summary>
            /// <para>The properties of the level-1 quota.</para>
            /// </summary>
            [NameInMap("parameter")]
            [Validation(Required=false)]
            public UpdateComputeQuotaPlanRequestQuotaParameter Parameter { get; set; }
            public class UpdateComputeQuotaPlanRequestQuotaParameter : TeaModel {
                /// <summary>
                /// <para>The auto-scaling upper limit for general-purpose CPU computing of the level-1 quota, in CUs. The value must be a non-negative integer and cannot exceed the maxCU of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. If you do not specify this parameter when you call the UpdateComputeQuotaPlan operation, the original value of the plan is retained. The auto-scaling upper limit of a level-2 quota for general-purpose CPU computing cannot exceed this value. If the upper limit is not configured, it is treated as 0 during validation. If you change the level-1 upper limit to 0, you must also explicitly set the upper limit to 0 in the same request for all level-2 quotas for general-purpose CPU computing that originally had a positive upper limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("autoScaleCPULimit")]
                [Validation(Required=false)]
                public long? AutoScaleCPULimit { get; set; }

                /// <summary>
                /// <para>The number of elastic reserved CUs for the level-1 quota.</para>
                /// <remarks>
                /// <list type="bullet">
                /// <item><description>The ElasticReservedCU of the level-1 quota must be a multiple of 50.</description></item>
                /// <item><description>The ElasticReservedCU of the level-1 quota must be greater than or equal to 0.</description></item>
                /// <item><description>The ElasticReservedCU of the level-1 quota must be less than or equal to the MaxCU of the level-1 quota.</description></item>
                /// </list>
                /// </remarks>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("elasticReservedCU")]
                [Validation(Required=false)]
                public long? ElasticReservedCU { get; set; }

            }

            /// <summary>
            /// <para>The list of level-2 quotas.</para>
            /// </summary>
            [NameInMap("subQuotaInfoList")]
            [Validation(Required=false)]
            public List<UpdateComputeQuotaPlanRequestQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
            public class UpdateComputeQuotaPlanRequestQuotaSubQuotaInfoList : TeaModel {
                /// <summary>
                /// <para>The nickname of the level-2 quota.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>os_ComputeQuota</para>
                /// </summary>
                [NameInMap("nickName")]
                [Validation(Required=false)]
                public string NickName { get; set; }

                /// <summary>
                /// <para>The properties of the level-2 quota.</para>
                /// </summary>
                [NameInMap("parameter")]
                [Validation(Required=false)]
                public UpdateComputeQuotaPlanRequestQuotaSubQuotaInfoListParameter Parameter { get; set; }
                public class UpdateComputeQuotaPlanRequestQuotaSubQuotaInfoListParameter : TeaModel {
                    /// <summary>
                    /// <para>The auto-scaling upper limit for general-purpose CPU computing of the level-2 quota, in CUs. The value must be a non-negative integer and cannot exceed the auto-scaling upper limit of the level-1 quota. A value of 0 indicates that auto-scaling is disabled. If you do not specify this parameter when you call the UpdateComputeQuotaPlan operation, the original value of the plan is retained. If the upper limit is not configured, it is treated as 0 during validation. Therefore, if the level-1 upper limit is 0 or not configured, the upper limit of the level-2 quota for general-purpose CPU computing cannot be a positive number.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("autoScaleCPULimit")]
                    [Validation(Required=false)]
                    public long? AutoScaleCPULimit { get; set; }

                    /// <summary>
                    /// <para>The number of elastic reserved CUs.</para>
                    /// <remarks>
                    /// <list type="bullet">
                    /// <item><description>The ElasticReservedCU of the level-2 quota must be greater than or equal to 0. </description></item>
                    /// <item><description>The sum of the ElasticReservedCU of all level-2 quotas must be equal to the ElasticReservedCU of the level-1 quota.</description></item>
                    /// </list>
                    /// </remarks>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("elasticReservedCU")]
                    [Validation(Required=false)]
                    public long? ElasticReservedCU { get; set; }

                    /// <summary>
                    /// <para>The upper limit of reserved CUs.</para>
                    /// <remarks>
                    /// <list type="bullet">
                    /// <item><description>The maxCU of the level-2 quota cannot exceed the maxCU of the level-1 quota.</description></item>
                    /// </list>
                    /// </remarks>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("maxCU")]
                    [Validation(Required=false)]
                    public long? MaxCU { get; set; }

                    /// <summary>
                    /// <para>The guaranteed number of reserved CUs.</para>
                    /// <remarks>
                    /// <list type="bullet">
                    /// <item><description>The sum of the minCU of all level-2 quotas must be equal to the minCU of the level-1 quota.</description></item>
                    /// <item><description>The minCU of the level-2 quota cannot exceed its own maxCU.</description></item>
                    /// </list>
                    /// </remarks>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("minCU")]
                    [Validation(Required=false)]
                    public long? MinCU { get; set; }

                }

            }

        }

    }

}
