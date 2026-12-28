// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteUnknownThreatDetectProcessRequest : TeaModel {
        /// <summary>
        /// <para>The list of process IDs. This parameter is required. If it is not provided, the service returns an InvalidId fault (HTTP 400), and the error message is Id must not be null idList must not be null!</para>
        /// </summary>
        [NameInMap("ProcessIdList")]
        [Validation(Required=false)]
        public List<string> ProcessIdList { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
