// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class CreatePolicyBindingsRequest : TeaModel {
        /// <summary>
        /// <para>The policy binding list.</para>
        /// </summary>
        [NameInMap("PolicyBindingList")]
        [Validation(Required=false)]
        public List<CreatePolicyBindingsRequestPolicyBindingList> PolicyBindingList { get; set; }
        public class CreatePolicyBindingsRequestPolicyBindingList : TeaModel {
            /// <summary>
            /// <para>The advanced options.</para>
            /// </summary>
            [NameInMap("AdvancedOptions")]
            [Validation(Required=false)]
            public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptions AdvancedOptions { get; set; }
            public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptions : TeaModel {
                /// <summary>
                /// <para>The advanced options for CPFS backup.</para>
                /// </summary>
                [NameInMap("CommonFileSystemDetail")]
                [Validation(Required=false)]
                public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsCommonFileSystemDetail CommonFileSystemDetail { get; set; }
                public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsCommonFileSystemDetail : TeaModel {
                    /// <summary>
                    /// <para>The sub-task slice size (number of files).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100000</para>
                    /// </summary>
                    [NameInMap("FetchSliceSize")]
                    [Validation(Required=false)]
                    public long? FetchSliceSize { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to switch to a full backup when an incremental backup fails. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: switches to a full backup upon failure.</description></item>
                    /// <item><description><b>false</b>: does not switch to a full backup upon failure.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("FullOnIncrementFail")]
                    [Validation(Required=false)]
                    public bool? FullOnIncrementFail { get; set; }

                }

                /// <summary>
                /// <para>The advanced options for on-premises NAS backup.</para>
                /// </summary>
                [NameInMap("CommonNasDetail")]
                [Validation(Required=false)]
                public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsCommonNasDetail CommonNasDetail { get; set; }
                public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsCommonNasDetail : TeaModel {
                    /// <summary>
                    /// <para>The ID of the backup client group. For on-premises NAS backup, a client is selected from the backup client group to perform the backup.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cl-000**************ggu</para>
                    /// </summary>
                    [NameInMap("ClusterId")]
                    [Validation(Required=false)]
                    public string ClusterId { get; set; }

                    /// <summary>
                    /// <para>The sub-task slice size (number of files).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100000</para>
                    /// </summary>
                    [NameInMap("FetchSliceSize")]
                    [Validation(Required=false)]
                    public long? FetchSliceSize { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to switch to a full backup when an incremental backup fails. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: switches to a full backup upon failure.</description></item>
                    /// <item><description><b>false</b>: does not switch to a full backup upon failure.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("FullOnIncrementFail")]
                    [Validation(Required=false)]
                    public bool? FullOnIncrementFail { get; set; }

                }

                /// <summary>
                /// <para>The advanced options for file backup.</para>
                /// </summary>
                [NameInMap("FileDetail")]
                [Validation(Required=false)]
                public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsFileDetail FileDetail { get; set; }
                public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsFileDetail : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to use the advanced policy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: used.</description></item>
                    /// <item><description><b>false</b>: not used.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("AdvPolicy")]
                    [Validation(Required=false)]
                    public bool? AdvPolicy { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable the Volume Shadow Copy Service (VSS) feature for Windows. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: enabled.</description></item>
                    /// <item><description><b>false</b>: disabled.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("UseVSS")]
                    [Validation(Required=false)]
                    public bool? UseVSS { get; set; }

                }

                /// <summary>
                /// <para>The advanced options for OSS backup.</para>
                /// </summary>
                [NameInMap("OssDetail")]
                [Validation(Required=false)]
                public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsOssDetail OssDetail { get; set; }
                public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsOssDetail : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to ignore archived objects in task statistics and failed file lists.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IgnoreArchiveObject")]
                    [Validation(Required=false)]
                    public bool? IgnoreArchiveObject { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to delete the inventory files after backup. This parameter takes effect only when an OSS inventory is used. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>NO_CLEANUP</b>: does not delete the files.</description></item>
                    /// <item><description><b>DELETE_CURRENT</b>: deletes the current file.</description></item>
                    /// <item><description><b>DELETE_CURRENT_AND_PREVIOUS</b>: deletes all files.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NO_CLEANUP</para>
                    /// </summary>
                    [NameInMap("InventoryCleanupPolicy")]
                    [Validation(Required=false)]
                    public string InventoryCleanupPolicy { get; set; }

                    /// <summary>
                    /// <para>The name of the OSS inventory. If this value is not empty, the OSS inventory is used for performance tuning.</para>
                    /// <list type="bullet">
                    /// <item><description>Use an inventory to improve incremental backup performance when backing up more than 100 million OSS objects. Storage fees generated by the inventory files are charged separately by OSS.</description></item>
                    /// <item><description>Generating OSS inventory files takes time. Backups may fail before the generation is complete. Wait for the next backup cycle.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oss-inventory-default</para>
                    /// </summary>
                    [NameInMap("InventoryId")]
                    [Validation(Required=false)]
                    public string InventoryId { get; set; }

                }

                /// <summary>
                /// <para>The advanced options for ECS instance backup.</para>
                /// </summary>
                [NameInMap("UdmDetail")]
                [Validation(Required=false)]
                public CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsUdmDetail UdmDetail { get; set; }
                public class CreatePolicyBindingsRequestPolicyBindingListAdvancedOptionsUdmDetail : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable application consistency. Application-consistent snapshots can be created only when all cloud disks are ESSDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AppConsistent")]
                    [Validation(Required=false)]
                    public bool? AppConsistent { get; set; }

                    /// <summary>
                    /// <para>The list of cloud disk IDs to be protected. This value is empty when all cloud disks are protected.</para>
                    /// </summary>
                    [NameInMap("DiskIdList")]
                    [Validation(Required=false)]
                    public List<string> DiskIdList { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to use the Linux FsFreeze mechanism to ensure read consistency of the file system before creating an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Default value: true.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("EnableFsFreeze")]
                    [Validation(Required=false)]
                    public bool? EnableFsFreeze { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable application-consistent snapshots. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: creates application-consistent snapshots.</description></item>
                    /// <item><description>false: creates file system-consistent snapshots.</description></item>
                    /// </list>
                    /// <para>Default value: true.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("EnableWriters")]
                    [Validation(Required=false)]
                    public bool? EnableWriters { get; set; }

                    /// <summary>
                    /// <para>The list of cloud disk IDs that do not need to be protected. This parameter is ignored when DiskIdList is not empty.</para>
                    /// </summary>
                    [NameInMap("ExcludeDiskIdList")]
                    [Validation(Required=false)]
                    public List<string> ExcludeDiskIdList { get; set; }

                    /// <summary>
                    /// <para>The path of the post-thaw script to be executed after creating an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/tmp/postscript.sh</para>
                    /// </summary>
                    [NameInMap("PostScriptPath")]
                    [Validation(Required=false)]
                    public string PostScriptPath { get; set; }

                    /// <summary>
                    /// <para>The path of the pre-freeze script to be executed before creating an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/tmp/prescript.sh</para>
                    /// </summary>
                    [NameInMap("PreScriptPath")]
                    [Validation(Required=false)]
                    public string PreScriptPath { get; set; }

                    /// <summary>
                    /// <para>The name of the RAM role configured for creating application-consistent snapshots. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AliyunECSInstanceForHbrRole</para>
                    /// </summary>
                    [NameInMap("RamRoleName")]
                    [Validation(Required=false)]
                    public string RamRoleName { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to create a snapshot-consistent group. A snapshot-consistent group can be created only when all cloud disks are ESSDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SnapshotGroup")]
                    [Validation(Required=false)]
                    public bool? SnapshotGroup { get; set; }

                    /// <summary>
                    /// <para>The I/O freeze timeout period, in seconds. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Default value: 30.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>30</para>
                    /// </summary>
                    [NameInMap("TimeoutInSeconds")]
                    [Validation(Required=false)]
                    public long? TimeoutInSeconds { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the RAM role created in the source account for cross-account backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hbrcrossrole</para>
            /// </summary>
            [NameInMap("CrossAccountRoleName")]
            [Validation(Required=false)]
            public string CrossAccountRoleName { get; set; }

            /// <summary>
            /// <para>The cross-account backup type. Default value: SELF_ACCOUNT. Valid values: </para>
            /// <list type="bullet">
            /// <item><description><b>SELF_ACCOUNT</b>: current account backup.</description></item>
            /// <item><description><b>CROSS_ACCOUNT</b>: cross-account backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SELF_ACCOUNT</para>
            /// </summary>
            [NameInMap("CrossAccountType")]
            [Validation(Required=false)]
            public string CrossAccountType { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud UID of the source account used for cross-account backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>144**********732</para>
            /// </summary>
            [NameInMap("CrossAccountUserId")]
            [Validation(Required=false)]
            public long? CrossAccountUserId { get; set; }

            /// <summary>
            /// <para>The data source ID. The meaning varies based on the <b>SourceType</b> field:</para>
            /// <list type="bullet">
            /// <item><description><b>UDM_ECS</b>: the ECS instance ID.</description></item>
            /// <item><description><b>OSS</b>: the OSS bucket name.</description></item>
            /// <item><description><b>NAS</b>: the NAS file system ID.</description></item>
            /// <item><description><b>COMMON_NAS</b>: the on-premises NAS instance ID.</description></item>
            /// <item><description><b>ECS_FILE</b>: the ECS instance ID.</description></item>
            /// <item><description><b>File</b>: the Cloud Backup client ID.</description></item>
            /// <item><description><b>COMMON_FILE_SYSTEM</b>: the data source ID of Cloud Paralleled File System (CPFS) with agent-based backup.</description></item>
            /// <item><description><b>CPFS</b>: the file system ID of CPFS with agentless backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>i-bp1************dl8</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <para>Specifies whether the policy is suspended for the data source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Suspended.</description></item>
            /// <item><description>false: Not suspended.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Disabled")]
            [Validation(Required=false)]
            public string Disabled { get; set; }

            /// <summary>
            /// <para>The file types to exclude from backup. This parameter can be configured when <b>SourceType</b> is set to <b>ECS_FILE</b>, <b>File</b>, <b>NAS</b>, <b>COMMON_NAS</b>, <b>COMMON_FILE_SYSTEM</b>, or <b>CPFS</b>. No files of the specified types are backed up. The value can be up to 255 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;<em>.doc&quot;,&quot;</em>.xltm&quot;]</para>
            /// </summary>
            [NameInMap("Exclude")]
            [Validation(Required=false)]
            public string Exclude { get; set; }

            /// <summary>
            /// <para>The file types to back up. This parameter can be configured when <b>SourceType</b> is set to <b>ECS_FILE</b>, <b>File</b>, <b>NAS</b>, <b>COMMON_NAS</b>, <b>COMMON_FILE_SYSTEM</b>, or <b>CPFS</b>. All files of the specified types are backed up. The value can be up to 255 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;<em>.doc&quot;,&quot;</em>.xltm&quot;]</para>
            /// </summary>
            [NameInMap("Include")]
            [Validation(Required=false)]
            public string Include { get; set; }

            /// <summary>
            /// <para>The description of the policy binding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a description of the policy binding</para>
            /// </summary>
            [NameInMap("PolicyBindingDescription")]
            [Validation(Required=false)]
            public string PolicyBindingDescription { get; set; }

            /// <summary>
            /// <para>The source path or object. The meaning varies based on the <b>SourceType</b> value:</para>
            /// <list type="bullet">
            /// <item><description><b>OSS</b>: the prefix to back up. If not specified, the root directory of the entire bucket is backed up. Only a single prefix is supported. To back up objects starting with the data prefix, enter data instead of /data.</description></item>
            /// <item><description><b>ECS_FILE</b>: the file directories to back up. If not specified, all directories are backed up. Multiple directories can be specified at the same time. To back up files in the /a and /b paths, enter [&quot;/a&quot;, &quot;/b&quot;].</description></item>
            /// <item><description><b>File</b>: the file directories to back up. If not specified, all directories are backed up. Multiple directories can be specified at the same time. To back up files in the /a and /b directories, enter [&quot;/a&quot;, &quot;/b&quot;].</description></item>
            /// <item><description><b>COMMON_FILE_SYSTEM</b>: required. The backup paths. Multiple paths can be specified at the same time. To back up the /a and /b paths, enter [&quot;/a&quot;, &quot;/b&quot;]. To back up the root path, enter [&quot;/&quot;].</description></item>
            /// <item><description><b>COMMON_NAS</b>: required. The backup path. Only a single path is supported. To back up the /a path, enter [&quot;/a&quot;]. To back up the root path, enter [&quot;/&quot;].</description></item>
            /// <item><description><b>NAS</b>: required. The backup path. Only a single path is supported. To back up the /a path, enter /a. To back up the root path, enter /.</description></item>
            /// <item><description><b>OTS</b>: the list of data tables to back up. If not specified, all data tables are backed up. Multiple data tables can be specified at the same time. To back up data table a and data table b, enter [&quot;a&quot;, &quot;b&quot;].</description></item>
            /// <item><description><b>CPFS</b>: required. The backup paths. Multiple paths can be specified at the same time. To back up the /a and /b paths, enter [&quot;/a&quot;, &quot;/b&quot;]. To back up the root path, enter [&quot;/&quot;].</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>/src</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The data source type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>UDM_ECS</b>: ECS instance backup.</description></item>
            /// <item><description><b>OSS</b>: OSS backup.</description></item>
            /// <item><description><b>NAS</b>: NAS backup.</description></item>
            /// <item><description><b>COMMON_NAS</b>: on-premises NAS backup.</description></item>
            /// <item><description><b>ECS_FILE</b>: ECS File Backup Standard Edition.</description></item>
            /// <item><description><b>File</b>: on-premises file backup.</description></item>
            /// <item><description><b>COMMON_FILE_SYSTEM</b>: CPFS agent-based backup.</description></item>
            /// <item><description><b>OTS</b>: Tablestore backup.</description></item>
            /// <item><description><b>CPFS</b>: CPFS agentless backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>UDM_ECS</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The backup traffic throttling. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b> or <b>File</b>. The format is <c>{start}{end}{bandwidth}</c>. Multiple throttling configurations are separated, and the configured time periods must not overlap.</para>
            /// <list type="bullet">
            /// <item><description><b>start</b>: the start hour.</description></item>
            /// <item><description><b>end</b>: the end hour.</description></item>
            /// <item><description><b>bandwidth</b>: the bandwidth limit, in KB/s.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0:24:1024</para>
            /// </summary>
            [NameInMap("SpeedLimit")]
            [Validation(Required=false)]
            public string SpeedLimit { get; set; }

        }

        /// <summary>
        /// <para>The policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>po-000************8ep</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public string PolicyId { get; set; }

    }

}
