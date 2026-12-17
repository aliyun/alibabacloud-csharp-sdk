// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class BatchEventRebootInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The list of events.</para>
        /// </summary>
        [NameInMap("EventInfos")]
        [Validation(Required=false)]
        public List<BatchEventRebootInstanceRequestEventInfos> EventInfos { get; set; }
        public class BatchEventRebootInstanceRequestEventInfos : TeaModel {
            /// <summary>
            /// <para>The ID of the system event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e-4452cec5a8f8eb9b2879a054207687d6</para>
            /// </summary>
            [NameInMap("EventId")]
            [Validation(Required=false)]
            public string EventId { get; set; }

            /// <summary>
            /// <para>The type of the O&amp;M task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>immediate: Executes the task immediately.</para>
            /// </description></item>
            /// <item><description><para>scheduled: Executes the task on a schedule.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>immediate</para>
            /// </summary>
            [NameInMap("OpsType")]
            [Validation(Required=false)]
            public string OpsType { get; set; }

            /// <summary>
            /// <para>The scheduled execution time, which is a timestamp in milliseconds. This parameter is required when OpsType is set to scheduled. This parameter is deprecated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742452232000</para>
            /// </summary>
            [NameInMap("PlanTime")]
            [Validation(Required=false)]
            public long? PlanTime { get; set; }

            /// <summary>
            /// <para>The scheduled execution time in UTC. The format is YYYY-MM-DDThh:mm:ssZ. If both this parameter and PlanTime are specified, PlanUtcTime takes precedence.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-03-20T15:42:09Z</para>
            /// </summary>
            [NameInMap("PlanUtcTime")]
            [Validation(Required=false)]
            public string PlanUtcTime { get; set; }

            /// <summary>
            /// <para>The ID of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>n-54hi3ffi63zrjt4wzx9mepeyh</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

        }

    }

}
