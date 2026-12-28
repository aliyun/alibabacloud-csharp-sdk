// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteBackupSnapshotRequest : TeaModel {
        /// <summary>
        /// <para>The list of backup regions.</para>
        /// </summary>
        [NameInMap("BackupRegionIdList")]
        [Validation(Required=false)]
        public List<string> BackupRegionIdList { get; set; }

        /// <summary>
        /// <para>The list of backup snapshots.</para>
        /// </summary>
        [NameInMap("BackupSnapshotList")]
        [Validation(Required=false)]
        public List<DeleteBackupSnapshotRequestBackupSnapshotList> BackupSnapshotList { get; set; }
        public class DeleteBackupSnapshotRequestBackupSnapshotList : TeaModel {
            /// <summary>
            /// <para>The ID of the backup client.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeSnapshots~~">DescribeSnapshots</a> operation to query this parameter.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-000a4h33w14ka8xa****</para>
            /// </summary>
            [NameInMap("ClientId")]
            [Validation(Required=false)]
            public string ClientId { get; set; }

            /// <summary>
            /// <para>The ID of the server instance.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-j6cj8vyajp1fo4at****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The region of the Security Center instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>cn-hangzhou</b>: Hangzhou</description></item>
            /// <item><description><b>ap-southeast-1</b>: Singapore</description></item>
            /// <item><description><b>cn-beijing</b>: Beijing</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the snapshot to be deleted.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeSnapshots~~">DescribeSnapshots</a> operation to query this parameter.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>s-000f9p6r5trm6u4d****</para>
            /// </summary>
            [NameInMap("SnapshotId")]
            [Validation(Required=false)]
            public string SnapshotId { get; set; }

            /// <summary>
            /// <para>The type of the data source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ECS_FILE</b>: backup snapshots of ECS files</description></item>
            /// <item><description><b>OSS</b>: backup snapshots of Alibaba Cloud OSS</description></item>
            /// <item><description><b>NAS</b>: backup snapshots of Alibaba Cloud NAS</description></item>
            /// <item><description><b>OTS_TABLE</b>: backup snapshots of Alibaba Cloud Tablestore</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS_FILE</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The ID of the backup vault for the restoration task.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeSnapshots~~">DescribeSnapshots</a> operation to query this parameter.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v-0004vhwcs2pmacfz****</para>
            /// </summary>
            [NameInMap("VaultId")]
            [Validation(Required=false)]
            public string VaultId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to query this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether to retain the latest snapshot.</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RetainLatestSnapshot")]
        [Validation(Required=false)]
        public bool? RetainLatestSnapshot { get; set; }

    }

}
