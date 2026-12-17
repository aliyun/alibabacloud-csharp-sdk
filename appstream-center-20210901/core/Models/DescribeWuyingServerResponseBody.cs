// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class DescribeWuyingServerResponseBody : TeaModel {
        /// <summary>
        /// <para>The development host details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeWuyingServerResponseBodyData Data { get; set; }
        public class DescribeWuyingServerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The bandwidth. Unit: Mbit/s.</para>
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
            /// <para>The creation time, in the 12-hour US English date and time format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sep 2, 2026 1:46:41 PM</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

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
            /// <para>The expiration time, in the 12-hour US English date and time format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Oct 3, 2026 12:00:00 AM</para>
            /// </summary>
            [NameInMap("ExpiredTime")]
            [Validation(Required=false)]
            public string ExpiredTime { get; set; }

            /// <summary>
            /// <para>The image ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>img-bp1234567890abcde</para>
            /// </summary>
            [NameInMap("ImageId")]
            [Validation(Required=false)]
            public string ImageId { get; set; }

            /// <summary>
            /// <para>The image name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ubuntu 22.04</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The internal IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.0.1</para>
            /// </summary>
            [NameInMap("NetworkInterfaceIp")]
            [Validation(Required=false)]
            public string NetworkInterfaceIp { get; set; }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou+dir-abc123</para>
            /// </summary>
            [NameInMap("OfficeSiteId")]
            [Validation(Required=false)]
            public string OfficeSiteId { get; set; }

            /// <summary>
            /// <para>The workspace name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Default workspace</para>
            /// </summary>
            [NameInMap("OfficeSiteName")]
            [Validation(Required=false)]
            public string OfficeSiteName { get; set; }

            /// <summary>
            /// <para>The workspace type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Simple</para>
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
            /// <para>The set of private IP addresses, including the primary and secondary IP addresses.</para>
            /// </summary>
            [NameInMap("PrivateIpSets")]
            [Validation(Required=false)]
            public List<DescribeWuyingServerResponseBodyDataPrivateIpSets> PrivateIpSets { get; set; }
            public class DescribeWuyingServerResponseBodyDataPrivateIpSets : TeaModel {
                /// <summary>
                /// <para>Indicates whether the IP address is the primary private IP address. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The IP address is the primary private IP address.</description></item>
                /// <item><description>false: The IP address is a secondary private IP address.</description></item>
                /// </list>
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
            /// <para>The instance type information.</para>
            /// </summary>
            [NameInMap("ServerInstanceTypeInfo")]
            [Validation(Required=false)]
            public DescribeWuyingServerResponseBodyDataServerInstanceTypeInfo ServerInstanceTypeInfo { get; set; }
            public class DescribeWuyingServerResponseBodyDataServerInstanceTypeInfo : TeaModel {
                /// <summary>
                /// <para>The number of CPU cores.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("Cpu")]
                [Validation(Required=false)]
                public string Cpu { get; set; }

                /// <summary>
                /// <para>The number of GPUs, represented as a string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.00</para>
                /// </summary>
                [NameInMap("Gpu")]
                [Validation(Required=false)]
                public string Gpu { get; set; }

                /// <summary>
                /// <para>The GPU memory size in MB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16384</para>
                /// </summary>
                [NameInMap("GpuMemory")]
                [Validation(Required=false)]
                public int? GpuMemory { get; set; }

                /// <summary>
                /// <para>The description of the GPU specifications.</para>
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
                /// <para>8192</para>
                /// </summary>
                [NameInMap("Memory")]
                [Validation(Required=false)]
                public int? Memory { get; set; }

                /// <summary>
                /// <para>The instance type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>appstreaming.general.4c8g</para>
                /// </summary>
                [NameInMap("ServerInstanceType")]
                [Validation(Required=false)]
                public string ServerInstanceType { get; set; }

            }

            /// <summary>
            /// <para>The model workstation information. This parameter is returned when a real model ID is configured for the delivery group.</para>
            /// </summary>
            [NameInMap("ServerModelInfo")]
            [Validation(Required=false)]
            public DescribeWuyingServerResponseBodyDataServerModelInfo ServerModelInfo { get; set; }
            public class DescribeWuyingServerResponseBodyDataServerModelInfo : TeaModel {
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
                /// <para>The list of input modalities for the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;]</para>
                /// </summary>
                [NameInMap("InputModalities")]
                [Validation(Required=false)]
                public List<string> InputModalities { get; set; }

                /// <summary>
                /// <para>The maximum context length in the runtime configuration. Unit: tokens.</para>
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
                /// <para>The model access method. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Normal: Standard access.</description></item>
                /// <item><description>Lan: Local area network (LAN) access.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Lan</para>
                /// </summary>
                [NameInMap("ModelAccessMethod")]
                [Validation(Required=false)]
                public string ModelAccessMethod { get; set; }

                /// <summary>
                /// <para>The real model ID associated with the workstation.</para>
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
                /// <para>The model service inference status reported by the unique persistent session of the workstation. This parameter is omitted when no status is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Running</para>
                /// </summary>
                [NameInMap("ModelServiceInferenceStatus")]
                [Validation(Required=false)]
                public string ModelServiceInferenceStatus { get; set; }

                /// <summary>
                /// <para>The list of output modalities for the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;]</para>
                /// </summary>
                [NameInMap("OutputModalities")]
                [Validation(Required=false)]
                public List<string> OutputModalities { get; set; }

                /// <summary>
                /// <para>The model runtime parameters saved when the workstation is created. The key names and JSON value types are returned based on the purchased specifications.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;serviceType&quot;:&quot;ref2va&quot;,&quot;steps&quot;:20}</para>
                /// </summary>
                [NameInMap("RunConfig")]
                [Validation(Required=false)]
                public Dictionary<string, object> RunConfig { get; set; }

                /// <summary>
                /// <para>The custom model ID used when connecting to the model service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-model</para>
                /// </summary>
                [NameInMap("ServedModelName")]
                [Validation(Required=false)]
                public string ServedModelName { get; set; }

            }

            /// <summary>
            /// <para>The status of the development host.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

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
            /// <para>The type of the system cloud disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_essd</para>
            /// </summary>
            [NameInMap("SystemDiskCategory")]
            [Validation(Required=false)]
            public string SystemDiskCategory { get; set; }

            /// <summary>
            /// <para>The size of the system cloud disk. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("SystemDiskSize")]
            [Validation(Required=false)]
            public int? SystemDiskSize { get; set; }

            /// <summary>
            /// <para>The ID of the development host.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aig-bp1234567890abcde</para>
            /// </summary>
            [NameInMap("WuyingServerId")]
            [Validation(Required=false)]
            public string WuyingServerId { get; set; }

            /// <summary>
            /// <para>The name of the development host.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-dev-server</para>
            /// </summary>
            [NameInMap("WuyingServerName")]
            [Validation(Required=false)]
            public string WuyingServerName { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
