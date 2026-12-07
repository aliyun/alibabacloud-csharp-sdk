// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsGroupConsumerUpdateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the group to configure.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_groupId</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The instance ID associated with the group ID to configure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether the consumer cluster associated with the group ID has the permission to read messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The consumer cluster associated with the specified group ID has the permission to read messages.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The consumer cluster associated with the specified group ID does not have the permission to read messages.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <b>true</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ReadEnable")]
        [Validation(Required=false)]
        public bool? ReadEnable { get; set; }

    }

}
