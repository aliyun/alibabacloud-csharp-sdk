// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class NodeSelector : TeaModel {
        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and replaced by the NodeGroupIds parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ng-869471354ecd****</para>
        /// </summary>
        [NameInMap("NodeGroupId")]
        [Validation(Required=false)]
        [Obsolete]
        public string NodeGroupId { get; set; }

        /// <summary>
        /// <para>The array of node group IDs.</para>
        /// </summary>
        [NameInMap("NodeGroupIds")]
        [Validation(Required=false)]
        public List<string> NodeGroupIds { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and replaced by NodeGroupNames.</para>
        /// 
        /// <b>Example:</b>
        /// <para>master-1</para>
        /// </summary>
        [NameInMap("NodeGroupName")]
        [Validation(Required=false)]
        [Obsolete]
        public string NodeGroupName { get; set; }

        /// <summary>
        /// <para>The array of node group names.</para>
        /// </summary>
        [NameInMap("NodeGroupNames")]
        [Validation(Required=false)]
        public List<string> NodeGroupNames { get; set; }

        /// <summary>
        /// <para>The node group types. This parameter takes effect when NodeSelectType is set to NODE_GROUP and the NodeGroupId parameter is empty. Valid values of N: 0 to 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;CORE&quot;,&quot;TASK&quot;]</para>
        /// </summary>
        [NameInMap("NodeGroupTypes")]
        [Validation(Required=false)]
        public List<string> NodeGroupTypes { get; set; }

        /// <summary>
        /// <para>The list of node names. This parameter takes effect when NodeSelectType is set to NODE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;core1-1&quot;]</para>
        /// </summary>
        [NameInMap("NodeNames")]
        [Validation(Required=false)]
        public List<string> NodeNames { get; set; }

        /// <summary>
        /// <para>The node selection type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CLUSTER: cluster</description></item>
        /// <item><description>NODE_GROUP: node group</description></item>
        /// <item><description>NODE: node</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CLUSTER</para>
        /// </summary>
        [NameInMap("NodeSelectType")]
        [Validation(Required=false)]
        public string NodeSelectType { get; set; }

    }

}
