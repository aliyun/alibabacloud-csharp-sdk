// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class ApproveOperationRequest : TeaModel {
        /// <summary>
        /// <para>The node ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e01-cn-zvp2tgykr08</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

        /// <summary>
        /// <para>The O&amp;M type. Different O&amp;M operations are performed based on the O&amp;M type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>RepairMachine: Performs node self-healing through offline maintenance.<list type="bullet">
        /// <item><description>Called when the CMS event category is a node hardware fault.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>RebootMachine: Performs node self-healing through restart and repair.<list type="bullet">
        /// <item><description>Called when the CMS event category is a fault that requires a node restart.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>UpgradeMachine: Performs node O&amp;M through shutdown maintenance.<list type="bullet">
        /// <item><description>Called when the CMS event category is node system O&amp;M.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RepairMachine</para>
        /// </summary>
        [NameInMap("OperationType")]
        [Validation(Required=false)]
        public string OperationType { get; set; }

    }

}
