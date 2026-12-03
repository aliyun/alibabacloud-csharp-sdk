// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateComputeQuotaPlanRequest : TeaModel {
        /// <summary>
        /// <para>The name of the new plan. The name must be unique among all plans under the same level-1 quota.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>planA</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The level-1 quota configuration corresponding to the plan. The parameter field is used to specify the elastic reserved CUs for the level-1 quota.</para>
        /// </summary>
        [NameInMap("quota")]
        [Validation(Required=false)]
        public CreateComputeQuotaPlanRequestQuota Quota { get; set; }
        public class CreateComputeQuotaPlanRequestQuota : TeaModel {
            /// <summary>
            /// <para>The elastic reserved CU value for the level-1 quota.</para>
            /// </summary>
            [NameInMap("parameter")]
            [Validation(Required=false)]
            public CreateComputeQuotaPlanRequestQuotaParameter Parameter { get; set; }
            public class CreateComputeQuotaPlanRequestQuotaParameter : TeaModel {
                /// <summary>
                /// <para>The elastic reserved CU value.</para>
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
            /// <para>The complete list of CU configurations for existing level-2 quotas in this plan. The nicknames and the number of level-2 quotas must match the current list under the level-1 quota.</para>
            /// </summary>
            [NameInMap("subQuotaInfoList")]
            [Validation(Required=false)]
            public List<CreateComputeQuotaPlanRequestQuotaSubQuotaInfoList> SubQuotaInfoList { get; set; }
            public class CreateComputeQuotaPlanRequestQuotaSubQuotaInfoList : TeaModel {
                /// <summary>
                /// <para>The nickname of the existing level-2 quota. This nickname is used to match the configuration. No new level-2 quotas are created when the plan is created.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>os_ComputeQuota</para>
                /// </summary>
                [NameInMap("nickName")]
                [Validation(Required=false)]
                public string NickName { get; set; }

                /// <summary>
                /// <para>The CU configuration for the level-2 quota.</para>
                /// </summary>
                [NameInMap("parameter")]
                [Validation(Required=false)]
                public CreateComputeQuotaPlanRequestQuotaSubQuotaInfoListParameter Parameter { get; set; }
                public class CreateComputeQuotaPlanRequestQuotaSubQuotaInfoListParameter : TeaModel {
                    /// <summary>
                    /// <para>The elastic reserved CU value.</para>
                    /// <remarks>
                    /// <list type="bullet">
                    /// <item><description>The sum of elasticReservedCU for all level-2 quotas cannot exceed the elasticReservedCU of the level-1 quota.</description></item>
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
                    /// <item><description>The maxCU of a level-2 quota cannot exceed the maxCU of the level-1 quota.</description></item>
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
                    /// <para>The guaranteed reserved CUs.</para>
                    /// <remarks>
                    /// <list type="bullet">
                    /// <item><description>The minCU of a level-2 quota cannot exceed its own maxCU.</description></item>
                    /// <item><description>The sum of minCU for all level-2 quotas cannot exceed the minCU of the level-1 quota.</description></item>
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
