// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeLoginBaseConfigsRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the page to return. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The Settings for the number of logon configurations to return on each page during paging in a paged query. Default value: <b>5</b>, which indicates that 5 logon configurations are displayed on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the Resource Directory folder (Alibaba Cloud account).</para>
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
        /// <para>The selection mode of the assets to which the policy applies. This parameter is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>Target</b>: the UUID of the server to add or remove, or the ID of the server group to which the server belongs.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the targetType parameter is set to uuid, set this parameter to the UUID of the server. If the targetType parameter is set to groupId, set this parameter to the ID of the server group. If the targetType parameter is set to global, set this parameter to a hyphen (-).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>targetType</b>: the selection mode of the assets to which the policy applies. Valid values:<list type="bullet">
        /// <item><description><b>uuid</b>: Queries by server.</description></item>
        /// <item><description><b>groupId</b>: Queries by server group.</description></item>
        /// <item><description><b>global</b>: Queries all servers.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[ {&quot;target&quot;: &quot;inet-7c676676-06fa-442e-90fb-b802e5d6****&quot;, &quot;targetType&quot;: &quot;uuid&quot; } ]</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public string Target { get; set; }

        /// <summary>
        /// <para>The type of the logon configuration to query. Valid values:</para>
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
