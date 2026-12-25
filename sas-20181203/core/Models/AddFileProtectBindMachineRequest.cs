// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddFileProtectBindMachineRequest : TeaModel {
        /// <summary>
        /// <para>The list of servers for which the alert protection level is enabled.</para>
        /// </summary>
        [NameInMap("AlertUuids")]
        [Validation(Required=false)]
        public List<string> AlertUuids { get; set; }

        /// <summary>
        /// <para>The list of servers for which tamper-proofing is enabled.</para>
        /// </summary>
        [NameInMap("BlockUuids")]
        [Validation(Required=false)]
        public List<string> BlockUuids { get; set; }

        /// <summary>
        /// <para>The list of servers for which the file protection feature is disabled.</para>
        /// </summary>
        [NameInMap("NoneUuids")]
        [Validation(Required=false)]
        public List<string> NoneUuids { get; set; }

        /// <summary>
        /// <para>The ID of member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to query the value of this parameter.</para>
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
