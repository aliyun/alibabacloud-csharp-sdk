// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class StartVirusScanTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The member accounts are Alibaba Cloud accounts.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The assets on which to execute the virus scan. You can select servers or server groups to scan for viruses. This parameter is represented as a character string format converted from a JSON array and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>type</b>: The Asset Type on which to execute the virus scan. Valid values:<list type="bullet">
        /// <item><description><b>groupId</b>: server group.</description></item>
        /// <item><description><b>uuid</b>: server.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>name</b>: The name of the server or server group.</description></item>
        /// <item><description><b>target</b>: The asset on which to execute the virus scan. Valid values:<list type="bullet">
        /// <item><description>If <b>type</b> is set to <b>groupId</b>, set this field to the ID of the server group. You can invoke the <a href="~~DescribeAllGroups~~">DescribeAllGroups</a> operation to obtain the server group ID.</description></item>
        /// <item><description>If <b>type</b> is set to <b>uuid</b>, set this field to the UUID of the server. You can invoke the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain the server UUID.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;uuid&quot;,&quot;name&quot;:&quot;Host001&quot;,&quot;target&quot;:&quot;503201a7-14c6-4280-801b-1169ed42****&quot;}]</para>
        /// </summary>
        [NameInMap("TargetInfo")]
        [Validation(Required=false)]
        public string TargetInfo { get; set; }

    }

}
