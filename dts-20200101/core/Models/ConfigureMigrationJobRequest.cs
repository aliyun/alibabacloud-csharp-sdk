// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ConfigureMigrationJobRequest : TeaModel {
        [NameInMap("DestinationEndpoint")]
        [Validation(Required=false)]
        public ConfigureMigrationJobRequestDestinationEndpoint DestinationEndpoint { get; set; }
        public class ConfigureMigrationJobRequestDestinationEndpoint : TeaModel {
            /// <summary>
            /// <para>The name of the destination database or the name of the authentication database. </para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>DestinationEndpoint.EngineName</b> is set to <b>PostgreSQL</b>, <b>DRDS</b>, or <b>MongoDB</b>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>If <b>DestinationEndpoint.EngineName</b> is set to <b>PostgreSQL</b> or <b>DRDS</b>, specify the name of the database to be migrated. If the value is <b>MongoDB</b>, specify the name of the authentication database for the database account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdatabase</para>
            /// </summary>
            [NameInMap("DataBaseName")]
            [Validation(Required=false)]
            public string DataBaseName { get; set; }

            /// <summary>
            /// <para>The database engine of the destination database. Valid values: <b>MySQL</b>, <b>DRDS</b>, <b>SQLServer</b>, <b>PostgreSQL</b>, <b>PPAS</b>, <b>MongoDB</b>, <b>Redis</b>, <b>POLARDB</b>, and <b>polardb_pg</b>.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>RDS</b>, <b>POLARDB</b>, <b>ECS</b>, <b>LocalInstance</b>, or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("EngineName")]
            [Validation(Required=false)]
            public string EngineName { get; set; }

            /// <summary>
            /// <para>The endpoint of the destination database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>LocalInstance</b> or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.88.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The destination instance ID.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>RDS</b>, <b>ECS</b>, <b>MongoDB</b>, <b>Redis</b>, <b>DRDS</b>, <b>PetaData</b>, <b>OceanBase</b>, <b>POLARDB</b>, <b>PolarDB_o</b>, <b>AnalyticDB</b>, or <b>Greenplum</b>. You must specify the corresponding instance ID. For example, if the value is <b>ECS</b>, specify the ID of the ECS instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>rm-bp1r46452ai50****</para>
            /// </summary>
            [NameInMap("InstanceID")]
            [Validation(Required=false)]
            public string InstanceID { get; set; }

            /// <summary>
            /// <para>The instance type of the destination database. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ECS</b>: self-managed database hosted on ECS.</description></item>
            /// <item><description><b>LocalInstance</b>: self-managed database with a public IP address.</description></item>
            /// <item><description><b>RDS</b>: ApsaraDB RDS instance.</description></item>
            /// <item><description><b>DRDS</b>: PolarDB-X instance.</description></item>
            /// <item><description><b>MongoDB</b>: ApsaraDB for MongoDB instance.</description></item>
            /// <item><description><b>Redis</b>: ApsaraDB for Redis instance.</description></item>
            /// <item><description><b>PetaData</b>: HybridDB for MySQL instance.</description></item>
            /// <item><description><b>POLARDB</b>: PolarDB for MySQL or PolarDB for PostgreSQL cluster.</description></item>
            /// <item><description><b>PolarDB_o</b>: PolarDB for Oracle cluster.</description></item>
            /// <item><description><b>AnalyticDB</b>: AnalyticDB for MySQL V3.0 or V2.0 cluster.</description></item>
            /// <item><description><b>Greenplum</b>: AnalyticDB for PostgreSQL instance.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The system ID (SID) of the Oracle database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.EngineName</b> is set to <b>Oracle</b> and the Oracle database is a non-RAC instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>testsid</para>
            /// </summary>
            [NameInMap("OracleSID")]
            [Validation(Required=false)]
            public string OracleSID { get; set; }

            /// <summary>
            /// <para>The password of the database account of the destination database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test123456</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The service port number of the destination database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>LocalInstance</b>, or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The region ID of the destination database.</para>
            /// <remarks>
            /// <para>If <b>DestinationEndpoint.InstanceType</b> is set to <b>LocalInstance</b>, you can set this parameter to <b>cn-hangzhou</b> or the region ID that is geographically closest to the self-managed database. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The database account of the destination database.</para>
            /// <para>Note: The required permissions vary based on the database to be migrated. For more information, see the corresponding configuration examples in the overview of data migration scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestaccount</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        [NameInMap("MigrationMode")]
        [Validation(Required=false)]
        public ConfigureMigrationJobRequestMigrationMode MigrationMode { get; set; }
        public class ConfigureMigrationJobRequestMigrationMode : TeaModel {
            /// <summary>
            /// <para>Specifies whether to perform full data migration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The support for full data migration varies based on the database engine. For more information, see <a href="https://help.aliyun.com/document_detail/26618.html">Supported databases and migration types</a>.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DataIntialization")]
            [Validation(Required=false)]
            public bool? DataIntialization { get; set; }

            /// <summary>
            /// <para>Specifies whether to perform incremental data migration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The support for incremental data migration varies based on the database engine. For more information, see <a href="https://help.aliyun.com/document_detail/26618.html">Supported databases and migration types</a>.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DataSynchronization")]
            [Validation(Required=false)]
            public bool? DataSynchronization { get; set; }

            /// <summary>
            /// <para>Specifies whether to perform schema migration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The support for schema migration varies based on the database engine. For more information, see <a href="https://help.aliyun.com/document_detail/26618.html">Supported databases and migration types</a>.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("StructureIntialization")]
            [Validation(Required=false)]
            public bool? StructureIntialization { get; set; }

        }

        [NameInMap("SourceEndpoint")]
        [Validation(Required=false)]
        public ConfigureMigrationJobRequestSourceEndpoint SourceEndpoint { get; set; }
        public class ConfigureMigrationJobRequestSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>The name of the database to be migrated or the name of the authentication database.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>SourceEndpoint.EngineName</b> is set to <b>PostgreSQL</b> or <b>MongoDB</b>.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>If <b>SourceEndpoint.EngineName</b> is set to <b>PostgreSQL</b>, specify the name of the database to be migrated. If the value is <b>MongoDB</b>, specify the name of the authentication database for the database account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdatabase</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>The database engine of the source database. Valid values: <b>MySQL</b>, <b>TiDB</b>, <b>SQLServer</b>, <b>PostgreSQL</b>, <b>Oracle</b>, <b>MongoDB</b>, <b>Redis</b>, <b>POLARDB</b>, and <b>polardb_pg</b>.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>DestinationEndpoint.InstanceType</b> is set to <b>RDS</b>, <b>POLARDB</b>, <b>ECS</b>, <b>LocalInstance</b>, or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("EngineName")]
            [Validation(Required=false)]
            public string EngineName { get; set; }

            /// <summary>
            /// <para>The endpoint of the source database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>LocalInstance</b> or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.88.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The instance ID of the source database.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>RDS</b>, <b>ECS</b>, <b>Express</b>, <b>MongoDB</b>, <b>POLARDB</b>, or <b>PolarDB_o</b>. You must specify the corresponding instance ID. For example, if the value is <b>ECS</b>, specify the ID of the ECS instance.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>If <b>SourceEndpoint.InstanceType</b> is set to <b>Express</b>, specify the VPC ID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>bp-rmxxxxxxxx</para>
            /// </summary>
            [NameInMap("InstanceID")]
            [Validation(Required=false)]
            public string InstanceID { get; set; }

            /// <summary>
            /// <para>The instance type of the source database. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>RDS</b>: ApsaraDB RDS instance.</description></item>
            /// <item><description><b>ECS</b>: self-managed database hosted on ECS.</description></item>
            /// <item><description><b>LocalInstance</b>: self-managed database with a public IP address.</description></item>
            /// <item><description><b>Express</b>: self-managed database connected over Express Connect, VPN Gateway, or Smart Access Gateway.</description></item>
            /// <item><description><b>dg</b>: self-managed database connected over Database Gateway.</description></item>
            /// <item><description><b>cen</b>: self-managed database connected over Cloud Enterprise Network (CEN).</description></item>
            /// <item><description><b>MongoDB</b>: ApsaraDB for MongoDB instance.</description></item>
            /// <item><description><b>POLARDB</b>: PolarDB for MySQL or PolarDB for PostgreSQL cluster.</description></item>
            /// <item><description><b>PolarDB_o</b>: PolarDB for Oracle cluster.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The system ID (SID) of the Oracle database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SourceEndpoint.EngineName</b> is set to <b>Oracle</b> and the Oracle database is a non-Real Application Cluster (non-RAC) instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>testsid</para>
            /// </summary>
            [NameInMap("OracleSID")]
            [Validation(Required=false)]
            public string OracleSID { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID of the source instance.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when you configure a cross-account data migration task.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>140692647406****</para>
            /// </summary>
            [NameInMap("OwnerID")]
            [Validation(Required=false)]
            public string OwnerID { get; set; }

            /// <summary>
            /// <para>The password of the database account of the source database.</para>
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
            /// <para>This parameter is available and required only when <b>SourceEndpoint.InstanceType</b> is set to <b>ECS</b>, <b>LocalInstance</b>, or <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The region ID of the source database.</para>
            /// <remarks>
            /// <para>If <b>SourceEndpoint.InstanceType</b> is set to <b>LocalInstance</b>, you can set this parameter to <b>cn-hangzhou</b> or the region ID that is geographically closest to the self-managed database. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The RAM role that is authorized to the destination Alibaba Cloud account to access the source instance. This parameter is required when the source and destination instances belong to different Alibaba Cloud accounts.</para>
            /// <remarks>
            /// <para>For more information about the required permissions and authorization methods for the RAM role, see <a href="https://help.aliyun.com/document_detail/48468.html">Configure RAM authorization for cross-account data migration or synchronization</a>.</para>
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
            /// <para>Note: The required permissions vary based on the database to be migrated. For more information, see the corresponding configuration examples in the overview of data migration scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestaccount</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account. You do not need to specify this parameter. This parameter will be deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12323344****</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        /// <summary>
        /// <para>The start checkpoint for incremental data migration. The value is a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>111</para>
        /// </summary>
        [NameInMap("Checkpoint")]
        [Validation(Required=false)]
        public string Checkpoint { get; set; }

        /// <summary>
        /// <para>Instance ID of the data migration instance. You can call the <b>DescribeMigrationJobs</b> operation to query instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtsxxxxxxxx</para>
        /// </summary>
        [NameInMap("MigrationJobId")]
        [Validation(Required=false)]
        public string MigrationJobId { get; set; }

        /// <summary>
        /// <para>The name of the migration task. The name can be up to 32 characters in length. Specify a descriptive name that is easy to identify. Uniqueness is not required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL_TO_RDS</para>
        /// </summary>
        [NameInMap("MigrationJobName")]
        [Validation(Required=false)]
        public string MigrationJobName { get; set; }

        /// <summary>
        /// <para>The objects to be migrated. The value is a JSON string and supports regular expressions. For more information, see <a href="https://www.alibabacloud.com/help/en/dts/developer-reference/migrationobject">Migration object configuration</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;DBName&quot;:&quot;dtstestdata&quot;,&quot;TableIncludes&quot;:[{&quot;TableName&quot;:&quot;customer&quot;}]}]</para>
        /// </summary>
        [NameInMap("MigrationObject")]
        [Validation(Required=false)]
        public string MigrationObject { get; set; }

        /// <summary>
        /// <para>The reserved parameters of DTS. The value is a JSON string. You can specify this parameter to meet specific requirements, such as whether to automatically start a precheck. For more information, see <a href="https://help.aliyun.com/document_detail/176470.html">MigrationReserved parameter description</a>.</para>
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
        /// <para>The region ID of the data migration instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>The value must be the same as the region ID of the destination database.</para>
        /// </remarks>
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

    }

}
