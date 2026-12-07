// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsGroupCreateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the consumer group that you want to create. The value must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description><para>The value must be 2 to 64 characters in length and can contain only letters, digits, hyphens (-), and underscores (_).</para>
        /// </description></item>
        /// <item><description><para>If the instance for which you want to create the group has a namespace, the group ID must be unique within the instance. It cannot be the same as an existing group ID or topic name in the instance. Group IDs can be the same across different instances. For example, a group ID in Instance A can be the same as a group ID or a topic name in Instance B.</para>
        /// </description></item>
        /// <item><description><para>If the instance for which you want to create the group does not have a namespace, the group ID must be globally unique across all instances and regions. It cannot be the same as any existing group ID or topic name.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The group ID cannot be changed after the group is created.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>To check whether an instance has a namespace, go to the <b>Basic Information</b> section on the <b>Instance Details</b> page in the ApsaraMQ for RocketMQ console.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_groupId</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The protocol to which the group ID applies. Group IDs for the TCP and HTTP protocols cannot be used interchangeably. Create a separate group ID for each protocol. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>tcp</b>: This is the default value. The created group ID applies only to message sending and receiving over the TCP protocol.</para>
        /// </description></item>
        /// <item><description><para><b>http</b>: The created group ID applies only to message sending and receiving over the HTTP protocol.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>tcp</para>
        /// </summary>
        [NameInMap("GroupType")]
        [Validation(Required=false)]
        public string GroupType { get; set; }

        /// <summary>
        /// <para>The ID of the instance to which the group belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The remarks on the group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

    }

}
