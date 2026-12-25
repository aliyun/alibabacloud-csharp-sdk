// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ModifyInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The name of the cross-database query datalink.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required if UseDsql is set to 1.</description></item>
        /// <item><description>The DBLink name can contain only lowercase letters and underscores (_).</description></item>
        /// <item><description>The DBLink name must be globally unique within the tenant.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dblink_test</para>
        /// </summary>
        [NameInMap("DataLinkName")]
        [Validation(Required=false)]
        public string DataLinkName { get; set; }

        /// <summary>
        /// <para>The database password.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test***</para>
        /// </summary>
        [NameInMap("DatabasePassword")]
        [Validation(Required=false)]
        public string DatabasePassword { get; set; }

        /// <summary>
        /// <para>The database account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testsdb</para>
        /// </summary>
        [NameInMap("DatabaseUser")]
        [Validation(Required=false)]
        public string DatabaseUser { get; set; }

        /// <summary>
        /// <para>The user ID of the DBA for the instance. You can call the <a href="https://help.aliyun.com/document_detail/141938.html">ListUsers</a> or <a href="https://help.aliyun.com/document_detail/141567.html">GetInstance</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>27****</para>
        /// </summary>
        [NameInMap("DbaId")]
        [Validation(Required=false)]
        public long? DbaId { get; set; }

        /// <summary>
        /// <para>Specifies whether structure change priority is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Do not use.</description></item>
        /// <item><description><b>1</b>: Native Online DDL takes priority.</description></item>
        /// <item><description><b>2</b>: DMS lock-free structure change takes priority.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Supported database types: ApsaraDB RDS for MySQL, PolarDB for MySQL engine, MyBase for MySQL, and MySQL from other sources.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DdlOnline")]
        [Validation(Required=false)]
        public int? DdlOnline { get; set; }

        /// <summary>
        /// <para>The instance ID of the ECS instance.</para>
        /// <remarks>
        /// <para>This parameter is required if InstanceSource is set to ECS_OWN.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>i-2zei9gs1t7h8l7ac****</para>
        /// </summary>
        [NameInMap("EcsInstanceId")]
        [Validation(Required=false)]
        public string EcsInstanceId { get; set; }

        /// <summary>
        /// <para>The region in which the instance resides.</para>
        /// <remarks>
        /// <para>This parameter is required if InstanceSource is set to RDS, ECS_OWN, or VPC_IDC.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("EcsRegion")]
        [Validation(Required=false)]
        public string EcsRegion { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the security collaboration feature for the instance.</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable.</description></item>
        /// <item><description>N: Do not enable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableSellCommon")]
        [Validation(Required=false)]
        public string EnableSellCommon { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the sensitive data protection feature for the instance.</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable sensitive data protection.</description></item>
        /// <item><description>N: Do not enable sensitive data protection.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableSellSitd")]
        [Validation(Required=false)]
        public string EnableSellSitd { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the stable change feature for the instance.</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable.</description></item>
        /// <item><description>N: Do not enable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>N</para>
        /// </summary>
        [NameInMap("EnableSellStable")]
        [Validation(Required=false)]
        public string EnableSellStable { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable security hosting for the instance.</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable security hosting mode.</description></item>
        /// <item><description>N: Do not enable security hosting mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableSellTrust")]
        [Validation(Required=false)]
        public string EnableSellTrust { get; set; }

        /// <summary>
        /// <para>The environment type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>product</b>: production environment.</description></item>
        /// <item><description><b>dev</b>: development environment.</description></item>
        /// <item><description><b>pre</b>: pre-release environment.</description></item>
        /// <item><description><b>test</b>: test environment.</description></item>
        /// <item><description><b>sit</b>: SIT environment.</description></item>
        /// <item><description><b>uat</b>: UAT environment.</description></item>
        /// <item><description><b>pet</b>: stress testing environment.</description></item>
        /// <item><description><b>stag</b>: STAG environment.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dev</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The export timeout period. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86400</para>
        /// </summary>
        [NameInMap("ExportTimeout")]
        [Validation(Required=false)]
        public int? ExportTimeout { get; set; }

        /// <summary>
        /// <para>The endpoint of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.XXX.0.56</para>
        /// </summary>
        [NameInMap("Host")]
        [Validation(Required=false)]
        public string Host { get; set; }

        /// <summary>
        /// <para>The alias of the instance, which helps users quickly identify and locate the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance_test</para>
        /// </summary>
        [NameInMap("InstanceAlias")]
        [Validation(Required=false)]
        public string InstanceAlias { get; set; }

        /// <summary>
        /// <para>The instance ID. You can call the <a href="https://help.aliyun.com/document_detail/141936.html">ListInstances</a> or <a href="https://help.aliyun.com/document_detail/141567.html">GetInstance</a> operation to obtain this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>183****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The source of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PUBLIC_OWN</b>: self-managed instance connected over the Internet.</description></item>
        /// <item><description><b>RDS</b>: ApsaraDB RDS instance.</description></item>
        /// <item><description><b>ECS_OWN</b>: self-managed instance on an ECS instance.</description></item>
        /// <item><description><b>VPC_IDC</b>: self-managed instance in a VPC-connected IDC.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("InstanceSource")]
        [Validation(Required=false)]
        public string InstanceSource { get; set; }

        /// <summary>
        /// <para>The database type. For more information about valid values, see <a href="https://help.aliyun.com/document_detail/198106.html">DbType parameter description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The network type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CLASSIC</b>: classic network.</description></item>
        /// <item><description><b>VPC</b>: VPC.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>VPC</para>
        /// </summary>
        [NameInMap("NetworkType")]
        [Validation(Required=false)]
        public string NetworkType { get; set; }

        /// <summary>
        /// <para>The port used to access the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        public int? Port { get; set; }

        /// <summary>
        /// <para>The query timeout period. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7200</para>
        /// </summary>
        [NameInMap("QueryTimeout")]
        [Validation(Required=false)]
        public int? QueryTimeout { get; set; }

        /// <summary>
        /// <para>If you want to enable the security collaboration feature package, you must configure a security rule set (GroupName) for the instance. You can call the <a href="https://help.aliyun.com/document_detail/465940.html">ListStandardGroups</a> or <a href="https://help.aliyun.com/document_detail/465826.html">GetInstance</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Finance-production</para>
        /// </summary>
        [NameInMap("SafeRule")]
        [Validation(Required=false)]
        public string SafeRule { get; set; }

        /// <summary>
        /// <para>The SID of the instance.</para>
        /// <remarks>
        /// <para>This parameter is required if InstanceType is set to ORACLE.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testSid</para>
        /// </summary>
        [NameInMap("Sid")]
        [Validation(Required=false)]
        public string Sid { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip the connectivity test for the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Skip.</description></item>
        /// <item><description><b>false</b>: Do not skip.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SkipTest")]
        [Validation(Required=false)]
        public bool? SkipTest { get; set; }

        /// <summary>
        /// <para>The data classification template ID. You can call the <a href="https://help.aliyun.com/document_detail/465947.html">ListClassificationTemplates</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31***</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public long? TemplateId { get; set; }

        /// <summary>
        /// <para>The data categorization templatetype. You can call the <a href="https://help.aliyun.com/document_detail/465947.html">ListClassificationTemplates</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INNER</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public string TemplateType { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can find the tenant ID by hovering over the profile icon in the upper-right corner of the DMS console.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>23****</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable cross-instance query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Disable.</description></item>
        /// <item><description><b>1</b>: Enable.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Supported database types: MySQL, SQL Server, PostgreSQL, PolarDB for PostgreSQL (Oracle-Compatible), and Redis.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("UseDsql")]
        [Validation(Required=false)]
        public int? UseDsql { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable SSL connection. After SSL is enabled, DMS connects to the database over SSL. The prerequisite is that the database has SSL enabled. The following options are supported:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Default value (DMS and the database service automatically negotiate whether to enable SSL). The system automatically identifies whether the target database has SSL enabled. If the database has SSL enabled, DMS connects to the database over SSL. If the database does not have SSL enabled, DMS connects through a regular connection.</description></item>
        /// <item><description><b>1</b>: Enable SSL connection. If the database does not have SSL enabled, this parameter does not take effect.</description></item>
        /// <item><description><b>-1</b>: Disable SSL connection.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This configuration item appears only when the database type is MySQL or Redis.</description></item>
        /// <item><description>SSL (Secure Sockets Layer) encrypts network Connections at the transport layer, improving the security and integrity of communication data, but increases network connection response time.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("UseSsl")]
        [Validation(Required=false)]
        public int? UseSsl { get; set; }

        /// <summary>
        /// <para>The VPC ID of the instance.</para>
        /// <remarks>
        /// <para>This parameter is required if InstanceSource is set to VPC_IDC.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp10wnlcmor****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
