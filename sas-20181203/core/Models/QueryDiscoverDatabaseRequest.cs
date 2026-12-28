// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class QueryDiscoverDatabaseRequest : TeaModel {
        /// <summary>
        /// <para>The identifier of the scan task.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~StartDiscoverDatabaseTask~~">StartDiscoverDatabaseTask</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>If this parameter is not provided, the response returns only RequestId and does not return TaskProgress. To query the task progress, call StartDiscoverDatabaseTask to obtain CreateMark and then pass it in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7f7b051f-7d1c-46da-b253-a03f3a27****</para>
        /// </summary>
        [NameInMap("CreateMark")]
        [Validation(Required=false)]
        public string CreateMark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
