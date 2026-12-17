// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListWuyingServerResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The list of workstation information.</para>
        /// </summary>
        [NameInMap("WuyingServerList")]
        [Validation(Required=false)]
        public List<ListWuyingServerResponseBodyWuyingServerList> WuyingServerList { get; set; }
        public class ListWuyingServerResponseBodyWuyingServerList : TeaModel {
            /// <summary>
            /// <para>The status of adding the instance to a virtual node pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Added</para>
            /// </summary>
            [NameInMap("AddVirtualNodePoolStatus")]
            [Validation(Required=false)]
            public string AddVirtualNodePoolStatus { get; set; }

            /// <summary>
            /// <para>The tenant UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The bandwidth in Mbps.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Bandwidth")]
            [Validation(Required=false)]
            public int? Bandwidth { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("BizRegionId")]
            [Validation(Required=false)]
            public string BizRegionId { get; set; }

            /// <summary>
            /// <para>The billing method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PrePaid</para>
            /// </summary>
            [NameInMap("ChargeType")]
            [Validation(Required=false)]
            public string ChargeType { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-02T16:52:11.000+00:00</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The list of data cloud disks.</para>
            /// </summary>
            [NameInMap("DataDisk")]
            [Validation(Required=false)]
            public List<ListWuyingServerResponseBodyWuyingServerListDataDisk> DataDisk { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListDataDisk : TeaModel {
                /// <summary>
                /// <para>The data cloud disk category.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_auto</para>
                /// </summary>
                [NameInMap("DataDiskCategory")]
                [Validation(Required=false)]
                public string DataDiskCategory { get; set; }

                /// <summary>
                /// <para>The data cloud disk ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d-bp1234567890abcde</para>
                /// </summary>
                [NameInMap("DataDiskId")]
                [Validation(Required=false)]
                public string DataDiskId { get; set; }

                /// <summary>
                /// <para>The data cloud disk sequence number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("DataDiskNo")]
                [Validation(Required=false)]
                public string DataDiskNo { get; set; }

                /// <summary>
                /// <para>The data cloud disk performance level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PL0</para>
                /// </summary>
                [NameInMap("DataDiskPerformanceLevel")]
                [Validation(Required=false)]
                public string DataDiskPerformanceLevel { get; set; }

                /// <summary>
                /// <para>The data cloud disk size in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("DataDiskSize")]
                [Validation(Required=false)]
                public int? DataDiskSize { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of private IP addresses per elastic network interface (ENI), including the primary IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("EniPrivateIpAddressQuantity")]
            [Validation(Required=false)]
            public int? EniPrivateIpAddressQuantity { get; set; }

            /// <summary>
            /// <para>The eRDMA activation status. Valid values: disabled, enabling, enabled, and failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("ErdmaStatus")]
            [Validation(Required=false)]
            public string ErdmaStatus { get; set; }

            /// <summary>
            /// <para>The expiration time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-09-03T16:00:00.000+00:00</para>
            /// </summary>
            [NameInMap("ExpiredTime")]
            [Validation(Required=false)]
            public string ExpiredTime { get; set; }

            /// <summary>
            /// <para>The FOTA version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.0.0</para>
            /// </summary>
            [NameInMap("FotaVersion")]
            [Validation(Required=false)]
            public string FotaVersion { get; set; }

            /// <summary>
            /// <para>The image ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>imgc-06****oagaev</para>
            /// </summary>
            [NameInMap("ImageId")]
            [Validation(Required=false)]
            public string ImageId { get; set; }

            /// <summary>
            /// <para>The image name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba Cloud Linux 3.2104 LTS 64-bit</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The list of workspace instances.</para>
            /// </summary>
            [NameInMap("InstanceInfoList")]
            [Validation(Required=false)]
            public List<ListWuyingServerResponseBodyWuyingServerListInstanceInfoList> InstanceInfoList { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListInstanceInfoList : TeaModel {
                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>p-0ceitx****c5</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The ID of the elastic network interface (ENI).</para>
                /// 
                /// <b>Example:</b>
                /// <para>eni-uf65b****dfnt3wb</para>
                /// </summary>
                [NameInMap("NetworkInterfaceId")]
                [Validation(Required=false)]
                public string NetworkInterfaceId { get; set; }

            }

            /// <summary>
            /// <para>The maximum price for a spot instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("MaxPrice")]
            [Validation(Required=false)]
            public float? MaxPrice { get; set; }

            /// <summary>
            /// <para>The internal IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.80.21.149</para>
            /// </summary>
            [NameInMap("NetworkInterfaceIp")]
            [Validation(Required=false)]
            public string NetworkInterfaceIp { get; set; }

            /// <summary>
            /// <para>The office network ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou+dir-1b****ayv2</para>
            /// </summary>
            [NameInMap("OfficeSiteId")]
            [Validation(Required=false)]
            public string OfficeSiteId { get; set; }

            /// <summary>
            /// <para>The office network name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleOfficeSite</para>
            /// </summary>
            [NameInMap("OfficeSiteName")]
            [Validation(Required=false)]
            public string OfficeSiteName { get; set; }

            /// <summary>
            /// <para>The office network type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SIMPLE</para>
            /// </summary>
            [NameInMap("OfficeSiteType")]
            [Validation(Required=false)]
            public string OfficeSiteType { get; set; }

            /// <summary>
            /// <para>The operating system type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Linux</para>
            /// </summary>
            [NameInMap("OsType")]
            [Validation(Required=false)]
            public string OsType { get; set; }

            /// <summary>
            /// <para>The list of policy group IDs.</para>
            /// </summary>
            [NameInMap("PolicyGroupIdList")]
            [Validation(Required=false)]
            public List<string> PolicyGroupIdList { get; set; }

            /// <summary>
            /// <para>The set of private IP addresses, including the primary and secondary IP addresses.</para>
            /// </summary>
            [NameInMap("PrivateIpSets")]
            [Validation(Required=false)]
            public List<ListWuyingServerResponseBodyWuyingServerListPrivateIpSets> PrivateIpSets { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListPrivateIpSets : TeaModel {
                /// <summary>
                /// <para>Indicates whether the IP address is the primary private IP address. A value of true indicates the primary private IP address, and a value of false indicates a secondary private IP address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Primary")]
                [Validation(Required=false)]
                public bool? Primary { get; set; }

                /// <summary>
                /// <para>The private IP address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.0.1</para>
                /// </summary>
                [NameInMap("PrivateIpAddress")]
                [Validation(Required=false)]
                public string PrivateIpAddress { get; set; }

            }

            /// <summary>
            /// <para>The status of the resource session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Connected</para>
            /// </summary>
            [NameInMap("ResourceSessionStatus")]
            [Validation(Required=false)]
            public string ResourceSessionStatus { get; set; }

            /// <summary>
            /// <para>The list of security group IDs.</para>
            /// </summary>
            [NameInMap("SecurityGroupIds")]
            [Validation(Required=false)]
            public List<string> SecurityGroupIds { get; set; }

            /// <summary>
            /// <para>The instance specifications.</para>
            /// </summary>
            [NameInMap("ServerInstanceTypeInfo")]
            [Validation(Required=false)]
            public ListWuyingServerResponseBodyWuyingServerListServerInstanceTypeInfo ServerInstanceTypeInfo { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListServerInstanceTypeInfo : TeaModel {
                /// <summary>
                /// <para>The number of vCPUs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>96</para>
                /// </summary>
                [NameInMap("Cpu")]
                [Validation(Required=false)]
                public string Cpu { get; set; }

                /// <summary>
                /// <para>The number of GPUs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("Gpu")]
                [Validation(Required=false)]
                public string Gpu { get; set; }

                /// <summary>
                /// <para>The GPU memory size in MB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>196608</para>
                /// </summary>
                [NameInMap("GpuMemory")]
                [Validation(Required=false)]
                public int? GpuMemory { get; set; }

                /// <summary>
                /// <para>The GPU specifications.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NVIDIA T4</para>
                /// </summary>
                [NameInMap("GpuSpec")]
                [Validation(Required=false)]
                public string GpuSpec { get; set; }

                /// <summary>
                /// <para>The memory size in MB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>393216</para>
                /// </summary>
                [NameInMap("Memory")]
                [Validation(Required=false)]
                public int? Memory { get; set; }

                /// <summary>
                /// <para>The workstation specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eds.proworkstation_flagship_elite_ne.96c384g.192g4x</para>
                /// </summary>
                [NameInMap("ServerInstanceType")]
                [Validation(Required=false)]
                public string ServerInstanceType { get; set; }

            }

            /// <summary>
            /// <para>The model workspace information. This parameter is returned when a real model ID is configured for the delivery group.</para>
            /// </summary>
            [NameInMap("ServerModelInfo")]
            [Validation(Required=false)]
            public ListWuyingServerResponseBodyWuyingServerListServerModelInfo ServerModelInfo { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListServerModelInfo : TeaModel {
                /// <summary>
                /// <para>The default inference engine in the deployment configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vLLM</para>
                /// </summary>
                [NameInMap("InferenceEngine")]
                [Validation(Required=false)]
                public string InferenceEngine { get; set; }

                /// <summary>
                /// <para>The list of model input modalities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;]</para>
                /// </summary>
                [NameInMap("InputModalities")]
                [Validation(Required=false)]
                public List<string> InputModalities { get; set; }

                /// <summary>
                /// <para>The maximum context length in the runtime configuration, measured in tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16384</para>
                /// </summary>
                [NameInMap("MaxModelLen")]
                [Validation(Required=false)]
                public long? MaxModelLen { get; set; }

                /// <summary>
                /// <para>The maximum concurrency in the runtime configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("MaxNumSeqs")]
                [Validation(Required=false)]
                public int? MaxNumSeqs { get; set; }

                /// <summary>
                /// <para>The model access method. Valid values: Normal for standard access and Lan for LAN access.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Lan</para>
                /// </summary>
                [NameInMap("ModelAccessMethod")]
                [Validation(Required=false)]
                public string ModelAccessMethod { get; set; }

                /// <summary>
                /// <para>The ID of the real model associated with the workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-model</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public string ModelId { get; set; }

                /// <summary>
                /// <para>The display name of the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample model</para>
                /// </summary>
                [NameInMap("ModelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The model service inference status reported by the unique persistent session of the workspace. This field is omitted when no status is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Running</para>
                /// </summary>
                [NameInMap("ModelServiceInferenceStatus")]
                [Validation(Required=false)]
                public string ModelServiceInferenceStatus { get; set; }

                /// <summary>
                /// <para>The list of model output modalities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;]</para>
                /// </summary>
                [NameInMap("OutputModalities")]
                [Validation(Required=false)]
                public List<string> OutputModalities { get; set; }

                /// <summary>
                /// <para>The model runtime parameters saved during workspace creation. The key names and JSON value types are returned based on the purchased specifications.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;serviceType&quot;:&quot;ref2va&quot;,&quot;steps&quot;:20}</para>
                /// </summary>
                [NameInMap("RunConfig")]
                [Validation(Required=false)]
                public Dictionary<string, object> RunConfig { get; set; }

                /// <summary>
                /// <para>The custom model ID used when accessing the model service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-model</para>
                /// </summary>
                [NameInMap("ServedModelName")]
                [Validation(Required=false)]
                public string ServedModelName { get; set; }

            }

            /// <summary>
            /// <para>The list of sessions.</para>
            /// </summary>
            [NameInMap("Sessions")]
            [Validation(Required=false)]
            public List<ListWuyingServerResponseBodyWuyingServerListSessions> Sessions { get; set; }
            public class ListWuyingServerResponseBodyWuyingServerListSessions : TeaModel {
                /// <summary>
                /// <para>The start time of the session in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-01-01T08:00:00Z</para>
                /// </summary>
                [NameInMap("ResourceSessionStartTime")]
                [Validation(Required=false)]
                public string ResourceSessionStartTime { get; set; }

                /// <summary>
                /// <para>The user ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user1</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

            /// <summary>
            /// <para>The workstation status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The sub-payment method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>spot</para>
            /// </summary>
            [NameInMap("SubPayType")]
            [Validation(Required=false)]
            public string SubPayType { get; set; }

            /// <summary>
            /// <para>Whether ASP streaming connection is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportASP")]
            [Validation(Required=false)]
            public bool? SupportASP { get; set; }

            /// <summary>
            /// <para>The system cloud disk category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_auto</para>
            /// </summary>
            [NameInMap("SystemDiskCategory")]
            [Validation(Required=false)]
            public string SystemDiskCategory { get; set; }

            /// <summary>
            /// <para>The ID of the system cloud disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-bp1234567890abcde</para>
            /// </summary>
            [NameInMap("SystemDiskId")]
            [Validation(Required=false)]
            public string SystemDiskId { get; set; }

            /// <summary>
            /// <para>The system cloud disk performance level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL0</para>
            /// </summary>
            [NameInMap("SystemDiskPerformanceLevel")]
            [Validation(Required=false)]
            public string SystemDiskPerformanceLevel { get; set; }

            /// <summary>
            /// <para>The system cloud disk size in GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("SystemDiskSize")]
            [Validation(Required=false)]
            public int? SystemDiskSize { get; set; }

            /// <summary>
            /// <para>The ID of the scheduled task group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tg-bp1234567890abcde</para>
            /// </summary>
            [NameInMap("TimerGroupId")]
            [Validation(Required=false)]
            public string TimerGroupId { get; set; }

            /// <summary>
            /// <para>The list of authorized users.</para>
            /// </summary>
            [NameInMap("Users")]
            [Validation(Required=false)]
            public List<string> Users { get; set; }

            /// <summary>
            /// <para>The IP address of the Virtual Kubelet node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.0.100</para>
            /// </summary>
            [NameInMap("VirtualKubeletIp")]
            [Validation(Required=false)]
            public string VirtualKubeletIp { get; set; }

            /// <summary>
            /// <para>The virtual node pool ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vnp-bp1234567890abcde</para>
            /// </summary>
            [NameInMap("VirtualNodePoolId")]
            [Validation(Required=false)]
            public string VirtualNodePoolId { get; set; }

            /// <summary>
            /// <para>Indicates whether a Virtual Kubelet upgrade is required.</para>
            /// </summary>
            [NameInMap("VkUpgradeNeeded")]
            [Validation(Required=false)]
            public bool? VkUpgradeNeeded { get; set; }

            /// <summary>
            /// <para>The Virtual Kubelet version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0.0</para>
            /// </summary>
            [NameInMap("VkVersion")]
            [Validation(Required=false)]
            public string VkVersion { get; set; }

            /// <summary>
            /// <para>The workstation ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-0byd****8wn2lwi</para>
            /// </summary>
            [NameInMap("WuyingServerId")]
            [Validation(Required=false)]
            public string WuyingServerId { get; set; }

            /// <summary>
            /// <para>The workstation name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleServerName</para>
            /// </summary>
            [NameInMap("WuyingServerName")]
            [Validation(Required=false)]
            public string WuyingServerName { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-h</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
