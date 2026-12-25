// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ConfirmVirusEventsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to handle all alerts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Yes.</description></item>
        /// <item><description><b>0</b>: No.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("OperationAll")]
        [Validation(Required=false)]
        public int? OperationAll { get; set; }

        /// <summary>
        /// <para>The handling method for the alert event. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>default</b>: Deep scan and removal.</description></item>
        /// <item><description><b>ignore</b>: Ignore.</description></item>
        /// <item><description><b>advance_mark_mis_info</b>: Add to the whitelist.</description></item>
        /// <item><description><b>manual_handled</b>: Manually handled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("OperationCode")]
        [Validation(Required=false)]
        public string OperationCode { get; set; }

        /// <summary>
        /// <para>The handling scope of virus defense alerts. This parameter is required when OperationAll is set to 0 and ignored when OperationAll is set to 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;machine&quot;,&quot;list&quot;:[&quot;3aedba3d-bd4d-4dfb-bb0d-xxxxxxxxxxxx&quot;]}]</para>
        /// </summary>
        [NameInMap("OperationRange")]
        [Validation(Required=false)]
        public string OperationRange { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource folder (Alibaba Cloud account).</para>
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

    }

}
