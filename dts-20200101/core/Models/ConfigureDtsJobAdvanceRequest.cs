// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ConfigureDtsJobAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The start offset for incremental data migration or the synchronization checkpoint. The value is a UNIX timestamp in seconds.</para>
        /// <remarks>
        /// <para>If you specify the <b>Checkpoint</b> parameter, make sure that no other running DTS instances use the same source database as the target DTS instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1610540493</para>
        /// </summary>
        [NameInMap("Checkpoint")]
        [Validation(Required=false)]
        public string Checkpoint { get; set; }

        /// <summary>
        /// <para>The parameters for the data validation node, in JSON character string format, such as parameter limits and alert configuration. For more information, see <a href="https://help.aliyun.com/document_detail/459023.html">DataCheckConfigure metric description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;fullCheckModel&quot;:1,&quot;fullCheckRatio&quot;:20,&quot;checkMaximumHourEnable&quot;:1,&quot;checkMaximumHour&quot;:1,&quot;fullCheckErrorNotice&quot;:true,&quot;fullCheckValidFailNotice&quot;:true,&quot;fullCheckNoticeValue&quot;:8,&quot;incrementalCheckErrorNotice&quot;:true,&quot;incrementalCheckValidFailNotice&quot;:true,&quot;incrementalCheckValidFailNoticeTimes&quot;:2,&quot;incrementalCheckValidFailNoticePeriod&quot;:1,&quot;incrementalCheckValidFailNoticeValue&quot;:1,&quot;incrementalCheckDelayNotice&quot;:true,&quot;incrementalCheckDelayNoticeTimes&quot;:2,&quot;incrementalCheckDelayNoticePeriod&quot;:1,&quot;incrementalCheckDelayNoticeValue&quot;:60,&quot;fullDataCheck&quot;:true,&quot;incrementalDataCheck&quot;:true,&quot;dataCheckNoticePhone&quot;:&quot;13126800****&quot;,&quot;dataCheckDbList&quot;:{&quot;dts&quot;:{&quot;name&quot;:&quot;dts&quot;,&quot;all&quot;:true}}}</para>
        /// </summary>
        [NameInMap("DataCheckConfigure")]
        [Validation(Required=false)]
        public string DataCheckConfigure { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform full data migration or initial full data synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes. This is the default value.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If <b>JobType</b> is set to <b>CHECK</b>, you can only set this parameter to <b>false</b>.</para>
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
        /// <para>Specifies whether to perform incremental data migration or synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: No. This is the default value.</description></item>
        /// <item><description><b>true</b>: Yes.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If <b>JobType</b> is set to <b>CHECK</b>, you can only set this parameter to <b>false</b>.</para>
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
        /// <para>The objects to be migrated or synchronized, in JSON format. For more information, see <a href="https://help.aliyun.com/document_detail/209545.html">Objects for migration, synchronization, or change tracking</a>.</para>
        /// <list type="bullet">
        /// <item><description>The DbList parameter supports up to 1 MB of data.</description></item>
        /// <item><description>If DbList contains filter conditions, the total length of DbList, including the filter conditions, cannot exceed 1 MB.</description></item>
        /// <item><description>For distributed tasks, such as migration or synchronization tasks where the source is PolarDB-X 1.0, DbList is split based on physical table shards to generate multiple subtasks. The DbList for each subtask supports up to 1 MB of data.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dtstest&quot;:{&quot;name&quot;:&quot;dtstest&quot;,&quot;all&quot;:true}}</para>
        /// </summary>
        [NameInMap("DbList")]
        [Validation(Required=false)]
        public string DbList { get; set; }

        /// <summary>
        /// <para>The ID of the DTS dedicated cluster.</para>
        /// <remarks>
        /// <para>When you specify the ID of a dedicated cluster, the task is scheduled to the corresponding cluster.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtscluster_atyl3b5214uk***</para>
        /// </summary>
        [NameInMap("DedicatedClusterId")]
        [Validation(Required=false)]
        public string DedicatedClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to monitor the latency status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DelayNotice")]
        [Validation(Required=false)]
        public bool? DelayNotice { get; set; }

        /// <summary>
        /// <para>The mobile phone numbers of the contacts to receive latency alerts. Separate multiple mobile phone numbers with commas (,).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is supported only on the China site and supports only mobile phone numbers in the Chinese mainland. You can specify up to 10 mobile phone numbers.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The international site does not support mobile phone alerts. You can only <a href="https://help.aliyun.com/document_detail/175876.html">configure alert rules for DTS tasks through CloudMonitor</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1361234****,1371234****</para>
        /// </summary>
        [NameInMap("DelayPhone")]
        [Validation(Required=false)]
        public string DelayPhone { get; set; }

        /// <summary>
        /// <para>The threshold for triggering a latency alert, in seconds. The value must be an integer. Set the threshold based on your business requirements. We recommend that you set the threshold to 10 seconds or more to avoid latency fluctuations caused by network or database loads.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>DelayNotice</b> is set to <b>true</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("DelayRuleTime")]
        [Validation(Required=false)]
        public long? DelayRuleTime { get; set; }

        /// <summary>
        /// <para>The path of the CA certificate when the destination database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/ca-cert.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/ca-cert.pem</a></para>
        /// </summary>
        [NameInMap("DestCaCertificateOssUrl")]
        [Validation(Required=false)]
        public string DestCaCertificateOssUrl { get; set; }

        /// <summary>
        /// <para>The password of the CA certificate when the destination database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DtsCert****2026</para>
        /// </summary>
        [NameInMap("DestCaCertificatePassword")]
        [Validation(Required=false)]
        public string DestCaCertificatePassword { get; set; }

        /// <summary>
        /// <para>The path of the client certificate when the destination database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-cert.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-cert.pem</a></para>
        /// </summary>
        [NameInMap("DestClientCertOssUrl")]
        [Validation(Required=false)]
        public string DestClientCertOssUrl { get; set; }

        /// <summary>
        /// <para>The path of the client certificate private key when the destination database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-key.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-key.pem</a></para>
        /// </summary>
        [NameInMap("DestClientKeyOssUrl")]
        [Validation(Required=false)]
        public string DestClientKeyOssUrl { get; set; }

        /// <summary>
        /// <para>The password of the client certificate private key when the destination database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DtsCert****2026</para>
        /// </summary>
        [NameInMap("DestClientPassword")]
        [Validation(Required=false)]
        public string DestClientPassword { get; set; }

        /// <summary>
        /// <para>The primary vSwitch at the destination end of the VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("DestPrimaryVswId")]
        [Validation(Required=false)]
        public string DestPrimaryVswId { get; set; }

        /// <summary>
        /// <para>The secondary vSwitch at the destination end of the VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("DestSecondaryVswId")]
        [Validation(Required=false)]
        public string DestSecondaryVswId { get; set; }

        /// <summary>
        /// <para>The name of the database to which the migration objects belong in the destination instance.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is available and required only when the destination instance or the database engine of the destination instance is PolarDB for PostgreSQL (Compatible with Oracle), AnalyticDB for PostgreSQL, PostgreSQL, MaxCompute, or MongoDB.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If the destination database is MaxCompute, specify the name of the MaxCompute project.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dtstestdata</para>
        /// </summary>
        [NameInMap("DestinationEndpointDataBaseName")]
        [Validation(Required=false)]
        public string DestinationEndpointDataBaseName { get; set; }

        /// <summary>
        /// <para>The database engine of the destination instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MYSQL</b>: MySQL, including ApsaraDB RDS for MySQL and self-managed MySQL databases.</description></item>
        /// <item><description><b>MARIADB</b>: ApsaraDB RDS for MariaDB.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL.</description></item>
        /// <item><description><b>POLARDB_O</b>: PolarDB for PostgreSQL (Compatible with Oracle).</description></item>
        /// <item><description><b>POLARDBX10</b>: PolarDB-X 1.0 (formerly DRDS).</description></item>
        /// <item><description><b>POLARDBX20</b>: cloud-native distributed database PolarDB-X 2.0.</description></item>
        /// <item><description><b>ORACLE</b>: A self-managed Oracle database.</description></item>
        /// <item><description><b>PostgreSQL</b>: PostgreSQL, including ApsaraDB RDS for PostgreSQL and self-managed PostgreSQL databases.</description></item>
        /// <item><description><b>MSSQL</b>: SQL Server, including ApsaraDB RDS for SQL Server and self-managed SQL Server databases.</description></item>
        /// <item><description><b>ADS</b>: AnalyticDB for MySQL V2.0.</description></item>
        /// <item><description><b>ADB30</b>: AnalyticDB for MySQL V3.0.</description></item>
        /// <item><description><b>MONGODB</b>: MongoDB, including self-managed MongoDB databases and ApsaraDB for MongoDB.</description></item>
        /// <item><description><b>ROCKETMQ</b>: Cloud MSMQ RocketMQ.</description></item>
        /// <item><description><b>GREENPLUM</b>: AnalyticDB for PostgreSQL.</description></item>
        /// <item><description><b>KAFKA</b>: Kafka, including Message Queue for Apache Kafka and self-managed Kafka clusters.</description></item>
        /// <item><description><b>DATAHUB</b>: DataHub.</description></item>
        /// <item><description><b>DB2</b>: A self-managed Db2 for LUW database.</description></item>
        /// <item><description><b>AS400</b>: A self-managed Db2 for i database.</description></item>
        /// <item><description><b>ODPS</b>: MaxCompute.</description></item>
        /// <item><description><b>Tablestore</b>: Tablestore.</description></item>
        /// <item><description><b>ELK</b>: Alibaba Cloud retrieve and analysis service Elasticsearch.</description></item>
        /// <item><description><b>REDIS</b>: Redis, including self-managed Redis databases and Tair (Redis OSS-compatible).</description></item>
        /// <item><description><b>LINDORM</b>: cloud-native multi-model database Lindorm.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>MYSQL</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If the database engine of the destination instance is <b>KAFKA</b>, <b>MONGODB</b>, or <b>PolarDB</b>, you must also specify some information in the reserved parameter Reserve. For more information, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve metric description</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MYSQL</para>
        /// </summary>
        [NameInMap("DestinationEndpointEngineName")]
        [Validation(Required=false)]
        public string DestinationEndpointEngineName { get; set; }

        /// <summary>
        /// <para>The IP address of the destination instance.</para>
        /// <remarks>
        /// <para>This parameter is available and required only when <b>DestinationEndpointInstanceType</b> is set to <b>OTHER</b>, <b>EXPRESS</b>, <b>DG</b>, or <b>CEN</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><c>172.16.**.**</c>*</para>
        /// </summary>
        [NameInMap("DestinationEndpointIP")]
        [Validation(Required=false)]
        public string DestinationEndpointIP { get; set; }

        /// <summary>
        /// <para>The instance ID of the destination instance.</para>
        /// <para>If the destination instance is an ApsaraDB database such as ApsaraDB RDS for MySQL, you must specify the instance ID of the ApsaraDB database.</para>
        /// <para>If the destination instance is a self-managed database, the value of this parameter varies based on the value of <b>DestinationEndpointInstanceType</b>. For example:</para>
        /// <list type="bullet">
        /// <item><description>If <b>DestinationEndpointInstanceType</b> is set to <b>ECS</b>, specify the instance ID of the ECS instance.</description></item>
        /// <item><description>If <b>DestinationEndpointInstanceType</b> is set to <b>DG</b>, specify the instance ID of the database gateway.</description></item>
        /// <item><description>If <b>DestinationEndpointInstanceType</b> is set to <b>EXPRESS</b> or <b>CEN</b>, specify the instance ID of the VPC that is connected to the source database.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the value is <b>CEN</b>, you must also specify the instance ID of the CEN instance in the reserved parameter Reserve. For more information, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve metric description</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1opxu1zkhn00gzv****</para>
        /// </summary>
        [NameInMap("DestinationEndpointInstanceID")]
        [Validation(Required=false)]
        public string DestinationEndpointInstanceID { get; set; }

        /// <summary>
        /// <para>The target instance type. Valid values:</para>
        /// <para><b>ApsaraDB databases</b></para>
        /// <list type="bullet">
        /// <item><description><b>RDS</b>: ApsaraDB RDS for MySQL, ApsaraDB RDS for SQL Server, ApsaraDB RDS for PostgreSQL, or ApsaraDB RDS for MariaDB.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL.</description></item>
        /// <item><description><b>DISTRIBUTED_POLARDBX10</b>: PolarDB-X 1.0 (formerly DRDS).</description></item>
        /// <item><description><b>POLARDBX20</b>: PolarDB-X 2.0.</description></item>
        /// <item><description><b>REDIS</b>: Tair (Redis OSS-compatible).</description></item>
        /// <item><description><b>ADS</b>: AnalyticDB for MySQL V2.0 or V3.0.</description></item>
        /// <item><description><b>MONGODB</b>: ApsaraDB for MongoDB.</description></item>
        /// <item><description><b>ROCKETMQ</b>: Cloud MSMQ RocketMQ.</description></item>
        /// <item><description><b>GREENPLUM</b>: AnalyticDB for PostgreSQL.</description></item>
        /// <item><description><b>DATAHUB</b>: Alibaba Cloud streaming data processing platform DataHub.</description></item>
        /// <item><description><b>ELK</b>: Alibaba Cloud retrieve and analysis service Elasticsearch.</description></item>
        /// <item><description><b>Tablestore</b>: Tablestore.</description></item>
        /// <item><description><b>ODPS</b>: MaxCompute.</description></item>
        /// <item><description><b>LINDORM</b>: cloud-native multi-model database Lindorm.</description></item>
        /// </list>
        /// <para><b>Self-managed databases</b></para>
        /// <list type="bullet">
        /// <item><description><b>OTHER</b>: A self-managed database with a public IP address.</description></item>
        /// <item><description><b>ECS</b>: A self-managed database hosted on an ECS instance.</description></item>
        /// <item><description><b>EXPRESS</b>: A self-managed database connected over an Express Connect circuit.</description></item>
        /// <item><description><b>CEN</b>: A self-managed database connected over a CEN instance.</description></item>
        /// <item><description><b>DG</b>: A self-managed database connected over a database gateway.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the destination instance is a PolarDB for PostgreSQL (Compatible with Oracle) cluster, you must set this parameter to <b>OTHER</b> or <b>EXPRESS</b> to treat it as a self-managed database and connect it over a public IP address or an Express Connect circuit.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If the destination instance is Message Queue for Apache Kafka, you must set this parameter to <b>ECS</b> or <b>EXPRESS</b> to treat it as a self-managed database and connect it over an ECS instance or an Express Connect circuit.</description></item>
        /// <item><description>For more information about the supported source and destination databases, see &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/131497.html">Supported databases</a>&lt;props=&quot;intl&quot;&gt;<a href="https://help.aliyun.com/document_detail/176064.html">Supported source and destination databases</a>.</description></item>
        /// <item><description>If the destination instance is a self-managed database, you must also execute the corresponding preparations. For more information, see <a href="https://help.aliyun.com/document_detail/146958.html">Preparations overview</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXPRESS</para>
        /// </summary>
        [NameInMap("DestinationEndpointInstanceType")]
        [Validation(Required=false)]
        public string DestinationEndpointInstanceType { get; set; }

        /// <summary>
        /// <para>The SID of the Oracle database.</para>
        /// <remarks>
        /// <para>This parameter is available and required only when <b>DestinationEndpointEngineName</b> is set to <b>Oracle</b> and the Oracle database is a non-RAC instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testsid</para>
        /// </summary>
        [NameInMap("DestinationEndpointOracleSID")]
        [Validation(Required=false)]
        public string DestinationEndpointOracleSID { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account ID to which the destination ApsaraDB RDS for MySQL instance belongs.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter can be configured only when the destination instance is ApsaraDB RDS for MySQL.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Specifying this parameter indicates that you want to execute data migration or synchronization across Alibaba Cloud accounts. You must also specify the <b>DestinationEndpointRole</b> parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>140692647406****</para>
        /// </summary>
        [NameInMap("DestinationEndpointOwnerID")]
        [Validation(Required=false)]
        public string DestinationEndpointOwnerID { get; set; }

        /// <summary>
        /// <para>The password of the database account for the destination database.</para>
        /// <remarks>
        /// <para>If the destination database is MaxCompute, specify the AccessKey secret of your Alibaba Cloud account. For more information, see <a href="https://help.aliyun.com/document_detail/116401.html">Create an AccessKey pair</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Test123456</para>
        /// </summary>
        [NameInMap("DestinationEndpointPassword")]
        [Validation(Required=false)]
        public string DestinationEndpointPassword { get; set; }

        /// <summary>
        /// <para>The database service port of the destination instance.</para>
        /// <remarks>
        /// <para>This parameter is active and required only when the destination instance is a self-managed database.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("DestinationEndpointPort")]
        [Validation(Required=false)]
        public string DestinationEndpointPort { get; set; }

        /// <summary>
        /// <para>The area of the destination instance. For details, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>This parameter is required if the destination instance is an ApsaraDB database.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DestinationEndpointRegion")]
        [Validation(Required=false)]
        public string DestinationEndpointRegion { get; set; }

        /// <summary>
        /// <para>The name of the RAM role configured for the Alibaba Cloud account to which the destination instance belongs.</para>
        /// <remarks>
        /// <para>This parameter is required when you migrate or synchronize data across Alibaba Cloud accounts. For more information about the required permissions and authorization method for this role, see <a href="https://help.aliyun.com/document_detail/48468.html">Configure RAM authorization for cross-account data migration or synchronization</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ram-for-dts</para>
        /// </summary>
        [NameInMap("DestinationEndpointRole")]
        [Validation(Required=false)]
        public string DestinationEndpointRole { get; set; }

        /// <summary>
        /// <para>The database account of the destination database.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>In most cases, you must specify the database account of the destination database.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The permissions required for migrating or synchronizing data vary based on the database engine. For more information, see <a href="https://help.aliyun.com/document_detail/175878.html">Prepare database accounts for data migration</a> and <a href="https://help.aliyun.com/document_detail/213152.html">Prepare database accounts for data synchronization</a>.</description></item>
        /// <item><description>If the destination database is MaxCompute, specify the AccessKey ID of your Alibaba Cloud account. For more information, see <a href="https://help.aliyun.com/document_detail/116401.html">Create an AccessKey pair</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dtstest</para>
        /// </summary>
        [NameInMap("DestinationEndpointUserName")]
        [Validation(Required=false)]
        public string DestinationEndpointUserName { get; set; }

        /// <summary>
        /// <para>Specifies whether the instance is a disaster recovery instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DisasterRecoveryJob")]
        [Validation(Required=false)]
        public bool? DisasterRecoveryJob { get; set; }

        /// <summary>
        /// <para>The environment tag of the DTS instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>normal</b>: Normal.</description></item>
        /// <item><description><b>online</b>: Online.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("DtsBisLabel")]
        [Validation(Required=false)]
        public string DtsBisLabel { get; set; }

        /// <summary>
        /// <para>The ID of the migration or synchronization instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/209702.html">DescribeDtsJobs</a> operation to query the instance ID.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtsk2gm967v16f****</para>
        /// </summary>
        [NameInMap("DtsInstanceId")]
        [Validation(Required=false)]
        public string DtsInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the migration or synchronization task.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/209702.html">DescribeDtsJobs</a> operation to query the task ID.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>k2gm967v16f****</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The name of the DTS instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rdsmysql_to_mysql</para>
        /// </summary>
        [NameInMap("DtsJobName")]
        [Validation(Required=false)]
        public string DtsJobName { get; set; }

        /// <summary>
        /// <para>Specifies whether to monitor the exception status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ErrorNotice")]
        [Validation(Required=false)]
        public bool? ErrorNotice { get; set; }

        /// <summary>
        /// <para>The mobile phone numbers of the contacts to receive exception alerts. Separate multiple mobile phone numbers with commas (,).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is supported only on the China site and supports only mobile phone numbers in the Chinese mainland. You can specify up to 10 mobile phone numbers.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The international site does not support mobile phone alerts. You can only <a href="https://help.aliyun.com/document_detail/175876.html">configure alert rules for DTS tasks through CloudMonitor</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1361234****,1371234****</para>
        /// </summary>
        [NameInMap("ErrorPhone")]
        [Validation(Required=false)]
        public string ErrorPhone { get; set; }

        /// <summary>
        /// <para>The OSS URL of the task file.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://db-list-os-file.oss-cn-shanghai.aliyuncs.com/8e42_121852**********_79dd3aeabe2f43cdb">http://db-list-os-file.oss-cn-shanghai.aliyuncs.com/8e42_121852**********_79dd3aeabe2f43cdb</a>**************</para>
        /// </summary>
        [NameInMap("FileOssUrl")]
        [Validation(Required=false)]
        public Stream FileOssUrlObject { get; set; }

        /// <summary>
        /// <para>The node type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MIGRATION</b>: Data migration.</description></item>
        /// <item><description><b>SYNC</b>: Data synchronization.</description></item>
        /// <item><description><b>CHECK</b>: Data validation (purchased separately).</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the value is <b>MIGRATION</b> or <b>SYNC</b>, you can also configure a data validation node in the migration or synchronization instance.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>To configure a data validation node, you must also configure the <b>DataCheckConfigure</b> parameter.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYNC</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The maximum number of DUs.</para>
        /// <remarks>
        /// <para>This parameter is supported only for serverless instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("MaxDu")]
        [Validation(Required=false)]
        public double? MaxDu { get; set; }

        /// <summary>
        /// <para>The minimum number of DUs.</para>
        /// <remarks>
        /// <para>This parameter is supported only for serverless instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MinDu")]
        [Validation(Required=false)]
        public double? MinDu { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The region of the DTS instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The reserved parameter of DTS, in JSON character string format. You can use this parameter to supplement the source and destination database information, such as the data storage format of the destination Kafka database, the instance ID of the CEN instance, and configure the ETL feature. For more information, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve metric description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{      &quot;srcInstanceId&quot;: &quot;cen-9kqshqum*******&quot;  }</para>
        /// </summary>
        [NameInMap("Reserve")]
        [Validation(Required=false)]
        public string Reserve { get; set; }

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
        /// <para>The name of the database to which the migration objects belong in the source instance.</para>
        /// <remarks>
        /// <para>This parameter is available and required only when the source instance or the database engine of the source instance is PolarDB for PostgreSQL (Compatible with Oracle), PostgreSQL, or MongoDB.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtstestdatabase</para>
        /// </summary>
        [NameInMap("SourceEndpointDatabaseName")]
        [Validation(Required=false)]
        public string SourceEndpointDatabaseName { get; set; }

        /// <summary>
        /// <para>The database engine of the source instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MYSQL</b>: MySQL, including ApsaraDB RDS for MySQL and self-managed MySQL databases.</description></item>
        /// <item><description><b>MARIADB</b>: ApsaraDB RDS for MariaDB.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL.</description></item>
        /// <item><description><b>POLARDB_O</b>: PolarDB for PostgreSQL (Compatible with Oracle).</description></item>
        /// <item><description><b>POLARDBX10</b>: PolarDB-X 1.0 (formerly DRDS).</description></item>
        /// <item><description><b>POLARDBX20</b>: cloud-native distributed database PolarDB-X 2.0.</description></item>
        /// <item><description><b>ADB30</b>: AnalyticDB for MySQL V3.0.</description></item>
        /// <item><description><b>ORACLE</b>: A self-managed Oracle database.</description></item>
        /// <item><description><b>POSTGRESQL</b>: PostgreSQL, including ApsaraDB RDS for PostgreSQL and self-managed PostgreSQL databases.</description></item>
        /// <item><description><b>MSSQL</b>: SQL Server, including ApsaraDB RDS for SQL Server and self-managed SQL Server databases.</description></item>
        /// <item><description><b>MONGODB</b>: MongoDB, including self-managed MongoDB databases and ApsaraDB for MongoDB.</description></item>
        /// <item><description><b>DB2</b>: A self-managed Db2 for LUW database.</description></item>
        /// <item><description><b>AS400</b>: A self-managed Db2 for i database.</description></item>
        /// <item><description><b>DMSPOLARDB</b>: A DMS logical database.</description></item>
        /// <item><description><b>HBASE</b>: A self-managed HBase database.</description></item>
        /// <item><description><b>TERADATA</b>: A Teradata database.</description></item>
        /// <item><description><b>TiDB</b>: A TiDB database.</description></item>
        /// <item><description><b>REDIS</b>: Redis, including self-managed Redis databases and Tair (Redis OSS-compatible).</description></item>
        /// <item><description><b>LINDORM</b>: cloud-native multi-model database Lindorm.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>MYSQL</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If the database engine of the source instance is <b>MONGODB</b>, you must also specify some information in the reserved parameter Reserve. For more information, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve metric description</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MYSQL</para>
        /// </summary>
        [NameInMap("SourceEndpointEngineName")]
        [Validation(Required=false)]
        public string SourceEndpointEngineName { get; set; }

        /// <summary>
        /// <para>The IP address of the source instance.</para>
        /// <remarks>
        /// <para>This parameter is available and required only when <b>SourceEndpointInstanceType</b> is set to <b>OTHER</b>, <b>EXPRESS</b>, <b>DG</b>, or <b>CEN</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><c>172.16.**.**</c>*</para>
        /// </summary>
        [NameInMap("SourceEndpointIP")]
        [Validation(Required=false)]
        public string SourceEndpointIP { get; set; }

        /// <summary>
        /// <para>The instance ID of the source instance.</para>
        /// <para>If the source instance is an ApsaraDB database such as ApsaraDB RDS for MySQL, you must specify the instance ID of the ApsaraDB database.</para>
        /// <para>If the source instance is a self-managed database, the value of this parameter varies based on the value of <b>SourceEndpointInstanceType</b>. For example:</para>
        /// <list type="bullet">
        /// <item><description>If <b>SourceEndpointInstanceType</b> is set to <b>ECS</b>, specify the instance ID of the ECS instance.</description></item>
        /// <item><description>If <b>SourceEndpointInstanceType</b> is set to <b>DG</b>, specify the instance ID of the database gateway.</description></item>
        /// <item><description>If <b>SourceEndpointInstanceType</b> is set to <b>EXPRESS</b> or <b>CEN</b>, specify the instance ID of the VPC that is connected to the source database.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the value is <b>CEN</b>, you must also specify the instance ID of the CEN instance in the reserved parameter Reserve. For more information about the configuration method, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve metric description</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>rm-bp1imrtn6fq7h****</para>
        /// </summary>
        [NameInMap("SourceEndpointInstanceID")]
        [Validation(Required=false)]
        public string SourceEndpointInstanceID { get; set; }

        /// <summary>
        /// <para>The type of the source instance. Valid values:</para>
        /// <para><b>Alibaba Cloud databases</b></para>
        /// <list type="bullet">
        /// <item><description><b>RDS</b>: ApsaraDB RDS for MySQL, ApsaraDB RDS for SQL Server, ApsaraDB RDS for PostgreSQL, or ApsaraDB RDS for MariaDB.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL.</description></item>
        /// <item><description><b>ADS</b>: AnalyticDB for MySQL.</description></item>
        /// <item><description><b>REDIS</b>: Tair (Redis OSS-compatible).</description></item>
        /// <item><description><b>DISTRIBUTED_POLARDBX10</b>: PolarDB-X 1.0 (formerly DRDS).</description></item>
        /// <item><description><b>POLARDBX20</b>: PolarDB-X 2.0.</description></item>
        /// <item><description><b>MONGODB</b>: ApsaraDB for MongoDB.</description></item>
        /// <item><description><b>DISTRIBUTED_DMSLOGICDB</b>: Data Management (DMS) logical database.</description></item>
        /// <item><description><b>LINDORM</b>: Lindorm.</description></item>
        /// </list>
        /// <para><b>Self-managed databases</b></para>
        /// <list type="bullet">
        /// <item><description><b>OTHER</b>: A self-managed database with a public IP address.</description></item>
        /// <item><description><b>ECS</b>: A self-managed database hosted on an ECS instance.</description></item>
        /// <item><description><b>EXPRESS</b>: A self-managed database connected over an Express Connect circuit.</description></item>
        /// <item><description><b>CEN</b>: A self-managed database connected over a Cloud Enterprise Network (CEN) instance.</description></item>
        /// <item><description><b>DG</b>: A self-managed database connected over a database gateway.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the source instance is a PolarDB for PostgreSQL (Compatible with Oracle) cluster, you must set this parameter to <b>OTHER</b> or <b>EXPRESS</b> to treat it as a self-managed database and connect it over a public IP address or an Express Connect circuit.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>For more information about the supported source and destination databases, see <a href="https://help.aliyun.com/document_detail/131497.html">Supported databases</a>.</description></item>
        /// <item><description>If the source instance is a self-managed database, you must also complete the corresponding preparations. For more information, see <a href="https://help.aliyun.com/document_detail/130607.html">Preparations overview</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("SourceEndpointInstanceType")]
        [Validation(Required=false)]
        public string SourceEndpointInstanceType { get; set; }

        /// <summary>
        /// <para>The system ID (SID) of the Oracle database.</para>
        /// <remarks>
        /// <para>This parameter is available and required only when <b>SourceEndpointEngineName</b> is set to <b>Oracle</b> and the Oracle database is a non-RAC instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testsid</para>
        /// </summary>
        [NameInMap("SourceEndpointOracleSID")]
        [Validation(Required=false)]
        public string SourceEndpointOracleSID { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account ID to which the source instance belongs.</para>
        /// <remarks>
        /// <para>Specifying this parameter indicates that you want to execute data migration or synchronization across Alibaba Cloud accounts. You must also specify the <b>SourceEndpointRole</b> parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>140692647406****</para>
        /// </summary>
        [NameInMap("SourceEndpointOwnerID")]
        [Validation(Required=false)]
        public string SourceEndpointOwnerID { get; set; }

        /// <summary>
        /// <para>The password of the database account for the source database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test123456</para>
        /// </summary>
        [NameInMap("SourceEndpointPassword")]
        [Validation(Required=false)]
        public string SourceEndpointPassword { get; set; }

        /// <summary>
        /// <para>The database service port of the source instance.</para>
        /// <remarks>
        /// <para>This parameter is active and required only when the source instance is a self-managed database.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("SourceEndpointPort")]
        [Validation(Required=false)]
        public string SourceEndpointPort { get; set; }

        /// <summary>
        /// <para>The area of the source instance. For details, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>This parameter is required if the source instance is an ApsaraDB database.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SourceEndpointRegion")]
        [Validation(Required=false)]
        public string SourceEndpointRegion { get; set; }

        /// <summary>
        /// <para>The name of the RAM role configured for the Alibaba Cloud account to which the source instance belongs.</para>
        /// <remarks>
        /// <para>This parameter is required when you migrate or synchronize data across Alibaba Cloud accounts. For more information about the required permissions and authorization method for this role, see <a href="https://help.aliyun.com/document_detail/48468.html">Configure RAM authorization for cross-account data migration or synchronization</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ram-for-dts</para>
        /// </summary>
        [NameInMap("SourceEndpointRole")]
        [Validation(Required=false)]
        public string SourceEndpointRole { get; set; }

        /// <summary>
        /// <para>The database account of the source database.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>In most cases, you must specify the database account of the source database.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The permissions required for migrating or synchronizing data vary based on the database engine. For more information, see <a href="https://help.aliyun.com/document_detail/175878.html">Prepare database accounts for data migration</a> and <a href="https://help.aliyun.com/document_detail/213152.html">Prepare database accounts for data synchronization</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dtstest</para>
        /// </summary>
        [NameInMap("SourceEndpointUserName")]
        [Validation(Required=false)]
        public string SourceEndpointUserName { get; set; }

        /// <summary>
        /// <para>The instance ID of the vSwitch for the data delivery link.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp10df3mxae6lpmku****</para>
        /// </summary>
        [NameInMap("SourceEndpointVSwitchID")]
        [Validation(Required=false)]
        public string SourceEndpointVSwitchID { get; set; }

        /// <summary>
        /// <para>The path of the CA certificate when the source database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/ca-cert.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/ca-cert.pem</a></para>
        /// </summary>
        [NameInMap("SrcCaCertificateOssUrl")]
        [Validation(Required=false)]
        public string SrcCaCertificateOssUrl { get; set; }

        /// <summary>
        /// <para>The password of the CA certificate when the source database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DtsCert****2026</para>
        /// </summary>
        [NameInMap("SrcCaCertificatePassword")]
        [Validation(Required=false)]
        public string SrcCaCertificatePassword { get; set; }

        /// <summary>
        /// <para>The path of the client certificate when the source database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-cert.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-cert.pem</a></para>
        /// </summary>
        [NameInMap("SrcClientCertOssUrl")]
        [Validation(Required=false)]
        public string SrcClientCertOssUrl { get; set; }

        /// <summary>
        /// <para>The path of the client certificate private key when the source database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-key.pem">https://dts-example.oss-cn-hangzhou.aliyuncs.com/client-key.pem</a></para>
        /// </summary>
        [NameInMap("SrcClientKeyOssUrl")]
        [Validation(Required=false)]
        public string SrcClientKeyOssUrl { get; set; }

        /// <summary>
        /// <para>The password of the client certificate private key when the source database is connected over SSL.</para>
        /// <remarks>
        /// <para>This feature is not supported. Do not specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DtsCert****2026</para>
        /// </summary>
        [NameInMap("SrcClientPassword")]
        [Validation(Required=false)]
        public string SrcClientPassword { get; set; }

        /// <summary>
        /// <para>The primary vSwitch at the source end of the VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("SrcPrimaryVswId")]
        [Validation(Required=false)]
        public string SrcPrimaryVswId { get; set; }

        /// <summary>
        /// <para>The secondary vSwitch at the source end of the VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("SrcSecondaryVswId")]
        [Validation(Required=false)]
        public string SrcSecondaryVswId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform schema migration or initial schema synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes. This is the default value.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If <b>JobType</b> is set to <b>CHECK</b>, you can only set this parameter to <b>false</b>.</para>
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
        /// <item><description><b>Forward</b>: Forward synchronization.</description></item>
        /// <item><description><b>Reverse</b>: Reverse synchronization.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>Forward</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when the synchronization topology of the synchronization task is two-way and the value is set to <b>Reverse</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Forward</para>
        /// </summary>
        [NameInMap("SynchronizationDirection")]
        [Validation(Required=false)]
        public string SynchronizationDirection { get; set; }

    }

}
