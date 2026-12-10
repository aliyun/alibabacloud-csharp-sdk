// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeAIDBClusterAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The node type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>vnode</b>: ACK-managed.</description></item>
        /// <item><description><b>container</b>: logon-enabled container.</description></item>
        /// <item><description><b>maas</b>: model service.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vnode</para>
        /// </summary>
        [NameInMap("AiNodeType")]
        [Validation(Required=false)]
        public string AiNodeType { get; set; }

        /// <summary>
        /// <para>The API key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-api-key-123456</para>
        /// </summary>
        [NameInMap("ApiKey")]
        [Validation(Required=false)]
        public string ApiKey { get; set; }

        /// <summary>
        /// <para>The name of the registered foundation model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3-32b</para>
        /// </summary>
        [NameInMap("BaseModelName")]
        [Validation(Required=false)]
        public string BaseModelName { get; set; }

        /// <summary>
        /// <para>The startup command currently used by the model service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>python -m vllm.entrypoints.openai.api_server</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public string Command { get; set; }

        /// <summary>
        /// <para>The container environment variable dictionary. The case of business keys and the nested JSON value types are preserved.</para>
        /// </summary>
        [NameInMap("ContainerEnv")]
        [Validation(Required=false)]
        public Dictionary<string, string> ContainerEnv { get; set; }

        /// <summary>
        /// <para>The time when the cluster was created. The time is displayed in ISO 8601 format in UTC (YYYY-MM-DDTHH:mm:ssZ).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-08-14T05:58:42Z</para>
        /// </summary>
        [NameInMap("CreationTime")]
        [Validation(Required=false)]
        public string CreationTime { get; set; }

        /// <summary>
        /// <para>The current measured model capacity of the instance. The abstract capacity unit is 1000, which is equivalent to one L20N card.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000</para>
        /// </summary>
        [NameInMap("CurrentCapacity")]
        [Validation(Required=false)]
        public long? CurrentCapacity { get; set; }

        /// <summary>
        /// <para>The registered asset name of the custom model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qwen3-32B</para>
        /// </summary>
        [NameInMap("CustomModelName")]
        [Validation(Required=false)]
        public string CustomModelName { get; set; }

        /// <summary>
        /// <para>The name of the OSS bucket for weights.</para>
        /// 
        /// <b>Example:</b>
        /// <para>model-bucket</para>
        /// </summary>
        [NameInMap("CustomOssBucketName")]
        [Validation(Required=false)]
        public string CustomOssBucketName { get; set; }

        /// <summary>
        /// <para>The path within the OSS bucket for weights.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/models/qwen3</para>
        /// </summary>
        [NameInMap("CustomOssBucketPath")]
        [Validation(Required=false)]
        public string CustomOssBucketPath { get; set; }

        /// <summary>
        /// <para>The custom model OSS path currently used by the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/my-model-bucket/models/qwen3</para>
        /// </summary>
        [NameInMap("CustomOssPath")]
        [Validation(Required=false)]
        public string CustomOssPath { get; set; }

        /// <summary>
        /// <para>The cluster description. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("DBClusterDescription")]
        [Validation(Required=false)]
        public string DBClusterDescription { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-**************</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The cluster status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Creating</b>: The cluster is being created.</description></item>
        /// <item><description><b>Running</b>: The cluster is running.</description></item>
        /// <item><description><b>Deleting</b>: The cluster is being released.</description></item>
        /// <item><description><b>DBNodeCreating</b>: Nodes are being added.</description></item>
        /// <item><description><b>DBNodeDeleting</b>: Nodes are being deleted.</description></item>
        /// <item><description><b>ClassChanging</b>: The node specifications are being changed. </description></item>
        /// <item><description><b>Deleted</b>: The cluster is released.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("DBClusterStatus")]
        [Validation(Required=false)]
        public string DBClusterStatus { get; set; }

        /// <summary>
        /// <para>The database instance status description. ACTIVATION indicates that the instance is running.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACTIVATION</para>
        /// </summary>
        [NameInMap("DBInstanceStatusDesc")]
        [Validation(Required=false)]
        public string DBInstanceStatusDesc { get; set; }

        /// <summary>
        /// <para>The details of the node information.</para>
        /// </summary>
        [NameInMap("DBNodes")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodyDBNodes> DBNodes { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyDBNodes : TeaModel {
            /// <summary>
            /// <para>The list of data cloud disks.</para>
            /// </summary>
            [NameInMap("ChildVolumes")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyDBNodesChildVolumes> ChildVolumes { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyDBNodesChildVolumes : TeaModel {
                /// <summary>
                /// <para>The actual mount path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/tmp/CrowdStrike</para>
                /// </summary>
                [NameInMap("MountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The name of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>jueming</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The size of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8192</para>
                /// </summary>
                [NameInMap("SizeGB")]
                [Validation(Required=false)]
                public string SizeGB { get; set; }

                /// <summary>
                /// <para>The storage type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PolarFs</para>
                /// </summary>
                [NameInMap("StorageCategory")]
                [Validation(Required=false)]
                public string StorageCategory { get; set; }

                /// <summary>
                /// <para>The storage class.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PL1</para>
                /// </summary>
                [NameInMap("StorageType")]
                [Validation(Required=false)]
                public string StorageType { get; set; }

            }

            /// <summary>
            /// <para>The startup command currently used by the model. This field is an empty string if no record exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>python -m vllm.entrypoints.openai.api_server</para>
            /// </summary>
            [NameInMap("Command")]
            [Validation(Required=false)]
            public string Command { get; set; }

            /// <summary>
            /// <para>The container environment variable dictionary. The case of business keys and the nested JSON value types are preserved.</para>
            /// </summary>
            [NameInMap("ContainerEnv")]
            [Validation(Required=false)]
            public Dictionary<string, string> ContainerEnv { get; set; }

            /// <summary>
            /// <para>The number of CPU cores of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("CpuCores")]
            [Validation(Required=false)]
            public string CpuCores { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// <para>The time follows the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-08-14T05:58:42Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The capacity of the model instance. This field is not returned if the read operation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8000</para>
            /// </summary>
            [NameInMap("CurrentCapacity")]
            [Validation(Required=false)]
            public long? CurrentCapacity { get; set; }

            /// <summary>
            /// <para>The registered asset name of the custom model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-32B</para>
            /// </summary>
            [NameInMap("CustomModelName")]
            [Validation(Required=false)]
            public string CustomModelName { get; set; }

            /// <summary>
            /// <para>The specification code of the model instance. This parameter is empty when the code cannot be determined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polar.ai.g8.2xlarge</para>
            /// </summary>
            [NameInMap("DBInstanceClass")]
            [Validation(Required=false)]
            public string DBInstanceClass { get; set; }

            /// <summary>
            /// <para>The model instance status. This uses the same criteria as the single-instance view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBInstanceStatus")]
            [Validation(Required=false)]
            public string DBInstanceStatus { get; set; }

            /// <summary>
            /// <para>The description of the model instance status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBInstanceStatusDesc")]
            [Validation(Required=false)]
            public string DBInstanceStatusDesc { get; set; }

            /// <summary>
            /// <para>The cluster specifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polar.pg.g8.8xlarge.gu30</para>
            /// </summary>
            [NameInMap("DBNodeClass")]
            [Validation(Required=false)]
            public string DBNodeClass { get; set; }

            /// <summary>
            /// <para>The node description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DBNodeDescription")]
            [Validation(Required=false)]
            public string DBNodeDescription { get; set; }

            /// <summary>
            /// <para>The node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pi-****************</para>
            /// </summary>
            [NameInMap("DBNodeId")]
            [Validation(Required=false)]
            public string DBNodeId { get; set; }

            /// <summary>
            /// <para>The node status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The node is being created. </description></item>
            /// <item><description><b>Running</b>: The node is running. </description></item>
            /// <item><description><b>Deleting</b>: The node is being deleted.  </description></item>
            /// <item><description><b>Rebooting</b>: The node is being restarted.  </description></item>
            /// <item><description><b>DBNodeCreating</b>: Nodes are being added.  </description></item>
            /// <item><description><b>DBNodeDeleting</b>: Nodes are being deleted. </description></item>
            /// <item><description><b>ClassChanging</b>: The node specifications are being modified.  </description></item>
            /// <item><description><b>MinorVersionUpgrading</b>: The minor version is being upgraded.</description></item>
            /// <item><description><b>Maintaining</b>: The instance is being maintained.  </description></item>
            /// <item><description><b>Switching</b>: The node is being switched.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBNodeStatus")]
            [Validation(Required=false)]
            public string DBNodeStatus { get; set; }

            /// <summary>
            /// <para>The collection gating identifier of the dedicated model. For the deployment form, see DeployForm. This parameter is not returned when the identifier is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DedicatedHostModel")]
            [Validation(Required=false)]
            public bool? DedicatedHostModel { get; set; }

            /// <summary>
            /// <para>The deployment form. Valid values: shared and dedicated. This value is not inferred from DedicatedHostModel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dedicated</para>
            /// </summary>
            [NameInMap("DeployForm")]
            [Validation(Required=false)]
            public string DeployForm { get; set; }

            /// <summary>
            /// <para>The direct startup command registered for the dedicated model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>python -m vllm.entrypoints.openai.api_server</para>
            /// </summary>
            [NameInMap("DirectCommand")]
            [Validation(Required=false)]
            public string DirectCommand { get; set; }

            /// <summary>
            /// <para>The current client-facing invocation name of the model instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PFC</para>
            /// </summary>
            [NameInMap("DisplayModelName")]
            [Validation(Required=false)]
            public string DisplayModelName { get; set; }

            /// <summary>
            /// <para>The number of GPUs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("GPU")]
            [Validation(Required=false)]
            public string GPU { get; set; }

            /// <summary>
            /// <para>The current running image of the single model. This parameter is empty when the image is unknown, and no fallback image is registered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry.example.com/customer/model:v1</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The private IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.*.*12</para>
            /// </summary>
            [NameInMap("LinkIP")]
            [Validation(Required=false)]
            public string LinkIP { get; set; }

            /// <summary>
            /// <para>The log indexing of the worker node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>worker-0</para>
            /// </summary>
            [NameInMap("LogIndex")]
            [Validation(Required=false)]
            public string LogIndex { get; set; }

            /// <summary>
            /// <para>The memory size of the node. Unit: MB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8192</para>
            /// </summary>
            [NameInMap("MemorySize")]
            [Validation(Required=false)]
            public string MemorySize { get; set; }

            /// <summary>
            /// <para>The valid registration ID of the custom model. This parameter is empty for public models or when the ID is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>35</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public object ModelId { get; set; }

            /// <summary>
            /// <para>The model name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-Embedding-8B</para>
            /// </summary>
            [NameInMap("ModelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The model parameter dictionary. The case of business keys and the nested JSON value types are preserved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;--context-length&quot;:&quot;32768&quot;}</para>
            /// </summary>
            [NameInMap("ModelParams")]
            [Validation(Required=false)]
            public Dictionary<string, object> ModelParams { get; set; }

            /// <summary>
            /// <para>The name of the space to which the model belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-model-space</para>
            /// </summary>
            [NameInMap("ModelSpaceName")]
            [Validation(Required=false)]
            public string ModelSpaceName { get; set; }

            /// <summary>
            /// <para>The model type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("ModelType")]
            [Validation(Required=false)]
            public string ModelType { get; set; }

            /// <summary>
            /// <para>The public IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>101.101.101.101</para>
            /// </summary>
            [NameInMap("PublicIp")]
            [Validation(Required=false)]
            public string PublicIp { get; set; }

            /// <summary>
            /// <para>The supported APIs.</para>
            /// </summary>
            [NameInMap("SupportedApis")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyDBNodesSupportedApis> SupportedApis { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyDBNodesSupportedApis : TeaModel {
                /// <summary>
                /// <para>The name of the API supported by the database node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Completions</para>
                /// </summary>
                [NameInMap("ApiName")]
                [Validation(Required=false)]
                public string ApiName { get; set; }

                /// <summary>
                /// <para>The generation mode of the API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>stream</para>
                /// </summary>
                [NameInMap("GenerationMode")]
                [Validation(Required=false)]
                public string GenerationMode { get; set; }

                /// <summary>
                /// <para>The path of the supported API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The protocol type of the supported API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HTTP</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

            }

            /// <summary>
            /// <para>The ID of the Kubernetes virtual node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vn-***************</para>
            /// </summary>
            [NameInMap("VNodeId")]
            [Validation(Required=false)]
            public string VNodeId { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-*******************</para>
            /// </summary>
            [NameInMap("VPCId")]
            [Validation(Required=false)]
            public string VPCId { get; set; }

            /// <summary>
            /// <para>The vSwitch ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-*********************</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <para>The zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-d</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The cluster version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1.0</b></description></item>
        /// <item><description><b>2.0</b></description></item>
        /// <item><description><b>3.0</b></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1.0</para>
        /// </summary>
        [NameInMap("DBVersion")]
        [Validation(Required=false)]
        public string DBVersion { get; set; }

        /// <summary>
        /// <para>Indicates whether the dedicated host mode is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DedicatedHostModel")]
        [Validation(Required=false)]
        public bool? DedicatedHostModel { get; set; }

        /// <summary>
        /// <para>The deployment mode. Valid values: shared or dedicated. This field is independent of the ModelType asset type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dedicated</para>
        /// </summary>
        [NameInMap("DeployForm")]
        [Validation(Required=false)]
        public string DeployForm { get; set; }

        /// <summary>
        /// <para>The direct startup command registered for the dedicated model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>python -m vllm.entrypoints.openai.api_server</para>
        /// </summary>
        [NameInMap("DirectCommand")]
        [Validation(Required=false)]
        public string DirectCommand { get; set; }

        /// <summary>
        /// <para>The current client-facing invocation name of the model instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PFC</para>
        /// </summary>
        [NameInMap("DisplayModelName")]
        [Validation(Required=false)]
        public string DisplayModelName { get; set; }

        /// <summary>
        /// <para>The ID of the security group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-xxxxxx</para>
        /// </summary>
        [NameInMap("EcsSecurityGroupId")]
        [Validation(Required=false)]
        public string EcsSecurityGroupId { get; set; }

        /// <summary>
        /// <para>The list of network endpoint addresses of the instance.</para>
        /// </summary>
        [NameInMap("EndpointList")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodyEndpointList> EndpointList { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyEndpointList : TeaModel {
            /// <summary>
            /// <para>The list of network information of the instance.</para>
            /// </summary>
            [NameInMap("NetInfoItems")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyEndpointListNetInfoItems> NetInfoItems { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyEndpointListNetInfoItems : TeaModel {
                /// <summary>
                /// <para>The database endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pc-**********.rwlb.rds.aliyuncs.com</para>
                /// </summary>
                [NameInMap("ConnectionString")]
                [Validation(Required=false)]
                public string ConnectionString { get; set; }

                /// <summary>
                /// <para>The network type of the connection string. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>Public</b>: public endpoint.</description></item>
                /// <item><description><b>Private</b>: private endpoint.</description></item>
                /// <item><description><b>Inner</b>: private endpoint (classic network).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Public</para>
                /// </summary>
                [NameInMap("NetType")]
                [Validation(Required=false)]
                public string NetType { get; set; }

                /// <summary>
                /// <para>The port number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3306</para>
                /// </summary>
                [NameInMap("Port")]
                [Validation(Required=false)]
                public string Port { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether engine metric collection is enabled. This field is not returned if the status is unknown.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EngineMetricCollectEnabled")]
        [Validation(Required=false)]
        public bool? EngineMetricCollectEnabled { get; set; }

        /// <summary>
        /// <para>The expiration time of the cluster.</para>
        /// <remarks>
        /// <para>A specific value is returned only for clusters whose billing method is <b>Prepaid</b> (subscription). For <b>Postpaid</b> (pay-as-you-go) clusters, an empty value is returned.</para>
        /// </remarks>
        /// <para>The time is displayed in ISO 8601 format in UTC (YYYY-MM-DDTHH:mm:ssZ).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-11-14T16:00:00Z</para>
        /// </summary>
        [NameInMap("ExpireTime")]
        [Validation(Required=false)]
        public string ExpireTime { get; set; }

        /// <summary>
        /// <para>Indicates whether the cluster has expired. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b></para>
        /// </description></item>
        /// <item><description><para><b>false</b></para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Expired")]
        [Validation(Required=false)]
        public bool? Expired { get; set; }

        /// <summary>
        /// <para>The AI gateway instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-2ze24rr575j5b18cg</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>Indicates whether GPU metric collection is enabled. This field is not returned if the status is unknown.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("GpuMetricCollectEnabled")]
        [Validation(Required=false)]
        public bool? GpuMetricCollectEnabled { get; set; }

        /// <summary>
        /// <para>The current running image of the single model. This field is empty if the image cannot be determined.</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/customer/model:v1</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public string ImageName { get; set; }

        /// <summary>
        /// <para>The model inference engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sglang</para>
        /// </summary>
        [NameInMap("InferenceEngine")]
        [Validation(Required=false)]
        public string InferenceEngine { get; set; }

        /// <summary>
        /// <para>The internal IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10.<em>.</em>.72</para>
        /// </summary>
        [NameInMap("InternalIp")]
        [Validation(Required=false)]
        public string InternalIp { get; set; }

        /// <summary>
        /// <para>The list of models returned in the space view, or the list of worker nodes returned in the single model view.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodyItems> Items { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The list of data cloud disks.</para>
            /// </summary>
            [NameInMap("ChildVolumes")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyItemsChildVolumes> ChildVolumes { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyItemsChildVolumes : TeaModel {
                /// <summary>
                /// <para>The actual mount path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/tmp/CrowdStrike</para>
                /// </summary>
                [NameInMap("MountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The name of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>jueming</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The size of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8192</para>
                /// </summary>
                [NameInMap("SizeGB")]
                [Validation(Required=false)]
                public string SizeGB { get; set; }

                /// <summary>
                /// <para>The storage type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PolarFs</para>
                /// </summary>
                [NameInMap("StorageCategory")]
                [Validation(Required=false)]
                public string StorageCategory { get; set; }

                /// <summary>
                /// <para>The storage class.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PL1</para>
                /// </summary>
                [NameInMap("StorageType")]
                [Validation(Required=false)]
                public string StorageType { get; set; }

            }

            /// <summary>
            /// <para>The startup command currently used by the model. This field is an empty string if no record exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>python -m vllm.entrypoints.openai.api_server</para>
            /// </summary>
            [NameInMap("Command")]
            [Validation(Required=false)]
            public string Command { get; set; }

            /// <summary>
            /// <para>The container environment variable dictionary. The case of business keys and the nested JSON value types are preserved.</para>
            /// </summary>
            [NameInMap("ContainerEnv")]
            [Validation(Required=false)]
            public Dictionary<string, string> ContainerEnv { get; set; }

            /// <summary>
            /// <para>The number of CPU cores of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("CpuCores")]
            [Validation(Required=false)]
            public string CpuCores { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-08-14T05:58:42Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The capacity of the model instance. This field is not returned if the read operation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8000</para>
            /// </summary>
            [NameInMap("CurrentCapacity")]
            [Validation(Required=false)]
            public long? CurrentCapacity { get; set; }

            /// <summary>
            /// <para>The registered asset name of the custom model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-32B</para>
            /// </summary>
            [NameInMap("CustomModelName")]
            [Validation(Required=false)]
            public string CustomModelName { get; set; }

            /// <summary>
            /// <para>The specification code of the model instance. This parameter is empty when the code cannot be determined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polar.ai.g8.2xlarge</para>
            /// </summary>
            [NameInMap("DBInstanceClass")]
            [Validation(Required=false)]
            public string DBInstanceClass { get; set; }

            /// <summary>
            /// <para>The instance status of the model. This field uses the same criteria as the single instance view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBInstanceStatus")]
            [Validation(Required=false)]
            public string DBInstanceStatus { get; set; }

            /// <summary>
            /// <para>The description of the model instance status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBInstanceStatusDesc")]
            [Validation(Required=false)]
            public string DBInstanceStatusDesc { get; set; }

            /// <summary>
            /// <para>The cluster specifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polar.pg.g8.8xlarge.gu30</para>
            /// </summary>
            [NameInMap("DBNodeClass")]
            [Validation(Required=false)]
            public string DBNodeClass { get; set; }

            /// <summary>
            /// <para>The node description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DBNodeDescription")]
            [Validation(Required=false)]
            public string DBNodeDescription { get; set; }

            /// <summary>
            /// <para>The node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pi-****************</para>
            /// </summary>
            [NameInMap("DBNodeId")]
            [Validation(Required=false)]
            public string DBNodeId { get; set; }

            /// <summary>
            /// <para>The node status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The node is being created. </description></item>
            /// <item><description><b>Running</b>: The node is running. </description></item>
            /// <item><description><b>Deleting</b>: The node is being deleted.  </description></item>
            /// <item><description><b>Rebooting</b>: The node is being restarted.  </description></item>
            /// <item><description><b>DBNodeCreating</b>: Nodes are being added.  </description></item>
            /// <item><description><b>DBNodeDeleting</b>: Nodes are being deleted. </description></item>
            /// <item><description><b>ClassChanging</b>: The node specifications are being modified.  </description></item>
            /// <item><description><b>MinorVersionUpgrading</b>: The minor version is being upgraded.</description></item>
            /// <item><description><b>Maintaining</b>: The instance is being maintained.  </description></item>
            /// <item><description><b>Switching</b>: The node is being switched.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("DBNodeStatus")]
            [Validation(Required=false)]
            public string DBNodeStatus { get; set; }

            /// <summary>
            /// <para>The collection gating identifier of the dedicated model. For the deployment form, see DeployForm. This parameter is not returned when the identifier is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DedicatedHostModel")]
            [Validation(Required=false)]
            public bool? DedicatedHostModel { get; set; }

            /// <summary>
            /// <para>The deployment form. Valid values: shared and dedicated. This value is not inferred from DedicatedHostModel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dedicated</para>
            /// </summary>
            [NameInMap("DeployForm")]
            [Validation(Required=false)]
            public string DeployForm { get; set; }

            /// <summary>
            /// <para>The direct startup command registered for the dedicated model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>python -m vllm.entrypoints.openai.api_server</para>
            /// </summary>
            [NameInMap("DirectCommand")]
            [Validation(Required=false)]
            public string DirectCommand { get; set; }

            /// <summary>
            /// <para>The current client-facing invocation name of the model instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PFC</para>
            /// </summary>
            [NameInMap("DisplayModelName")]
            [Validation(Required=false)]
            public string DisplayModelName { get; set; }

            /// <summary>
            /// <para>The number of GPUs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("GPU")]
            [Validation(Required=false)]
            public string GPU { get; set; }

            /// <summary>
            /// <para>The current running image of the single model. This parameter is empty when the image is unknown, and no fallback image is registered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry.example.com/customer/model:v1</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The private IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.*.*12</para>
            /// </summary>
            [NameInMap("LinkIP")]
            [Validation(Required=false)]
            public string LinkIP { get; set; }

            /// <summary>
            /// <para>The worker node log indexing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>worker-0</para>
            /// </summary>
            [NameInMap("LogIndex")]
            [Validation(Required=false)]
            public string LogIndex { get; set; }

            /// <summary>
            /// <para>The memory size of the node. Unit: MB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8192</para>
            /// </summary>
            [NameInMap("MemorySize")]
            [Validation(Required=false)]
            public string MemorySize { get; set; }

            /// <summary>
            /// <para>The valid registration ID of the custom model. This parameter is empty for public models or when the ID is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>35</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public object ModelId { get; set; }

            /// <summary>
            /// <para>The original name of the model asset. For the invocation name, refer to DisplayModelName.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-Embedding-8B</para>
            /// </summary>
            [NameInMap("ModelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The model parameter dictionary. The case of business keys and the nested JSON value types are preserved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;--context-length&quot;:&quot;32768&quot;}</para>
            /// </summary>
            [NameInMap("ModelParams")]
            [Validation(Required=false)]
            public Dictionary<string, object> ModelParams { get; set; }

            /// <summary>
            /// <para>The name of the space to which the model belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-model-space</para>
            /// </summary>
            [NameInMap("ModelSpaceName")]
            [Validation(Required=false)]
            public string ModelSpaceName { get; set; }

            /// <summary>
            /// <para>The model type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("ModelType")]
            [Validation(Required=false)]
            public string ModelType { get; set; }

            /// <summary>
            /// <para>The public IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>101.101.101.101</para>
            /// </summary>
            [NameInMap("PublicIp")]
            [Validation(Required=false)]
            public string PublicIp { get; set; }

            /// <summary>
            /// <para>The supported APIs.</para>
            /// </summary>
            [NameInMap("SupportedApis")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyItemsSupportedApis> SupportedApis { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyItemsSupportedApis : TeaModel {
                /// <summary>
                /// <para>The name of the API supported by the database node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Completions</para>
                /// </summary>
                [NameInMap("ApiName")]
                [Validation(Required=false)]
                public string ApiName { get; set; }

                /// <summary>
                /// <para>The generation mode of the API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>stream</para>
                /// </summary>
                [NameInMap("GenerationMode")]
                [Validation(Required=false)]
                public string GenerationMode { get; set; }

                /// <summary>
                /// <para>The path of the supported API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The protocol type of the supported API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HTTP</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

            }

            /// <summary>
            /// <para>The ID of the Kubernetes virtual node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vn-***************</para>
            /// </summary>
            [NameInMap("VNodeId")]
            [Validation(Required=false)]
            public string VNodeId { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-*******************</para>
            /// </summary>
            [NameInMap("VPCId")]
            [Validation(Required=false)]
            public string VPCId { get; set; }

            /// <summary>
            /// <para>The vSwitch ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-*********************</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <para>The zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-d</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the KVCache instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkv-xxxxx</para>
        /// </summary>
        [NameInMap("KVCacheInstanceId")]
        [Validation(Required=false)]
        public string KVCacheInstanceId { get; set; }

        /// <summary>
        /// <para>The ACK cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ack-example-cluster-id</para>
        /// </summary>
        [NameInMap("KubeClusterId")]
        [Validation(Required=false)]
        public string KubeClusterId { get; set; }

        /// <summary>
        /// <para>The lock mode of the instance. Valid value: <b>lock</b>, which indicates that the instance has automatically expired or has an overdue payment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Unlock</para>
        /// </summary>
        [NameInMap("LockMode")]
        [Validation(Required=false)]
        public string LockMode { get; set; }

        /// <summary>
        /// <para>The maximum number of requests per minute.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxQPM")]
        [Validation(Required=false)]
        public string MaxQPM { get; set; }

        /// <summary>
        /// <para>The maximum number of tokens allowed per minute.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("MaxTPM")]
        [Validation(Required=false)]
        public string MaxTPM { get; set; }

        /// <summary>
        /// <para>The valid registration ID of the custom model. This parameter is empty for public models or when the ID is unknown.</para>
        /// 
        /// <b>Example:</b>
        /// <para>35</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public object ModelId { get; set; }

        /// <summary>
        /// <para>The model name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qwen3-Embedding-8B</para>
        /// </summary>
        [NameInMap("ModelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The model parameter dictionary. The case of business keys and the nested JSON value types are preserved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;--context-length&quot;:&quot;32768&quot;}</para>
        /// </summary>
        [NameInMap("ModelParams")]
        [Validation(Required=false)]
        public Dictionary<string, object> ModelParams { get; set; }

        /// <summary>
        /// <para>The name of the space to which the model belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-model-space</para>
        /// </summary>
        [NameInMap("ModelSpaceName")]
        [Validation(Required=false)]
        public string ModelSpaceName { get; set; }

        /// <summary>
        /// <para>The model type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>The OSS weight path of the model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/model-bucket/models/qwen3</para>
        /// </summary>
        [NameInMap("OssPath")]
        [Validation(Required=false)]
        public string OssPath { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Postpaid</b>: pay-as-you-go.</description></item>
        /// <item><description><b>Prepaid</b>: subscription.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Postpaid</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The ID of the PFS instance for the weight source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pfs-example</para>
        /// </summary>
        [NameInMap("PfsInstanceId")]
        [Validation(Required=false)]
        public string PfsInstanceId { get; set; }

        /// <summary>
        /// <para>The absolute path of the weights in PFS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/weights/qwen3</para>
        /// </summary>
        [NameInMap("PfsPath")]
        [Validation(Required=false)]
        public string PfsPath { get; set; }

        /// <summary>
        /// <para>The custom model OSS path used before the last change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/my-model-bucket/models/qwen2</para>
        /// </summary>
        [NameInMap("PreviousCustomOssPath")]
        [Validation(Required=false)]
        public string PreviousCustomOssPath { get; set; }

        /// <summary>
        /// <para>The public IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8.xxx.xxx.xxx</para>
        /// </summary>
        [NameInMap("PublicIp")]
        [Validation(Required=false)]
        public string PublicIp { get; set; }

        /// <summary>
        /// <para>The identifier of the public weight model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3-32b</para>
        /// </summary>
        [NameInMap("PublicWeightId")]
        [Validation(Required=false)]
        public string PublicWeightId { get; set; }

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
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EBEAA83D-1734-42E3-85E3-E25F6E******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The architecture type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>container</b>: AI container.</description></item>
        /// <item><description><b>ainode</b>: AI node.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>container</para>
        /// </summary>
        [NameInMap("RunType")]
        [Validation(Required=false)]
        public string RunType { get; set; }

        /// <summary>
        /// <para>The IP address whitelist groups of the model instance.</para>
        /// </summary>
        [NameInMap("SecurityIPGroups")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodySecurityIPGroups> SecurityIPGroups { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodySecurityIPGroups : TeaModel {
            /// <summary>
            /// <para>The attribute of the whitelist group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("DBInstanceIPArrayAttribute")]
            [Validation(Required=false)]
            public string DBInstanceIPArrayAttribute { get; set; }

            /// <summary>
            /// <para>The name of the whitelist group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("DBInstanceIPArrayName")]
            [Validation(Required=false)]
            public string DBInstanceIPArrayName { get; set; }

            /// <summary>
            /// <para>The list of IP addresses in the whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("SecurityIps")]
            [Validation(Required=false)]
            public string SecurityIps { get; set; }

        }

        /// <summary>
        /// <para>The weight source. Valid values: oss, pfs, or public.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pfs</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The storage type. Valid values for Enterprise Edition:</para>
        /// <list type="bullet">
        /// <item><description><b>PSL5</b></description></item>
        /// <item><description><b>PSL4</b></description></item>
        /// </list>
        /// <para>Valid values for Standard Edition:</para>
        /// <list type="bullet">
        /// <item><description><b>ESSDPL0</b></description></item>
        /// <item><description><b>ESSDPL1</b></description></item>
        /// <item><description><b>ESSDPL2</b></description></item>
        /// <item><description><b>ESSDPL3</b></description></item>
        /// <item><description><b>ESSDAUTOPL</b></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>essdpl1</para>
        /// </summary>
        [NameInMap("StorageType")]
        [Validation(Required=false)]
        public string StorageType { get; set; }

        /// <summary>
        /// <para>The list of APIs supported by the model.</para>
        /// </summary>
        [NameInMap("SupportedApis")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodySupportedApis> SupportedApis { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodySupportedApis : TeaModel {
            /// <summary>
            /// <para>The name of the API supported by the database node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Completions</para>
            /// </summary>
            [NameInMap("ApiName")]
            [Validation(Required=false)]
            public string ApiName { get; set; }

            /// <summary>
            /// <para>The generation mode of the API.</para>
            /// 
            /// <b>Example:</b>
            /// <para>stream</para>
            /// </summary>
            [NameInMap("GenerationMode")]
            [Validation(Required=false)]
            public string GenerationMode { get; set; }

            /// <summary>
            /// <para>The path of the supported API.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/v1/chat/completions</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The protocol type of the supported API.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The time slice configuration for pay-as-you-go billing.</para>
        /// </summary>
        [NameInMap("TimeSlicesInfo")]
        [Validation(Required=false)]
        public DescribeAIDBClusterAttributeResponseBodyTimeSlicesInfo TimeSlicesInfo { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyTimeSlicesInfo : TeaModel {
            /// <summary>
            /// <para>The list of time slices for pay-as-you-go billing.</para>
            /// </summary>
            [NameInMap("TimeSlices")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyTimeSlicesInfoTimeSlices> TimeSlices { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyTimeSlicesInfoTimeSlices : TeaModel {
                /// <summary>
                /// <para>The start time of the time slice, in HH:mm format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>08:00</para>
                /// </summary>
                [NameInMap("BeginTime")]
                [Validation(Required=false)]
                public string BeginTime { get; set; }

                /// <summary>
                /// <para>The end time of the time slice, in HH:mm format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>18:00</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public string EndTime { get; set; }

            }

        }

        /// <summary>
        /// <para>The cycle type of the time slice configuration, such as daily. This field represents the name of the cycle type, not a date or timestamp, and is not subject to time zones or time formats.</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily</para>
        /// </summary>
        [NameInMap("TimeSlicesType")]
        [Validation(Required=false)]
        public string TimeSlicesType { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) specified for zone switching.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-*******************</para>
        /// </summary>
        [NameInMap("VPCId")]
        [Validation(Required=false)]
        public string VPCId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// <remarks>
        /// <para>If VPCId is specified, VSwitchId is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-*********************</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The Kubernetes configuration of the virtual node.</para>
        /// </summary>
        [NameInMap("VnodeKubernetesConfig")]
        [Validation(Required=false)]
        public DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfig VnodeKubernetesConfig { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfig : TeaModel {
            /// <summary>
            /// <para>The list of Kubernetes node labels.</para>
            /// </summary>
            [NameInMap("Labels")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfigLabels> Labels { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfigLabels : TeaModel {
                /// <summary>
                /// <para>The key of the node label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>environment</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the node label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>production</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The list of Kubernetes node taints.</para>
            /// </summary>
            [NameInMap("Taints")]
            [Validation(Required=false)]
            public List<DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfigTaints> Taints { get; set; }
            public class DescribeAIDBClusterAttributeResponseBodyVnodeKubernetesConfigTaints : TeaModel {
                /// <summary>
                /// <para>The scheduling effect of the node taint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NoSchedule</para>
                /// </summary>
                [NameInMap("Effect")]
                [Validation(Required=false)]
                public string Effect { get; set; }

                /// <summary>
                /// <para>The key of the node taint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dedicated</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the node taint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>groupName</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The list of data cloud disks.</para>
        /// </summary>
        [NameInMap("Volumes")]
        [Validation(Required=false)]
        public List<DescribeAIDBClusterAttributeResponseBodyVolumes> Volumes { get; set; }
        public class DescribeAIDBClusterAttributeResponseBodyVolumes : TeaModel {
            /// <summary>
            /// <para>The mount path in the container.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/var/run/secrets/kubernetes.io/serviceaccount</para>
            /// </summary>
            [NameInMap("MountPath")]
            [Validation(Required=false)]
            public string MountPath { get; set; }

            /// <summary>
            /// <para>The name of the cloud disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jueming</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The storage size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8192</para>
            /// </summary>
            [NameInMap("SizeGB")]
            [Validation(Required=false)]
            public string SizeGB { get; set; }

            /// <summary>
            /// <para>The storage type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("StorageCategory")]
            [Validation(Required=false)]
            public string StorageCategory { get; set; }

            /// <summary>
            /// <para>The storage class.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PolarFs</para>
            /// </summary>
            [NameInMap("StorageType")]
            [Validation(Required=false)]
            public string StorageType { get; set; }

        }

        /// <summary>
        /// <para>The zone ID of the PolarDB cluster node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-d</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-i,cn-hangzhou-g</para>
        /// </summary>
        [NameInMap("ZoneIds")]
        [Validation(Required=false)]
        public string ZoneIds { get; set; }

    }

}
