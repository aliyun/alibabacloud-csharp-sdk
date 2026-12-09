// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class CreateBackupJobRequest : TeaModel {
        /// <summary>
        /// <para>The backup type. This parameter is required when SourceType is set to UDM_ECS. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>COMPLETE</b>: full backup.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>COMPLETE</para>
        /// </summary>
        [NameInMap("BackupType")]
        [Validation(Required=false)]
        public string BackupType { get; set; }

        /// <summary>
        /// <para>Not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>Not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ContainerClusterId")]
        [Validation(Required=false)]
        public string ContainerClusterId { get; set; }

        /// <summary>
        /// <para>Not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ContainerResources")]
        [Validation(Required=false)]
        public string ContainerResources { get; set; }

        /// <summary>
        /// <para>The name of the RAM role created in the original account for the cross-account backup managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BackupRole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The cross-account backup type. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>SELF_ACCOUNT: backup within the current account.</description></item>
        /// <item><description>CROSS_ACCOUNT: cross-account backup.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SELF_ACCOUNT</para>
        /// </summary>
        [NameInMap("CrossAccountType")]
        [Validation(Required=false)]
        public string CrossAccountType { get; set; }

        /// <summary>
        /// <para>The ID of the original account for the cross-account backup managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>158975xxxxxx4625</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

        /// <summary>
        /// <para>The details of the backup job. This parameter is required when <b>SourceType</b> is set to <b>UDM_ECS</b>.
        /// The value is a JSON character string.</para>
        /// <list type="bullet">
        /// <item><description>doCopy: Specifies whether to enable cross-region replication.</description></item>
        /// <item><description>destinationRegionId: The destination region for cross-region replication.</description></item>
        /// <item><description>destinationRetention: The retention period of copy backup points for cross-region replication.</description></item>
        /// <item><description>diskIdList: The IDs of the cloud disks to be backed up. If this parameter is left empty, all cloud disks are backed up.</description></item>
        /// <item><description>snapshotGroup: Specifies whether to use a consistent snapshot group. This takes effect only when all cloud disks of the instance are ESSDs.</description></item>
        /// <item><description>appConsistent: Specifies whether to enable application consistency. This parameter must be used together with the preScriptPath and postScriptPath parameters.</description></item>
        /// <item><description>preScriptPath: The path of the pre-freeze script.</description></item>
        /// <item><description>postScriptPath: The path of the post-thaw script.</description></item>
        /// <item><description>enableWriters: This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Specifies whether to configure the Settings for application-consistent snapshots. Default value: true.<list type="bullet">
        /// <item><description>true: creates an application-consistent snapshot.</description></item>
        /// <item><description>false: creates a file system-consistent snapshot.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>enableFsFreeze: This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Specifies whether to use the FsFreeze mechanism of Linux to ensure read consistency of the file system before an application-consistent snapshot is created. Default value: true.</description></item>
        /// <item><description>timeoutSeconds: This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. The I/O freeze timeout period. Default value: 30. Unit: seconds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;doCopy&quot;: false,
        ///     &quot;destinationRegionId&quot;: &quot;&quot;,
        ///     &quot;destinationRetention&quot;: null,
        ///     &quot;diskIdList&quot;: [],
        ///     &quot;snapshotGroup&quot;: false,
        ///     &quot;appConsistent&quot;: false,
        ///     &quot;enableWriters&quot;: true,
        ///     &quot;preScriptPath&quot;: &quot;&quot;,
        ///     &quot;postScriptPath&quot;: &quot;&quot;,
        ///     &quot;enableFsFreeze&quot;: true,
        ///     &quot;timeoutInSeconds&quot;: 60
        /// }</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public Dictionary<string, object> Detail { get; set; }

        /// <summary>
        /// <para>The paths to be excluded from the backup. All files in the specified paths are not backed up. This parameter does not take effect when <b>SourceType</b> is set to <b>UDM_ECS</b>. The value can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/var&quot;, &quot;/proc&quot;]</para>
        /// </summary>
        [NameInMap("Exclude")]
        [Validation(Required=false)]
        public string Exclude { get; set; }

        /// <summary>
        /// <para>The paths to be backed up. All files in the specified paths are backed up. This parameter does not take effect when <b>SourceType</b> is set to <b>UDM_ECS</b>. The value can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/home/alice/<em>.pdf&quot;, &quot;/home/bob/</em>.txt&quot;]</para>
        /// </summary>
        [NameInMap("Include")]
        [Validation(Required=false)]
        public string Include { get; set; }

        /// <summary>
        /// <para>Set this parameter to false or leave it empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InitiatedByAck")]
        [Validation(Required=false)]
        public bool? InitiatedByAck { get; set; }

        /// <summary>
        /// <para>The ECS instance ID. This parameter is required when <b>SourceType</b> is set to <b>UDM_ECS</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1xxxxxxxxxxxxxxysm</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the backup job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>k8s-backup-infra-20220131150046-hbr</para>
        /// </summary>
        [NameInMap("JobName")]
        [Validation(Required=false)]
        public string JobName { get; set; }

        /// <summary>
        /// <para>Not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Options")]
        [Validation(Required=false)]
        public string Options { get; set; }

        /// <summary>
        /// <para>The retention period of the backup. Unit: days. Valid values: 1 to 364635, which is approximately 999 years. A value of -1 indicates that the backup never expires. If you set this parameter to 0 or other invalid values, the request is rejected and a BadRequest error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("Retention")]
        [Validation(Required=false)]
        public long? Retention { get; set; }

        /// <summary>
        /// <para>The type of the data source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>UDM_ECS</b>: full backup of an ECS instance.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UDM_ECS</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The throttling for backup traffic. This parameter does not take effect when <b>SourceType</b> is set to <b>UDM_ECS</b>. The format is <c>{start}|{end}|{bandwidth}</c>. Separate multiple throttling configurations with vertical bars (|). The time periods of different configurations cannot overlap.</para>
        /// <list type="bullet">
        /// <item><description><b>start</b>: The start hour.</description></item>
        /// <item><description><b>end</b>: The end hour.</description></item>
        /// <item><description><b>bandwidth</b>: The bandwidth limit. Unit: KB/s.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0|24|1024</para>
        /// </summary>
        [NameInMap("SpeedLimit")]
        [Validation(Required=false)]
        public string SpeedLimit { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault.
        /// This parameter is not required when SourceType is set to UDM_ECS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-000xxxxxxxxxxxxxxy1v</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

    }

}
