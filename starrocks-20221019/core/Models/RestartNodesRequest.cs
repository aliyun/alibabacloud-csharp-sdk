// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class RestartNodesRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b25e21e24388****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The compute group nodes to restart.</para>
        /// </summary>
        [NameInMap("RestartNodeGroups")]
        [Validation(Required=false)]
        public List<RestartNodesRequestRestartNodeGroups> RestartNodeGroups { get; set; }
        public class RestartNodesRequestRestartNodeGroups : TeaModel {
            /// <summary>
            /// <para>Specifies whether to restart the nodes in fast restart mode. Default value: false.</para>
            /// <list type="bullet">
            /// <item><description>true: Restarts compute nodes in fast restart mode. Compute nodes are restarted in multiple batches. Nodes within a batch are restarted in parallel, and batches execute sequentially.</description></item>
            /// <item><description>false: Restarts compute nodes in rolling restart mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("FastMode")]
            [Validation(Required=false)]
            public bool? FastMode { get; set; }

            /// <summary>
            /// <para>The compute group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ng-dcc7450e06a271b9</para>
            /// </summary>
            [NameInMap("NodeGroupId")]
            [Validation(Required=false)]
            public string NodeGroupId { get; set; }

            /// <summary>
            /// <para>The list of node IDs.</para>
            /// </summary>
            [NameInMap("NodeIds")]
            [Validation(Required=false)]
            public List<string> NodeIds { get; set; }

        }

    }

}
