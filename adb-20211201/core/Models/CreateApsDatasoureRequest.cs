// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CreateApsDatasoureRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-xxxxx</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The Databricks data source information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;WorkspaceURL&quot;:&quot;<a href="https://workspace.example.com%22%7D">https://workspace.example.com&quot;}</a></para>
        /// </summary>
        [NameInMap("DatabricksInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestDatabricksInfo DatabricksInfo { get; set; }
        public class CreateApsDatasoureRequestDatabricksInfo : TeaModel {
            /// <summary>
            /// <para>The access token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example****token</para>
            /// </summary>
            [NameInMap("AccessToken")]
            [Validation(Required=false)]
            public string AccessToken { get; set; }

            /// <summary>
            /// <para>The workspace URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://workspace.example.com">https://workspace.example.com</a></para>
            /// </summary>
            [NameInMap("WorkspaceURL")]
            [Validation(Required=false)]
            public string WorkspaceURL { get; set; }

        }

        /// <summary>
        /// <para>The data source description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>description</para>
        /// </summary>
        [NameInMap("DatasourceDescription")]
        [Validation(Required=false)]
        public string DatasourceDescription { get; set; }

        /// <summary>
        /// <para>The data source name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sls-******</para>
        /// </summary>
        [NameInMap("DatasourceName")]
        [Validation(Required=false)]
        public string DatasourceName { get; set; }

        /// <summary>
        /// <para>The data source type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>KAFKA</para>
        /// </summary>
        [NameInMap("DatasourceType")]
        [Validation(Required=false)]
        public string DatasourceType { get; set; }

        /// <summary>
        /// <para>The Hive data source information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Vswitch&quot;:&quot;vsw-bp1*<b><b>k&quot;,&quot;SecurityGroup&quot;:&quot;sg-uf</b></b>***h&quot;}</para>
        /// </summary>
        [NameInMap("HiveInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestHiveInfo HiveInfo { get; set; }
        public class CreateApsDatasoureRequestHiveInfo : TeaModel {
            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-1234567890abcdef</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The IP address and hostname mapping for the Hive data source. Separate the IP address and hostname in each pair with a space, and separate multiple pairs with commas. Replace the IP address and hostname in the example with actual values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.0.2.10 hive-master.example.com,192.0.2.11 hive-worker.example.com</para>
            /// </summary>
            [NameInMap("HostConfig")]
            [Validation(Required=false)]
            public string HostConfig { get; set; }

            /// <summary>
            /// <para>The metastore endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thrift://metastore.example.com:9083</para>
            /// </summary>
            [NameInMap("MetaStoreUri")]
            [Validation(Required=false)]
            public string MetaStoreUri { get; set; }

            /// <summary>
            /// <para>The security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-uf*******h</para>
            /// </summary>
            [NameInMap("SecurityGroup")]
            [Validation(Required=false)]
            public string SecurityGroup { get; set; }

            /// <summary>
            /// <para>The vSwitch ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-bp1*****k</para>
            /// </summary>
            [NameInMap("Vswitch")]
            [Validation(Required=false)]
            public string Vswitch { get; set; }

        }

        /// <summary>
        /// <para>The Kafka information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;KafkaClusterId&quot;:&quot;alikafka_pre-cn-aaa1a1aaa111&quot;,&quot;KafkaTopic&quot;:&quot;example-topic&quot;}</para>
        /// </summary>
        [NameInMap("KafkaInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestKafkaInfo KafkaInfo { get; set; }
        public class CreateApsDatasoureRequestKafkaInfo : TeaModel {
            /// <summary>
            /// <para>The Kafka instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alikafka_pre-cn-aaa1a1aaa111</para>
            /// </summary>
            [NameInMap("KafkaClusterId")]
            [Validation(Required=false)]
            public string KafkaClusterId { get; set; }

            /// <summary>
            /// <para>The assigned Kafka topic name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("KafkaTopic")]
            [Validation(Required=false)]
            public string KafkaTopic { get; set; }

        }

        /// <summary>
        /// <para>The mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALI_CLOUD_INSTANCE</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The PolarDB for MySQL data source information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;RegionId&quot;:&quot;cn-shanghai&quot;}</para>
        /// </summary>
        [NameInMap("PolarDBMysqlInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestPolarDBMysqlInfo PolarDBMysqlInfo { get; set; }
        public class CreateApsDatasoureRequestPolarDBMysqlInfo : TeaModel {
            /// <summary>
            /// <para>Specifies whether cross-account access is used. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The current network instance is a cross-account resource.</description></item>
            /// <item><description><b>false</b>: The current network instance is a resource within the current account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Across")]
            [Validation(Required=false)]
            public bool? Across { get; set; }

            /// <summary>
            /// <para>The cross-account role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-role</para>
            /// </summary>
            [NameInMap("AcrossRole")]
            [Validation(Required=false)]
            public string AcrossRole { get; set; }

            /// <summary>
            /// <para>The cross-account UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789*</para>
            /// </summary>
            [NameInMap("AcrossUid")]
            [Validation(Required=false)]
            public string AcrossUid { get; set; }

            /// <summary>
            /// <para>The connection endpoint of the PolarDB for MySQL data source, in the format of jdbc:polar://<hostname>:<port>. Replace the hostname and port in the example with actual values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jdbc:polar://polardb-mysql.example.com:3306</para>
            /// </summary>
            [NameInMap("ConnectUrl")]
            [Validation(Required=false)]
            public string ConnectUrl { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pc-bp*********</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The password.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example****123!</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-******</para>
            /// </summary>
            [NameInMap("SecurityGroup")]
            [Validation(Required=false)]
            public string SecurityGroup { get; set; }

            /// <summary>
            /// <para>The username.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-user-name</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para><b>[Deprecated]</b> The PolarDB-X data source information. This parameter is not required.</para>
        /// </summary>
        [NameInMap("PolarDBXInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestPolarDBXInfo PolarDBXInfo { get; set; }
        public class CreateApsDatasoureRequestPolarDBXInfo : TeaModel {
            /// <summary>
            /// <para><b>[Deprecated]</b> The PolarDB-X instance ID. This parameter is not required.</para>
            /// 
            /// <b>Example:</b>
            /// <list type="bullet">
            /// <item><description></description></item>
            /// </list>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

        }

        /// <summary>
        /// <para>The ApsaraDB RDS for MySQL data source information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;RegionId&quot;:&quot;cn-shanghai&quot;}</para>
        /// </summary>
        [NameInMap("RdsMysqlInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestRdsMysqlInfo RdsMysqlInfo { get; set; }
        public class CreateApsDatasoureRequestRdsMysqlInfo : TeaModel {
            /// <summary>
            /// <para>The connection endpoint of the ApsaraDB RDS for MySQL read-only instance, in the format of jdbc:mysql://<hostname>:<port>. Replace the hostname and port in the example with actual values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jdbc:mysql://rds-mysql.example.com:3306</para>
            /// </summary>
            [NameInMap("ConnectUrl")]
            [Validation(Required=false)]
            public string ConnectUrl { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-xxxxxxx</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The password.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example****123!</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-******</para>
            /// </summary>
            [NameInMap("SecurityGroup")]
            [Validation(Required=false)]
            public string SecurityGroup { get; set; }

            /// <summary>
            /// <para>The username.</para>
            /// 
            /// <b>Example:</b>
            /// <para>username</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The Simple Log Service (SLS) information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Project&quot;:&quot;example-project&quot;,&quot;Store&quot;:&quot;example-logstore&quot;,&quot;Across&quot;:false}</para>
        /// </summary>
        [NameInMap("SlsInfo")]
        [Validation(Required=false)]
        public CreateApsDatasoureRequestSlsInfo SlsInfo { get; set; }
        public class CreateApsDatasoureRequestSlsInfo : TeaModel {
            /// <summary>
            /// <para>Specifies whether cross-account access is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Across")]
            [Validation(Required=false)]
            public bool? Across { get; set; }

            /// <summary>
            /// <para>The cross-account role name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yyy</para>
            /// </summary>
            [NameInMap("AcrossRole")]
            [Validation(Required=false)]
            public string AcrossRole { get; set; }

            /// <summary>
            /// <para>The cross-account UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("AcrossUid")]
            [Validation(Required=false)]
            public string AcrossUid { get; set; }

            /// <summary>
            /// <para>The Simple Log Service (SLS) project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-project</para>
            /// </summary>
            [NameInMap("Project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The region ID of the source cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("SourceRegionId")]
            [Validation(Required=false)]
            public string SourceRegionId { get; set; }

            /// <summary>
            /// <para>The SLS Logstore name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-store</para>
            /// </summary>
            [NameInMap("Store")]
            [Validation(Required=false)]
            public string Store { get; set; }

        }

    }

}
