// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class UpdateNodeAttributeShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to ignore the nodes that fail to be modified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: ignores the failed nodes. The task is considered successful as long as at least one node is modified.</description></item>
        /// <item><description>false: does not ignore the failed nodes. The task fails if any node fails to be modified.
        /// Default value: false. Failed nodes remain in the operating state and require manual intervention.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IgnoreFailedNodeTasks")]
        [Validation(Required=false)]
        public bool? IgnoreFailedNodeTasks { get; set; }

        /// <summary>
        /// <para>The name of the key pair. A non-empty string replaces the key pair bound to the nodes. An empty string (&quot;&quot;) unbinds the key pair from the nodes. If you do not specify this parameter, the current key pair bound to the nodes is not modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-keypair</para>
        /// </summary>
        [NameInMap("KeyPairName")]
        [Validation(Required=false)]
        public string KeyPairName { get; set; }

        /// <summary>
        /// <para>The logon password of the nodes. A non-empty string specifies a new password for the nodes. An empty string (&quot;&quot;) clears the password of the nodes. If you do not specify this parameter, the current password of the nodes is not modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Demo****123!</para>
        /// </summary>
        [NameInMap("LoginPassword")]
        [Validation(Required=false)]
        public string LoginPassword { get; set; }

        /// <summary>
        /// <para>The network configurations of the nodes. If you do not specify this parameter, the current network configurations of the nodes are not modified.</para>
        /// </summary>
        [NameInMap("NetworkOptions")]
        [Validation(Required=false)]
        public string NetworkOptionsShrink { get; set; }

        /// <summary>
        /// <para>The list of node IDs. The nodes must be Lingjun nodes in the running state. You can call the ListClusterNodes operation to query the nodes. You can specify a maximum of 500 nodes at a time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;e01-cn-067da4ca9c2&quot;]</para>
        /// </summary>
        [NameInMap("NodeIds")]
        [Validation(Required=false)]
        public string NodeIdsShrink { get; set; }

    }

}
