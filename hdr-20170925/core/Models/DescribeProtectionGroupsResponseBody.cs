// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeProtectionGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success. A numeric string indicates the corresponding error code upon failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message. A value of successful indicates success. An error description indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the current page in a paged query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page in a paged query. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The protection groups.</para>
        /// </summary>
        [NameInMap("ProtectionGroups")]
        [Validation(Required=false)]
        public DescribeProtectionGroupsResponseBodyProtectionGroups ProtectionGroups { get; set; }
        public class DescribeProtectionGroupsResponseBodyProtectionGroups : TeaModel {
            /// <summary>
            /// <para>The list of protection groups.</para>
            /// </summary>
            [NameInMap("ProtectionGroup")]
            [Validation(Required=false)]
            public List<DescribeProtectionGroupsResponseBodyProtectionGroupsProtectionGroup> ProtectionGroup { get; set; }
            public class DescribeProtectionGroupsResponseBodyProtectionGroupsProtectionGroup : TeaModel {
                /// <summary>
                /// <para>The list of operations that can be performed on the site pair. CreateProtectionGroup is returned only when the site pair has secondary zone mappings, vSwitch mappings, and security group mappings. Otherwise, an empty array is returned.</para>
                /// </summary>
                [NameInMap("AllowActions")]
                [Validation(Required=false)]
                public List<string> AllowActions { get; set; }

                /// <summary>
                /// <para>The current replication direction. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>FORWARD: forward replication</description></item>
                /// <item><description>REVERSED: reverse replication</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>FORWARD</para>
                /// </summary>
                [NameInMap("Direction")]
                [Validation(Required=false)]
                public string Direction { get; set; }

                /// <summary>
                /// <para>The ID of the storage set at the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ss-000000000002</para>
                /// </summary>
                [NameInMap("DrStorageSetId")]
                [Validation(Required=false)]
                public string DrStorageSetId { get; set; }

                /// <summary>
                /// <para>The name of the storage set at the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ssCluster2</para>
                /// </summary>
                [NameInMap("DrStorageSetName")]
                [Validation(Required=false)]
                public string DrStorageSetName { get; set; }

                /// <summary>
                /// <para>The ID of the drill group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dpg-000r5l3n9xnf953359fn</para>
                /// </summary>
                [NameInMap("DrillGroupId")]
                [Validation(Required=false)]
                public string DrillGroupId { get; set; }

                /// <summary>
                /// <para>The error code returned when the protection group is abnormal. The error code is an i18n error code key. Tested values in the production environment include hdr.replicaGroup.ReplicaGroupInInvalidStatus and hdr.replicaGroup.ReplicaGroupNotExist.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hdr.replicaGroup.ReplicaGroupInInvalidStatus</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The parameters attached to the error code in JSON string format. These parameters are used to fill placeholders in the error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;replicaGroupId&quot;:&quot;pg-0007l1j3pd3vpljjlpv3&quot;,&quot;status&quot;:&quot;invalid&quot;}</para>
                /// </summary>
                [NameInMap("ErrorParams")]
                [Validation(Required=false)]
                public string ErrorParams { get; set; }

                /// <summary>
                /// <para>The list of events for the protection group. The events are stored as JSON strings in the database and deserialized upon output.</para>
                /// </summary>
                [NameInMap("Events")]
                [Validation(Required=false)]
                public List<DescribeProtectionGroupsResponseBodyProtectionGroupsProtectionGroupEvents> Events { get; set; }
                public class DescribeProtectionGroupsResponseBodyProtectionGroupsProtectionGroupEvents : TeaModel {
                    /// <summary>
                    /// <para>The return code. A value of 200 indicates success. A numeric string indicates the corresponding error code upon failure.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>200</para>
                    /// </summary>
                    [NameInMap("Code")]
                    [Validation(Required=false)]
                    public string Code { get; set; }

                    /// <summary>
                    /// <para>The event type. Valid values: ALARM, SET_IMAGE_ID, SET_INSTANCE_TYPE, RECEIVE_META_DATA, and SET_USER_AKSK.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALARM</para>
                    /// </summary>
                    [NameInMap("EventType")]
                    [Validation(Required=false)]
                    public string EventType { get; set; }

                    /// <summary>
                    /// <para>The level of the event. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>CRITICAL: critical</description></item>
                    /// <item><description>WARNING: warning</description></item>
                    /// <item><description>INFO: info</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CRITICAL</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                    /// <summary>
                    /// <para>The detailed parameters of the event in JSON string format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("Param")]
                    [Validation(Required=false)]
                    public string Param { get; set; }

                    /// <summary>
                    /// <para>The ID of the associated resource.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pg-0000000000001</para>
                    /// </summary>
                    [NameInMap("RelationId")]
                    [Validation(Required=false)]
                    public string RelationId { get; set; }

                }

                /// <summary>
                /// <para>The progress of full replication. The value is an integer percentage ranging from 0 to 100. This parameter is returned only when the protection group is in the full replication state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>90</para>
                /// </summary>
                [NameInMap("FullSyncProgress")]
                [Validation(Required=false)]
                public int? FullSyncProgress { get; set; }

                /// <summary>
                /// <para>The estimated remaining time for full replication, in seconds. The maximum value is 86400. This parameter is returned only when the protection group is in the full replication state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>22</para>
                /// </summary>
                [NameInMap("FullSyncRemainingTime")]
                [Validation(Required=false)]
                public long? FullSyncRemainingTime { get; set; }

                /// <summary>
                /// <para>The start time of full replication. The value is a UNIX timestamp in seconds (UTC). This parameter is returned only when the protection group is in the full replication state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1680016800</para>
                /// </summary>
                [NameInMap("FullSyncStartTime")]
                [Validation(Required=false)]
                public long? FullSyncStartTime { get; set; }

                /// <summary>
                /// <para>The ID of the protection group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pg-0006k0i2oc2uokiikou2</para>
                /// </summary>
                [NameInMap("GroupId")]
                [Validation(Required=false)]
                public string GroupId { get; set; }

                /// <summary>
                /// <para>The actual recovery time objective (RTO) of the last failover or failback, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>180</para>
                /// </summary>
                [NameInMap("LastRto")]
                [Validation(Required=false)]
                public int? LastRto { get; set; }

                /// <summary>
                /// <para>The time of the latest recovery point. The value is a UNIX timestamp in seconds (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>1788488333</para>
                /// </summary>
                [NameInMap("LatestRecoveryPoint")]
                [Validation(Required=false)]
                public long? LatestRecoveryPoint { get; set; }

                /// <summary>
                /// <para>The name of the protection group. The name must be 2 to 128 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PG-hkg-example</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The number of production instances added to the protection group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("NumberOfEntities")]
                [Validation(Required=false)]
                public int? NumberOfEntities { get; set; }

                /// <summary>
                /// <para>The zone ID of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hongkong-d</para>
                /// </summary>
                [NameInMap("PrimaryZoneId")]
                [Validation(Required=false)]
                public string PrimaryZoneId { get; set; }

                /// <summary>
                /// <para>The ID of the storage set at the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ss-000000000001</para>
                /// </summary>
                [NameInMap("ProductStorageSetId")]
                [Validation(Required=false)]
                public string ProductStorageSetId { get; set; }

                /// <summary>
                /// <para>The name of the storage set at the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ssCluster1</para>
                /// </summary>
                [NameInMap("ProductStorageSetName")]
                [Validation(Required=false)]
                public string ProductStorageSetName { get; set; }

                /// <summary>
                /// <para>The actual RPO of the protection group, in seconds. The minimum value is 5.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("RealRpo")]
                [Validation(Required=false)]
                public long? RealRpo { get; set; }

                /// <summary>
                /// <para>The maximum replication bandwidth, in Mbit/s. Valid values: 80 to 640. The value must be a multiple of 8. Default value: 640.</para>
                /// 
                /// <b>Example:</b>
                /// <para>640</para>
                /// </summary>
                [NameInMap("ReplicaBandwidth")]
                [Validation(Required=false)]
                public long? ReplicaBandwidth { get; set; }

                /// <summary>
                /// <para>The expected recovery point objective (RPO) of the protection group, in seconds. Valid values: 120 to 604800. Default value in the production environment: 900.</para>
                /// 
                /// <b>Example:</b>
                /// <para>900</para>
                /// </summary>
                [NameInMap("Rpo")]
                [Validation(Required=false)]
                public long? Rpo { get; set; }

                /// <summary>
                /// <para>The zone ID of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hongkong-c</para>
                /// </summary>
                [NameInMap("SecondaryZoneId")]
                [Validation(Required=false)]
                public string SecondaryZoneId { get; set; }

                /// <summary>
                /// <para>The site pair ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SitePairId")]
                [Validation(Required=false)]
                public string SitePairId { get; set; }

                /// <summary>
                /// <para>The status of the protection group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>initial: initializing</description></item>
                /// <item><description>addingEntities: adding instances</description></item>
                /// <item><description>addingEntitiesError: failed to add instances</description></item>
                /// <item><description>removingEntities: removing instances</description></item>
                /// <item><description>removingEntitiesError: failed to remove instances</description></item>
                /// <item><description>enableReplicating: enabling replication</description></item>
                /// <item><description>enableReplicatingError: failed to enable replication</description></item>
                /// <item><description>disableReplicating: disabling replication</description></item>
                /// <item><description>disableReplicatingError: failed to disable replication</description></item>
                /// <item><description>fullReplicating: performing full replication</description></item>
                /// <item><description>replicating: performing incremental replication</description></item>
                /// <item><description>replicatingError: replication error</description></item>
                /// <item><description>failovering: performing failover</description></item>
                /// <item><description>failoverError: failover error</description></item>
                /// <item><description>failovered: failover completed</description></item>
                /// <item><description>committing: committing failover</description></item>
                /// <item><description>commitError: failover commit error</description></item>
                /// <item><description>committed: failover committed</description></item>
                /// <item><description>reversedRegistering: performing reverse registration (continuous replication only)</description></item>
                /// <item><description>reversedRegistered: reverse registration completed (continuous replication only)</description></item>
                /// <item><description>reversedRegisterError: reverse registration error (continuous replication only)</description></item>
                /// <item><description>reversedFullReplicating: performing reverse full replication</description></item>
                /// <item><description>reversedReplicatingError: reverse replication error</description></item>
                /// <item><description>reversedReplicating: performing reverse incremental replication</description></item>
                /// <item><description>reversedEnableReplicating: enabling reverse replication</description></item>
                /// <item><description>reversedEnableReplicatingError: failed to enable reverse replication</description></item>
                /// <item><description>reversedDisableReplicating: disabling reverse replication</description></item>
                /// <item><description>reversedDisableReplicatingError: failed to disable reverse replication</description></item>
                /// <item><description>failbacking: performing failback</description></item>
                /// <item><description>failbacked: failback completed</description></item>
                /// <item><description>failbackError: failback failed</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>initial</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The ID of the task. This parameter is returned when a task is being executed for the protection group. If no task is being executed, this parameter is empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>t-000kyewg2qg82ywwy28g</para>
                /// </summary>
                [NameInMap("TaskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

                /// <summary>
                /// <para>The total number of target instances created on the disaster recovery side for the protection group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TotalTargetInstances")]
                [Validation(Required=false)]
                public int? TotalTargetInstances { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the Code and Message to an API error.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
