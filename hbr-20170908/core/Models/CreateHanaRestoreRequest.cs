// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class CreateHanaRestoreRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1645628400235</para>
        /// </summary>
        [NameInMap("BackupId")]
        [Validation(Required=false)]
        public long? BackupId { get; set; }

        /// <summary>
        /// <para>The backup prefix.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMPLETE_DATA_BACKUP_2022_05_02_15_39</para>
        /// </summary>
        [NameInMap("BackupPrefix")]
        [Validation(Required=false)]
        public string BackupPrefix { get; set; }

        /// <summary>
        /// <para>Specifies whether to check the availability of differential and log backups. If you enable this option, the system checks whether the required differential and log backups are available at the beginning of the restore job. If a differential or log backup is missing, the restore job stops before any data is changed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CheckAccess")]
        [Validation(Required=false)]
        public bool? CheckAccess { get; set; }

        /// <summary>
        /// <para>Specifies whether to initialize the log area. If you do not want to restore the log segments that reside in the log area, set this parameter to false. After the restore job is complete, log entries are deleted from the log area.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ClearLog")]
        [Validation(Required=false)]
        public bool? ClearLog { get; set; }

        /// <summary>
        /// <para>The instance ID of the SAP HANA instance to be recovered.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cl-000fbrs5******ka9w</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The name of the database to be restored.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TS2</para>
        /// </summary>
        [NameInMap("DatabaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>The log position. This parameter is valid only when the Mode parameter is set to <b>RECOVERY_TO_LOG_POSITION</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("LogPosition")]
        [Validation(Required=false)]
        public long? LogPosition { get; set; }

        /// <summary>
        /// <para>The client ID of the primary HANA node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-000ii8tzv**********</para>
        /// </summary>
        [NameInMap("MasterClientId")]
        [Validation(Required=false)]
        public string MasterClientId { get; set; }

        /// <summary>
        /// <para>The restore mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RECOVERY_TO_MOST_RECENT</b>: Most recent time. Restores the database to the most recent available state from backups.</description></item>
        /// <item><description><b>RECOVERY_TO_POINT_IN_TIME</b>: Point in time. Restores the database to a specific point in time.</description></item>
        /// <item><description><b>RECOVERY_TO_SPECIFIC_BACKUP</b>: Specific backup. Restores the database to a specific database backup.</description></item>
        /// <item><description><b>RECOVERY_TO_LOG_POSITION</b>: Log position. Restores the database to a specific log position.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RECOVERY_TO_POINT_IN_TIME</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The point in time to which you want to restore the database. This parameter is valid only when the Mode parameter is set to <b>RECOVERY_TO_POINT_IN_TIME</b>. The system restores the database to the state closest to this time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1635315505</para>
        /// </summary>
        [NameInMap("RecoveryPointInTime")]
        [Validation(Required=false)]
        public long? RecoveryPointInTime { get; set; }

        /// <summary>
        /// <para>The SIDAdmin account, which is a system account created by SAP HANA.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DB</para>
        /// </summary>
        [NameInMap("SidAdmin")]
        [Validation(Required=false)]
        public string SidAdmin { get; set; }

        /// <summary>
        /// <para>The name of the source system. This parameter specifies the name of the source database to be restored. The format is <c>Source database name@SID</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HNP@HNP</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The source SAP HANA instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cl-000ii8tzv******xm0t</para>
        /// </summary>
        [NameInMap("SourceClusterId")]
        [Validation(Required=false)]
        public string SourceClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a cross-instance restore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SystemCopy")]
        [Validation(Required=false)]
        public bool? SystemCopy { get; set; }

        /// <summary>
        /// <para>Specifies whether to search for backups from the catalog. This parameter is valid only when the Mode parameter is set to <b>RECOVERY_TO_SPECIFIC_BACKUP</b>. If you do not use the catalog, you must specify a backup prefix. Cloud Backup restores the database based on the backup prefix.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseCatalog")]
        [Validation(Required=false)]
        public bool? UseCatalog { get; set; }

        /// <summary>
        /// <para>Specifies whether to use differential backups. Select this option if you want to use differential or incremental backups for the restore job. If you choose to perform the restore job without using differential or incremental backups, log backups are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseDelta")]
        [Validation(Required=false)]
        public bool? UseDelta { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-000************yqr</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

        /// <summary>
        /// <para>The ID of the volume to be restored. This parameter is valid only when the Mode parameter is set to <b>RECOVERY_TO_LOG_POSITION</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("VolumeId")]
        [Validation(Required=false)]
        public int? VolumeId { get; set; }

    }

}
