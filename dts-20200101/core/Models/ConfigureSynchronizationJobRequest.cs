// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ConfigureSynchronizationJobRequest : TeaModel {
        [NameInMap("DestinationEndpoint")]
        [Validation(Required=false)]
        public ConfigureSynchronizationJobRequestDestinationEndpoint DestinationEndpoint { get; set; }
        public class ConfigureSynchronizationJobRequestDestinationEndpoint : TeaModel {
            /// <summary>
            /// <para>The name of the database to which the synchronization objects in the destination instance belong.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DataBaseName")]
            [Validation(Required=false)]
            public string DataBaseName { get; set; }

            /// <summary>
            /// <para>The IP address of the destination database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>Express</b>, <b>dg</b>, or <b>cen</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.88.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The instance ID of the destination instance.</para>
            /// <remarks>
            /// <para>When <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b> or <b>DataHub</b>, set this parameter to the name of the MaxCompute project or DataHub project.
            /// When the destination instance is an AnalyticDB for MySQL database, set this parameter to the cluster ID of the AnalyticDB for MySQL database.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>rm-bp1r46452ai50****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The destination instance type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Redis</b>: ApsaraDB for Redis instance</description></item>
            /// <item><description><b>RDS</b>: ApsaraDB RDS instance</description></item>
            /// <item><description><b>PolarDB</b>: PolarDB cluster. Only PolarDB for MySQL and PolarDB for PostgreSQL (Oracle-Compatible) are supported.</description></item>
            /// <item><description><b>ECS</b>: self-managed database hosted on ECS</description></item>
            /// <item><description><b>Express</b>: self-managed local database connected over Express Connect</description></item>
            /// <item><description><b>DataHub</b>: DataHub instance</description></item>
            /// <item><description><b>MaxCompute</b>: MaxCompute instance</description></item>
            /// <item><description><b>AnalyticDB</b>: AnalyticDB for MySQL 3.0 and 2.0</description></item>
            /// <item><description><b>Greenplum</b>: AnalyticDB for PostgreSQL</description></item>
            /// </list>
            /// <remarks>
            /// <para>Default value: <b>RDS</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The password of the database account for the destination database.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is required when <b>DestinationEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Test654321</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The service port number of the destination database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The database account of the destination database.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>The required permissions vary based on the databases to be synchronized. For more information, see the corresponding configuration cases in <a href="https://help.aliyun.com/document_detail/140954.html">Overview of DTS data synchronization scenarios</a>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is required when <b>DestinationEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</description></item>
            /// <item><description>You do not need to specify this parameter or the <b>DestinationEndpoint.Password</b> parameter when <b>DestinationEndpoint.InstanceType</b> is set to <b>RDS</b> and the database engine version is MySQL 5.5 or MySQL 5.6.</description></item>
            /// <item><description>You do not need to specify this parameter when <b>DestinationEndpoint.InstanceType</b> is set to <b>Redis</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestaccount</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        [NameInMap("PartitionKey")]
        [Validation(Required=false)]
        public ConfigureSynchronizationJobRequestPartitionKey PartitionKey { get; set; }
        public class ConfigureSynchronizationJobRequestPartitionKey : TeaModel {
            /// <summary>
            /// <para>Specifies whether the incremental log table contains partitions defined by the day of the incremental update time. Valid values: <b>true</b> and <b>false</b>.</para>
            /// <remarks>
            /// <para>This parameter is available only when <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ModifyTime_Day")]
            [Validation(Required=false)]
            public bool? ModifyTimeDay { get; set; }

            /// <summary>
            /// <para>Specifies whether the incremental log table contains partitions defined by the hour of the incremental update time. Valid values: <b>true</b> and <b>false</b>.</para>
            /// <remarks>
            /// <para>This parameter is available only when <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ModifyTime_Hour")]
            [Validation(Required=false)]
            public bool? ModifyTimeHour { get; set; }

            /// <summary>
            /// <para>Specifies whether the incremental log table contains partitions defined by the minute of the incremental update time. Valid values: <b>true</b> and <b>false</b>.</para>
            /// <remarks>
            /// <para>This parameter is available only when <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ModifyTime_Minute")]
            [Validation(Required=false)]
            public bool? ModifyTimeMinute { get; set; }

            /// <summary>
            /// <para>Specifies whether the incremental log table contains partitions defined by the month of the incremental update time. Valid values: <b>true</b> and <b>false</b>.</para>
            /// <remarks>
            /// <para>This parameter is available only when <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ModifyTime_Month")]
            [Validation(Required=false)]
            public bool? ModifyTimeMonth { get; set; }

            /// <summary>
            /// <para>Specifies whether the incremental log table contains partitions defined by the year of the incremental update time. Valid values: <b>true</b> and <b>false</b>.</para>
            /// <remarks>
            /// <para>This parameter is available only when <b>DestinationEndpoint.InstanceType</b> is set to <b>MaxCompute</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ModifyTime_Year")]
            [Validation(Required=false)]
            public bool? ModifyTimeYear { get; set; }

        }

        [NameInMap("SourceEndpoint")]
        [Validation(Required=false)]
        public ConfigureSynchronizationJobRequestSourceEndpoint SourceEndpoint { get; set; }
        public class ConfigureSynchronizationJobRequestSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>The name of the database to which the synchronization objects in the source instance belong.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>The IP address of the source database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.88.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The instance ID of the source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-bp1i99e8l7913****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The type of the source instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>RDS</b>: ApsaraDB RDS instance</description></item>
            /// <item><description><b>Redis</b>: ApsaraDB for Redis instance</description></item>
            /// <item><description><b>PolarDB</b>: PolarDB cluster. Only PolarDB for MySQL and PolarDB for PostgreSQL (Oracle-Compatible) are supported.</description></item>
            /// <item><description><b>ECS</b>: self-managed database hosted on ECS</description></item>
            /// <item><description><b>Express</b>: self-managed database connected over Express Connect</description></item>
            /// <item><description><b>dg</b>: self-managed database connected over Database Gateway</description></item>
            /// <item><description><b>cen</b>: self-managed database connected over Cloud Enterprise Network (CEN)</description></item>
            /// </list>
            /// <remarks>
            /// <para>Default value: <b>RDS</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID of the source ApsaraDB RDS instance.</para>
            /// <remarks>
            /// <para>Specifying this parameter indicates that you execute cross-account data synchronization. You must also specify the <b>SourceEndpoint.Role</b> parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>140692647406****</para>
            /// </summary>
            [NameInMap("OwnerID")]
            [Validation(Required=false)]
            public string OwnerID { get; set; }

            /// <summary>
            /// <para>The password of the database account for the source database.</para>
            /// <remarks>
            /// <para>This parameter is required only when <b>SourceEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>Test123456</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The service port number of the source database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The name of the RAM role configured for the Alibaba Cloud account to which the source instance belongs.</para>
            /// <remarks>
            /// <para>This parameter is required for cross-account data synchronization. For more information about the required permissions and authorization methods for this role, see <a href="https://help.aliyun.com/document_detail/48468.html">Configure RAM authorization for cross-account data migration or synchronization</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ram-for-dts</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The database account of the source database.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>Express</b>, <b>dg</b>, or <b>cen</b>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>You do not need to specify this parameter when <b>SourceEndpoint.InstanceType</b> is set to <b>Redis</b>.</description></item>
            /// <item><description>The required permissions vary based on the databases to be synchronized. For more information, see the corresponding configuration cases in <a href="https://help.aliyun.com/document_detail/140954.html">Overview of DTS data synchronization scenarios</a>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestaccount</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account. You do not need to specify this parameter. This parameter is deprecated and will be removed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12323344****</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        /// <summary>
        /// <para>The synchronization checkpoint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1610540493</para>
        /// </summary>
        [NameInMap("Checkpoint")]
        [Validation(Required=false)]
        public string Checkpoint { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform initial full data synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes</description></item>
        /// <item><description><b>false</b>: no</description></item>
        /// </list>
        /// <remarks>
        /// <para>Default value: <b>true</b>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DataInitialization")]
        [Validation(Required=false)]
        public bool? DataInitialization { get; set; }

        /// <summary>
        /// <para>The reserved parameter of DTS. The value is a JSON string. You can specify this parameter to meet special requirements, such as whether to automatically start a precheck. For more information, see <a href="https://help.aliyun.com/document_detail/176470.html">MigrationReserved parameter description</a>.</para>
        /// <remarks>
        /// <para>For example, you can use this parameter for data synchronization between ApsaraDB for Redis Enterprise instances. For more information, see <a href="https://help.aliyun.com/document_detail/155967.html">Invoke OpenAPI operations to configure one-way or bidirectional data synchronization between ApsaraDB for Redis Enterprise instances</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;autoStartModulesAfterConfig&quot;: &quot;none&quot;,     &quot;targetTableMode&quot;: 2 }</para>
        /// </summary>
        [NameInMap("MigrationReserved")]
        [Validation(Required=false)]
        public string MigrationReserved { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the region where the data synchronization instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzawhxxc****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform initial schema synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes</description></item>
        /// <item><description><b>false</b>: no</description></item>
        /// </list>
        /// <remarks>
        /// <para>Default value: <b>true</b>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("StructureInitialization")]
        [Validation(Required=false)]
        public bool? StructureInitialization { get; set; }

        /// <summary>
        /// <para>The synchronization direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Forward</b>: forward</description></item>
        /// <item><description><b>Reverse</b>: reverse</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>Forward</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when the synchronization topology of the data synchronization instance is two-way synchronization and the value is set to <b>Reverse</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Forward</para>
        /// </summary>
        [NameInMap("SynchronizationDirection")]
        [Validation(Required=false)]
        public string SynchronizationDirection { get; set; }

        /// <summary>
        /// <para>Instance ID of the data synchronization instance. You can call the <a href="https://help.aliyun.com/document_detail/49454.html">DescribeSynchronizationJobs</a> operation to query instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtsz4ao1dor13d****</para>
        /// </summary>
        [NameInMap("SynchronizationJobId")]
        [Validation(Required=false)]
        public string SynchronizationJobId { get; set; }

        /// <summary>
        /// <para>The name of the synchronization task.</para>
        /// <remarks>
        /// <para>Specify a name that reflects the business purpose to facilitate subsequent identification. The name does not need to be unique.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL synchronization</para>
        /// </summary>
        [NameInMap("SynchronizationJobName")]
        [Validation(Required=false)]
        public string SynchronizationJobName { get; set; }

        /// <summary>
        /// <para>The objects to be synchronized. The value is a JSON string and supports specific regular expressions. For more information, see <a href="https://help.aliyun.com/document_detail/141901.html">Configure synchronization objects</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;DBName&quot;:&quot;dtstestdata&quot;,&quot;TableIncludes&quot;:[{&quot;TableName&quot;:&quot;customer&quot;}]}]</para>
        /// </summary>
        [NameInMap("SynchronizationObjects")]
        [Validation(Required=false)]
        public string SynchronizationObjects { get; set; }

    }

}
