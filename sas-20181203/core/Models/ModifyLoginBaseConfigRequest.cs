// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyLoginBaseConfigRequest : TeaModel {
        /// <summary>
        /// <para>The detailed configuration information of the unusual logon detection rule for servers. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>totalCount</b>: The total number of assets.</description></item>
        /// <item><description><b>uuidCount</b>: The number of assets to which the rule applies.</description></item>
        /// <item><description><b>id</b>: The ID of the unusual logon detection rule for servers.</description></item>
        /// <item><description><b>location</b>: The name of the common logon location.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when the Type parameter is set to login_common_location.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>ip</b>: The common logon IP address.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when the Type parameter is set to login_common_ip.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>endTime</b>: The end time of the common logon time period.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when the Type parameter is set to login_common_time.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>startTime</b>: The start time of the common logon time period.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when the Type parameter is set to login_common_time.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>account</b>: The common logon account.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when the Type parameter is set to login_common_account.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;totalCount&quot;:174,&quot;uuidCount&quot;:4,&quot;location&quot;:&quot;Montenegro&quot;,&quot;id&quot;:0}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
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
        /// <para>The configuration information of the servers to which the unusual logon detection rule applies. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>Target</b>: The UUID of the server to be added or removed.</description></item>
        /// <item><description><b>targetType</b>: The mode in which the asset is added. Valid values:<list type="bullet">
        /// <item><description><b>uuid</b>: Add by single server.</description></item>
        /// <item><description><b>groupId</b>: Add by server group.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>flag</b>: The specific operation on the asset. Valid values:<list type="bullet">
        /// <item><description><b>del</b>: Remove the server from the rule.</description></item>
        /// <item><description><b>add</b>: Add the server to the rule.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;target&quot;:&quot;inet-7c676676-06fa-442e-90fb-b802e5d6****&quot;,&quot;targetType&quot;:&quot;uuid&quot;,&quot;flag&quot;:&quot;add&quot;}]</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public string Target { get; set; }

        /// <summary>
        /// <para>The type of unusual logon detection for servers to be modified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>login_common_location</b>: Common logon location.</description></item>
        /// <item><description><b>login_common_ip</b>: Common logon IP address.</description></item>
        /// <item><description><b>login_common_time</b>: Common logon time.</description></item>
        /// <item><description><b>login_common_account</b>: Common logon account.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>login_common_location</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
