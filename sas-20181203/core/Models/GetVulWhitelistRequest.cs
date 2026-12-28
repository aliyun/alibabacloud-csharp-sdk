// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetVulWhitelistRequest : TeaModel {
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
        /// <para>The ID of the vulnerability whitelist.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeVulWhitelist~~">DescribeVulWhitelist</a> operation to obtain this parameter. If DescribeVulWhitelist returns an empty list, call <a href="~~ModifyCreateVulWhitelist~~">ModifyCreateVulWhitelist</a> to create a whitelist entry first, and then obtain its ID. The ID must belong to an existing whitelist record under the current account. Otherwise, the VulWhitelistNotExist error is returned.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1275</para>
        /// </summary>
        [NameInMap("VulWhitelistId")]
        [Validation(Required=false)]
        public long? VulWhitelistId { get; set; }

    }

}
