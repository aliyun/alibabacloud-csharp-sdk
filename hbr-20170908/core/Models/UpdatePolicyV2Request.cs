// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class UpdatePolicyV2Request : TeaModel {
        /// <summary>
        /// <para>The policy description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Perform a backup once every day at 10:00 AM, and configure a cross-region backup to Shanghai.</para>
        /// </summary>
        [NameInMap("PolicyDescription")]
        [Validation(Required=false)]
        public string PolicyDescription { get; set; }

        /// <summary>
        /// <para>The policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>po-000************viy</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public string PolicyId { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Daily backup + cross-region backup</para>
        /// </summary>
        [NameInMap("PolicyName")]
        [Validation(Required=false)]
        public string PolicyName { get; set; }

        /// <summary>
        /// <para>The list of policy rules.</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public List<UpdatePolicyV2RequestRules> Rules { get; set; }
        public class UpdatePolicyV2RequestRules : TeaModel {
            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b>. The number of days after which backups are transitioned to archive storage. Unit: days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>90</para>
            /// </summary>
            [NameInMap("ArchiveDays")]
            [Validation(Required=false)]
            public long? ArchiveDays { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>BACKUP</b>. The backup type. A value of <b>COMPLETE</b> indicates a full backup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("BackupType")]
            [Validation(Required=false)]
            public string BackupType { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b>. The number of days after which backups are transitioned to cold archive storage. Unit: days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>365</para>
            /// </summary>
            [NameInMap("ColdArchiveDays")]
            [Validation(Required=false)]
            public long? ColdArchiveDays { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TAG</b>. The data source filtering rules.</para>
            /// </summary>
            [NameInMap("DataSourceFilters")]
            [Validation(Required=false)]
            public List<UpdatePolicyV2RequestRulesDataSourceFilters> DataSourceFilters { get; set; }
            public class UpdatePolicyV2RequestRulesDataSourceFilters : TeaModel {
                /// <summary>
                /// <para>The account scope to which the policy applies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SPECIFIED_ACCOUNT</para>
                /// </summary>
                [NameInMap("AccountScope")]
                [Validation(Required=false)]
                public string AccountScope { get; set; }

                /// <summary>
                /// <para>The list of account information in the data source filtering conditions.</para>
                /// </summary>
                [NameInMap("Accounts")]
                [Validation(Required=false)]
                public List<UpdatePolicyV2RequestRulesDataSourceFiltersAccounts> Accounts { get; set; }
                public class UpdatePolicyV2RequestRulesDataSourceFiltersAccounts : TeaModel {
                    /// <summary>
                    /// <para>The name of the RAM role created in the account that owns the resources to be backed up.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hbrcrossrole</para>
                    /// </summary>
                    [NameInMap("CrossAccountRoleName")]
                    [Validation(Required=false)]
                    public string CrossAccountRoleName { get; set; }

                    /// <summary>
                    /// <para>The account association type, which is used to distinguish between the current account and cross-account scenarios.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CROSS_ACCOUNT_BY_RD</para>
                    /// </summary>
                    [NameInMap("CrossAccountType")]
                    [Validation(Required=false)]
                    public string CrossAccountType { get; set; }

                    /// <summary>
                    /// <para>The Alibaba Cloud account ID of the account that owns the resources to be backed up.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567890123456</para>
                    /// </summary>
                    [NameInMap("CrossAccountUserId")]
                    [Validation(Required=false)]
                    public long? CrossAccountUserId { get; set; }

                }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b></para>
                /// </summary>
                [NameInMap("DataSourceIds")]
                [Validation(Required=false)]
                [Obsolete]
                public List<string> DataSourceIds { get; set; }

                /// <summary>
                /// <para>The data source type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>UDM_ECS</b>: ECS instance backup. This data source type is supported only when <b>RuleType</b> is set to <b>UDM_ECS_ONLY</b>.</description></item>
                /// <item><description><b>OSS</b>: OSS backup. This data source type is supported only when <b>RuleType</b> is set to <b>STANDARD</b>.</description></item>
                /// <item><description><b>NAS</b>: Alibaba Cloud NAS backup. This data source type is supported only when <b>RuleType</b> is set to <b>STANDARD</b>.</description></item>
                /// <item><description><b>ECS_FILE</b>: ECS File Backup Standard Edition. This data source type is supported only when <b>RuleType</b> is set to <b>STANDARD</b>.</description></item>
                /// <item><description><b>OTS</b>: Tablestore backup. This data source type is supported only when <b>RuleType</b> is set to <b>STANDARD</b>.</description></item>
                /// <item><description><b>CPFS</b>: agentless CPFS backup. This data source type is supported only when <b>RuleType</b> is set to <b>STANDARD</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>UDM_ECS</para>
                /// </summary>
                [NameInMap("SourceType")]
                [Validation(Required=false)]
                public string SourceType { get; set; }

            }

            /// <summary>
            /// <para>This parameter is required only when <b>PolicyType</b> is set to <b>UDM_ECS_ONLY</b> and <b>RuleType</b> is set to <b>SECURITY</b>. Specifies whether to enable backup locking.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Immutable")]
            [Validation(Required=false)]
            public bool? Immutable { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain at least one backup version. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: do not retain.</description></item>
            /// <item><description>1: retain.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("KeepLatestSnapshots")]
            [Validation(Required=false)]
            public long? KeepLatestSnapshots { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>REPLICATION</b>. The ID of the destination region for replication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("ReplicationRegionId")]
            [Validation(Required=false)]
            public string ReplicationRegionId { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b> or <b>REPLICATION</b>.</para>
            /// <list type="bullet">
            /// <item><description>If <b>RuleType</b> is set to <b>TRANSITION</b>: the retention period of backups. The minimum value is 1. Unit: days.</description></item>
            /// <item><description>If <b>RuleType</b> is set to <b>REPLICATION</b>: the retention period for cross-region backups. The minimum value is 1. Unit: days.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Retention")]
            [Validation(Required=false)]
            public long? Retention { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b>. The special retention rules.</para>
            /// </summary>
            [NameInMap("RetentionRules")]
            [Validation(Required=false)]
            public List<UpdatePolicyV2RequestRulesRetentionRules> RetentionRules { get; set; }
            public class UpdatePolicyV2RequestRulesRetentionRules : TeaModel {
                /// <summary>
                /// <para>The special retention rule type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>WEEKLY</b>: weekly backup.</description></item>
                /// <item><description><b>MONTHLY</b>: monthly backup.</description></item>
                /// <item><description><b>YEARLY</b>: yearly backup.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>YEARLY</para>
                /// </summary>
                [NameInMap("AdvancedRetentionType")]
                [Validation(Required=false)]
                public string AdvancedRetentionType { get; set; }

                /// <summary>
                /// <para>The special retention period for the backup. The minimum value is 1. Unit: days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>365</para>
                /// </summary>
                [NameInMap("Retention")]
                [Validation(Required=false)]
                public long? Retention { get; set; }

                /// <summary>
                /// <para>The sequence number of the backup to which the rule applies. Currently, only the first backup is supported. Set the value to 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("WhichSnapshot")]
                [Validation(Required=false)]
                public long? WhichSnapshot { get; set; }

            }

            /// <summary>
            /// <para>The rule ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule-000************rof</para>
            /// </summary>
            [NameInMap("RuleId")]
            [Validation(Required=false)]
            public string RuleId { get; set; }

            /// <summary>
            /// <para>The rule type. Each policy must contain at least one <b>BACKUP</b> rule and exactly one <b>TRANSITION</b> rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>BACKUP</b>: backup rule.</description></item>
            /// <item><description><b>TRANSITION</b>: lifecycle rule.</description></item>
            /// <item><description><b>REPLICATION</b>: replication rule.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>BACKUP</para>
            /// </summary>
            [NameInMap("RuleType")]
            [Validation(Required=false)]
            public string RuleType { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>BACKUP</b>. The backup schedule. Valid formats:</para>
            /// <list type="bullet">
            /// <item><description><para><c>I|{startTime}|{interval}</c>: executes a backup job at an interval of {interval} starting from {startTime}. For example, <c>I|1631685600|P1D</c> indicates that a backup is executed every day starting from 14:00:00 on September 15, 2021.</para>
            /// <list type="bullet">
            /// <item><description>startTime: the start time of the backup. It is a UNIX timestamp in seconds.</description></item>
            /// <item><description>interval: the ISO 8601 time interval. For example, <c>PT1H</c> indicates an interval of one hour, and <c>P1D</c> indicates an interval of one day.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para><c>C|{startTime}|{crontab}</c>: executes a backup job based on the {crontab} expression starting from {startTime}. For example, <c>C|1631685600|0 0 2 ? * 3,5,7</c> indicates that a backup is executed at 02:00:00 every Tuesday, Thursday, and Saturday starting from 14:00:00 on September 15, 2021.</para>
            /// <list type="bullet">
            /// <item><description>startTime: the start time of the backup. It is a UNIX timestamp in seconds.</description></item>
            /// <item><description>crontab: the crontab expression. For example, <c>0 0 2 ? * 3,5,7</c> indicates 02:00:00 every Tuesday, Thursday, and Saturday.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <para>Missed backup jobs are not compensated. If the previous backup job is not completed, the next backup job is not triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>I|1648647166|P1D</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public string Schedule { get; set; }

            /// <summary>
            /// <para>This parameter is required only when <b>RuleType</b> is set to <b>TAG</b>. The resource tag filtering rules.</para>
            /// </summary>
            [NameInMap("TagFilters")]
            [Validation(Required=false)]
            public List<UpdatePolicyV2RequestRulesTagFilters> TagFilters { get; set; }
            public class UpdatePolicyV2RequestRulesTagFilters : TeaModel {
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
                /// <item><description><b>EQUAL</b>: matches both the tag key and the tag value.</description></item>
                /// <item><description><b>NOT</b>: matches the tag key but not the tag value.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>EQUAL</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>The tag value. An empty value indicates any value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>prod</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>This parameter is required only when RuleType is set to BACKUP. The backup vault ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v-0001************aseg</para>
            /// </summary>
            [NameInMap("VaultId")]
            [Validation(Required=false)]
            public string VaultId { get; set; }

        }

    }

}
