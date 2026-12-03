// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class CreateDBInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The number of ApsaraDB RDS for MySQL instances to create. This parameter is applicable only when you create multiple ApsaraDB RDS for MySQL instances at a time.</para>
        /// <para>Valid values: <b>1</b> to <b>20</b>. Default value: <b>1</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When you create multiple ApsaraDB RDS for MySQL instances, you can use the <b>Tag.Key</b> and <b>Tag.Value</b> parameters to add tags to the instances in the same batch. This facilitates instance management by tag after the instances are created.</description></item>
        /// <item><description>After multiple ApsaraDB RDS for MySQL instances are created, the operation returns only the <b>TaskId</b>, <b>RequestId</b>, and <b>Message</b> parameters, and does not return other detail parameters. To query the details of a specific instance, you can call the DescribeDBInstanceAttribute operation.</description></item>
        /// <item><description>If <b>Engine</b> is not set to <b>MySQL</b> and the value of this parameter is greater than <b>1</b>, the operation fails and returns the error code InvalidParam.Engine.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public int? Amount { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically create a proxy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: enables automatic creation. By default, a general-purpose proxy is created.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: disables automatic creation.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoCreateProxy")]
        [Validation(Required=false)]
        public bool? AutoCreateProxy { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic payment. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables automatic payment. You must ensure that your account balance is sufficient.</description></item>
        /// <item><description><b>false</b>: generates an order but does not deduct fees.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Default value: true. If your payment method has an insufficient balance, you can set AutoPay to false. In this case, an unpaid order is generated, and you can log on to the ApsaraDB RDS console to complete the payment.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable auto-renewal for the instance. This parameter is valid only when you create a subscription instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b></description></item>
        /// <item><description><b>false</b></description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you purchase the instance on a monthly basis, the auto-renewal epoch is one month.</description></item>
        /// <item><description>If you purchase the instance on a yearly basis, the auto-renewal epoch is one year.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoRenew")]
        [Validation(Required=false)]
        public string AutoRenew { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable or disable automatic minor version upgrades. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Auto</b>: Enabled.</description></item>
        /// <item><description><b>Manual</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Auto</para>
        /// </summary>
        [NameInMap("AutoUpgradeMinorVersion")]
        [Validation(Required=false)]
        public string AutoUpgradeMinorVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a voucher. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: uses a voucher.</description></item>
        /// <item><description><b>false</b>: does not use a voucher. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you use a voucher and later need to downgrade the instance, the amount deducted by the voucher will not be refunded.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoUseCoupon")]
        [Validation(Required=false)]
        public bool? AutoUseCoupon { get; set; }

        /// <summary>
        /// <para>The configuration information for Babelfish for ApsaraDB RDS for PostgreSQL.</para>
        /// <para>Configuration format: {&quot;babelfishEnabled&quot;:&quot;true&quot;,&quot;migrationMode&quot;:&quot;xxxxxxx&quot;,&quot;masterUsername&quot;:&quot;xxxxxxx&quot;,&quot;masterUserPassword&quot;:&quot;xxxxxxxx&quot;}</para>
        /// <para>Parameter description:</para>
        /// <list type="bullet">
        /// <item><description><b>babelfishEnabled</b>: specifies whether to enable Babelfish. Set the value to <b>true</b> to enable Babelfish. By default, Babelfish is disabled if this parameter is not specified.</description></item>
        /// <item><description><b>migrationMode</b>: the database mode. Set the value to <b>single-db</b> for the single-database mode, or <b>multi-db</b> for the multi-database mode.</description></item>
        /// <item><description><b>masterUsername</b>: the initial administrator account. The username can contain lowercase letters, digits, and underscores (_). It must start with a letter and end with a letter or digit. It can be up to 63 characters in length and cannot start with pg.</description></item>
        /// <item><description><b>masterUserPassword</b>: the password of the administrator account. The password must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters. It must be 8 to 32 characters in length. Special characters include ! @ # $ % ^ &amp; * () _ + - =.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is applicable only to ApsaraDB RDS for PostgreSQL instances. For more information about Babelfish for ApsaraDB RDS for PostgreSQL, see <a href="https://help.aliyun.com/document_detail/428613.html">Babelfish overview</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;babelfishEnabled&quot;:&quot;true&quot;,&quot;migrationMode&quot;:&quot;single-db&quot;,&quot;masterUsername&quot;:&quot;babelfish_user&quot;,&quot;masterUserPassword&quot;:&quot;Babelfish123!&quot;}</para>
        /// </summary>
        [NameInMap("BabelfishConfig")]
        [Validation(Required=false)]
        public string BabelfishConfig { get; set; }

        [NameInMap("BpeEnabled")]
        [Validation(Required=false)]
        public string BpeEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the I/O performance burst feature for premium performance cloud disks. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables the feature.</description></item>
        /// <item><description><b>false</b>: shutdown.<remarks>
        /// <para>For more information about the I/O performance burst feature for premium performance cloud disks, see <a href="https://help.aliyun.com/document_detail/2340501.html">What are premium performance cloud disks?</a>.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BurstingEnabled")]
        [Validation(Required=false)]
        public bool? BurstingEnabled { get; set; }

        /// <summary>
        /// <para>The business extension parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>121436975448952</para>
        /// </summary>
        [NameInMap("BusinessInfo")]
        [Validation(Required=false)]
        public string BusinessInfo { get; set; }

        /// <summary>
        /// <para>The instance edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Regular instances</para>
        /// <list type="bullet">
        /// <item><description><b>Basic</b>: Basic Edition.</description></item>
        /// <item><description><b>HighAvailability</b>: high availability series.</description></item>
        /// <item><description><b>cluster</b>: Cluster Edition for MySQL or PostgreSQL.</description></item>
        /// <item><description><b>AlwaysOn</b>: Cluster Edition for SQL Server.</description></item>
        /// <item><description><b>Finance</b>: RDS Enterprise Edition.<remarks>
        /// <para>This parameter is required when you create a SQL Server Cluster Edition&lt;props=&quot;china&quot;&gt;, Basic Edition Standard Edition, or Basic Edition Enterprise Edition instance. For example, when you create a Basic Edition 2022 Cluster Edition (2022_ent) instance, you must set this parameter to Basic.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Serverless instances</para>
        /// <list type="bullet">
        /// <item><description><b>serverless_basic</b>: Serverless Basic Edition. This value is applicable only to MySQL and PostgreSQL.</description></item>
        /// <item><description><b>serverless_standard</b>: Serverless high availability series. This value is applicable only to MySQL and PostgreSQL.</description></item>
        /// <item><description><b>serverless_ha</b>: SQL Server Serverless high availability series.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required when PayType is set to Serverless.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HighAvailability</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token, but you must make sure that the token is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ETnLKlblzczshOTUbOCz****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the <a href="https://help.aliyun.com/document_detail/2701832.html">data archiving</a> feature for premium performance cloud disks. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables the feature.</description></item>
        /// <item><description><b>false</b>: shutdown.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ColdDataEnabled")]
        [Validation(Required=false)]
        public bool? ColdDataEnabled { get; set; }

        /// <summary>
        /// <para>The access mode of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Standard</b>: standard access mode.</description></item>
        /// <item><description><b>Safe</b>: database proxy mode.</description></item>
        /// </list>
        /// <para>By default, the system allocates an access mode.</para>
        /// <remarks>
        /// <para>SQL Server 2012, 2016, and 2017 instances only support the standard access mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Standard</para>
        /// </summary>
        [NameInMap("ConnectionMode")]
        [Validation(Required=false)]
        public string ConnectionMode { get; set; }

        /// <summary>
        /// <para>The internal endpoint of the database.</para>
        /// <para>Endpoint format: xxx.mysql.rds.aliyuncs.com, where xxx is the prefix of the instance ID, such as rm-uf6wjk5***.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-uf6wjk5****.mysql.rds.aliyuncs.com</para>
        /// </summary>
        [NameInMap("ConnectionString")]
        [Validation(Required=false)]
        public string ConnectionString { get; set; }

        /// <summary>
        /// <para>The strategy for creating multiple instances at a time. This parameter takes effect only when <b>Amount</b> is greater than 1. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Atomicity</b>: atomic strategy. All instances in the same batch are created successfully, or if one instance fails to be created, all instances fail to be created. This is the default value.</description></item>
        /// <item><description><b>Partial</b>: non-atomic strategy. The creation of an instance is not affected by other instances in the same batch.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Atomicity</para>
        /// </summary>
        [NameInMap("CreateStrategy")]
        [Validation(Required=false)]
        public string CreateStrategy { get; set; }

        /// <summary>
        /// <para>The custom extension parameter used to pass additional information internally.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Internal reserved field. You do not need to specify it</para>
        /// </summary>
        [NameInMap("CustomExtraInfo")]
        [Validation(Required=false)]
        public string CustomExtraInfo { get; set; }

        /// <summary>
        /// <para>The instance type. You can specify a standard or YiTian instance type. For more details, see <a href="https://help.aliyun.com/document_detail/26312.html">Primary instance types</a>.</para>
        /// <para>To create a Serverless instance, set this parameter to one of the following values:</para>
        /// <list type="bullet">
        /// <item><description>MySQL Basic Edition: <b>mysql.n2.serverless.1c</b></description></item>
        /// <item><description>MySQL high availability series: <b>mysql.n2.serverless.2c</b></description></item>
        /// <item><description>SQL Server: <b>mssql.mem2.serverless.s2</b></description></item>
        /// <item><description>PostgreSQL Basic Edition: <b>pg.n2.serverless.1c</b></description></item>
        /// <item><description>PostgreSQL high availability series: <b>pg.n2.serverless.2c</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mysql.n2.medium.2c</para>
        /// </summary>
        [NameInMap("DBInstanceClass")]
        [Validation(Required=false)]
        public string DBInstanceClass { get; set; }

        /// <summary>
        /// <para>The instance name. The name must be 2 to 255 characters in length. It must start with a letter or a Chinese character and can contain letters, Chinese characters, digits, and hyphens (-).</para>
        /// <remarks>
        /// <para>It cannot start with http:// or https://.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testInstance</para>
        /// </summary>
        [NameInMap("DBInstanceDescription")]
        [Validation(Required=false)]
        public string DBInstanceDescription { get; set; }

        /// <summary>
        /// <para>The network connectivity type of the instance. Set the value to <b>Intranet</b>, which indicates an internal network connection.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Intranet</para>
        /// </summary>
        [NameInMap("DBInstanceNetType")]
        [Validation(Required=false)]
        public string DBInstanceNetType { get; set; }

        /// <summary>
        /// <para>Instance storage capacity of the instance. Unit: GB. Instance storage capacity increases in increments of 5 GB. For more information about the valid values, see <a href="https://help.aliyun.com/document_detail/26312.html">Instance types</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("DBInstanceStorage")]
        [Validation(Required=false)]
        public int? DBInstanceStorage { get; set; }

        /// <summary>
        /// <para>The instance storage type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>local_ssd</b>: high-performance local SSD (recommended).</description></item>
        /// <item><description><b>general_essd</b>: premium performance cloud disk (recommended).</description></item>
        /// <item><description><b>cloud_essd</b>: PL1 ESSD.</description></item>
        /// <item><description><b>cloud_essd2</b>: PL2 ESSD.</description></item>
        /// <item><description><b>cloud_essd3</b>: PL3 ESSD.</description></item>
        /// <item><description><b>cloud_ssd</b>: standard SSD (not recommended, and unavailable in some regions).</description></item>
        /// </list>
        /// <para>The default value of this parameter is automatically determined based on the instance type specified by <b>DBInstanceClass</b>:</para>
        /// <list type="bullet">
        /// <item><description>If the instance type is a high-performance local SSD type, the default value is <b>local_ssd</b>.</description></item>
        /// <item><description>If the instance type is a cloud disk type, the default value is <b>cloud_essd</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Serverless instances only support PL1 ESSDs and premium performance cloud disks.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>general_essd</para>
        /// </summary>
        [NameInMap("DBInstanceStorageType")]
        [Validation(Required=false)]
        public string DBInstanceStorageType { get; set; }

        /// <summary>
        /// <para>Specifies whether table names are case-sensitive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Table names are not case-sensitive. This is the default value.</description></item>
        /// <item><description><b>false</b>: Table names are case-sensitive.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DBIsIgnoreCase")]
        [Validation(Required=false)]
        public string DBIsIgnoreCase { get; set; }

        /// <summary>
        /// <para>The ID of the parameter template. You can call the DescribeParameterGroups operation to query the parameter template ID.</para>
        /// <remarks>
        /// <para>This parameter is supported only for MySQL and PostgreSQL. If you do not specify this parameter, the default parameter template is used. You can also create a custom parameter template and use it here.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>rpg-sys-****</para>
        /// </summary>
        [NameInMap("DBParamGroupId")]
        [Validation(Required=false)]
        public string DBParamGroupId { get; set; }

        /// <summary>
        /// <para>The time zone of the instance. This parameter takes effect only when <b>Engine</b> is set to <b>MySQL</b> or <b>PostgreSQL</b>.</para>
        /// <list type="bullet">
        /// <item><description>If <b>Engine</b> is set to <b>MySQL</b>:<list type="bullet">
        /// <item><description>This parameter specifies the UTC time zone. Valid values: <b>-12:59</b> to <b>+13:00</b>.</description></item>
        /// <item><description>For an instance with Premium Local SSDs, you can use a named time zone, such as Asia/Hong_Kong. For more information about named time zones, see <a href="https://help.aliyun.com/document_detail/297356.html">Named time zones</a>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>If <b>Engine</b> is set to <b>PostgreSQL</b>:<list type="bullet">
        /// <item><description>This parameter specifies a named time zone. UTC time zones are not supported. For more information about named time zones, see <a href="https://help.aliyun.com/document_detail/297356.html">Named time zones</a>.</description></item>
        /// <item><description>This parameter can be configured only when the instance uses cloud disks.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can set the time zone when you purchase a primary instance. Read-only instances do not support parameter settings and inherit the time zone of the primary instance.</description></item>
        /// <item><description>If you do not specify this parameter, the system selects the default time zone based on the region where the instance is created.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>+08:00</para>
        /// </summary>
        [NameInMap("DBTimeZone")]
        [Validation(Required=false)]
        public string DBTimeZone { get; set; }

        /// <summary>
        /// <para>The ID of the dedicated host group.</para>
        /// <para>Specify this parameter when you create an ApsaraDB RDS instance in a dedicated cluster.</para>
        /// <list type="bullet">
        /// <item><description>You can call the DescribeDedicatedHostGroups operation to query dedicated host groups.</description></item>
        /// <item><description>If you have not created a dedicated host group, you can call the CreateDedicatedHostGroup operation to create one.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dhg-4n****</para>
        /// </summary>
        [NameInMap("DedicatedHostGroupId")]
        [Validation(Required=false)]
        public string DedicatedHostGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the release protection feature for the instance. This feature is supported only for pay-as-you-go instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables the feature.</description></item>
        /// <item><description><b>false</b>: disables the feature. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DeletionProtection")]
        [Validation(Required=false)]
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a precheck on the instance creation operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: performs a precheck but does not create the instance. The check items include request parameters, request format, business limits, and inventory.</description></item>
        /// <item><description><b>false</b>: sends a normal request and creates the instance directly after the check passes. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        [NameInMap("EnableLakehouse")]
        [Validation(Required=false)]
        public bool? EnableLakehouse { get; set; }

        /// <summary>
        /// <para>The ID of the key used for cloud disk encryption in the same region. If you specify this parameter, cloud disk encryption is enabled and cannot be disabled. You must also specify <b>RoleARN</b>.</para>
        /// <para>You can view the key ID in the Key Management Service (KMS) console or create a new key. For more information, see <a href="https://help.aliyun.com/document_detail/181610.html">Create a CMK</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>For ApsaraDB RDS for MySQL, ApsaraDB RDS for PostgreSQL, and ApsaraDB RDS for SQL Server, you do not need to specify this parameter. You only need to specify <b>RoleARN</b> to use the service key to create an instance with cloud disk encryption enabled.</description></item>
        /// <item><description>You can use RAM authorization to require RAM users to enable cloud disk encryption when they create instances. If cloud disk encryption is not enabled, the instances cannot be created. The following RAM policy configuration is used:
        /// <c>{&quot;Version&quot;:&quot;1&quot;,&quot;Statement&quot;:[{&quot;Effect&quot;:&quot;Deny&quot;,&quot;Action&quot;:&quot;rds:CreateDBInstance&quot;,&quot;Resource&quot;:&quot;*&quot;,&quot;Condition&quot;:{&quot;StringEquals&quot;:{&quot;rds:DiskEncryptionRequired&quot;:&quot;false&quot;}}}]}</c>
        /// Warning: This configuration also affects the CreateOrder operation for creating instances in the console.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0d24*****-da7b-4786-b981-9a164dxxxxxx</para>
        /// </summary>
        [NameInMap("EncryptionKey")]
        [Validation(Required=false)]
        public string EncryptionKey { get; set; }

        /// <summary>
        /// <para>The database engine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MySQL</b></description></item>
        /// <item><description><b>SQLServer</b></description></item>
        /// <item><description><b>PostgreSQL</b></description></item>
        /// <item><description><b>MariaDB</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The database engine version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Regular instances<list type="bullet">
        /// <item><description>MySQL: <b>5.5</b>, <b>5.6</b>, <b>5.7</b>, <b>8.0</b>, and <b>8.4</b></description></item>
        /// <item><description>SQL Server: <b>08r2_ent_ha</b> (cloud disk edition, discontinued), <b>2008r2</b> (high-performance local SSD edition, discontinued), <b>2012</b> (Enterprise Edition Basic), <b>2012_ent_ha</b>, <b>2012_std_ha</b>, <b>2012_web</b>, <b>2014_ent_ha</b>, <b>2014_std_ha</b>, <b>2016_ent_ha</b>, <b>2016_std_ha</b>, <b>2016_web</b>, <b>2017_ent</b>, <b>2017_std_ha</b>, <b>2017_web</b>, <b>2019_ent</b>, <b>2019_std_ha</b>, <b>2019_web</b>, <b>2022_ent</b>, <b>2022_std_ha</b>, <b>2022_web</b>, <b>2025_ent</b>, and <b>2025_std</b></description></item>
        /// <item><description>PostgreSQL: <b>10.0</b>, <b>11.0</b>, <b>12.0</b>, <b>13.0</b>, <b>14.0</b>, <b>15.0</b>, <b>16.0</b>, <b>17.0</b>, and <b>18.0</b></description></item>
        /// <item><description>MariaDB: <b>10.3</b> and <b>10.6</b></description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Serverless instances<list type="bullet">
        /// <item><description>MySQL: <b>5.7</b> and <b>8.0</b></description></item>
        /// <item><description>SQL Server: <b>2016_std_sl</b>, <b>2017_std_sl</b>, and <b>2019_std_sl</b></description></item>
        /// <item><description>PostgreSQL: <b>14.0</b>, <b>15.0</b>, <b>16.0</b>, <b>17.0</b>, and <b>18.0</b></description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>MariaDB does not support Serverless instances.</description></item>
        /// <item><description>For SQL Server instances, _ent indicates the Cluster Edition, _ent_ha indicates the Enterprise Edition, _std_ha indicates the Standard Edition, and _web indicates the Web Edition.</description></item>
        /// <item><description>SQL Server 2014 instances are not available on the international site.</description></item>
        /// <item><description>Babelfish for ApsaraDB RDS for PostgreSQL instances only support major version 15.0.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8.0</para>
        /// </summary>
        [NameInMap("EngineVersion")]
        [Validation(Required=false)]
        public string EngineVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable <a href="https://help.aliyun.com/document_detail/2856526.html">native replication for ApsaraDB RDS for MySQL</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables the feature.</description></item>
        /// <item><description><b>false</b>: disables the feature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ExternalReplication")]
        [Validation(Required=false)]
        public bool? ExternalReplication { get; set; }

        /// <summary>
        /// <para>The network type of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>VPC</b>: Virtual Private Cloud (VPC).</description></item>
        /// <item><description><b>Classic</b>: classic network.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>ApsaraDB RDS for MySQL cloud disk instances only support VPCs. You must set this parameter to <b>VPC</b>.</description></item>
        /// <item><description>ApsaraDB RDS for PostgreSQL and ApsaraDB RDS for MariaDB instances only support VPCs. You must set this parameter to <b>VPC</b>.</description></item>
        /// <item><description>ApsaraDB RDS for SQL Server Basic Edition and Web Edition instances support both the classic network and VPCs. Other instances only support VPCs. You must set this parameter to <b>VPC</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>VPC</para>
        /// </summary>
        [NameInMap("InstanceNetworkType")]
        [Validation(Required=false)]
        public string InstanceNetworkType { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the <a href="https://help.aliyun.com/document_detail/2527067.html">Buffer Pool Extension (BPE)</a> feature for premium performance cloud disks. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: enables the feature.</description></item>
        /// <item><description><b>0</b>: disables the feature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IoAccelerationEnabled")]
        [Validation(Required=false)]
        public string IoAccelerationEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the <a href="https://help.aliyun.com/document_detail/2858761.html">16KB atomic write</a> feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>optimized</b>: enables the feature.</description></item>
        /// <item><description><b>none</b>: disables the feature. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>optimized</para>
        /// </summary>
        [NameInMap("OptimizedWrites")]
        [Validation(Required=false)]
        public string OptimizedWrites { get; set; }

        /// <summary>
        /// <para>The billing method of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Postpaid</b>: pay-as-you-go.</description></item>
        /// <item><description><b>Prepaid</b>: subscription.</description></item>
        /// <item><description><b>Serverless</b>: Serverless billing method. MariaDB instances are not supported. For more information, see <a href="https://help.aliyun.com/document_detail/411291.html">Overview of ApsaraDB RDS for MySQL Serverless instances</a>, <a href="https://help.aliyun.com/document_detail/604344.html">Overview of ApsaraDB RDS for SQL Server Serverless instances</a>, and <a href="https://help.aliyun.com/document_detail/607742.html">Overview of ApsaraDB RDS for PostgreSQL Serverless instances</a>.<remarks>
        /// <para>The system automatically generates an order and completes the payment. You do not need to manually confirm the payment.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Postpaid</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The subscription period unit of the subscription instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Year</b>: year.</description></item>
        /// <item><description><b>Month</b>: month.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required when <b>PayType</b> is set to <b>Prepaid</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Year</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The port used to initialize the instance upon creation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MySQL: 1000 to 65534</description></item>
        /// <item><description>PostgreSQL, SQL Server, and MariaDB: 1000 to 5999</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        public string Port { get; set; }

        /// <summary>
        /// <para>Settings for the internal network IP address of the instance. The IP address must be within the address range of the specified vSwitch. By default, the system automatically allocates an IP address based on <b>VPCId</b> and <b>VSwitchId</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.16.XX.XX</para>
        /// </summary>
        [NameInMap("PrivateIpAddress")]
        [Validation(Required=false)]
        public string PrivateIpAddress { get; set; }

        /// <summary>
        /// <para>The coupon code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliwood-1688-mobile-promotion</para>
        /// </summary>
        [NameInMap("PromotionCode")]
        [Validation(Required=false)]
        public string PromotionCode { get; set; }

        /// <summary>
        /// <para>The region ID. You can call <a href="https://help.aliyun.com/document_detail/610399.html">DescribeRegions</a> to query the region ID.</para>
        /// <para>This parameter is required.</para>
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
        /// <para>rg-acfmy****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The global resource descriptor (ARN) of the RAM role that is used for the authorization of the ApsaraDB RDS service account to access KMS. You can call the CheckCloudResourceAuthorized operation to query the resource descriptor.</para>
        /// <remarks>
        /// <para>Notice: You must specify <b>RoleARN</b> when you enable cloud disk encryption.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1406****:role/aliyunrdsinstanceencryptiondefaultrole</para>
        /// </summary>
        [NameInMap("RoleARN")]
        [Validation(Required=false)]
        public string RoleARN { get; set; }

        /// <summary>
        /// <para>The <a href="https://help.aliyun.com/document_detail/43185.html">IP address whitelist</a> of the instance. Separate multiple IP addresses or CIDR blocks with commas (,). Duplicate IP addresses or CIDR blocks are not allowed. You can add up to 1,000 IP addresses or CIDR blocks to the whitelist of a single instance. The following formats are supported:</para>
        /// <list type="bullet">
        /// <item><description>IP addresses, such as 10.10.XX.XX.</description></item>
        /// <item><description>CIDR blocks, such as 10.10.XX.XX/24. The number 24 indicates the length of the prefix in the CIDR block, and the prefix length ranges from 1 to 32.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10.10.XX.XX/24</para>
        /// </summary>
        [NameInMap("SecurityIPList")]
        [Validation(Required=false)]
        public string SecurityIPList { get; set; }

        /// <summary>
        /// <para>The settings for the Serverless instance. This parameter is required when you create a Serverless instance.</para>
        /// <remarks>
        /// <para>MariaDB does not support Serverless instances.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ServerlessConfig")]
        [Validation(Required=false)]
        public CreateDBInstanceRequestServerlessConfig ServerlessConfig { get; set; }
        public class CreateDBInstanceRequestServerlessConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the smart pause and start feature for the Serverless instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enables the feature.</description></item>
            /// <item><description><b>false</b>: disables the feature. This is the default value.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is required only for MySQL and PostgreSQL Serverless instances. If no connections are established within 10 minutes, the instance enters the paused state. When a connection is established, the instance automatically resumes.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AutoPause")]
            [Validation(Required=false)]
            public bool? AutoPause { get; set; }

            /// <summary>
            /// <para>The maximum number of RDS capacity units (RCUs) for automatic scaling of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>MySQL: <b>1</b> to <b>32</b></description></item>
            /// <item><description>SQL Server: <b>2</b> to <b>16</b></description></item>
            /// <item><description>PostgreSQL: <b>1</b> to <b>14</b></description></item>
            /// </list>
            /// <remarks>
            /// <para>The value of this parameter must be greater than or equal to <b>MinCapacity</b>, and only integers are supported.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("MaxCapacity")]
            [Validation(Required=false)]
            public double? MaxCapacity { get; set; }

            /// <summary>
            /// <para>The minimum number of RCUs for automatic scaling of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>MySQL: <b>0.5</b> to <b>32</b></description></item>
            /// <item><description>SQL Server: <b>2</b> to <b>16</b> (only integers are supported)</description></item>
            /// <item><description>PostgreSQL: <b>0.5</b> to <b>14</b></description></item>
            /// </list>
            /// <remarks>
            /// <para>The value of this parameter must be less than or equal to <b>MaxCapacity</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("MinCapacity")]
            [Validation(Required=false)]
            public double? MinCapacity { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable forced elastic scaling for the Serverless instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enables the feature.</description></item>
            /// <item><description><b>false</b>: disables the feature. This is the default value.</description></item>
            /// </list>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is required only for MySQL and PostgreSQL Serverless instances. After you enable this feature, the instance may be unavailable for 30 to 120 seconds during forced scaling. Use this feature with caution based on your actual situation.</description></item>
            /// <item><description>Elastic scaling of instance RCUs usually takes effect immediately. However, in some special cases, such as when a large transaction is being executed, the scaling cannot be completed immediately. In this case, you can enable this parameter to perform forced scaling.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("SwitchForce")]
            [Validation(Required=false)]
            public bool? SwitchForce { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable automatic storage expansion. This parameter is supported only for MySQL and PostgreSQL. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Enable</b>: enables automatic storage expansion.</description></item>
        /// <item><description><b>Disable</b>: disables automatic storage expansion. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can also call the ModifyDasInstanceConfig operation to adjust this setting after the instance is created. For more information, see <a href="https://help.aliyun.com/document_detail/173826.html">Configure automatic storage expansion</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Disable</para>
        /// </summary>
        [NameInMap("StorageAutoScale")]
        [Validation(Required=false)]
        public string StorageAutoScale { get; set; }

        /// <summary>
        /// <para>The threshold percentage that triggers automatic storage expansion. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>10</b></description></item>
        /// <item><description><b>20</b></description></item>
        /// <item><description><b>30</b></description></item>
        /// <item><description><b>40</b></description></item>
        /// <item><description><b>50</b></description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required when <b>StorageAutoScale</b> is set to <b>Enable</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("StorageThreshold")]
        [Validation(Required=false)]
        public int? StorageThreshold { get; set; }

        /// <summary>
        /// <para>The upper limit of the total storage capacity for automatic storage expansion. Automatic storage expansion does not cause the total storage capacity of the instance to exceed this value. Unit: GB.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The value must be greater than or equal to 0.</description></item>
        /// <item><description>This parameter is required when <b>StorageAutoScale</b> is set to <b>Enable</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2000</para>
        /// </summary>
        [NameInMap("StorageUpperBound")]
        [Validation(Required=false)]
        public int? StorageUpperBound { get; set; }

        /// <summary>
        /// <para>Deprecated. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gbk</para>
        /// </summary>
        [NameInMap("SystemDBCharset")]
        [Validation(Required=false)]
        public string SystemDBCharset { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateDBInstanceRequestTag> Tag { get; set; }
        public class CreateDBInstanceRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key. Specify this parameter to bind a tag to the instance.</para>
            /// <list type="bullet">
            /// <item><description>If the specified tag key already exists, the tag key is directly bound to the instance. You can call the ListTagResources operation to query existing tags.</description></item>
            /// <item><description>If the specified tag key does not exist, the tag key is created and then bound to the instance.</description></item>
            /// <item><description>Empty strings are not allowed.</description></item>
            /// <item><description>This parameter must be used together with <b>Tag.Value</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>testkey1</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value corresponding to the tag key. Specify this parameter to bind a tag to the instance.</para>
            /// <list type="bullet">
            /// <item><description>If the specified tag value exists for the corresponding tag key, the tag value is directly bound to the instance. You can call the ListTagResources operation to query existing tags.</description></item>
            /// <item><description>If the specified tag value does not exist for the corresponding tag key, the tag value is created and then bound to the instance.</description></item>
            /// <item><description>This parameter must be used together with <b>Tag.Key</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>testvalue1</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the host on which the logger instance is created in the dedicated cluster.</para>
        /// <para>This parameter is required when you create an RDS Enterprise Edition instance in a dedicated cluster. If you do not specify this parameter, the system allocates a host by default.</para>
        /// <list type="bullet">
        /// <item><description>You can invoke the DescribeDedicatedHosts operation to query the host information in the dedicated cluster.</description></item>
        /// <item><description>If you do not have a host, you can invoke the CreateDedicatedHost operation to add one.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp****</para>
        /// </summary>
        [NameInMap("TargetDedicatedHostIdForLog")]
        [Validation(Required=false)]
        public string TargetDedicatedHostIdForLog { get; set; }

        /// <summary>
        /// <para>The ID of the host on which the primary instance is created in the dedicated cluster.</para>
        /// <para>This parameter is required when you create an instance in a dedicated cluster. If you do not specify this parameter, the system automatically assigns a host.</para>
        /// <list type="bullet">
        /// <item><description>You can call the DescribeDedicatedHosts operation to query the host information in the dedicated cluster.</description></item>
        /// <item><description>If you do not have a host, you can call the CreateDedicatedHost operation to add one.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp****</para>
        /// </summary>
        [NameInMap("TargetDedicatedHostIdForMaster")]
        [Validation(Required=false)]
        public string TargetDedicatedHostIdForMaster { get; set; }

        /// <summary>
        /// <para>The ID of the host on which the secondary instance is created in the dedicated cluster.</para>
        /// <para>This parameter is required when you create a high availability series or RDS Enterprise Edition instance in a dedicated cluster. If you do not specify this parameter, the system allocates a host by default.</para>
        /// <list type="bullet">
        /// <item><description>You can invoke the DescribeDedicatedHosts operation to query the host information in the dedicated cluster.</description></item>
        /// <item><description>If you do not have a host, you can invoke the CreateDedicatedHost operation to add one.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp****</para>
        /// </summary>
        [NameInMap("TargetDedicatedHostIdForSlave")]
        [Validation(Required=false)]
        public string TargetDedicatedHostIdForSlave { get; set; }

        /// <summary>
        /// <para>The minor engine version of the instance. This parameter is required only when you create a MySQL or PostgreSQL instance.
        /// Format:</para>
        /// <list type="bullet">
        /// <item><description><para>MySQL: <Instance version>_<Numeric version number>. Examples: rds_20200229, xcluster_20200229, and xcluster80_20200229. Description:</para>
        /// <list type="bullet">
        /// <item><description>rds: high availability series or Basic Edition.</description></item>
        /// <item><description>xcluster: MySQL 5.7 RDS Enterprise Edition.</description></item>
        /// <item><description>xcluster80: MySQL 8.0 RDS Enterprise Edition.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can invoke the DescribeDBMiniEngineVersions operation to query the numeric version number. For more information about the differences between versions, see <a href="https://help.aliyun.com/document_detail/96060.html">AliSQL release notes</a>.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>PostgreSQL: rds_postgres_<Major version>00_<Minor version number>. Example: rds_postgres_1400_20220830. Description:</para>
        /// <list type="bullet">
        /// <item><description>1400: The major version of PostgreSQL is 14.</description></item>
        /// <item><description>20220830: The minor kernel version of AliPG. You can invoke the DescribeDBMiniEngineVersions operation to query the minor kernel version. For more information about the differences between versions, see <a href="https://help.aliyun.com/document_detail/126002.html">PostgreSQL release notes</a>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If Babelfish is enabled in <b>BabelfishConfig</b>, the minor engine version format for an ApsaraDB RDS for PostgreSQL instance is rds_postgres_<Major version>00_<AliPG minor engine version>_babelfish.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>rds_20200229</para>
        /// </summary>
        [NameInMap("TargetMinorVersion")]
        [Validation(Required=false)]
        public string TargetMinorVersion { get; set; }

        /// <summary>
        /// <para>The subscription duration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>Period</b> is set to <b>Year</b>, valid values for <b>UsedTime</b> are <b>1</b> to <b>5</b>.</description></item>
        /// <item><description>If <b>Period</b> is set to <b>Month</b>, valid values for <b>UsedTime</b> are <b>1</b> to <b>11</b>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required when <b>PayType</b> is set to <b>Prepaid</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("UsedTime")]
        [Validation(Required=false)]
        public string UsedTime { get; set; }

        /// <summary>
        /// <para>The ID of the user backup. You can call the ListUserBackupFiles operation to query the backup ID. If you specify this parameter, the instance is created based on the user backup.</para>
        /// <para>To specify this parameter, the following limits apply:</para>
        /// <list type="bullet">
        /// <item><description><b>PayType</b> must be set to <b>Postpaid</b>.</description></item>
        /// <item><description><b>Engine</b> must be set to <b>MySQL</b>.</description></item>
        /// <item><description><b>EngineVersion</b> must be set to <b>5.7</b>.</description></item>
        /// <item><description><b>Category</b> must be set to <b>Basic</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>67798****</para>
        /// </summary>
        [NameInMap("UserBackupId")]
        [Validation(Required=false)]
        public string UserBackupId { get; set; }

        /// <summary>
        /// <para>The VPC ID.</para>
        /// <remarks>
        /// <para>This parameter takes effect only when the network type <b>InstanceNetworkType</b> is set to <b>VPC</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-****</para>
        /// </summary>
        [NameInMap("VPCId")]
        [Validation(Required=false)]
        public string VPCId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// <list type="bullet">
        /// <item><description><b>Zone mapping</b>: The zone of the vSwitch specified by VSwitchId must match the zone of the primary node (ZoneId) and the zone of the secondary node (ZoneIdSlave1). If you specify two vSwitch IDs, their sequence must match the sequence of ZoneId and ZoneIdSlave1.</description></item>
        /// <item><description><b>Network type limit</b>: <b>InstanceNetworkType</b> must be set to <b>VPC</b>.</description></item>
        /// <item><description><b>Multiple vSwitches</b>: If you specify <b>ZoneIdSlave1</b> and the value is not <b>Auto</b>, you must specify two vSwitch IDs and separate them with commas (,).</description></item>
        /// <item><description><b>Character limit</b>: VSwitchId cannot contain special characters such as spaces, exclamation marks (!), number signs (#), currency symbols (¥), ampersands (&amp;), and percent signs (%).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-****</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The whitelist template list.
        /// To configure multiple IP addresses, separate the IP addresses or CIDR blocks with commas (,). Do not add spaces before or after the commas. Example: 192.168.0.1,172.16.213.9.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.0.1,172.16.213.9</para>
        /// </summary>
        [NameInMap("WhitelistTemplateList")]
        [Validation(Required=false)]
        public string WhitelistTemplateList { get; set; }

        /// <summary>
        /// <para>The zone ID of the primary node.</para>
        /// <list type="bullet">
        /// <item><description>If you specify a VPC and a vSwitch, you must set this parameter to the zone ID of the vSwitch. Otherwise, the instance cannot be created.</description></item>
        /// <item><description>For a high availability series instance, you must also specify <b>ZoneIdSlave1</b> to determine whether the instance uses a single-zone deployment or a multi-zone deployment.</description></item>
        /// <item><description>For an RDS Enterprise Edition instance, you must also specify <b>ZoneIdSlave1</b> and <b>ZoneIdSlave2</b> to determine whether the instance uses a single-zone deployment or a multi-zone deployment.</description></item>
        /// <item><description>For a Cluster Edition instance, you must also specify <b>ZoneIdSlave1</b> for a two-node instance, and <b>ZoneIdSlave1</b> and <b>ZoneIdSlave2</b> for a three-node instance.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-b</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

        /// <summary>
        /// <para>The zone ID of the secondary node.</para>
        /// <list type="bullet">
        /// <item><description>If you set this parameter to <b>Auto</b>, the instance uses a multi-zone deployment, and the system automatically selects an active zone for the secondary node.</description></item>
        /// <item><description>If you set this parameter to the same value as <b>ZoneId</b>, the instance uses a single-zone deployment.</description></item>
        /// <item><description>If you set this parameter to a value different from <b>ZoneId</b>, the instance uses a multi-zone deployment.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-c</para>
        /// </summary>
        [NameInMap("ZoneIdSlave1")]
        [Validation(Required=false)]
        public string ZoneIdSlave1 { get; set; }

        /// <summary>
        /// <para>The zone ID of the second secondary node. ApsaraDB RDS for MySQL Cluster Edition instances support the creation of one or two secondary nodes when you create the instance. If you need to create two secondary nodes, you can use this parameter to specify the zone of the second secondary node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-d</para>
        /// </summary>
        [NameInMap("ZoneIdSlave2")]
        [Validation(Required=false)]
        public string ZoneIdSlave2 { get; set; }

    }

}
