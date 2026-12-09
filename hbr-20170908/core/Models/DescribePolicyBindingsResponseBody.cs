// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribePolicyBindingsResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The number of results returned per query. Valid values: 10 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The return message. &quot;successful&quot; is returned for successful requests, and specific error messages are returned for failed requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of policy and data source bindings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of policy bindings.</para>
        /// </summary>
        [NameInMap("PolicyBindings")]
        [Validation(Required=false)]
        public List<DescribePolicyBindingsResponseBodyPolicyBindings> PolicyBindings { get; set; }
        public class DescribePolicyBindingsResponseBodyPolicyBindings : TeaModel {
            /// <summary>
            /// <para>The advanced options.</para>
            /// </summary>
            [NameInMap("AdvancedOptions")]
            [Validation(Required=false)]
            public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptions AdvancedOptions { get; set; }
            public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptions : TeaModel {
                /// <summary>
                /// <para>The advanced options for large-scale file system backup.</para>
                /// </summary>
                [NameInMap("CommonFileSystemDetail")]
                [Validation(Required=false)]
                public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsCommonFileSystemDetail CommonFileSystemDetail { get; set; }
                public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsCommonFileSystemDetail : TeaModel {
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
                    /// <item><description><b>true</b>: Switches to a full backup upon failure.</description></item>
                    /// <item><description><b>false</b>: Does not switch to a full backup upon failure.</description></item>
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
                public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsCommonNasDetail CommonNasDetail { get; set; }
                public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsCommonNasDetail : TeaModel {
                    /// <summary>
                    /// <para>The backup client ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c-0001eg6mcvjs93f46s2d</para>
                    /// </summary>
                    [NameInMap("ClientId")]
                    [Validation(Required=false)]
                    public string ClientId { get; set; }

                    /// <summary>
                    /// <para>The client group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cl-000gkcofngi04j6k680a</para>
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
                    /// <item><description><b>true</b>: Switches to a full backup upon failure.</description></item>
                    /// <item><description><b>false</b>: Does not switch to a full backup upon failure.</description></item>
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
                public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsFileDetail FileDetail { get; set; }
                public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsFileDetail : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to use the advanced policy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: Used.</description></item>
                    /// <item><description><b>false</b>: Not used.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AdvPolicy")]
                    [Validation(Required=false)]
                    public bool? AdvPolicy { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable the Volume Shadow Copy Service (VSS) feature for Windows. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: Enabled.</description></item>
                    /// <item><description><b>false</b>: Disabled.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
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
                public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsOssDetail OssDetail { get; set; }
                public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsOssDetail : TeaModel {
                    /// <summary>
                    /// <para>Excludes archive objects from task statistics and failed file lists.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IgnoreArchiveObject")]
                    [Validation(Required=false)]
                    public bool? IgnoreArchiveObject { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to delete the inventory file after the backup. This parameter is valid only when an OSS inventory is used. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>NO_CLEANUP</b>: Does not delete the file.</description></item>
                    /// <item><description><b>DELETE_CURRENT</b>: Deletes the current file.</description></item>
                    /// <item><description><b>DELETE_CURRENT_AND_PREVIOUS</b>: Deletes all files.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DELETE_CURRENT_AND_PREVIOUS</para>
                    /// </summary>
                    [NameInMap("InventoryCleanupPolicy")]
                    [Validation(Required=false)]
                    public string InventoryCleanupPolicy { get; set; }

                    /// <summary>
                    /// <para>The name of the OSS inventory. If this value is not empty, the OSS inventory is used for performance tuning.</para>
                    /// <list type="bullet">
                    /// <item><description>We recommend that you use an inventory to improve incremental backup performance when backing up more than 100 million OSS objects. Storage fees generated by inventory files are charged separately by OSS.</description></item>
                    /// <item><description>It takes time to generate an OSS inventory file. Backups may fail before the inventory file is generated. You can wait for the next backup cycle.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>inventory_test</para>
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
                public DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsUdmDetail UdmDetail { get; set; }
                public class DescribePolicyBindingsResponseBodyPolicyBindingsAdvancedOptionsUdmDetail : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable application consistency. You can enable application consistency for snapshots only when all cloud disks are ESSDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AppConsistent")]
                    [Validation(Required=false)]
                    public bool? AppConsistent { get; set; }

                    /// <summary>
                    /// <para>The ID of the custom KMS key in the destination region. If this field is not empty and cross-region replication is enabled, this key is used to encrypt the cross-region replication data.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>4ed37b1e-da51-4187-aceb-9db4f9b7148b</para>
                    /// </summary>
                    [NameInMap("DestinationKmsKeyId")]
                    [Validation(Required=false)]
                    public string DestinationKmsKeyId { get; set; }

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
                    /// <para>Specifies whether to create an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: Creates an application-consistent snapshot.</description></item>
                    /// <item><description>false: Creates a file system-consistent snapshot.
                    /// Default value: true.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("EnableWriters")]
                    [Validation(Required=false)]
                    public bool? EnableWriters { get; set; }

                    /// <summary>
                    /// <para>The list of cloud disk IDs that do not need to be protected. This parameter is ignored if DiskIdList is not empty.</para>
                    /// </summary>
                    [NameInMap("ExcludeDiskIdList")]
                    [Validation(Required=false)]
                    public List<string> ExcludeDiskIdList { get; set; }

                    /// <summary>
                    /// <para>The path of the post-thaw script executed after creating an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/tmp/postscript.sh</para>
                    /// </summary>
                    [NameInMap("PostScriptPath")]
                    [Validation(Required=false)]
                    public string PostScriptPath { get; set; }

                    /// <summary>
                    /// <para>The path of the pre-freeze script executed before creating an application-consistent snapshot. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>.</para>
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
                    /// <para>Specifies whether to create a snapshot-consistent group. You can create a snapshot-consistent group only when all cloud disks are ESSDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SnapshotGroup")]
                    [Validation(Required=false)]
                    public bool? SnapshotGroup { get; set; }

                    /// <summary>
                    /// <para>The I/O freeze timeout period. Unit: seconds. This parameter is required only when <b>AppConsistent</b> is set to <b>true</b>. Default value: 30.</para>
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
            /// <para>Indicates whether the resource is automatically associated through the resource tags of the backup policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CreatedByTag")]
            [Validation(Required=false)]
            public bool? CreatedByTag { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1661399570</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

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
            /// <para>The cross-account backup type. Valid values: </para>
            /// <list type="bullet">
            /// <item><description>SELF_ACCOUNT: Same-account backup.</description></item>
            /// <item><description>CROSS_ACCOUNT: Cross-account backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CROSS_ACCOUNT</para>
            /// </summary>
            [NameInMap("CrossAccountType")]
            [Validation(Required=false)]
            public string CrossAccountType { get; set; }

            /// <summary>
            /// <para>The ID of the source account for cross-account backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1480************</para>
            /// </summary>
            [NameInMap("CrossAccountUserId")]
            [Validation(Required=false)]
            public long? CrossAccountUserId { get; set; }

            /// <summary>
            /// <para>The data source ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-8vb************5ly</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <para>Specifies whether the policy is disabled for the data source. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Disabled.</description></item>
            /// <item><description>false: Enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Disabled")]
            [Validation(Required=false)]
            public bool? Disabled { get; set; }

            /// <summary>
            /// <para>The file types to exclude from the backup. All files of these types are excluded. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b> or <b>File</b>. The value can be up to 255 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;<em>.doc&quot;,&quot;</em>.xltm&quot;]</para>
            /// </summary>
            [NameInMap("Exclude")]
            [Validation(Required=false)]
            public string Exclude { get; set; }

            /// <summary>
            /// <para>The matched tag rules.</para>
            /// </summary>
            [NameInMap("HitTags")]
            [Validation(Required=false)]
            public List<DescribePolicyBindingsResponseBodyPolicyBindingsHitTags> HitTags { get; set; }
            public class DescribePolicyBindingsResponseBodyPolicyBindingsHitTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag matching rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>EQUAL</b>: Matches both the tag key and the tag value.</description></item>
                /// <item><description><b>NOT</b>: Matches the tag key but not the tag value.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>EQUAL</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>prod</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The file types to include in the backup. All files of these types are backed up. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b> or <b>File</b>. The value can be up to 255 characters in length.</para>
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
            /// <para>po-000<b><b><b><b><b><b>eslc-i-uf6</b></b></b></b></b></b>y5g</para>
            /// </summary>
            [NameInMap("PolicyBindingDescription")]
            [Validation(Required=false)]
            public string PolicyBindingDescription { get; set; }

            /// <summary>
            /// <para>The policy binding ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pd-000************slc</para>
            /// </summary>
            [NameInMap("PolicyBindingId")]
            [Validation(Required=false)]
            public string PolicyBindingId { get; set; }

            /// <summary>
            /// <para>The policy ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>po-000************56y</para>
            /// </summary>
            [NameInMap("PolicyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The backup source.</para>
            /// <list type="bullet">
            /// <item><description>If <b>SourceType</b> is set to <b>OSS</b>, this parameter specifies the prefix to back up. If this parameter is not specified, the root directory of the entire bucket is backed up.</description></item>
            /// <item><description>If <b>SourceType</b> is set to <b>ECS_FILE</b> or <b>File</b>, this parameter specifies the file directory to back up. If this parameter is not specified, all directories are backed up.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>backup/</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The data source type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>UDM_ECS</b>: ECS instance backup.</description></item>
            /// <item><description><b>OSS</b>: OSS backup.</description></item>
            /// <item><description><b>NAS</b>: Alibaba Cloud NAS backup.</description></item>
            /// <item><description><b>COMMON_NAS</b>: On-premises NAS backup.</description></item>
            /// <item><description><b>ECS_FILE</b>: ECS File Backup Standard Edition.</description></item>
            /// <item><description><b>File</b>: On-premises file backup.</description></item>
            /// <item><description><b>COMMON_FILE_SYSTEM</b>: CPFS backup.</description></item>
            /// <item><description><b>OTS</b>: Tablestore backup.</description></item>
            /// <item><description><b>CPFS</b>: Agentless CPFS backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>UDM_ECS</para>
            /// </summary>
            [NameInMap("SourceType")]
            [Validation(Required=false)]
            public string SourceType { get; set; }

            /// <summary>
            /// <para>The backup traffic throttling. This parameter is required only when <b>SourceType</b> is set to <b>ECS_FILE</b> or <b>File</b>. The format is <c>{start}{end}{bandwidth}</c>. Multiple throttling configurations are separated by delimiters, and the configured time ranges cannot overlap.</para>
            /// <list type="bullet">
            /// <item><description><b>start</b>: The start hour.</description></item>
            /// <item><description><b>end</b>: The end hour.</description></item>
            /// <item><description><b>bandwidth</b>: The bandwidth limit, in KB/s.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0:24:10240</para>
            /// </summary>
            [NameInMap("SpeedLimit")]
            [Validation(Required=false)]
            public string SpeedLimit { get; set; }

            /// <summary>
            /// <para>The update time. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1653611573</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public long? UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5225929A-4EBD-55EE-9FE1-4A130E582A76</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Successful.</description></item>
        /// <item><description>false: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>38</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
