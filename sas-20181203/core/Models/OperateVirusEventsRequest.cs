// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateVirusEventsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to process all alerts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Yes.</description></item>
        /// <item><description><b>0</b>: No.</description></item>
        /// </list>
        /// <para>If this parameter is set to 0 (No), you must also specify the operation scope by using the OperationRange parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("OperationAll")]
        [Validation(Required=false)]
        public int? OperationAll { get; set; }

        /// <summary>
        /// <para>The operation to perform on the alert event. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>default</b>: Deep scan.</description></item>
        /// <item><description><b>ignore</b>: Ignore.</description></item>
        /// <item><description><b>advance_mark_mis_info</b>: Add to whitelist.</description></item>
        /// <item><description><b>manual_handled</b>: Manually processed.</description></item>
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
        /// <para>The scope of the operation.</para>
        /// <para>This parameter is required when OperationAll is set to 0. If this parameter is not provided, the service returns an HTTP 400 fault with the error message &quot;illegal parameter operationRange&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;machine&quot;,&quot;list&quot;:[&quot;xxxxxxxxx-4cbf-4ca6-a1b7-8a09d1f86ab0&quot;]}]</para>
        /// </summary>
        [NameInMap("OperationRange")]
        [Validation(Required=false)]
        public string OperationRange { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to retrieve this parameter.</para>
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
