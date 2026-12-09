// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribePoliciesV2ResponseBody : TeaModel {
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
        /// <para>The maximum number of entries to return for a single request.</para>
        /// <para>Valid values: 10 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The return message. If the request is successful, &quot;successful&quot; is returned. If an error occurs, the corresponding error message is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of policies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of policies.</para>
        /// </summary>
        [NameInMap("Policies")]
        [Validation(Required=false)]
        public List<DescribePoliciesV2ResponseBodyPolicies> Policies { get; set; }
        public class DescribePoliciesV2ResponseBodyPolicies : TeaModel {
            /// <summary>
            /// <para>The user business status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVE</para>
            /// </summary>
            [NameInMap("BusinessStatus")]
            [Validation(Required=false)]
            public string BusinessStatus { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1650248136</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The number of data sources bound to the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PolicyBindingCount")]
            [Validation(Required=false)]
            public long? PolicyBindingCount { get; set; }

            /// <summary>
            /// <para>The description of the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Back up data at 10:00 AM every day and replicate it to Shanghai</para>
            /// </summary>
            [NameInMap("PolicyDescription")]
            [Validation(Required=false)]
            public string PolicyDescription { get; set; }

            /// <summary>
            /// <para>The ID of the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>po-000************bkz</para>
            /// </summary>
            [NameInMap("PolicyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The Policy Name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily backup + geo-redundancy</para>
            /// </summary>
            [NameInMap("PolicyName")]
            [Validation(Required=false)]
            public string PolicyName { get; set; }

            /// <summary>
            /// <para>The policy type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>STANDARD</b>: general backup policy, which supports backing up data sources other than ECS instances</description></item>
            /// <item><description><b>UDM_ECS_ONLY</b>: ECS instance backup policy, which supports backing up only ECS instances</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

            /// <summary>
            /// <para>The list of policy rules.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<DescribePoliciesV2ResponseBodyPoliciesRules> Rules { get; set; }
            public class DescribePoliciesV2ResponseBodyPoliciesRules : TeaModel {
                /// <summary>
                /// <para>The period after which backups are archived. This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b>. Unit: days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("ArchiveDays")]
                [Validation(Required=false)]
                public long? ArchiveDays { get; set; }

                /// <summary>
                /// <para>The backup type. This parameter is required only when <b>RuleType</b> is set to <b>BACKUP</b>. Set the value to <b>COMPLETE</b>, which indicates full backup.</para>
                /// 
                /// <b>Example:</b>
                /// <para>COMPLETE</para>
                /// </summary>
                [NameInMap("BackupType")]
                [Validation(Required=false)]
                public string BackupType { get; set; }

                /// <summary>
                /// <para>The data source filtering rules. This parameter is required only when <b>RuleType</b> is set to <b>TAG</b>.</para>
                /// </summary>
                [NameInMap("DataSourceFilters")]
                [Validation(Required=false)]
                public List<DescribePoliciesV2ResponseBodyPoliciesRulesDataSourceFilters> DataSourceFilters { get; set; }
                public class DescribePoliciesV2ResponseBodyPoliciesRulesDataSourceFilters : TeaModel {
                    /// <summary>
                    /// <para>The scope of accounts to which the policy applies.</para>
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
                    public List<DescribePoliciesV2ResponseBodyPoliciesRulesDataSourceFiltersAccounts> Accounts { get; set; }
                    public class DescribePoliciesV2ResponseBodyPoliciesRulesDataSourceFiltersAccounts : TeaModel {
                        /// <summary>
                        /// <para>The name of the RAM role created in the account whose resources need to be backed up.</para>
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
                        /// <para>The Alibaba Cloud account ID of the account whose resources need to be backed up.</para>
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
                    /// <item><description><b>UDM_ECS</b>: ECS instance backup</description></item>
                    /// <item><description><b>OSS</b>: OSS backup</description></item>
                    /// <item><description><b>NAS</b>: NAS backup</description></item>
                    /// <item><description><b>ECS_FILE</b>: ECS File Backup Standard Edition</description></item>
                    /// <item><description><b>OTS</b>: Tablestore backup</description></item>
                    /// <item><description><b>CPFS</b>: agentless CPFS backup</description></item>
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
                /// <para>Specifies whether to enable backup locking. This field is valid only when <b>PolicyType</b> is set to <b>UDM_ECS_ONLY</b>.</para>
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
                /// <item><description><b>0</b>: no</description></item>
                /// <item><description><b>1</b>: yes</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("KeepLatestSnapshots")]
                [Validation(Required=false)]
                public long? KeepLatestSnapshots { get; set; }

                /// <summary>
                /// <para>The ID of the destination region for replication. This parameter is required only when <b>RuleType</b> is set to <b>REPLICATION</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("ReplicationRegionId")]
                [Validation(Required=false)]
                public string ReplicationRegionId { get; set; }

                /// <summary>
                /// <para>The retention period. This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b> or <b>REPLICATION</b>.</para>
                /// <list type="bullet">
                /// <item><description>If <b>RuleType</b> is set to <b>TRANSITION</b>, this parameter specifies the backup retention period. The minimum value is 1, in days.</description></item>
                /// <item><description>If <b>RuleType</b> is set to <b>REPLICATION</b>, this parameter specifies the geo-redundancy retention period. The minimum value is 1, in days.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>7</para>
                /// </summary>
                [NameInMap("Retention")]
                [Validation(Required=false)]
                public long? Retention { get; set; }

                /// <summary>
                /// <para>The list of special retention rules. This parameter is required only when <b>RuleType</b> is set to <b>TRANSITION</b>.</para>
                /// </summary>
                [NameInMap("RetentionRules")]
                [Validation(Required=false)]
                public List<DescribePoliciesV2ResponseBodyPoliciesRulesRetentionRules> RetentionRules { get; set; }
                public class DescribePoliciesV2ResponseBodyPoliciesRulesRetentionRules : TeaModel {
                    /// <summary>
                    /// <para>The type of the special retention rule. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>WEEKLY</b>: weekly backup</description></item>
                    /// <item><description><b>MONTHLY</b>: monthly backup</description></item>
                    /// <item><description><b>YEARLY</b>: yearly backup</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>YEARLY</para>
                    /// </summary>
                    [NameInMap("AdvancedRetentionType")]
                    [Validation(Required=false)]
                    public string AdvancedRetentionType { get; set; }

                    /// <summary>
                    /// <para>The special retention period for the backup. The minimum value is 1, in days.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>730</para>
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
                /// <para>The ID of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rule-000************f1e</para>
                /// </summary>
                [NameInMap("RuleId")]
                [Validation(Required=false)]
                public string RuleId { get; set; }

                /// <summary>
                /// <para>The type of the rule. Each policy must have at least one <b>BACKUP</b> rule and exactly one <b>TRANSITION</b> rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>BACKUP</b>: backup rule</description></item>
                /// <item><description><b>TRANSITION</b>: lifecycle rule</description></item>
                /// <item><description><b>REPLICATION</b>: replication rule</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>BACKUP</para>
                /// </summary>
                [NameInMap("RuleType")]
                [Validation(Required=false)]
                public string RuleType { get; set; }

                /// <summary>
                /// <para>The backup schedule. This parameter is required only when <b>RuleType</b> is set to <b>BACKUP</b>. Format: <c>I|{startTime}|{interval}</c>. This indicates that a backup job is executed at an interval of {interval} starting from {startTime}. Missed backup jobs are not compensated. If the previous backup job is not completed, the next backup job is not triggered. For example, <c>I|1631685600|P1D</c> indicates that a backup is performed every day starting from 14:00:00 on September 15, 2021.</para>
                /// <list type="bullet">
                /// <item><description>startTime: the start time of the backup. The value is a UNIX timestamp in seconds.</description></item>
                /// <item><description>interval: the ISO 8601 time interval. For example, PT1H indicates an interval of one hour, and P1D indicates an interval of one day.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>I|1648647166|P1D</para>
                /// </summary>
                [NameInMap("Schedule")]
                [Validation(Required=false)]
                public string Schedule { get; set; }

                /// <summary>
                /// <para>The resource tag filtering rules. This parameter is required only when <b>RuleType</b> is set to <b>TAG</b>.</para>
                /// </summary>
                [NameInMap("TagFilters")]
                [Validation(Required=false)]
                public List<DescribePoliciesV2ResponseBodyPoliciesRulesTagFilters> TagFilters { get; set; }
                public class DescribePoliciesV2ResponseBodyPoliciesRulesTagFilters : TeaModel {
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
                    /// <item><description><b>EQUAL</b>: matches both the tag key and the tag value</description></item>
                    /// <item><description><b>NOT</b>: matches the tag key but not the tag value</description></item>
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
                /// <para>The ID of the backup vault. This parameter is required only when RuleType is set to BACKUP.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v-000**************kgm</para>
                /// </summary>
                [NameInMap("VaultId")]
                [Validation(Required=false)]
                public string VaultId { get; set; }

            }

            /// <summary>
            /// <para>The update time. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1662080404</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public long? UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: successful</description></item>
        /// <item><description>false: failed</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
