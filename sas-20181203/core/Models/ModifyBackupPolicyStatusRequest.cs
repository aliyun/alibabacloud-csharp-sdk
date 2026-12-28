// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyBackupPolicyStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the mitigation policy that you want to enable or disable.</para>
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
        /// <para>The version of the policy that you want to enable or disable. Set the value to <b>2.0.0</b>, which indicates version 2.0.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0.0</para>
        /// </summary>
        [NameInMap("PolicyVersion")]
        [Validation(Required=false)]
        [Obsolete]
        public string PolicyVersion { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable or disable the mitigation policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Enables the mitigation policy. After the policy is enabled, the anti-ransomware feature protects your server data by backing up data on specified servers based on the policy.</description></item>
        /// <item><description><b>disabled</b>: Disables the mitigation policy. After the policy is disabled, running backup tasks are stopped.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Executing backup tasks consumes network bandwidth. Enable the policy during off-peak hours to run data backup tasks.</para>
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
