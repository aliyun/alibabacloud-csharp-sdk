// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class CreateDtsInstanceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable auto-renewal upon expiration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: no. This is the default value.</description></item>
        /// <item><description><b>true</b>: yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically start the task after the purchase is completed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: no. This is the default value.</description></item>
        /// <item><description><b>true</b>: yes.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when it is set to <b>true</b> and a valid task ID is specified for the <b>JobId</b> parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoStart")]
        [Validation(Required=false)]
        public bool? AutoStart { get; set; }

        /// <summary>
        /// <para>The specifications of the ETL task. Unit: compute unit (CU). 1 CU equals 1 vCPU and 4 GB of memory. The value must be an integer greater than or equal to 2.
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <remarks>
        /// <para>If you specify this parameter, the <a href="https://help.aliyun.com/document_detail/212324.html">ETL feature</a> is enabled to perform data cleaning and transformation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ComputeUnit")]
        [Validation(Required=false)]
        public int? ComputeUnit { get; set; }

        /// <summary>
        /// <para>The number of private custom ApsaraDB RDS instances under PolarDB-X. Default value: <b>1</b>.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>SourceEndpointEngineName</b> is set to <b>drds</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("DatabaseCount")]
        [Validation(Required=false)]
        public int? DatabaseCount { get; set; }

        /// <summary>
        /// <para>The database engine type of the destination instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MySQL</b>: MySQL database, including ApsaraDB RDS for MySQL and self-managed MySQL databases.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL cluster.</description></item>
        /// <item><description><b>polardb_o</b>: PolarDB O engine.</description></item>
        /// <item><description><b>polardb_pg</b>: PolarDB for PostgreSQL cluster.</description></item>
        /// <item><description><b>Redis</b>: Redis database, including Tair (Redis® OSS-Compatible) and self-managed Redis databases.</description></item>
        /// <item><description><b>DRDS</b>: cloud-native distributed database PolarDB-X 1.0.</description></item>
        /// <item><description><b>PolarDBX20</b>: cloud-native distributed database PolarDB-X 2.0.</description></item>
        /// <item><description><b>PostgreSQL</b>: self-managed PostgreSQL database.</description></item>
        /// <item><description><b>odps</b>: MaxCompute.</description></item>
        /// <item><description><b>oracle</b>: self-managed Oracle database.</description></item>
        /// <item><description><b>mongodb</b>: MongoDB database, including ApsaraDB for MongoDB and self-managed MongoDB databases.</description></item>
        /// <item><description><b>tidb</b>: TiDB database.</description></item>
        /// <item><description><b>ADS</b>: cloud-native data warehouse AnalyticDB MySQL 2.0.</description></item>
        /// <item><description><b>ADB30</b>: cloud-native data warehouse AnalyticDB MySQL 3.0.</description></item>
        /// <item><description><b>Greenplum</b>: cloud-native data warehouse AnalyticDB PostgreSQL.</description></item>
        /// <item><description><b>MSSQL</b>: SQL Server database, including ApsaraDB RDS for SQL Server and self-managed SQL Server databases.</description></item>
        /// <item><description><b>kafka</b>: Kafka database, including MSMQ for Apache Kafka and self-managed Kafka clusters.</description></item>
        /// <item><description><b>DataHub</b>: DataHub.</description></item>
        /// <item><description><b>DB2</b>: self-managed Db2 for LUW database.</description></item>
        /// <item><description><b>as400</b>: AS/400.</description></item>
        /// <item><description><b>Tablestore</b>: Tablestore.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>MySQL</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>For more information about the supported source and destination databases, see <a href="https://help.aliyun.com/document_detail/130744.html">Supported databases, initial synchronization types, and synchronization topology</a> and <a href="https://help.aliyun.com/document_detail/26618.html">Supported databases and migration types</a>.</description></item>
        /// <item><description>You must specify this parameter or <b>JobId</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("DestinationEndpointEngineName")]
        [Validation(Required=false)]
        public string DestinationEndpointEngineName { get; set; }

        /// <summary>
        /// <para>The region of the destination instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>You must specify this parameter or <b>JobId</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DestinationRegion")]
        [Validation(Required=false)]
        public string DestinationRegion { get; set; }

        /// <summary>
        /// <para>The region to which the instance belongs. The value must be the same as the value of <b>RegionId</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DtsRegion")]
        [Validation(Required=false)]
        public string DtsRegion { get; set; }

        /// <summary>
        /// <para>The number of DU resources allocated to the DTS task in the dedicated DTS cluster. Valid values: <b>1</b> to <b>100</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The specified value must be within the range of available DUs in the dedicated DTS cluster.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>For more information about dedicated DTS clusters, see <a href="https://help.aliyun.com/document_detail/417481.html">What is a dedicated DTS cluster?</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("Du")]
        [Validation(Required=false)]
        public int? Du { get; set; }

        /// <summary>
        /// <para>The billing type for change tracking. Valid values: <b>ONLY_CONFIGURATION_FEE</b> (only the configuration fee is charged and the data traffic fee is waived) and <b>CONFIGURATION_FEE_AND_DATA_FEE</b> (the data traffic fee is charged in addition to the configuration fee).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ONLY_CONFIGURATION_FEE</para>
        /// </summary>
        [NameInMap("FeeType")]
        [Validation(Required=false)]
        public string FeeType { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the DTS Insight intelligent O&amp;M module for the newly created DTS instance. For task types that support DTS Insight, enabling this module adds the Insight component to the purchase request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: yes.</description></item>
        /// <item><description>false: no.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("InsightModule")]
        [Validation(Required=false)]
        public bool? InsightModule { get; set; }

        /// <summary>
        /// <para>The specifications of the data migration or data synchronization instance.</para>
        /// <list type="bullet">
        /// <item><description>Supported specifications for data migration instances: <b>xxlarge</b>, <b>xlarge</b>, <b>large</b>, <b>medium</b>, and <b>small</b>.</description></item>
        /// <item><description>Supported specifications for data synchronization instances: <b>large</b>, <b>medium</b>, <b>small</b>, and <b>micro</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>For more information about the performance of different specifications, see <a href="https://help.aliyun.com/document_detail/26606.html">Specifications of data migration instances</a> and <a href="https://help.aliyun.com/document_detail/26605.html">Specifications of data synchronization instances</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>xxlarge</para>
        /// </summary>
        [NameInMap("InstanceClass")]
        [Validation(Required=false)]
        public string InstanceClass { get; set; }

        /// <summary>
        /// <para>The task ID (<b>DtsJobId</b>) returned by the <b>ConfigureDtsJob</b> operation.</para>
        /// <remarks>
        /// <para>If you specify this parameter, you do not need to specify the <b>SourceRegion</b>, <b>DestinationRegion</b>, <b>Type</b>, <b>SourceEndpointEngineName</b>, or <b>DestinationEndpointEngineName</b> parameters. Even if you specify them, the configurations in <b>JobId</b> prevail.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>bi6e22ay243****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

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

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PrePaid</b>: subscription.</description></item>
        /// <item><description><b>PostPaid</b>: pay-as-you-go.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Note: This parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>PrePaid</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The billing method of the subscription instance. Valid values: <b>Year</b> and <b>Month</b>.</para>
        /// <remarks>
        /// <para>This parameter is valid and required only when <b>PayType</b> is set to <b>PrePaid</b> (subscription).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Month</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The number of instances that you want to purchase.</para>
        /// <remarks>
        /// <para>You can purchase only one instance in a single call.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Quantity")]
        [Validation(Required=false)]
        public int? Quantity { get; set; }

        /// <summary>
        /// <para>The region of the instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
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
        /// <para>The database engine type of the source instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MySQL</b>: MySQL database, including ApsaraDB RDS for MySQL and self-managed MySQL databases.</description></item>
        /// <item><description><b>PolarDB</b>: PolarDB for MySQL cluster.</description></item>
        /// <item><description><b>polardb_o</b>: PolarDB O engine.</description></item>
        /// <item><description><b>polardb_pg</b>: PolarDB for PostgreSQL cluster.</description></item>
        /// <item><description><b>Redis</b>: Redis database, including Tair (Redis® OSS-Compatible) and self-managed Redis databases.</description></item>
        /// <item><description><b>DRDS</b>: cloud-native distributed database PolarDB-X 1.0.</description></item>
        /// <item><description><b>PolarDBX20</b>: cloud-native distributed database PolarDB-X 2.0.</description></item>
        /// <item><description><b>PostgreSQL</b>: self-managed PostgreSQL database.</description></item>
        /// <item><description><b>odps</b>: MaxCompute.</description></item>
        /// <item><description><b>oracle</b>: self-managed Oracle database.</description></item>
        /// <item><description><b>mongodb</b>: MongoDB database, including ApsaraDB for MongoDB and self-managed MongoDB databases.</description></item>
        /// <item><description><b>tidb</b>: TiDB database.</description></item>
        /// <item><description><b>ADS</b>: cloud-native data warehouse AnalyticDB MySQL 2.0.</description></item>
        /// <item><description><b>ADB30</b>: cloud-native data warehouse AnalyticDB MySQL 3.0.</description></item>
        /// <item><description><b>Greenplum</b>: cloud-native data warehouse AnalyticDB PostgreSQL.</description></item>
        /// <item><description><b>MSSQL</b>: SQL Server database, including ApsaraDB RDS for SQL Server and self-managed SQL Server databases.</description></item>
        /// <item><description><b>kafka</b>: Kafka database, including MSMQ for Apache Kafka and self-managed Kafka clusters.</description></item>
        /// <item><description><b>DataHub</b>: DataHub.</description></item>
        /// <item><description><b>DB2</b>: self-managed Db2 for LUW database.</description></item>
        /// <item><description><b>as400</b>: AS/400.</description></item>
        /// <item><description><b>Tablestore</b>: Tablestore.</description></item>
        /// <item><description><b>OceanBase</b>: OceanBase (MySQL mode). This engine is supported only for data migration instances.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>MySQL</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>For more information about the supported source and destination databases, see <a href="https://help.aliyun.com/document_detail/130744.html">Supported databases, initial synchronization types, and synchronization topology</a> and <a href="https://help.aliyun.com/document_detail/26618.html">Supported databases and migration types</a>.</description></item>
        /// <item><description>You must specify this parameter or <b>JobId</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("SourceEndpointEngineName")]
        [Validation(Required=false)]
        public string SourceEndpointEngineName { get; set; }

        /// <summary>
        /// <para>The region of the source instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>You must specify this parameter or <b>JobId</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SourceRegion")]
        [Validation(Required=false)]
        public string SourceRegion { get; set; }

        /// <summary>
        /// <para>The synchronization topology. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>oneway</b>: one-way synchronization. This is the default value.</description></item>
        /// <item><description><b>bidirectional</b>: two-way synchronization.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oneway</para>
        /// </summary>
        [NameInMap("SyncArchitecture")]
        [Validation(Required=false)]
        public string SyncArchitecture { get; set; }

        /// <summary>
        /// <para>The instance type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MIGRATION</b>: data migration.</description></item>
        /// <item><description><b>SYNC</b>: data synchronization.</description></item>
        /// <item><description><b>SUBSCRIBE</b>: change tracking.<remarks>
        /// <para>You must specify this parameter or <b>JobId</b>.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SYNC</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The purchase duration of the subscription instance.</para>
        /// <list type="bullet">
        /// <item><description>Valid values when <b>Period</b> is set to <b>Month</b>: 1, 2, 3, 4, 5, 6, 7, 8, and 9.</description></item>
        /// <item><description>Valid values when <b>Period</b> is set to <b>Year</b>: 1, 2, 3, and 5.<remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is valid and required only when <b>PayType</b> is set to <b>PrePaid</b> (subscription).</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// <item><description>You can specify the billing method of the subscription instance in the <b>Period</b> parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("UsedTime")]
        [Validation(Required=false)]
        public int? UsedTime { get; set; }

    }

}
