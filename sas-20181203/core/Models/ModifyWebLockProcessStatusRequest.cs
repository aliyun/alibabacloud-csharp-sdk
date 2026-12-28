// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyWebLockProcessStatusRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to simultaneously process servers that run the same process. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: No.</description></item>
        /// <item><description><b>1</b>: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DealAll")]
        [Validation(Required=false)]
        public int? DealAll { get; set; }

        /// <summary>
        /// <para>The operation parameters passed when you set the status of tamper-proofing processes in batches. The parameters are passed in JSON format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;processPath&quot;:&quot;/etc/test1&quot;,&quot;uuid&quot;:&quot;0c1714dc-f7a3-4265-8364-7aa3fce8****&quot;},{&quot;processPath&quot;:&quot;/etc/test2&quot;,&quot;uuid&quot;:&quot;1cc45e7d-7698-4b2c-89d8-e8cba407****&quot;}]</para>
        /// </summary>
        [NameInMap("OperateInfo")]
        [Validation(Required=false)]
        public string OperateInfo { get; set; }

        /// <summary>
        /// <para>The list of process paths.</para>
        /// </summary>
        [NameInMap("ProcessPath")]
        [Validation(Required=false)]
        public List<string> ProcessPath { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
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
        /// <para>The status of the tamper-proofing process. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Remove from the whitelist.</description></item>
        /// <item><description><b>1</b>: Add to the whitelist.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The UUID of the server for which you want to set the tamper-proofing process status. This parameter is required. If this parameter is not provided, the service returns HTTP 400, error code -101, and the error message &quot;illegal parameter, param is uuid&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bc8510e7-7327-4030-b75c-956e434d****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
