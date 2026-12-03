// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeSuspiciousUUIDConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1766185894104675</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of proactive defense to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>auto_breaking</b>: anti-virus</description></item>
        /// <item><description><b>ransomware_breaking</b>: anti-ransomware (bait capture)</description></item>
        /// <item><description><b>webshell_cloud_breaking</b>: web shell connection defense</description></item>
        /// <item><description><b>alinet</b>: malicious network behavior defense</description></item>
        /// <item><description><b>alisecguard</b>: client self-protection</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alinet</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
