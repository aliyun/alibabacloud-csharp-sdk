// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyVulWhitelistTargetRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the vulnerability whitelist.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeVulWhitelist~~">DescribeVulWhitelist</a> operation to obtain the ID of the vulnerability whitelist.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2533681</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The reason for adding the servers to the whitelist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1221</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud accounts).</para>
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
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>42.120.75.150</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>Specifies the scope where the whitelist takes effect. This field is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>type</b>: the target type. Valid values:<list type="bullet">
        /// <item><description><b>GroupId</b>: server group</description></item>
        /// <item><description><b>Uuid</b>: server</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>uuids</b>: the UUIDs of the servers.</description></item>
        /// <item><description><b>groupIds</b>: the IDs of the server groups.<remarks>
        /// <para>If this value is empty, the whitelist applies to all servers. If <b>type</b> is set to <b>GroupId</b>, <b>groupIds</b> cannot be empty. If <b>type</b> is set to <b>Uuid</b>, <b>uuids</b> cannot be empty.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;type&quot;: &quot;GroupId&quot;,
        ///       &quot;uuids&quot;: [],
        ///       &quot;groupIds&quot;: [
        ///             10782678
        ///       ]
        /// }</para>
        /// </summary>
        [NameInMap("TargetInfo")]
        [Validation(Required=false)]
        public string TargetInfo { get; set; }

    }

}
