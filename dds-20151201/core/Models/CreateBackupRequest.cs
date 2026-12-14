// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dds20151201.Models
{
    public class CreateBackupRequest : TeaModel {
        /// <summary>
        /// <para>The backup method of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Snapshot</b>: snapshot backup.</description></item>
        /// <item><description><b>Logical</b>: logical backup.</description></item>
        /// <item><description><b>Physical</b> (default): physical backup.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Cloud disk instances support only snapshot backups.</description></item>
        /// <item><description>Only replica set and sharded cluster instances support selecting a backup method. For standalone instances, you do not need to specify this parameter, and snapshot backup is used by default.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Logical</para>
        /// </summary>
        [NameInMap("BackupMethod")]
        [Validation(Required=false)]
        public string BackupMethod { get; set; }

        /// <summary>
        /// <para>The retention period of the backup. This parameter is applicable only to cloud disk replica set and cloud disk sharded cluster instances.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the retention period remains the same as that in the default backup policy. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>7 to 730: The backup is retained for 7 to 730 days.</description></item>
        /// <item><description>-1: The backup is permanently retained.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("BackupRetentionPeriod")]
        [Validation(Required=false)]
        public long? BackupRetentionPeriod { get; set; }

        /// <summary>
        /// <para>The backup note. It cannot start with http:// or https://. It can contain uppercase and lowercase letters, Chinese characters, digits, underscores (_), and hyphens (-). The value must be 2 to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Backup_Comment</para>
        /// </summary>
        [NameInMap("Comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-bp2235****</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
