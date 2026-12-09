// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RocketMQ20220801.Models
{
    public class ExecuteMigrationOperationRequest : TeaModel {
        /// <summary>
        /// <para>The operation parameters.</para>
        /// </summary>
        [NameInMap("operationParam")]
        [Validation(Required=false)]
        public ExecuteMigrationOperationRequestOperationParam OperationParam { get; set; }
        public class ExecuteMigrationOperationRequestOperationParam : TeaModel {
            /// <summary>
            /// <para>The parameter information. The parameter type is a JSON string. Refer to the examples.</para>
            /// <para>Valid values for the action field:</para>
            /// <list type="bullet">
            /// <item><description>MIGRATE_FORWARD: Migrate forward.</description></item>
            /// <item><description>MIGRATE_BACKWARD: Migrate backward.</description></item>
            /// </list>
            /// <para>Valid values for the targetStage field:</para>
            /// <list type="bullet">
            /// <item><description>MIGRATE_WAIT: Read and write the source cluster.</description></item>
            /// <item><description>DOUBLE_READ: Write to the source cluster with redundant reads.</description></item>
            /// <item><description>SWITCH_WRITE: Write to the destination cluster with redundant reads.</description></item>
            /// <item><description>MIGRATE_FINISH: Read and write the destination cluster.</description></item>
            /// </list>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>For forward migration, you can only advance to the next stage sequentially.</description></item>
            /// <item><description>For rollback, you can roll back to any previous stage.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Migrate forward: {&quot;action&quot;:&quot;MIGRATE_FORWARD&quot;,&quot;targetStage&quot;:&quot;MIGRATE_FINISH&quot;}</para>
            /// <para>Migrate backward: {&quot;action&quot;:&quot;MIGRATE_BACKWARD&quot;,&quot;targetStage&quot;:&quot;MIGRATE_WAIT&quot;}</para>
            /// </summary>
            [NameInMap("paramData")]
            [Validation(Required=false)]
            public object ParamData { get; set; }

        }

        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rmq-cn-x0r37kel***</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

    }

}
