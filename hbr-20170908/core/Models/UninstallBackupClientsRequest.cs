// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class UninstallBackupClientsRequest : TeaModel {
        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The list of backup client IDs. The total number of client IDs and ECS instance IDs cannot exceed 20. Otherwise, an error is reported. The actual data type of this parameter is a list of strings. Pass the value in JSON array format, such as [&quot;c-xxx1&quot;,&quot;c-xxx2&quot;]. If you pass the value in object format, a BadRequest error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;c-*********************&quot;]</para>
        /// </summary>
        [NameInMap("ClientIds")]
        [Validation(Required=false)]
        [Obsolete]
        public Dictionary<string, object> ClientIds { get; set; }

        /// <summary>
        /// <para>The name of the RAM role created in the source account for cross-account backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BackupRole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The cross-account backup type. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>SELF_ACCOUNT: current account backup</description></item>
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
        /// <para>The ID of the source account used for cross-account backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>129349237xxxxx</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The list of ECS instance IDs. The total number of ECS instance IDs and backup client IDs cannot exceed 20. Otherwise, an error is reported. The actual data type of this parameter is a list of strings. Pass the value in JSON array format, such as [&quot;i-xxx1&quot;,&quot;i-xxx2&quot;]. If you pass the value in object format, a BadRequest error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-0xi5wj5*****v3j3bh2gj5&quot;]</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        [Obsolete]
        public Dictionary<string, object> InstanceIds { get; set; }

    }

}
