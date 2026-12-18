// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ConfigureSubscriptionInstanceRequest : TeaModel {
        [NameInMap("SourceEndpoint")]
        [Validation(Required=false)]
        public ConfigureSubscriptionInstanceRequestSourceEndpoint SourceEndpoint { get; set; }
        public class ConfigureSubscriptionInstanceRequestSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>The name of the database to be tracked.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>The endpoint of the source database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when the source database is a self-managed database.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.88.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The source instance ID.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when the instance type of the source database is RDS MySQL, PolarDB-X 1.0, or PolarDB for MySQL.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>rm-bp1zc3iyqe3qw****</para>
            /// </summary>
            [NameInMap("InstanceID")]
            [Validation(Required=false)]
            public string InstanceID { get; set; }

            /// <summary>
            /// <para>The instance type of the source database. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>RDS</b>: RDS MySQL.</description></item>
            /// <item><description><b>PolarDB</b>: PolarDB for MySQL.</description></item>
            /// <item><description><b>LocalInstance</b>: a self-managed database with a public IP address.</description></item>
            /// <item><description><b>ECS</b>: a self-managed database hosted on an ECS instance.</description></item>
            /// <item><description><b>Express</b>: a self-managed database connected over an Express Connect circuit.</description></item>
            /// <item><description><b>CEN</b>: a self-managed database connected over a Cloud Enterprise Network (CEN) instance.</description></item>
            /// <item><description><b>dg</b>: a self-managed database connected over a database gateway.</description></item>
            /// </list>
            /// <remarks>
            /// <para>The supported database types for self-managed databases are MySQL and Oracle. You must specify the database type in advance by calling the <a href="https://help.aliyun.com/document_detail/49436.html">CreateSubscriptionInstance</a> operation.</para>
            /// </remarks>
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
            /// <para>This parameter is available and required only when the source database is a self-managed Oracle database and the Oracle database is not a Real Application Clusters (RAC) instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>testsid</para>
            /// </summary>
            [NameInMap("OracleSID")]
            [Validation(Required=false)]
            public string OracleSID { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID to which the source instance belongs.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when you configure change tracking across Alibaba Cloud accounts.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>140692647406****</para>
            /// </summary>
            [NameInMap("OwnerID")]
            [Validation(Required=false)]
            public string OwnerID { get; set; }

            /// <summary>
            /// <para>The password of the database account of the source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test123456</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The service port of the source database.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when the source database is a self-managed database.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The authorized role of the source instance. If the source instance and the change tracking task belong to different Alibaba Cloud accounts, you must specify this parameter to authorize the Alibaba Cloud account that owns the change tracking task to access the source instance.</para>
            /// <remarks>
            /// <para>For more information about the required permissions and authorization methods, see <a href="https://help.aliyun.com/document_detail/48468.html">Configure RAM authorization for cross-account data migration or synchronization</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ram-for-dts</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The database account of the source instance.</para>
            /// <remarks>
            /// <para>The required permissions vary based on the database to be tracked. For more information, see the corresponding configuration examples in <a href="https://help.aliyun.com/document_detail/145715.html">Overview of DTS change tracking solutions</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestaccount</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        [NameInMap("SubscriptionDataType")]
        [Validation(Required=false)]
        public ConfigureSubscriptionInstanceRequestSubscriptionDataType SubscriptionDataType { get; set; }
        public class ConfigureSubscriptionInstanceRequestSubscriptionDataType : TeaModel {
            /// <summary>
            /// <para>Specifies whether to track data definition language (DDL) statements. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes. This is the default value.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DDL")]
            [Validation(Required=false)]
            public bool? DDL { get; set; }

            /// <summary>
            /// <para>Specifies whether to track data manipulation language (DML) statements. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes. This is the default value.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DML")]
            [Validation(Required=false)]
            public bool? DML { get; set; }

        }

        [NameInMap("SubscriptionInstance")]
        [Validation(Required=false)]
        public ConfigureSubscriptionInstanceRequestSubscriptionInstance SubscriptionInstance { get; set; }
        public class ConfigureSubscriptionInstanceRequestSubscriptionInstance : TeaModel {
            /// <summary>
            /// <para>The VPC ID of the change tracking instance.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SubscriptionInstanceNetworkType</b> is set to <b>vpc</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1vwnn14rqpyiczj****</para>
            /// </summary>
            [NameInMap("VPCId")]
            [Validation(Required=false)]
            public string VPCId { get; set; }

            /// <summary>
            /// <para>The vSwitch ID of the change tracking instance.</para>
            /// <remarks>
            /// <para>This parameter is available and required only when <b>SubscriptionInstanceNetworkType</b> is set to <b>vpc</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-bp10df3mxae6lpmku****</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account. You do not need to specify this parameter. This parameter is about to be deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12323344****</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the region where the change tracking instance resides. For more information, see
        /// <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a></para>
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
        /// <para>The ID of the change tracking instance. You can call the <a href="https://help.aliyun.com/document_detail/49442.html">DescribeSubscriptionInstances</a> operation to query the instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtshp8n2ze4r5x****</para>
        /// </summary>
        [NameInMap("SubscriptionInstanceId")]
        [Validation(Required=false)]
        public string SubscriptionInstanceId { get; set; }

        /// <summary>
        /// <para>The name of the change tracking instance.</para>
        /// <remarks>
        /// <para>Specify a descriptive name that reflects the business purpose to facilitate subsequent identification. The name does not need to be unique.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL change tracking</para>
        /// </summary>
        [NameInMap("SubscriptionInstanceName")]
        [Validation(Required=false)]
        public string SubscriptionInstanceName { get; set; }

        /// <summary>
        /// <para>The network type of the change tracking instance. Only <b>vpc</b> is supported, which indicates a virtual private cloud (VPC).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you specify this parameter, the change tracking instance is defined as a new version instance, and you must also correctly set the <b>SubscriptionInstance.VPCId</b> and <b>SubscriptionInstance.VSwitchID</b> parameters. If you do not specify this parameter, the change tracking instance is defined as a legacy instance.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Legacy change tracking instances support tracking data from self-managed MySQL databases, ApsaraDB RDS for MySQL instances, and DRDS instances. New version change tracking instances support tracking data from self-managed MySQL databases, ApsaraDB RDS for MySQL instances, PolarDB for MySQL clusters, and Oracle databases.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vpc</para>
        /// </summary>
        [NameInMap("SubscriptionInstanceNetworkType")]
        [Validation(Required=false)]
        public string SubscriptionInstanceNetworkType { get; set; }

        /// <summary>
        /// <para>The objects to be tracked. The value is a JSON string and supports specific regular expressions. For more information, see <a href="https://help.aliyun.com/document_detail/141902.html">Configure the objects to be tracked</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{     &quot;DBName&quot;: &quot;dtstestdata&quot; }]</para>
        /// </summary>
        [NameInMap("SubscriptionObject")]
        [Validation(Required=false)]
        public string SubscriptionObject { get; set; }

    }

}
