// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ScalingPolicy : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b933c5aac8fe****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The constraints on the minimum and maximum number of nodes in the node group.</para>
        /// </summary>
        [NameInMap("Constraints")]
        [Validation(Required=false)]
        public ManagedScalingConstraints Constraints { get; set; }

        /// <summary>
        /// <para>Specifies whether it is enabled.</para>
        /// </summary>
        [NameInMap("Disabled")]
        [Validation(Required=false)]
        public bool? Disabled { get; set; }

        /// <summary>
        /// <para>The node group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ng-869471354ecd****</para>
        /// </summary>
        [NameInMap("NodeGroupId")]
        [Validation(Required=false)]
        public string NodeGroupId { get; set; }

        /// <summary>
        /// <para>The node group name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>core-1</para>
        /// </summary>
        [NameInMap("NodeGroupName")]
        [Validation(Required=false)]
        public string NodeGroupName { get; set; }

        /// <summary>
        /// <para>The elastic scaling policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asp-asduwe23znl***</para>
        /// </summary>
        [NameInMap("ScalingPolicyId")]
        [Validation(Required=false)]
        public string ScalingPolicyId { get; set; }

        /// <summary>
        /// <para>The elastic scaling type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AUTO / MANAGED</para>
        /// </summary>
        [NameInMap("ScalingPolicyType")]
        [Validation(Required=false)]
        public string ScalingPolicyType { get; set; }

        /// <summary>
        /// <para>The elastic scaling rules.</para>
        /// </summary>
        [NameInMap("ScalingRules")]
        [Validation(Required=false)]
        public List<ScalingRule> ScalingRules { get; set; }

    }

}
