// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class UpdateNodeAttributeRequest : TeaModel {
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
        public UpdateNodeAttributeRequestNetworkOptions NetworkOptions { get; set; }
        public class UpdateNodeAttributeRequestNetworkOptions : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable jumbo frames for the nodes. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>false: disables jumbo frames.</description></item>
            /// <item><description>true: enables jumbo frames.
            /// If the instance type supports jumbo frames, you can choose whether to enable them. If jumbo frames are enabled, the maximum transmission unit (MTU) of all elastic network interfaces (ENIs) on the node, including the primary ENI and secondary ENIs, is set to 8500. If jumbo frames are disabled, the MTU of all ENIs on the node is set to 1500.
            /// If the instance type does not support jumbo frames, the request is rejected and a 400 InvalidParameter error is returned regardless of whether you set this parameter to true or false.
            /// You can call the ListMachineNetworkInfo operation to check whether the instance type supports jumbo frames.</description></item>
            /// </list>
            /// <para>Note: After you modify the jumbo frame configurations, the MTU of newly attached ENIs on the node takes effect based on the latest configurations. For nodes on which eRDMA is disabled, the modifications take effect immediately. For nodes on which eRDMA is enabled, you must run the following dhclient command to update the MTU of the primary ENI, or restart the system for the modifications to take effect:
            /// sudo dhclient -r eth0 &amp;&amp; sudo dhclient eth0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableJumboFrame")]
            [Validation(Required=false)]
            public bool? EnableJumboFrame { get; set; }

        }

        /// <summary>
        /// <para>The list of node IDs. The nodes must be Lingjun nodes in the running state. You can call the ListClusterNodes operation to query the nodes. You can specify a maximum of 500 nodes at a time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;e01-cn-067da4ca9c2&quot;]</para>
        /// </summary>
        [NameInMap("NodeIds")]
        [Validation(Required=false)]
        public List<string> NodeIds { get; set; }

    }

}
