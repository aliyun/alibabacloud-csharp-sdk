// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyWebLockRefreshRequest : TeaModel {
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
        /// <para>The UUID of the server for which you want to refresh the web tamper-proofing configuration.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeWebLockBindList~~">DescribeWebLockBindList</a> operation to query the list of servers that are configured with web tamper-proofing.</para>
        /// </remarks>
        /// <para>This parameter is required. If this parameter is not specified, the service returns an HTTP 500 InternalError.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55c0f41b-3093-47a7-8eae-02d3a584****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
