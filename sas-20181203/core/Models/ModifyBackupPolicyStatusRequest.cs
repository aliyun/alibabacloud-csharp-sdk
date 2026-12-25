// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyBackupPolicyStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the protection policy to start or shutdown.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30490</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The version of the policy to enable or disable. Set the value to <b>2.0.0</b>, which indicates that the version of the policy to enable or disable is 2.0.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0.0</para>
        /// </summary>
        [NameInMap("PolicyVersion")]
        [Validation(Required=false)]
        [Obsolete]
        public string PolicyVersion { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable or disable the protection policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: enables the protection policy. After the policy is enabled, the anti-ransomware feature protects your server data by backing up data on specified servers based on the protection policy.</description></item>
        /// <item><description><b>disabled</b>: disables the protection policy. After the policy is disabled, running backup nodes are stopped.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Backup nodes consume network bandwidth when you execute them. We recommend that you enable the policy and execute data backup nodes during off-peak hours.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
