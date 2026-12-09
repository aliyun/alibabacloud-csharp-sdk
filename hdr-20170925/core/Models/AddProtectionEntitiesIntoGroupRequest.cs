// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class AddProtectionEntitiesIntoGroupRequest : TeaModel {
        /// <summary>
        /// <para>The agent port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9080</para>
        /// </summary>
        [NameInMap("AgentPort")]
        [Validation(Required=false)]
        public int? AgentPort { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable deletion protection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("DeletionProtection")]
        [Validation(Required=false)]
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-0000000000001</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The ECS instance IDs. Separate multiple IDs with commas. You can specify up to 10 IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-0000000000001</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The ID of the storage set. Specify the storage set to be used by drill cloud disks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss-0000000000001</para>
        /// </summary>
        [NameInMap("StorageSetId")]
        [Validation(Required=false)]
        public string StorageSetId { get; set; }

        /// <summary>
        /// <para>The partition number of the storage set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("StorageSetPartitionNumber")]
        [Validation(Required=false)]
        public int? StorageSetPartitionNumber { get; set; }

    }

}
