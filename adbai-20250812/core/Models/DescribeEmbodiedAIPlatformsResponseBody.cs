// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ADBAI20250812.Models
{
    public class DescribeEmbodiedAIPlatformsResponseBody : TeaModel {
        /// <summary>
        /// <para>For paging query parameters, use PageSize, PageNumber, and TotalCount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>For paging query parameters, use PageSize, PageNumber, and TotalCount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9c3158c2e8acf616501bd5ee05******</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The list of embodied AI multimodal data platforms.</para>
        /// </summary>
        [NameInMap("Platforms")]
        [Validation(Required=false)]
        public List<DescribeEmbodiedAIPlatformsResponseBodyPlatforms> Platforms { get; set; }
        public class DescribeEmbodiedAIPlatformsResponseBodyPlatforms : TeaModel {
            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1793702212000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The web server configuration of the platform.</para>
            /// </summary>
            [NameInMap("EapConfig")]
            [Validation(Required=false)]
            public DescribeEmbodiedAIPlatformsResponseBodyPlatformsEapConfig EapConfig { get; set; }
            public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsEapConfig : TeaModel {
                /// <summary>
                /// <para>The public network access address of the web server of the platform.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://amv-2z******-***-roboto.ads.example.com:80">http://amv-2z******-***-roboto.ads.example.com:80</a></para>
                /// </summary>
                [NameInMap("WebserverAddress")]
                [Validation(Required=false)]
                public string WebserverAddress { get; set; }

                /// <summary>
                /// <para>The specification of the web server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>large</para>
                /// </summary>
                [NameInMap("WebserverSpecName")]
                [Validation(Required=false)]
                public string WebserverSpecName { get; set; }

            }

            /// <summary>
            /// <para>The name of the bound LakeCache cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>lc-xxx</para>
            /// </summary>
            [NameInMap("LakeCacheClusterName")]
            [Validation(Required=false)]
            public string LakeCacheClusterName { get; set; }

            /// <summary>
            /// <para>The name of the lake storage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>adb-lake-cn-beijing-5q1w******</para>
            /// </summary>
            [NameInMap("OssBucketName")]
            [Validation(Required=false)]
            public string OssBucketName { get; set; }

            /// <summary>
            /// <para>The name of the platform.</para>
            /// 
            /// <b>Example:</b>
            /// <para>platform1</para>
            /// </summary>
            [NameInMap("PlatformName")]
            [Validation(Required=false)]
            public string PlatformName { get; set; }

            /// <summary>
            /// <para>The Ray specification information of the platform.</para>
            /// </summary>
            [NameInMap("RayConfig")]
            [Validation(Required=false)]
            public DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayConfig RayConfig { get; set; }
            public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayConfig : TeaModel {
                /// <summary>
                /// <para>The type of the Ray cluster. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>BASIC: Basic type, not highly available.</description></item>
                /// <item><description>HIGH_AVAILABILITY: High-availability type.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Basic</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>The disk capacity of the head node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100G</para>
                /// </summary>
                [NameInMap("HeadDiskCapacity")]
                [Validation(Required=false)]
                public string HeadDiskCapacity { get; set; }

                /// <summary>
                /// <para>The head node specifications.</para>
                /// 
                /// <b>Example:</b>
                /// <para>large</para>
                /// </summary>
                [NameInMap("HeadSpec")]
                [Validation(Required=false)]
                public string HeadSpec { get; set; }

                /// <summary>
                /// <para>The resource type of the head node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CPU</para>
                /// </summary>
                [NameInMap("HeadSpecType")]
                [Validation(Required=false)]
                public string HeadSpecType { get; set; }

                /// <summary>
                /// <para>The address of the Ray cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://ray-cluster-address.example.com">http://ray-cluster-address.example.com</a></para>
                /// </summary>
                [NameInMap("RayClusterAddress")]
                [Validation(Required=false)]
                public string RayClusterAddress { get; set; }

                /// <summary>
                /// <para>The address of the Ray dashboard.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://ray-dashboard-address.example.com">http://ray-dashboard-address.example.com</a></para>
                /// </summary>
                [NameInMap("RayDashboardAddress")]
                [Validation(Required=false)]
                public string RayDashboardAddress { get; set; }

                /// <summary>
                /// <para>The address of Ray Grafana.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://ray-grafana-address.example.com">http://ray-grafana-address.example.com</a></para>
                /// </summary>
                [NameInMap("RayGrafanaAddress")]
                [Validation(Required=false)]
                public string RayGrafanaAddress { get; set; }

                /// <summary>
                /// <para>The list of Ray worker group configurations.</para>
                /// </summary>
                [NameInMap("WorkerGroups")]
                [Validation(Required=false)]
                public List<DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayConfigWorkerGroups> WorkerGroups { get; set; }
                public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayConfigWorkerGroups : TeaModel {
                    /// <summary>
                    /// <para>The allocation unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("AllocateUnit")]
                    [Validation(Required=false)]
                    public string AllocateUnit { get; set; }

                    /// <summary>
                    /// <para>The name of the worker group.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>worker1</para>
                    /// </summary>
                    [NameInMap("GroupName")]
                    [Validation(Required=false)]
                    public string GroupName { get; set; }

                    /// <summary>
                    /// <para>The maximum number of workers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("MaxWorkerQuantity")]
                    [Validation(Required=false)]
                    public int? MaxWorkerQuantity { get; set; }

                    /// <summary>
                    /// <para>The minimum number of workers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("MinWorkerQuantity")]
                    [Validation(Required=false)]
                    public int? MinWorkerQuantity { get; set; }

                    /// <summary>
                    /// <para>The disk capacity per worker.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100G</para>
                    /// </summary>
                    [NameInMap("WorkerDiskCapacity")]
                    [Validation(Required=false)]
                    public string WorkerDiskCapacity { get; set; }

                    /// <summary>
                    /// <para>The resource specification of the worker.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>large</para>
                    /// </summary>
                    [NameInMap("WorkerSpecName")]
                    [Validation(Required=false)]
                    public string WorkerSpecName { get; set; }

                    /// <summary>
                    /// <para>The resource type of the Ray worker.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CPU</para>
                    /// </summary>
                    [NameInMap("WorkerSpecType")]
                    [Validation(Required=false)]
                    public string WorkerSpecType { get; set; }

                }

            }

            /// <summary>
            /// <para>The development and training resource configuration.</para>
            /// </summary>
            [NameInMap("RayTrainConfig")]
            [Validation(Required=false)]
            public DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfig RayTrainConfig { get; set; }
            public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfig : TeaModel {
                /// <summary>
                /// <para>The number of CPU ACUs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("CpuAcu")]
                [Validation(Required=false)]
                public long? CpuAcu { get; set; }

                /// <summary>
                /// <para>The list of purchased GPU types.</para>
                /// </summary>
                [NameInMap("GpuSpecs")]
                [Validation(Required=false)]
                public List<DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigGpuSpecs> GpuSpecs { get; set; }
                public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigGpuSpecs : TeaModel {
                    /// <summary>
                    /// <para>The allocation unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>&quot;1&quot;</para>
                    /// </summary>
                    [NameInMap("AllocateUnit")]
                    [Validation(Required=false)]
                    public string AllocateUnit { get; set; }

                    /// <summary>
                    /// <para>The number of GPUs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Count")]
                    [Validation(Required=false)]
                    public long? Count { get; set; }

                    /// <summary>
                    /// <para>The GPU model.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ADB.MLTensor.2</para>
                    /// </summary>
                    [NameInMap("SpecName")]
                    [Validation(Required=false)]
                    public string SpecName { get; set; }

                }

                /// <summary>
                /// <para>The development machine configuration.</para>
                /// </summary>
                [NameInMap("TerminalConfig")]
                [Validation(Required=false)]
                public DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigTerminalConfig TerminalConfig { get; set; }
                public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigTerminalConfig : TeaModel {
                    /// <summary>
                    /// <para>The image repository configuration.</para>
                    /// </summary>
                    [NameInMap("AcrConfig")]
                    [Validation(Required=false)]
                    public DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigTerminalConfigAcrConfig AcrConfig { get; set; }
                    public class DescribeEmbodiedAIPlatformsResponseBodyPlatformsRayTrainConfigTerminalConfigAcrConfig : TeaModel {
                        /// <summary>
                        /// <para>The instance ID of the image repository.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>cri-***</para>
                        /// </summary>
                        [NameInMap("InstanceId")]
                        [Validation(Required=false)]
                        public string InstanceId { get; set; }

                        /// <summary>
                        /// <para>The address of the image repository instance.</para>
                        /// </summary>
                        [NameInMap("Namespaces")]
                        [Validation(Required=false)]
                        public List<string> Namespaces { get; set; }

                        /// <summary>
                        /// <para>The namespace.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example-vpc.example-region.cr.aliyuncs.com</para>
                        /// </summary>
                        [NameInMap("Registry")]
                        [Validation(Required=false)]
                        public string Registry { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The running status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B47EED99-BFA5-529D-8D85-A6642421D390</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of platforms.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
