// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeMachineCanRebootRequest : TeaModel {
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
        /// <para>The type of vulnerability that requires a restart to take effect. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cve: Linux system vulnerability</description></item>
        /// <item><description>sys: Windows system vulnerability</description></item>
        /// </list>
        /// <para>This parameter is required. If you do not specify this parameter, the service returns an HTTP 400 fault with the error message &quot;illegal parameter, param is type&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The UUID of the machine to be restarted.</para>
        /// <para>This parameter is required. If you do not specify this parameter, the service returns an HTTP 400 fault with the error message &quot;illegal parameter, param is uuid&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5b268326-273e-44fc-a0e3-9482435c****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
