// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class DescribeInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeInstancesResponseBodyData> Data { get; set; }
        public class DescribeInstancesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The network ACL ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acl-bp1xc6b9vs013jjtp****</para>
            /// </summary>
            [NameInMap("AclId")]
            [Validation(Required=false)]
            public string AclId { get; set; }

            /// <summary>
            /// <para>The ID of the AI dedicated cluster. The ID is prefixed with af-. This parameter is returned if an unreleased dedicated cluster exists, including those being created. If no dedicated cluster is created, this parameter is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>af-498ae4af</para>
            /// </summary>
            [NameInMap("AiFunctionClusterId")]
            [Validation(Required=false)]
            public string AiFunctionClusterId { get; set; }

            /// <summary>
            /// <para>The internal network connection endpoint of the AI dedicated cluster. The format is fe-{AiFunctionClusterId}-internal.starrocks.aliyuncs.com. This parameter is returned only after the dedicated cluster is created. If no dedicated cluster is created, this parameter is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fe-af-498ae4af-internal.starrocks.aliyuncs.com</para>
            /// </summary>
            [NameInMap("AiFunctionEndpoint")]
            [Validation(Required=false)]
            public string AiFunctionEndpoint { get; set; }

            /// <summary>
            /// <para>The AI function billing instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aif-xxxxxxxx</para>
            /// </summary>
            [NameInMap("AiFunctionInstanceId")]
            [Validation(Required=false)]
            public string AiFunctionInstanceId { get; set; }

            /// <summary>
            /// <para>The instance architecture. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>onEci: Deployed on ECI.</description></item>
            /// <item><description>onECS: Deployed on ECS.</description></item>
            /// <item><description>onBareMetal: Deployed on bare metal resource pools.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>onECS</para>
            /// </summary>
            [NameInMap("Architecture")]
            [Validation(Required=false)]
            public string Architecture { get; set; }

            /// <summary>
            /// <para>The time when the cluster was created. The value is a UNIX/POSIX timestamp in milliseconds (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1733292921000</para>
            /// </summary>
            [NameInMap("BeginTime")]
            [Validation(Required=false)]
            public long? BeginTime { get; set; }

            /// <summary>
            /// <para>Indicates whether the instance is free of charge for compute resources. A value of true indicates a free instance. A value of false indicates a regular paid instance.</para>
            /// </summary>
            [NameInMap("ComputeFree")]
            [Validation(Required=false)]
            public bool? ComputeFree { get; set; }

            /// <summary>
            /// <para>Indicates whether the AI center is enabled. Default value: false.</para>
            /// </summary>
            [NameInMap("EnableAiFunction")]
            [Validation(Required=false)]
            public bool? EnableAiFunction { get; set; }

            /// <summary>
            /// <para>Indicates whether automatic minor version upgrades are allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAutoMinorVersionUpgrade")]
            [Validation(Required=false)]
            public bool? EnableAutoMinorVersionUpgrade { get; set; }

            /// <summary>
            /// <para>Indicates whether disaster recovery is enabled.</para>
            /// </summary>
            [NameInMap("EnableMultiAz")]
            [Validation(Required=false)]
            public bool? EnableMultiAz { get; set; }

            /// <summary>
            /// <para>Indicates whether SSL is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableSSL")]
            [Validation(Required=false)]
            public bool? EnableSSL { get; set; }

            /// <summary>
            /// <para>Indicates whether the audit plug-in is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnabledAuditLoader")]
            [Validation(Required=false)]
            public bool? EnabledAuditLoader { get; set; }

            /// <summary>
            /// <para>Indicates whether encryption is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Encrypted")]
            [Validation(Required=false)]
            public bool? Encrypted { get; set; }

            /// <summary>
            /// <para>The expiration date of the cluster version support. The date format is YYYY-MM-DD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-07-30</para>
            /// </summary>
            [NameInMap("EosDate")]
            [Validation(Required=false)]
            public string EosDate { get; set; }

            /// <summary>
            /// <para>The time when the cluster expires. The value is a UNIX/POSIX timestamp in milliseconds (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>4889001600000</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-d4be777ff5e8cXXX</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The instance name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sr_test_1</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The instance status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>not_init: Not initialized.</description></item>
            /// <item><description>unpaid: Pending payment.</description></item>
            /// <item><description>paid: Paid.</description></item>
            /// <item><description>creating: Creating.</description></item>
            /// <item><description>creating_failed: Creation failed.</description></item>
            /// <item><description>created: Created.</description></item>
            /// <item><description>running: Running.</description></item>
            /// <item><description>updating: Updating.</description></item>
            /// <item><description>agent_creating: Creating the agent.</description></item>
            /// <item><description>agent_scaling_up: Scaling up the agent.</description></item>
            /// <item><description>modifying_config: Updating the configuration.</description></item>
            /// <item><description>scaling_out: Scaling out.</description></item>
            /// <item><description>restarting: Restarting.</description></item>
            /// <item><description>scaling_in: Scaling in.</description></item>
            /// <item><description>scaling_up: Scaling up.</description></item>
            /// <item><description>scaling_down: Scaling down.</description></item>
            /// <item><description>upgrading: Upgrading the version.</description></item>
            /// <item><description>enable_public_network: Enabling the public network.</description></item>
            /// <item><description>disable_public_network: Disabling the public network.</description></item>
            /// <item><description>convert_from_trial_to_official: Converting the edition.</description></item>
            /// <item><description>migration_cluster_to_serverless: Migrating the cluster.</description></item>
            /// <item><description>modifying_timezone: Modifying the time zone.</description></item>
            /// <item><description>switch_az: Switching between primary and secondary zones.</description></item>
            /// <item><description>enabling: Resuming.</description></item>
            /// <item><description>disable: Unavailable.</description></item>
            /// <item><description>actively_disabled: Unavailable.</description></item>
            /// <item><description>deleting: Deleting.</description></item>
            /// <item><description>deleting_failed: Deletion failed.</description></item>
            /// <item><description>deleted_with_error: Ended due to creation failure.</description></item>
            /// <item><description>deleted: Deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("InstanceStatus")]
            [Validation(Required=false)]
            public string InstanceStatus { get; set; }

            /// <summary>
            /// <para>Indicates whether read/write splitting is enabled. If enabled, the Leader FE node processes write requests and other nodes process read requests.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsolateLeader")]
            [Validation(Required=false)]
            public bool? IsolateLeader { get; set; }

            /// <summary>
            /// <para>The KMS key ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rewqfds****</para>
            /// </summary>
            [NameInMap("KmsKeyId")]
            [Validation(Required=false)]
            public string KmsKeyId { get; set; }

            /// <summary>
            /// <para>The maintenance window of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>00:00-06:00</description></item>
            /// <item><description>06:00-07:00</description></item>
            /// <item><description>07:00-08:00</description></item>
            /// <item><description>08:00-09:00</description></item>
            /// <item><description>09:00-10:00</description></item>
            /// <item><description>10:00-11:00</description></item>
            /// <item><description>11:00-12:00</description></item>
            /// <item><description>12:00-13:00</description></item>
            /// <item><description>13:00-14:00</description></item>
            /// <item><description>14:00-15:00</description></item>
            /// <item><description>15:00-16:00</description></item>
            /// <item><description>16:00-17:00</description></item>
            /// <item><description>17:00-18:00</description></item>
            /// <item><description>18:00-19:00</description></item>
            /// <item><description>19:00-20:00</description></item>
            /// <item><description>20:00-21:00</description></item>
            /// <item><description>21:00-22:00</description></item>
            /// <item><description>22:00-23:00</description></item>
            /// <item><description>23:00-24:00</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>00:00-06:00</para>
            /// </summary>
            [NameInMap("MaintainablePeriod")]
            [Validation(Required=false)]
            public string MaintainablePeriod { get; set; }

            /// <summary>
            /// <para>The minor version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.2.11-1.79-1.6.5</para>
            /// </summary>
            [NameInMap("MinorVersion")]
            [Validation(Required=false)]
            public string MinorVersion { get; set; }

            /// <summary>
            /// <para>The monitoring service type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cms</para>
            /// </summary>
            [NameInMap("MonitorType")]
            [Validation(Required=false)]
            public string MonitorType { get; set; }

            /// <summary>
            /// <para>The OSS address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://sr-c-****</para>
            /// </summary>
            [NameInMap("OssLocation")]
            [Validation(Required=false)]
            public string OssLocation { get; set; }

            /// <summary>
            /// <para>The instance edition. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>trial: Trial Edition.</description></item>
            /// <item><description>official: Standard Edition.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>official</para>
            /// </summary>
            [NameInMap("PackageType")]
            [Validation(Required=false)]
            public string PackageType { get; set; }

            /// <summary>
            /// <para>The billing method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>prePaid: Subscription.</description></item>
            /// <item><description>postPaid: Pay-as-you-go.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>postPaid</para>
            /// </summary>
            [NameInMap("PayType")]
            [Validation(Required=false)]
            public string PayType { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmytyuofb****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The running mode of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>shared_nothing: Shared-nothing.</description></item>
            /// <item><description>shared_data: Shared-data.</description></item>
            /// <item><description>lakehouse: Lakehouse.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>shared_nothing</para>
            /// </summary>
            [NameInMap("RunMode")]
            [Validation(Required=false)]
            public string RunMode { get; set; }

            /// <summary>
            /// <para>The duration for which the cluster has been running. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3645445</para>
            /// </summary>
            [NameInMap("RunningTime")]
            [Validation(Required=false)]
            public long? RunningTime { get; set; }

            /// <summary>
            /// <para>Indicates whether it is a managed security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SecurityGroupManaged")]
            [Validation(Required=false)]
            public bool? SecurityGroupManaged { get; set; }

            /// <summary>
            /// <para>The security group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-8vbaz2etr66a62b9****</para>
            /// </summary>
            [NameInMap("SgId")]
            [Validation(Required=false)]
            public string SgId { get; set; }

            /// <summary>
            /// <para>The list of storage volumes.</para>
            /// </summary>
            [NameInMap("StorageVolumes")]
            [Validation(Required=false)]
            public List<DescribeInstancesResponseBodyDataStorageVolumes> StorageVolumes { get; set; }
            public class DescribeInstancesResponseBodyDataStorageVolumes : TeaModel {
                /// <summary>
                /// <para>The name of the storage volume.</para>
                /// 
                /// <b>Example:</b>
                /// <para>builtin_storage_volume</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The tags bound to the instance.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<DescribeInstancesResponseBodyDataTags> Tags { get; set; }
            public class DescribeInstancesResponseBodyDataTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>k1</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The list of vSwitches.</para>
            /// </summary>
            [NameInMap("VSwitches")]
            [Validation(Required=false)]
            public List<DescribeInstancesResponseBodyDataVSwitches> VSwitches { get; set; }
            public class DescribeInstancesResponseBodyDataVSwitches : TeaModel {
                /// <summary>
                /// <para>Indicates whether the vSwitch is the primary vSwitch.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Primary")]
                [Validation(Required=false)]
                public bool? Primary { get; set; }

                /// <summary>
                /// <para>The vSwitch ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-bp1p0mldwx5av55v0xXXX</para>
                /// </summary>
                [NameInMap("VswId")]
                [Validation(Required=false)]
                public string VswId { get; set; }

                /// <summary>
                /// <para>The zone ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou-i</para>
                /// </summary>
                [NameInMap("ZoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

            }

            /// <summary>
            /// <para>The cluster version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.2</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The version lifecycle status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Long-term support</para>
            /// </summary>
            [NameInMap("VersionLifecycleStatus")]
            [Validation(Required=false)]
            public string VersionLifecycleStatus { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1rbvag1cafkj4prwXXX</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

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
        /// <para>32A44F0D-BFF6-5664-999A-218BBDE74XXX</para>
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
        /// <para>The total number of instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
