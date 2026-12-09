// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class UpgradeBackupClientsRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the backup clients. The sum of the number of backup client IDs and ECS instance IDs cannot exceed 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-0xi5wj******3j3bh2gj5&quot;]</para>
        /// </summary>
        [NameInMap("ClientIds")]
        [Validation(Required=false)]
        public Dictionary<string, object> ClientIds { get; set; }

        /// <summary>
        /// <para>The name of the role created in the RAM of the source account for cross-account backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hbrcrossrole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The cross-account backup type. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>SELF_ACCOUNT: backup within the current account</description></item>
        /// <item><description>CROSS_ACCOUNT: cross-account backup</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CROSS_ACCOUNT</para>
        /// </summary>
        [NameInMap("CrossAccountType")]
        [Validation(Required=false)]
        public string CrossAccountType { get; set; }

        /// <summary>
        /// <para>The ID of the source account used for the cross-account backup feature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1283948272xxxxx</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

        /// <summary>
        /// <para>The IDs of the ECS instances. The sum of the number of ECS instance IDs and backup client IDs cannot exceed 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;c-*********************&quot;]</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public Dictionary<string, object> InstanceIds { get; set; }

    }

}
