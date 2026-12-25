// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteLoginBaseConfigRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the detailed content of the configuration to delete. Different configuration types correspond to different configuration information. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>login_common_ip</b>: common logon IP address.<br>Example: {&quot;ip&quot;:&quot;10.23.23.23&quot;}</description></item>
        /// <item><description><b>login_common_time</b>: common logon time.<br>Example: {&quot;startTime&quot;:&quot;06:00:00&quot;,&quot;endTime&quot;:&quot;16:00:00&quot;}</description></item>
        /// <item><description><b>login_common_account</b>: common logon account.<br>Example: {&quot;account&quot;:&quot;test_account_001&quot;}</description></item>
        /// <item><description><b>login_common_location</b>: common logon location.<br>Example: {&quot;location&quot;:&quot;Shanghai&quot;}</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;startTime&quot;:&quot;06:00:00&quot;,&quot;endTime&quot;:&quot;16:00:00&quot;}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>To retrieve this parameter, invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies the UUID of the server for which you want to delete the configuration.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain the UUID of the server.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>4fe8e1cd-3c37-4851-b9de-124da32c****</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public string Target { get; set; }

        /// <summary>
        /// <para>Specifies the type of the common logon configuration to delete. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>login_common_ip</b>: common logon IP address</description></item>
        /// <item><description><b>login_common_time</b>: common logon time</description></item>
        /// <item><description><b>login_common_account</b>: common logon account</description></item>
        /// <item><description><b>login_common_location</b>: common logon location</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>login_common_time</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
