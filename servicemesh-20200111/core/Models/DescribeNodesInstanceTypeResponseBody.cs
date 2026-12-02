// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeNodesInstanceTypeResponseBody : TeaModel {
        /// <summary>
        /// <para>A list of node type information.</para>
        /// </summary>
        [NameInMap("InstanceTypes")]
        [Validation(Required=false)]
        public List<DescribeNodesInstanceTypeResponseBodyInstanceTypes> InstanceTypes { get; set; }
        public class DescribeNodesInstanceTypeResponseBodyInstanceTypes : TeaModel {
            /// <summary>
            /// <para>The key of the node label that supports MultiBuffer optimization. If you specify this parameter, MultiBuffer optimization is enabled only when a pod is scheduled to a node that has this label key and a label value that matches the `Value` parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>feature.node.kubernetes.io/mb-feature-enable</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>Indicates whether the MultiBuffer acceleration feature is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: The MultiBuffer acceleration feature is supported.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: The MultiBuffer acceleration feature is not supported.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("MultiBufferEnabled")]
            [Validation(Required=false)]
            public bool? MultiBufferEnabled { get; set; }

            /// <summary>
            /// <para>The instance type of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs.g7.xlarge</para>
            /// </summary>
            [NameInMap("NodeType")]
            [Validation(Required=false)]
            public string NodeType { get; set; }

            /// <summary>
            /// <para>The value of the node label that supports MultiBuffer optimization. If you specify this parameter, MultiBuffer optimization is enabled only when a pod is scheduled to a node that has the specified `Key` and a label value that matches this parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
