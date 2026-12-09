// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class ModifyBackupPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The list of advanced data backup policies.</para>
        /// </summary>
        [NameInMap("AdvancedDataPolicies")]
        [Validation(Required=false)]
        public List<ModifyBackupPolicyRequestAdvancedDataPolicies> AdvancedDataPolicies { get; set; }
        public class ModifyBackupPolicyRequestAdvancedDataPolicies : TeaModel {
            /// <summary>
            /// <para>The operation on this sub-policy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CREATE: creates a sub-policy.</description></item>
            /// <item><description>UPDATE: updates a sub-policy.</description></item>
            /// <item><description>DELETE: deletes a sub-policy.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>delete/update</para>
            /// </summary>
            [NameInMap("ActionType")]
            [Validation(Required=false)]
            public string ActionType { get; set; }

            /// <summary>
            /// <para>The backup type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>F: full backup.</description></item>
            /// <item><description>L: log backup. This value takes effect only for ApsaraDB RDS for SQL Server.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>F</para>
            /// </summary>
            [NameInMap("BakType")]
            [Validation(Required=false)]
            public string BakType { get; set; }

            /// <summary>
            /// <para>The region ID of the destination region for data backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ap-northeast-1</para>
            /// </summary>
            [NameInMap("DestRegion")]
            [Validation(Required=false)]
            public string DestRegion { get; set; }

            /// <summary>
            /// <para>The type of the destination storage pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>level1: level-1 storage.</description></item>
            /// <item><description>level2Cross: cross-region backup.</description></item>
            /// <item><description>level2: same-region backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>level1</para>
            /// </summary>
            [NameInMap("DestType")]
            [Validation(Required=false)]
            public string DestType { get; set; }

            /// <summary>
            /// <para>The filter option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>backupInterval: fixed interval.</description></item>
            /// <item><description>dayOfWeek: fixed day of the week.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dayOfWeek</para>
            /// </summary>
            [NameInMap("FilterKey")]
            [Validation(Required=false)]
            public string FilterKey { get; set; }

            /// <summary>
            /// <para>The filter type. Valid value: crontab, which indicates periodic backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>crontab</para>
            /// </summary>
            [NameInMap("FilterType")]
            [Validation(Required=false)]
            public string FilterType { get; set; }

            /// <summary>
            /// <para>The filter condition value for data backup. If the filter option is crontab, enter a cron expression.</para>
            /// <list type="bullet">
            /// <item><description>If FilterKey is set to backupInterval, this value specifies the backup interval in minutes.</description></item>
            /// <item><description>If FilterKey is set to dayOfWeek, this value specifies the day of the week for backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0 2 * * 1-5</para>
            /// </summary>
            [NameInMap("FilterValue")]
            [Validation(Required=false)]
            public string FilterValue { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain only one data backup per day.</para>
            /// </summary>
            [NameInMap("OnlyPreserveOneEachDay")]
            [Validation(Required=false)]
            public bool? OnlyPreserveOneEachDay { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain only one data backup per hour.</para>
            /// </summary>
            [NameInMap("OnlyPreserveOneEachHour")]
            [Validation(Required=false)]
            public bool? OnlyPreserveOneEachHour { get; set; }

            /// <summary>
            /// <para>The retention type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>delay: fixed retention period.</description></item>
            /// <item><description>never: long-term retention (LTR).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>delay</para>
            /// </summary>
            [NameInMap("RetentionType")]
            [Validation(Required=false)]
            public string RetentionType { get; set; }

            /// <summary>
            /// <para>The number of days for which data backups are retained. This parameter takes effect only when RetentionType is set to delay.</para>
            /// 
            /// <b>Example:</b>
            /// <para>365</para>
            /// </summary>
            [NameInMap("RetentionValue")]
            [Validation(Required=false)]
            public int? RetentionValue { get; set; }

            /// <summary>
            /// <para>The region ID of the source region for data backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("SrcRegion")]
            [Validation(Required=false)]
            public string SrcRegion { get; set; }

            /// <summary>
            /// <para>The type of the source storage pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>db</para>
            /// </summary>
            [NameInMap("SrcType")]
            [Validation(Required=false)]
            public string SrcType { get; set; }

            /// <summary>
            /// <para>The ID of the sub-backup policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cb875ec7f9809b284f02b88a229061ce</para>
            /// </summary>
            [NameInMap("StrategyId")]
            [Validation(Required=false)]
            public string StrategyId { get; set; }

        }

        /// <summary>
        /// <para>The list of advanced log backup policies.</para>
        /// </summary>
        [NameInMap("AdvancedLogPolicies")]
        [Validation(Required=false)]
        public List<ModifyBackupPolicyRequestAdvancedLogPolicies> AdvancedLogPolicies { get; set; }
        public class ModifyBackupPolicyRequestAdvancedLogPolicies : TeaModel {
            /// <summary>
            /// <para>The operation on this sub-policy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CREATE: creates a sub-policy.</description></item>
            /// <item><description>UPDATE: updates a sub-policy.</description></item>
            /// <item><description>DELETE: deletes a sub-policy.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>update</para>
            /// </summary>
            [NameInMap("ActionType")]
            [Validation(Required=false)]
            public string ActionType { get; set; }

            /// <summary>
            /// <para>The region ID of the destination region for log backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ap-northeast-1</para>
            /// </summary>
            [NameInMap("DestRegion")]
            [Validation(Required=false)]
            public string DestRegion { get; set; }

            /// <summary>
            /// <para>The type of the destination storage pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>level1: level-1 storage.</description></item>
            /// <item><description>level2Cross: cross-region backup.</description></item>
            /// <item><description>level2: same-region backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>level1</para>
            /// </summary>
            [NameInMap("DestType")]
            [Validation(Required=false)]
            public string DestType { get; set; }

            /// <summary>
            /// <para>The flag that indicates whether log backup is enabled. Pass an integer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("EnableLogBackup")]
            [Validation(Required=false)]
            public int? EnableLogBackup { get; set; }

            /// <summary>
            /// <para>The filter option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>backupInterval: fixed interval.</description></item>
            /// <item><description>dayOfWeek: fixed day of the week.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dayOfWeek</para>
            /// </summary>
            [NameInMap("FilterKey")]
            [Validation(Required=false)]
            public string FilterKey { get; set; }

            /// <summary>
            /// <para>The filter condition value for log backup. If the filter option is crontab, enter a cron expression.</para>
            /// <list type="bullet">
            /// <item><description>If FilterKey is set to backupInterval, this value specifies the backup interval in minutes.</description></item>
            /// <item><description>If FilterKey is set to dayOfWeek, this value specifies the day of the week for backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0 2 * * 1-5</para>
            /// </summary>
            [NameInMap("FilterValue")]
            [Validation(Required=false)]
            public string FilterValue { get; set; }

            /// <summary>
            /// <para>The log retention type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>delay: fixed retention period.</description></item>
            /// <item><description>never: long-term retention (LTR).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>delay</para>
            /// </summary>
            [NameInMap("LogRetentionType")]
            [Validation(Required=false)]
            public string LogRetentionType { get; set; }

            /// <summary>
            /// <para>The number of days for which logs are retained. This parameter takes effect only when LogRetentionType is set to delay.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("LogRetentionValue")]
            [Validation(Required=false)]
            public int? LogRetentionValue { get; set; }

            /// <summary>
            /// <para>The region ID of the source region for log backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("SrcRegion")]
            [Validation(Required=false)]
            public string SrcRegion { get; set; }

            /// <summary>
            /// <para>The type of the source storage pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>db</para>
            /// </summary>
            [NameInMap("SrcType")]
            [Validation(Required=false)]
            public string SrcType { get; set; }

            /// <summary>
            /// <para>The ID of the sub-backup policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cb875ec7f9809b284f02b88a229061ce</para>
            /// </summary>
            [NameInMap("StrategyId")]
            [Validation(Required=false)]
            public string StrategyId { get; set; }

        }

        /// <summary>
        /// <para>The number of archive backups to retain. Default value: <b>1</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>ArchiveBackupKeepPolicy</b> is set to <b>ByMonth</b>, valid values are <b>1</b> to <b>31</b>.</description></item>
        /// <item><description>If <b>ArchiveBackupKeepPolicy</b> is set to <b>ByWeek</b>, valid values are <b>1</b> to <b>7</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If <b>ArchiveBackupKeepPolicy</b> is set to <b>KeepAll</b>, you do not need to specify this parameter.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ArchiveBackupKeepCount")]
        [Validation(Required=false)]
        public int? ArchiveBackupKeepCount { get; set; }

        /// <summary>
        /// <para>The retention period of archive backups. The number of backups that can be retained within this period is determined by <b>ArchiveBackupKeepCount</b>. Default value: <b>0</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ByMonth</b>: month</description></item>
        /// <item><description><b>ByWeek</b>: week</description></item>
        /// <item><description><b>KeepAll</b>: all</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ByMonth</para>
        /// </summary>
        [NameInMap("ArchiveBackupKeepPolicy")]
        [Validation(Required=false)]
        public string ArchiveBackupKeepPolicy { get; set; }

        /// <summary>
        /// <para>The number of days for which archive backups are retained. Default value: <b>0</b>, which indicates that archive backup is disabled. Valid values: <b>30</b> to <b>1095</b>.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>365</para>
        /// </summary>
        [NameInMap("ArchiveBackupRetentionPeriod")]
        [Validation(Required=false)]
        public string ArchiveBackupRetentionPeriod { get; set; }

        /// <summary>
        /// <para>The snapshot backup frequency. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>15</b>: 15 minutes.</description></item>
        /// <item><description><b>30</b>: 30 minutes.</description></item>
        /// <item><description><b>60</b>: 60 minutes.</description></item>
        /// <item><description><b>120</b>: 120 minutes.</description></item>
        /// <item><description><b>180</b>: 180 minutes.</description></item>
        /// <item><description><b>240</b>: 240 minutes.</description></item>
        /// <item><description><b>360</b>: 360 minutes.</description></item>
        /// <item><description><b>480</b>: 480 minutes.</description></item>
        /// <item><description><b>720</b>: 720 minutes.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter and the <b>PreferredBackupPeriod</b> parameter determine the backup policy together.</description></item>
        /// <item><description>The ApsaraDB RDS for MySQL instance must be a cloud disk instance of the High-availability Edition or Cluster Edition running MySQL 5.7 or 8.0.</description></item>
        /// <item><description>The ApsaraDB RDS for PostgreSQL instance must be a cloud disk instance.</description></item>
        /// <item><description><a href="https://help.aliyun.com/document_detail/211143.html">Snapshot backup</a> must be <b>enabled</b> for the ApsaraDB RDS for SQL Server instance.</description></item>
        /// <item><description>This parameter does not take effect when <b>Category</b> is set to <b>Flash</b>.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("BackupInterval")]
        [Validation(Required=false)]
        public string BackupInterval { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable log backup. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enable</b>: enables log backup.</description></item>
        /// <item><description><b>Disabled</b>: disables log backup.</description></item>
        /// </list>
        /// <para><b>For ApsaraDB RDS for SQL Server instances</b>, log backup is enabled by default and cannot be disabled. However, you can modify the log backup frequency as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>Every 5 minutes</b>: Set BackupLog to Enable and leave LogBackupFrequency empty. For more information, see <a href="https://help.aliyun.com/document_detail/2861729.html">5-minute log backup</a>. <b>This configuration is not supported when the secondary instance is prioritized for backup (BackupPriority is set to 1). Otherwise, an error is reported.</b></description></item>
        /// <item><description><b>Every 30 minutes</b>: Leave BackupLog empty and set LogBackupFrequency to LogInterval.</description></item>
        /// <item><description><b>Consistent with data backup</b>: Leave both BackupLog and LogBackupFrequency empty.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>. It is used to enable or disable log backup.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Enable</para>
        /// </summary>
        [NameInMap("BackupLog")]
        [Validation(Required=false)]
        public string BackupLog { get; set; }

        /// <summary>
        /// <para>The backup method for <b>ApsaraDB RDS for SQL Server instances that use cloud disks</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Physical</b> (default): physical backup.</description></item>
        /// <item><description><b>Snapshot</b>: snapshot backup.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Physical</para>
        /// </summary>
        [NameInMap("BackupMethod")]
        [Validation(Required=false)]
        public string BackupMethod { get; set; }

        /// <summary>
        /// <para>The backup type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>DataBackupPolicy</b>: data backup</description></item>
        /// <item><description><b>LogBackupPolicy</b>: log backup</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DataBackupPolicy</para>
        /// </summary>
        [NameInMap("BackupPolicyMode")]
        [Validation(Required=false)]
        public string BackupPolicyMode { get; set; }

        /// <summary>
        /// <para>The setting for <a href="https://help.aliyun.com/document_detail/95717.html">secondary instance backup</a> of <b>ApsaraDB RDS for SQL Server Cluster Edition</b> instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: prioritizes the secondary instance.</description></item>
        /// <item><description><b>2</b>: forces the primary instance.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when <b>BackupMethod</b> is set to <b>Physical</b>. If <b>BackupMethod</b> is set to <b>Snapshot</b>, ApsaraDB RDS for SQL Server Cluster Edition instances forcibly perform backups on the primary instance.</description></item>
        /// <item><description>After you set <b>BackupPriority</b> to <b>1</b> to prioritize the secondary instance, the <b>5-minute log backup</b> policy (BackupLog is set to Enable and LogBackupFrequency is left empty) is not supported. Otherwise, an error is reported. Set the log backup frequency to every 30 minutes or consistent with data backup.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("BackupPriority")]
        [Validation(Required=false)]
        public int? BackupPriority { get; set; }

        /// <summary>
        /// <para>The number of days for which data backups are retained. Valid values: <b>7</b> to <b>730</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("BackupRetentionPeriod")]
        [Validation(Required=false)]
        public string BackupRetentionPeriod { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable backup within seconds. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Flash</b>: enables backup within seconds.</description></item>
        /// <item><description><b>Standard</b>: disables backup within seconds.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Standard</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The backup compression method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: no compression.</description></item>
        /// <item><description><b>1</b>: zlib compression. The format is tar.gz.</description></item>
        /// <item><description><b>2</b>: parallel zlib compression.</description></item>
        /// <item><description><b>4</b>: QuickLZ compression. The format is xb.gz. This method is supported only for ApsaraDB RDS for MySQL 5.6 and 5.7, and ApsaraDB RDS for PostgreSQL. You can use this compression method for <a href="https://help.aliyun.com/document_detail/103175.html">restoration of individual databases and tables</a>.</description></item>
        /// <item><description><b>8</b>: QuickLZ compression. The format is xb.gz. This method is supported only for ApsaraDB RDS for MySQL 8.0. Restoration of individual databases and tables is not supported.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("CompressType")]
        [Validation(Required=false)]
        public string CompressType { get; set; }

        /// <summary>
        /// <para>Instance ID of the instance. You can call the DescribeDBInstances operation to query instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-uf6wjk5****</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to disable the public download URL for backups. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>True: yes.</description></item>
        /// <item><description>False: no.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("DisablePublicAccess")]
        [Validation(Required=false)]
        public bool? DisablePublicAccess { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the advanced backup policy. If you set this parameter to 1, both the advanced data backup policy and the advanced log backup policy are configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EnableAdvancedBackupPolicy")]
        [Validation(Required=false)]
        public int? EnableAdvancedBackupPolicy { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable instance log backup for <b>ApsaraDB RDS for MySQL</b>, <b>ApsaraDB RDS for PostgreSQL</b>, and <b>ApsaraDB RDS for MariaDB</b> instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>True</b> or <b>1</b>: enables instance log backup.</description></item>
        /// <item><description><b>False</b> or <b>0</b>: shutdown.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Instance log backup is enabled by default and cannot be shut down for <b>ApsaraDB RDS for SQL Server</b> instances. Therefore, you do not need to configure this parameter for ApsaraDB RDS for SQL Server instances.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>LogBackupPolicy</b>. It is used to enable or disable instance log backup.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EnableBackupLog")]
        [Validation(Required=false)]
        public string EnableBackupLog { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description><b>Specifies whether to enable the immutable backup feature</b><list type="bullet">
        /// <item><description><b>Valid values</b>: Only <c>true</c> is supported. If you pass other values, an error is reported. <b>If you do not pass this parameter, the feature remains disabled</b>.</description></item>
        /// <item><description><b>Limits</b>: This parameter is supported only for ApsaraDB RDS for PostgreSQL and takes effect only when <c>EnableAdvancedBackupPolicy</c> is set to 1.</description></item>
        /// <item><description><b>⚠️ Important</b>: After this feature is enabled, it <b>cannot be disabled</b>. Carefully evaluate the impact on your business before you proceed.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("EnableImmutableBackup")]
        [Validation(Required=false)]
        public bool? EnableImmutableBackup { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable incremental backup for <b>ApsaraDB RDS for SQL Server instances that use cloud disks</b> and <b>ApsaraDB RDS for MySQL instances that use local SSDs</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>False</b> (default): disables incremental backup.</description></item>
        /// <item><description><b>True</b>: enables incremental backup.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("EnableIncrementDataBackup")]
        [Validation(Required=false)]
        public bool? EnableIncrementDataBackup { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable point-in-time recovery (PITR) for <b>ApsaraDB RDS for MySQL</b> instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>True</b>: enables PITR.</description></item>
        /// <item><description><b>False</b>: disables PITR.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b> and <b>BackupLog</b> is set to <b>Enable</b>. For more information, see <a href="https://help.aliyun.com/document_detail/2666046.html">Configure a point-in-time recovery policy</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("EnablePitrProtection")]
        [Validation(Required=false)]
        public bool? EnablePitrProtection { get; set; }

        /// <summary>
        /// <para>The retention period of high-frequency backups. This parameter takes effect only when the sparse retention policy is enabled for ApsaraDB RDS for MySQL instances that use cloud disks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("HighFrequencyBackupRetentionPeriod")]
        [Validation(Required=false)]
        public int? HighFrequencyBackupRetentionPeriod { get; set; }

        /// <summary>
        /// <para>Specifies whether to unconditionally delete binary log files when the storage usage of an <b>ApsaraDB RDS for MySQL</b> instance exceeds 80% or the remaining storage is less than 5 GB. Valid values: <b>Enable</b> and <b>Disable</b>. By default, this parameter is not modified.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>LogBackupPolicy</b>. In this case, this parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Enable</para>
        /// </summary>
        [NameInMap("HighSpaceUsageProtection")]
        [Validation(Required=false)]
        public string HighSpaceUsageProtection { get; set; }

        /// <summary>
        /// <para>The high-frequency incremental backup frequency for <b>ApsaraDB RDS for MySQL instances that use local SSDs</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>60</b>: 60 minutes.</description></item>
        /// <item><description><b>120</b>: 120 minutes.</description></item>
        /// <item><description><b>240</b>: 240 minutes.</description></item>
        /// <item><description><b>360</b>: 360 minutes.</description></item>
        /// <item><description><b>720</b>: 720 minutes.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>EnableIncrementDataBackup</b> is set to <b>True</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("IncBackupInterval")]
        [Validation(Required=false)]
        public int? IncBackupInterval { get; set; }

        /// <summary>
        /// <para>The retention period of incremental backups. This parameter takes effect only when the sparse retention policy is enabled for ApsaraDB RDS for MySQL instances that use local SSDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("IncrementBackupRetentionPeriod")]
        [Validation(Required=false)]
        public int? IncrementBackupRetentionPeriod { get; set; }

        /// <summary>
        /// <para>The number of hours for which instance log backups are retained for <b>ApsaraDB RDS for MySQL</b> instances. Valid values: <b>0</b> to <b>168</b> (7 × 24). A value of 0 indicates that instance log backups are not retained.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>LogBackupPolicy</b>. In this case, this parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>18</para>
        /// </summary>
        [NameInMap("LocalLogRetentionHours")]
        [Validation(Required=false)]
        public string LocalLogRetentionHours { get; set; }

        /// <summary>
        /// <para>The maximum usage of the local log circular space for <b>ApsaraDB RDS for MySQL</b> instances. If the usage exceeds this value, the earliest binary log files are deleted until the usage drops below this value. Valid values: <b>0</b> to <b>50</b>. By default, this parameter is not modified.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>LogBackupPolicy</b>. In this case, this parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("LocalLogRetentionSpace")]
        [Validation(Required=false)]
        public string LocalLogRetentionSpace { get; set; }

        /// <summary>
        /// <para>The log backup frequency for <b>ApsaraDB RDS for SQL Server</b> instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>LogInterval</b>: every 30 minutes.</description></item>
        /// <item><description><b>Empty</b> (no value required): every 5 minutes or consistent with data backup.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>LogInterval</para>
        /// </summary>
        [NameInMap("LogBackupFrequency")]
        [Validation(Required=false)]
        public string LogBackupFrequency { get; set; }

        /// <summary>
        /// <para>The number of local binary log files to retain. Default value: <b>60</b>. Valid values: <b>6</b> to <b>100</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>LogBackupPolicy</b>.</description></item>
        /// <item><description>If the instance is an ApsaraDB RDS for MySQL instance, you can set this parameter to -1, which indicates that the number of local binary log files to retain is not limited.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("LogBackupLocalRetentionNumber")]
        [Validation(Required=false)]
        public int? LogBackupLocalRetentionNumber { get; set; }

        /// <summary>
        /// <para>The number of days for which log backups are retained. Valid values: <b>7</b> to <b>730</b>. The value cannot be greater than the number of days for which data backups are retained.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When log backup is enabled, you can specify the number of days for which log backup files are retained. This parameter is supported only for ApsaraDB RDS for MySQL and ApsaraDB RDS for PostgreSQL instances.</description></item>
        /// <item><description>This parameter takes effect when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b> or <b>LogBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("LogBackupRetentionPeriod")]
        [Validation(Required=false)]
        public string LogBackupRetentionPeriod { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The backup cycle. You must specify at least two days. Separate multiple values with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Monday</b>: Monday</description></item>
        /// <item><description><b>Tuesday</b>: Tuesday</description></item>
        /// <item><description><b>Wednesday</b>: Wednesday</description></item>
        /// <item><description><b>Thursday</b>: Thursday</description></item>
        /// <item><description><b>Friday</b>: Friday</description></item>
        /// <item><description><b>Saturday</b>: Saturday</description></item>
        /// <item><description><b>Sunday</b>: Sunday</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter and the <b>BackupInterval</b> parameter determine the backup policy together. For example, if this parameter is set to Saturday and Sunday, and the <b>BackupInterval</b> parameter is set to 30 minutes, a backup is executed every 30 minutes on Saturdays and Sundays.</description></item>
        /// <item><description>This parameter is required when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Monday</para>
        /// </summary>
        [NameInMap("PreferredBackupPeriod")]
        [Validation(Required=false)]
        public string PreferredBackupPeriod { get; set; }

        /// <summary>
        /// <para>The time when the backup task is executed. Format: <i>HH:mm</i>Z-<i>HH:mm</i>Z (UTC time).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>00:00Z-01:00Z</para>
        /// </summary>
        [NameInMap("PreferredBackupTime")]
        [Validation(Required=false)]
        public string PreferredBackupTime { get; set; }

        /// <summary>
        /// <para>The archive backup data retention policy for deleted <b>ApsaraDB RDS for MySQL</b> instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>None</b>: does not retain backups.</description></item>
        /// <item><description><b>Lastest</b>: retains the last backup.</description></item>
        /// <item><description><b>All</b>: retains all backups.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when <b>BackupPolicyMode</b> is set to <b>DataBackupPolicy</b>.</description></item>
        /// <item><description>For an RDS MySQL cloud disk instance purchased on or after February 1, 2024, the default value of ReleasedKeepPolicy is <b>Lastest</b>. For an instance with Premium Local SSDs, the default value is <b>None</b>. For feature details, see <a href="https://help.aliyun.com/document_detail/2836955.html">Backups of deleted instances</a>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("ReleasedKeepPolicy")]
        [Validation(Required=false)]
        public string ReleasedKeepPolicy { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
