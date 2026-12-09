// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class CheckRoleRequest : TeaModel {
        /// <summary>
        /// <para>The role type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>EcsRole: ECS resource access permissions.</description></item>
        /// <item><description>CsgRole: Cloud Storage Gateway backup permissions.</description></item>
        /// <item><description>NasRole: NAS backup permissions.</description></item>
        /// <item><description>OssRole: OSS backup permissions.</description></item>
        /// <item><description>UdmRole: ECS instance backup permissions.</description></item>
        /// <item><description>VMwareLocalRole: on-premises VMware virtual machine backup permissions.</description></item>
        /// <item><description>VMwareCloudRole: cloud VMware virtual machine backup permissions.</description></item>
        /// <item><description>EcsBackupRole: ECS backup permissions.</description></item>
        /// <item><description>OtsRole: OTS backup permissions.</description></item>
        /// <item><description>CrossAccountRole: cross-account backup permissions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OssRole</para>
        /// </summary>
        [NameInMap("CheckRoleType")]
        [Validation(Required=false)]
        public string CheckRoleType { get; set; }

        /// <summary>
        /// <para>The name of the role created in the RAM of the source account for cross-account backups managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BackupRole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The ID of the source account for cross-account backups managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>158975xxxxx4625</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

    }

}
