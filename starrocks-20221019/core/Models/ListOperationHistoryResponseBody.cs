// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class ListOperationHistoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the permission check failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;PolicyType&quot;: &quot;AccountLevelIdentityBasedPolicy&quot;,     &quot;AuthPrincipalOwnerId&quot;: &quot;xxx&quot;,     &quot;EncodedDiagnosticMessage&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalType&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalDisplayName&quot;: &quot;xxx&quot;,     &quot;NoPermissionType&quot;: &quot;ImplicitDeny&quot;,     &quot;AuthAction&quot;: &quot;sr:xxx&quot;   }</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListOperationHistoryResponseBodyData> Data { get; set; }
        public class ListOperationHistoryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The value after the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FE enable = true</para>
            /// </summary>
            [NameInMap("AfterValue")]
            [Validation(Required=false)]
            public string AfterValue { get; set; }

            /// <summary>
            /// <para>The value before the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FE enable = false</para>
            /// </summary>
            [NameInMap("BeforeValue")]
            [Validation(Required=false)]
            public string BeforeValue { get; set; }

            /// <summary>
            /// <para>The start time of the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742179008000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The end time of the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742179008000</para>
            /// </summary>
            [NameInMap("GmtEnd")]
            [Validation(Required=false)]
            public long? GmtEnd { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-cd7a3a6f2186d5c9</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The operation details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Insufficient inventory, operation failed, refunded</para>
            /// </summary>
            [NameInMap("OperationDetail")]
            [Validation(Required=false)]
            public string OperationDetail { get; set; }

            /// <summary>
            /// <para>The operation ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>op-f49743caa809****</para>
            /// </summary>
            [NameInMap("OperationId")]
            [Validation(Required=false)]
            public string OperationId { get; set; }

            /// <summary>
            /// <para>The operation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>COMPLETED: completed</description></item>
            /// <item><description>TERMINATED: terminated</description></item>
            /// <item><description>HUMAN_PROCESSING: pending manual processing</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("OperationStatus")]
            [Validation(Required=false)]
            public string OperationStatus { get; set; }

            /// <summary>
            /// <para>The operation type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>trial_to_official: upgrade from the trial edition to the standard edition</description></item>
            /// <item><description>upgrade_version: version upgrade</description></item>
            /// <item><description>update_configuration: configuration update</description></item>
            /// <item><description>update_public_network_status: update the public network status</description></item>
            /// <item><description>create_cluster: create a cluster</description></item>
            /// <item><description>delete_cluster: delete a cluster</description></item>
            /// <item><description>disable_cluster: stop a cluster</description></item>
            /// <item><description>enable_cluster: recover a cluster</description></item>
            /// <item><description>restart_cluster: restart a cluster</description></item>
            /// <item><description>migrate_cluster: migrate a cluster</description></item>
            /// <item><description>renew_cluster: cluster renewal</description></item>
            /// <item><description>modify_charge_type: change the billing method</description></item>
            /// <item><description>UPGRADE: upgrade a cluster</description></item>
            /// <item><description>DOWNGRADE: downgrade a cluster</description></item>
            /// <item><description>create_node_group: create a node group</description></item>
            /// <item><description>delete_node_group: delete a node group</description></item>
            /// <item><description>disable_node_group: stop a node group</description></item>
            /// <item><description>enable_node_group: recover a node group</description></item>
            /// <item><description>sre_operation: perform O&amp;M on a cluster</description></item>
            /// <item><description>resource_change: resource change</description></item>
            /// <item><description>disable_postpaid_resource: disable pay-as-you-go resources</description></item>
            /// <item><description>enable_postpaid_resource: recover pay-as-you-go resources</description></item>
            /// <item><description>restart_node_group: restart a compute group</description></item>
            /// <item><description>enable_ha_cluster: enable high availability (HA) for a cluster to keep it active</description></item>
            /// <item><description>restart_node: restart a node</description></item>
            /// <item><description>backup: data backup</description></item>
            /// <item><description>delete_backup: delete a data backup</description></item>
            /// <item><description>cancel_backup_task: cancel a data backup task</description></item>
            /// <item><description>modify_timezone: change the system time zone</description></item>
            /// <item><description>restore: recover data</description></item>
            /// <item><description>switch_az: switch the primary and secondary active zones</description></item>
            /// <item><description>rollback_upgrade_version: roll back a version upgrade</description></item>
            /// <item><description>scale_out_fe: scale out FE nodes</description></item>
            /// <item><description>scale_in_fe: scale in FE nodes</description></item>
            /// <item><description>upgrade_fe_cu: upgrade FE CU specifications</description></item>
            /// <item><description>downgrade_fe_cu: decrease the quota of FE CU specifications</description></item>
            /// <item><description>increase_fe_disk_size: increase the FE disk size</description></item>
            /// <item><description>decrease_fe_disk_size: decrease the FE disk size</description></item>
            /// <item><description>increase_fe_disk_number: increase the number of FE disks</description></item>
            /// <item><description>decrease_fe_disk_number: decrease the number of FE disks</description></item>
            /// <item><description>upgrade_fe_disk_performance_level: upgrade the FE disk performance level (PL)</description></item>
            /// <item><description>downgrade_fe_disk_performance_level: decrease the quota of the FE disk performance level (PL)</description></item>
            /// <item><description>create_agent: create an agent</description></item>
            /// <item><description>upgrade_agent_cu: upgrade agent CU specifications</description></item>
            /// <item><description>scale_out_be: scale out BE nodes</description></item>
            /// <item><description>scale_in_be: scale in BE nodes</description></item>
            /// <item><description>upgrade_be_cu: upgrade BE CU specifications</description></item>
            /// <item><description>downgrade_be_cu: decrease the quota of BE CU specifications</description></item>
            /// <item><description>increase_be_disk_size: increase the BE disk size</description></item>
            /// <item><description>decrease_be_disk_size: decrease the BE disk size</description></item>
            /// <item><description>increase_be_disk_number: increase the number of BE disks</description></item>
            /// <item><description>decrease_be_disk_number: decrease the number of BE disks</description></item>
            /// <item><description>upgrade_be_disk_performance_level: upgrade the BE disk performance level (PL)</description></item>
            /// <item><description>downgrade_be_disk_performance_level: decrease the quota of the BE disk performance level (PL)</description></item>
            /// <item><description>upgrade_be_spec_type: upgrade the BE specification type</description></item>
            /// <item><description>downgrade_be_spec_type: decrease the quota of the BE specification type</description></item>
            /// <item><description>scale_out_cn: scale out CN nodes</description></item>
            /// <item><description>scale_in_cn: scale in CN nodes</description></item>
            /// <item><description>upgrade_cn_cu: upgrade CN CU specifications</description></item>
            /// <item><description>downgrade_cn_cu: decrease the quota of CN CU specifications</description></item>
            /// <item><description>increase_cn_disk_size: increase the CN disk size</description></item>
            /// <item><description>decrease_cn_disk_size: decrease the CN disk size</description></item>
            /// <item><description>increase_cn_disk_number: increase the number of CN disks</description></item>
            /// <item><description>decrease_cn_disk_number: decrease the number of CN disks</description></item>
            /// <item><description>upgrade_cn_disk_performance: upgrade the CN disk performance level (PL)</description></item>
            /// <item><description>downgrade_cn_disk_performance: decrease the quota of the CN disk performance level (PL)</description></item>
            /// <item><description>upgrade_cn_spec_type: upgrade the CN specification type</description></item>
            /// <item><description>downgrade_cn_spec_type: decrease the quota of the CN specification type</description></item>
            /// <item><description>elastic_scale_out_cn: elastically scale out CN nodes</description></item>
            /// <item><description>elastic_scale_in_cn: elastically scale in CN nodes</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>upgrade_version</para>
            /// </summary>
            [NameInMap("OperationType")]
            [Validation(Required=false)]
            public string OperationType { get; set; }

            /// <summary>
            /// <para>The operation progress.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Progress")]
            [Validation(Required=false)]
            public int? Progress { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParams</para>
        /// </summary>
        [NameInMap("ErrCode")]
        [Validation(Required=false)]
        public string ErrCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid params: [instance not exists].</para>
        /// </summary>
        [NameInMap("ErrMessage")]
        [Validation(Required=false)]
        public string ErrMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32A44F0D-BFF6-5664-999A-218BBDE7****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>832</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
