// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateComputeSubQuotaRequest : TeaModel {
        /// <summary>
        /// <para>The complete list of target secondary quotas. Each item must contain a unique nickName and the compute resource parameter. If you submit an empty list or omit this list, the system processes it as an empty target list.</para>
        /// </summary>
        [NameInMap("subQuotaInfoList")]
        [Validation(Required=false)]
        public List<UpdateComputeSubQuotaRequestSubQuotaInfoList> SubQuotaInfoList { get; set; }
        public class UpdateComputeSubQuotaRequestSubQuotaInfoList : TeaModel {
            /// <summary>
            /// <para>The nickname of the secondary quota. Nicknames in the same request must be unique.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_compute_batch</para>
            /// </summary>
            [NameInMap("nickName")]
            [Validation(Required=false)]
            public string NickName { get; set; }

            /// <summary>
            /// <para>The compute resource configuration of the secondary quota. The value of minCU cannot be greater than the value of maxCU for the same secondary quota, and the sum of minCU values of all secondary quotas cannot exceed the minCU value of the primary quota.</para>
            /// </summary>
            [NameInMap("parameter")]
            [Validation(Required=false)]
            public UpdateComputeSubQuotaRequestSubQuotaInfoListParameter Parameter { get; set; }
            public class UpdateComputeSubQuotaRequestSubQuotaInfoListParameter : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enablePriority")]
                [Validation(Required=false)]
                public bool? EnablePriority { get; set; }

                /// <summary>
                /// <para>Specifies whether the resources are exclusive.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("forceReservedMin")]
                [Validation(Required=false)]
                public bool? ForceReservedMin { get; set; }

                /// <summary>
                /// <para>The upper limit of reserved CUs.</para>
                /// <remarks>
                /// <list type="bullet">
                /// <item><description>The maxCU value of a secondary quota cannot exceed the maxCU value of the primary quota.</description></item>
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
                /// <item><description>The minCU value of a secondary quota cannot exceed its own maxCU value.</description></item>
                /// <item><description>The sum of minCU values of all secondary quotas cannot exceed the minCU value of the primary quota.</description></item>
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

                /// <summary>
                /// <para>The scheduling policy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Fifo</para>
                /// </summary>
                [NameInMap("schedulerType")]
                [Validation(Required=false)]
                public string SchedulerType { get; set; }

                /// <summary>
                /// <para>The CU limit for a single job.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("singleJobCULimit")]
                [Validation(Required=false)]
                public long? SingleJobCULimit { get; set; }

            }

            /// <summary>
            /// <para>The quota type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FUXI_OFFLINE</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
