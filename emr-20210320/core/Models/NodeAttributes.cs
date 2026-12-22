// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class NodeAttributes : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable encryption for the data cloud disk. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/ecs/user-guide/encrypt-a-data-disk">Encrypt encrypted data cloud disk</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/ecs/user-guide/encryption-overview">Encrypt encrypted data cloud disk</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables encryption.</description></item>
        /// <item><description>false: Disables encryption. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DataDiskEncrypted")]
        [Validation(Required=false)]
        public bool? DataDiskEncrypted { get; set; }

        /// <summary>
        /// <para>The KMS key ID for the data cloud disk.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
        /// </summary>
        [NameInMap("DataDiskKMSKeyId")]
        [Validation(Required=false)]
        public string DataDiskKMSKeyId { get; set; }

        /// <summary>
        /// <para>The ECS SSH logon key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>emr_login</para>
        /// </summary>
        [NameInMap("KeyPairName")]
        [Validation(Required=false)]
        public string KeyPairName { get; set; }

        /// <summary>
        /// <para>The root password of the master node. This parameter is returned as empty in API responses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EAQ#86****</para>
        /// </summary>
        [NameInMap("MasterRootPassword")]
        [Validation(Required=false)]
        public string MasterRootPassword { get; set; }

        /// <summary>
        /// <para>The RAM role bound for ECS resource access. Default value: AliyunECSInstanceForEMRRole.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunECSInstanceForEMRRole</para>
        /// </summary>
        [NameInMap("RamRole")]
        [Validation(Required=false)]
        public string RamRole { get; set; }

        /// <summary>
        /// <para>The security group ID. EMR supports only common security groups and does not support advanced security groups.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-hp3abbae8lb6lmb1****</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable encryption for the system cloud disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables encryption.</description></item>
        /// <item><description>false: Disables encryption. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SystemDiskEncrypted")]
        [Validation(Required=false)]
        public bool? SystemDiskEncrypted { get; set; }

        /// <summary>
        /// <para>The KMS key ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
        /// </summary>
        [NameInMap("SystemDiskKMSKeyId")]
        [Validation(Required=false)]
        public string SystemDiskKMSKeyId { get; set; }

        /// <summary>
        /// <para>The VPC ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1tgey2p0ytxmdo5****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing-h</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
