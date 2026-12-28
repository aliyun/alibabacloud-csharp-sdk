// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRestoreJobsRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the page to return. Default value: <b>1</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The identifier of the server on which the anti-ransomware restoration task is executed, such as the server IP address or server name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.1.XX.XX</para>
        /// </summary>
        [NameInMap("MachineRemark")]
        [Validation(Required=false)]
        public string MachineRemark { get; set; }

        /// <summary>
        /// <para>The number of restoration tasks to return per page in a paging query. Default value: <b>10</b>, which indicates that 10 restoration tasks are displayed on each page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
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

        /// <summary>
        /// <para>The restoration status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RUNNING</b>: The restoration task is running.</description></item>
        /// <item><description><b>COMPLETE</b>: The restoration task is completed.</description></item>
        /// <item><description><b>FAILED</b>: The restoration task failed.</description></item>
        /// <item><description><b>CANCELING</b>: The restoration task is being canceled.</description></item>
        /// <item><description><b>CANCELED</b>: The restoration task is canceled.</description></item>
        /// <item><description><b>PARTIAL_COMPLETE</b>: The restoration task is partially completed.</description></item>
        /// <item><description><b>CREATED</b>: The restoration task is created but not started.</description></item>
        /// <item><description><b>EXPIRED</b>: The restoration task is not updated.</description></item>
        /// <item><description><b>QUEUED</b>: The restoration task is queued for startup.</description></item>
        /// <item><description><b>CLIENT_DELETED</b>: The anti-ransomware client is deleted, and the task failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
