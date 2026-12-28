// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class IgnoreIdcProbeScanResultRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the operation to perform. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Whitelist.</description></item>
        /// <item><description><b>2</b>: Ignore.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IgnoreAction")]
        [Validation(Required=false)]
        public int? IgnoreAction { get; set; }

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

        /// <summary>
        /// <para>The IDs of the scan results. Separate multiple IDs with commas (,).</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeIdcProbeScanResultList~~">DescribeIdcProbeScanResultList</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>332098932,332098964,332098963</para>
        /// </summary>
        [NameInMap("ScanResultIds")]
        [Validation(Required=false)]
        public string ScanResultIds { get; set; }

    }

}
