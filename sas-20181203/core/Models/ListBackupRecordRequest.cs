// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListBackupRecordRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the backup. The time is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1699600611000</para>
        /// </summary>
        [NameInMap("BackupEndTime")]
        [Validation(Required=false)]
        public long? BackupEndTime { get; set; }

        /// <summary>
        /// <para>The start time of the backup. The time is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1699514211000</para>
        /// </summary>
        [NameInMap("BackupStartTime")]
        [Validation(Required=false)]
        public long? BackupStartTime { get; set; }

        /// <summary>
        /// <para>The page number of the returned page. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The identification information of the server protected by the anti-ransomware policy that you want to query. You can enter the IP address or instance ID of the server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.XX.XX</para>
        /// </summary>
        [NameInMap("MachineRemark")]
        [Validation(Required=false)]
        public string MachineRemark { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page in a paging query. Default value: 20. If you leave this parameter empty, 20 entries are returned by default.</para>
        /// <remarks>
        /// <para>Do not leave the PageSize parameter empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of backup task statuses. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>BACKUP_COMPLETE</b>: Backup succeeded.</description></item>
        /// <item><description><b>BACKUP_FAILED</b>: Backup failed.</description></item>
        /// <item><description><b>PARTIAL_COMPLETE</b>: Backup partially succeeded.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("StatusList")]
        [Validation(Required=false)]
        public List<string> StatusList { get; set; }

    }

}
