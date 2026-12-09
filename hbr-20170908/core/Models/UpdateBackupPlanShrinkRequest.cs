// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class UpdateBackupPlanShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the incremental file synchronization list. This parameter is required only for synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataSourceId&quot;: &quot;ds-123456789&quot;, &quot;path&quot;: &quot;/changelist&quot;}</para>
        /// </summary>
        [NameInMap("ChangeListPath")]
        [Validation(Required=false)]
        public string ChangeListPath { get; set; }

        /// <summary>
        /// <para>The details of the ECS instance backup. The value is a JSON string.</para>
        /// <list type="bullet">
        /// <item><description>snapshotGroup: Specifies whether to use a consistent snapshot group. This is valid only when all cloud disks of the instance are ESSDs.</description></item>
        /// <item><description>appConsistent: Specifies whether to use application consistency. This parameter must be used together with the preScriptPath and postScriptPath parameters.</description></item>
        /// <item><description>preScriptPath: The path of the pre-freeze script.</description></item>
        /// <item><description>postScriptPath: The path of the post-thaw script.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;EnableFsFreeze&quot;:true,&quot;appConsistent&quot;:false,&quot;postScriptPath&quot;:&quot;&quot;,&quot;preScriptPath&quot;:&quot;&quot;,&quot;snapshotGroup&quot;:true,&quot;timeoutInSeconds&quot;:60}</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public string DetailShrink { get; set; }

        /// <summary>
        /// <para>The edition type. Valid values: BASIC and STANDARD. Default value: STANDARD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("Edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>The paths to be excluded from backup. All files in the specified paths are not backed up. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b>. The value can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/var&quot;, &quot;/proc&quot;]</para>
        /// </summary>
        [NameInMap("Exclude")]
        [Validation(Required=false)]
        public string Exclude { get; set; }

        /// <summary>
        /// <para>The paths to be backed up. All files in the specified paths are backed up. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b>. The value can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/home/alice/<em>.pdf&quot;, &quot;/home/bob/</em>.txt&quot;]</para>
        /// </summary>
        [NameInMap("Include")]
        [Validation(Required=false)]
        public string Include { get; set; }

        /// <summary>
        /// <para>Specifies whether to retain at least one backup version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: does not retain.</description></item>
        /// <item><description>1: retains.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("KeepLatestSnapshots")]
        [Validation(Required=false)]
        public long? KeepLatestSnapshots { get; set; }

        /// <summary>
        /// <para>Specifies whether to use Volume Shadow Copy Service (VSS) to define backup paths for Windows. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b>.</para>
        /// <list type="bullet">
        /// <item><description>This feature is supported only for Windows ECS instances.</description></item>
        /// <item><description>If data in the backup source changes and you need to ensure consistency between the backup data and the source data, set this parameter to <c>[&quot;UseVSS&quot;:true]</c>.</description></item>
        /// <item><description>If you use VSS, you cannot back up multiple file folders at the same time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;UseVSS&quot;:false}</para>
        /// </summary>
        [NameInMap("Options")]
        [Validation(Required=false)]
        public string Options { get; set; }

        /// <summary>
        /// <para>The details of the Tablestore instance.</para>
        /// </summary>
        [NameInMap("OtsDetail")]
        [Validation(Required=false)]
        public string OtsDetailShrink { get; set; }

        /// <summary>
        /// <para>The backup path.</para>
        /// </summary>
        [NameInMap("Path")]
        [Validation(Required=false)]
        public List<string> Path { get; set; }

        /// <summary>
        /// <para>The ID of the backup plan.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>plan-20211***735</para>
        /// </summary>
        [NameInMap("PlanId")]
        [Validation(Required=false)]
        public string PlanId { get; set; }

        /// <summary>
        /// <para>The name of the backup plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>planname</para>
        /// </summary>
        [NameInMap("PlanName")]
        [Validation(Required=false)]
        public string PlanName { get; set; }

        /// <summary>
        /// <para>The backup prefix. This parameter is required only when <b>SourceType</b> is set to <b>OSS</b>. After this parameter is specified, only objects whose names match the prefix are backed up.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss-prefix</para>
        /// </summary>
        [NameInMap("Prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>The retention period of backups in days. The minimum value is 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("Retention")]
        [Validation(Required=false)]
        public long? Retention { get; set; }

        /// <summary>
        /// <para>The rules of the backup plan.</para>
        /// </summary>
        [NameInMap("Rule")]
        [Validation(Required=false)]
        public List<UpdateBackupPlanShrinkRequestRule> Rule { get; set; }
        public class UpdateBackupPlanShrinkRequestRule : TeaModel {
            /// <summary>
            /// <para>The backup type. Valid value: <b>COMPLETE</b>, which specifies a full backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("BackupType")]
            [Validation(Required=false)]
            public string BackupType { get; set; }

            /// <summary>
            /// <para>The ID of the destination region for geo-redundant backups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("DestinationRegionId")]
            [Validation(Required=false)]
            public string DestinationRegionId { get; set; }

            /// <summary>
            /// <para>The retention period of geo-redundant backups in days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("DestinationRetention")]
            [Validation(Required=false)]
            public long? DestinationRetention { get; set; }

            /// <summary>
            /// <para>Specifies whether the policy is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Disabled")]
            [Validation(Required=false)]
            public bool? Disabled { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable cross-region replication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DoCopy")]
            [Validation(Required=false)]
            public bool? DoCopy { get; set; }

            /// <summary>
            /// <para>The retention period of backups in days. The minimum value is 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Retention")]
            [Validation(Required=false)]
            public long? Retention { get; set; }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule-test-name</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>The backup policy. Valid format: I|{startTime}|{interval}. This format specifies that a backup job is executed at an interval of {interval} starting from {startTime}. Backup jobs for past time are not executed. If the previous backup job is not completed, the next backup job is not triggered. For example, I|1631685600|P1D specifies that a backup is performed every day starting from 2021-09-15 14:00:00.</para>
            /// <para>startTime: The start time of the backup. The value is a UNIX timestamp in seconds. interval: The ISO 8601 time interval. For example, PT1H specifies an interval of one hour. P1D specifies an interval of one day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>I|1631685600|P1D</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public string Schedule { get; set; }

        }

        /// <summary>
        /// <para>The backup policy. Valid format: <c>I|{startTime}|{interval}</c>. This format specifies that a backup job is executed at an interval of <c>{interval}</c> starting from <c>{startTime}</c>. Backup jobs for past time are not compensated. If the previous backup job is not completed, the next backup job is not triggered. For example, <c>I|1631685600|P1D</c> specifies that a backup is performed every day starting from 2021-09-15 14:00:00.</para>
        /// <list type="bullet">
        /// <item><description><b>startTime</b>: The start time of the backup. The value is a UNIX timestamp in seconds.</description></item>
        /// <item><description><b>interval</b>: The ISO 8601 time interval. For example, PT1H specifies an interval of one hour. P1D specifies an interval of one day.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>I|1602673264|P1D</para>
        /// </summary>
        [NameInMap("Schedule")]
        [Validation(Required=false)]
        public string Schedule { get; set; }

        /// <summary>
        /// <para>The type of the data source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS_FILE</b>: ECS files.</description></item>
        /// <item><description><b>OSS</b>: Alibaba Cloud OSS.</description></item>
        /// <item><description><b>NAS</b>: Alibaba Cloud NAS.</description></item>
        /// <item><description><b>OTS</b>: Alibaba Cloud Tablestore.</description></item>
        /// <item><description><b>UDM_ECS</b>: ECS instances.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ECS_FILE</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The throttling for backup traffic. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b>. Throttling helps you control the traffic of backup files during peak hours to prevent impacts on normal business. The format is <c>{start}|{end}|{bandwidth}</c>. Multiple throttling configurations are separated by vertical bars (|), and the configured time periods cannot overlap.</para>
        /// <list type="bullet">
        /// <item><description><b>start</b>: The start hour.</description></item>
        /// <item><description><b>end</b>: The end hour.</description></item>
        /// <item><description><b>bandwidth</b>: The bandwidth limit in KB/s.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0:24:5120</para>
        /// </summary>
        [NameInMap("SpeedLimit")]
        [Validation(Required=false)]
        public string SpeedLimit { get; set; }

        /// <summary>
        /// <para>Specifies whether to update the source paths when the source paths are empty. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: updates the source paths based on the paths defined in this operation.</description></item>
        /// <item><description>false: does not update the source paths. The backup continues based on the paths specified when the backup plan was created.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UpdatePaths")]
        [Validation(Required=false)]
        public bool? UpdatePaths { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-0006******q</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

    }

}
