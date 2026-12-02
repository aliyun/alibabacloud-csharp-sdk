// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeClustersInServiceMeshResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of clusters.</para>
        /// </summary>
        [NameInMap("Clusters")]
        [Validation(Required=false)]
        public List<DescribeClustersInServiceMeshResponseBodyClusters> Clusters { get; set; }
        public class DescribeClustersInServiceMeshResponseBodyClusters : TeaModel {
            /// <summary>
            /// <para>The list of access log configurations.</para>
            /// </summary>
            [NameInMap("AccessLogDashboards")]
            [Validation(Required=false)]
            public List<DescribeClustersInServiceMeshResponseBodyClustersAccessLogDashboards> AccessLogDashboards { get; set; }
            public class DescribeClustersInServiceMeshResponseBodyClustersAccessLogDashboards : TeaModel {
                /// <summary>
                /// <para>The title of the access log.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mesh-access-log_details_cn</para>
                /// </summary>
                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The URL of the access log.</para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The domain name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("ClusterDomain")]
            [Validation(Required=false)]
            public string ClusterDomain { get; set; }

            /// <summary>
            /// <para>The ID of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c80f45444b3da447da60a911390c2****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The type of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ask</para>
            /// </summary>
            [NameInMap("ClusterType")]
            [Validation(Required=false)]
            public string ClusterType { get; set; }

            /// <summary>
            /// <para>The time when the cluster was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-05-12T15:38:16+08:00</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>,</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The guest cluster configuration, including SMC-R optimization settings.</para>
            /// </summary>
            [NameInMap("GuestClusterConfig")]
            [Validation(Required=false)]
            public DescribeClustersInServiceMeshResponseBodyClustersGuestClusterConfig GuestClusterConfig { get; set; }
            public class DescribeClustersInServiceMeshResponseBodyClustersGuestClusterConfig : TeaModel {
                /// <summary>
                /// <para>The SMC-R optimization configuration.</para>
                /// </summary>
                [NameInMap("SMC")]
                [Validation(Required=false)]
                public DescribeClustersInServiceMeshResponseBodyClustersGuestClusterConfigSMC SMC { get; set; }
                public class DescribeClustersInServiceMeshResponseBodyClustersGuestClusterConfigSMC : TeaModel {
                    /// <summary>
                    /// <para>Indicates whether SMC-R optimization is enabled.</para>
                    /// </summary>
                    [NameInMap("Enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The API server address of the ACK cluster currently used by ASM and the load balancing attach information for the cluster.</para>
            /// </summary>
            [NameInMap("GuestClusterEndpoints")]
            [Validation(Required=false)]
            public DescribeClustersInServiceMeshResponseBodyClustersGuestClusterEndpoints GuestClusterEndpoints { get; set; }
            public class DescribeClustersInServiceMeshResponseBodyClustersGuestClusterEndpoints : TeaModel {
                /// <summary>
                /// <para>The API server address of the ACK cluster currently used by ASM.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://192.0.2.10:6443">https://192.0.2.10:6443</a></para>
                /// </summary>
                [NameInMap("CurrentServer")]
                [Validation(Required=false)]
                public string CurrentServer { get; set; }

                /// <summary>
                /// <para>The list of load balancing instances attached to the API server of the ACK cluster.</para>
                /// </summary>
                [NameInMap("LoadBalancers")]
                [Validation(Required=false)]
                public List<DescribeClustersInServiceMeshResponseBodyClustersGuestClusterEndpointsLoadBalancers> LoadBalancers { get; set; }
                public class DescribeClustersInServiceMeshResponseBodyClustersGuestClusterEndpointsLoadBalancers : TeaModel {
                    /// <summary>
                    /// <para>The address used to access the API server of the ACK cluster through load balancing.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://nlb-bp1example123456789.cn-hangzhou.nlb.aliyuncsslb.com:6443">https://nlb-bp1example123456789.cn-hangzhou.nlb.aliyuncsslb.com:6443</a></para>
                    /// </summary>
                    [NameInMap("Endpoint")]
                    [Validation(Required=false)]
                    public string Endpoint { get; set; }

                    /// <summary>
                    /// <para>The endpoint type of the API server. private indicates the private network, and public indicates the public network.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>private</para>
                    /// </summary>
                    [NameInMap("EndpointType")]
                    [Validation(Required=false)]
                    public string EndpointType { get; set; }

                    /// <summary>
                    /// <para>The ID of the load balancing instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>nlb-bp1example123456789</para>
                    /// </summary>
                    [NameInMap("LoadBalancerId")]
                    [Validation(Required=false)]
                    public string LoadBalancerId { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether the system failed to read the current API server address. true indicates that the read operation failed.</para>
                /// </summary>
                [NameInMap("LoadFailed")]
                [Validation(Required=false)]
                public bool? LoadFailed { get; set; }

            }

            /// <summary>
            /// <para>The installation state of the Logtail component in the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>logtail_installed</c>: The Logtail component is installed.</para>
            /// </description></item>
            /// <item><description><para><c>logtail_uninstalled</c>: The Logtail component is not installed.</para>
            /// </description></item>
            /// <item><description><para><c>logtail_state_get_error</c>: The installation of the Logtail component failed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>logtail_installed</para>
            /// </summary>
            [NameInMap("LogtailInstalledState")]
            [Validation(Required=false)]
            public string LogtailInstalledState { get; set; }

            /// <summary>
            /// <para>The name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ask1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the region where the cluster resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-bp197668l6iupljy****</para>
            /// </summary>
            [NameInMap("SgId")]
            [Validation(Required=false)]
            public string SgId { get; set; }

            /// <summary>
            /// <para>The state of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The time when the cluster was last updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-05-12T15:38:16+08:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The version of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1.16.6-aliyun.1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The ID of the VPC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-2zew0rajjkmxy2369****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31d3a0f0-07ed-4f6e-9004-1804498c****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
