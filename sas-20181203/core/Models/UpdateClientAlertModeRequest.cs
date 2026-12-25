// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateClientAlertModeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the protection mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>strict</b>: Strict mode. Defense mode has a certain risk of false positives and is recommended during critical event protection.</description></item>
        /// <item><description><b>balance</b>: Balance mode. Defense mode detects more suspicious risks while reducing false positives.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>balance</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The member accounts are Alibaba Cloud accounts.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1766185894104675</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of server UUIDs.</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public List<string> Uuids { get; set; }

    }

}
