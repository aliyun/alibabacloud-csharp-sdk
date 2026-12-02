// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11fd0027-c27e-41bb-a565-75583054****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the service mesh.</para>
        /// </summary>
        [NameInMap("ServiceMesh")]
        [Validation(Required=false)]
        public DescribeServiceMeshDetailResponseBodyServiceMesh ServiceMesh { get; set; }
        public class DescribeServiceMeshDetailResponseBodyServiceMesh : TeaModel {
            /// <summary>
            /// <para>The instance type of the Service Mesh instance. The value can be one of the following:</para>
            /// <list type="bullet">
            /// <item><description><para><c>standard</c>: Standard Edition.</para>
            /// </description></item>
            /// <item><description><para><c>enterprise</c>: Enterprise Edition.</para>
            /// </description></item>
            /// <item><description><para><c>ultimate</c>: Ultimate Edition.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("ClusterSpec")]
            [Validation(Required=false)]
            public string ClusterSpec { get; set; }

            /// <summary>
            /// <para>The list of clusters.</para>
            /// </summary>
            [NameInMap("Clusters")]
            [Validation(Required=false)]
            public List<string> Clusters { get; set; }

            /// <summary>
            /// <para>The endpoint details.</para>
            /// </summary>
            [NameInMap("Endpoints")]
            [Validation(Required=false)]
            public DescribeServiceMeshDetailResponseBodyServiceMeshEndpoints Endpoints { get; set; }
            public class DescribeServiceMeshDetailResponseBodyServiceMeshEndpoints : TeaModel {
                /// <summary>
                /// <para>The internal endpoint of the API server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>https://<c>192.168.**.**</c>:6443</para>
                /// </summary>
                [NameInMap("IntranetApiServerEndpoint")]
                [Validation(Required=false)]
                public string IntranetApiServerEndpoint { get; set; }

                /// <summary>
                /// <para>The internal endpoint of the canary version of Istio Pilot.</para>
                /// 
                /// <b>Example:</b>
                /// <para><c>192.168.**.**</c>:15011</para>
                /// </summary>
                [NameInMap("IntranetCanaryPilotEndpoint")]
                [Validation(Required=false)]
                public string IntranetCanaryPilotEndpoint { get; set; }

                /// <summary>
                /// <para>The internal endpoint of Istio Pilot.</para>
                /// 
                /// <b>Example:</b>
                /// <para><c>192.168.**.**</c>:15011</para>
                /// </summary>
                [NameInMap("IntranetPilotEndpoint")]
                [Validation(Required=false)]
                public string IntranetPilotEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint of the API server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>https://<c>123.56.**.**</c>:6443</para>
                /// </summary>
                [NameInMap("PublicApiServerEndpoint")]
                [Validation(Required=false)]
                public string PublicApiServerEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint of the canary version of Istio Pilot.</para>
                /// 
                /// <b>Example:</b>
                /// <para><c>182.92.**.**</c>:15011</para>
                /// </summary>
                [NameInMap("PublicCanaryPilotEndpoint")]
                [Validation(Required=false)]
                public string PublicCanaryPilotEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint of Istio Pilot.</para>
                /// 
                /// <b>Example:</b>
                /// <para><c>182.92.**.**</c>:15011</para>
                /// </summary>
                [NameInMap("PublicPilotEndpoint")]
                [Validation(Required=false)]
                public string PublicPilotEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The ID of the cloud product instance that created the mesh.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cc3e96f249d124eb38b72718ec5*****</para>
            /// </summary>
            [NameInMap("OwnerId")]
            [Validation(Required=false)]
            public string OwnerId { get; set; }

            /// <summary>
            /// <para>The type of cloud product that created the mesh. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>ackone</c>: The mesh was created by ACK One.</para>
            /// </description></item>
            /// <item><description><para>If this parameter is empty, the mesh was created by a user.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ackone</para>
            /// </summary>
            [NameInMap("OwnerType")]
            [Validation(Required=false)]
            public string OwnerType { get; set; }

            /// <summary>
            /// <para>The basic information about the service mesh.</para>
            /// </summary>
            [NameInMap("ServiceMeshInfo")]
            [Validation(Required=false)]
            public DescribeServiceMeshDetailResponseBodyServiceMeshServiceMeshInfo ServiceMeshInfo { get; set; }
            public class DescribeServiceMeshDetailResponseBodyServiceMeshServiceMeshInfo : TeaModel {
                /// <summary>
                /// <para>The time when the service mesh was created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2020-04-21T09:42:20+08:00</para>
                /// </summary>
                [NameInMap("CreationTime")]
                [Validation(Required=false)]
                public string CreationTime { get; set; }

                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>error</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The name of the service mesh.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mesh1</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The edition of the mesh. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>Default</c>: Standard Edition.</para>
                /// </description></item>
                /// <item><description><para><c>Pro</c>: ASM Commercial Edition (Professional Edition).</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Default</para>
                /// </summary>
                [NameInMap("Profile")]
                [Validation(Required=false)]
                public string Profile { get; set; }

                /// <summary>
                /// <para>The ID of the region where the service mesh resides.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-beijing</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The ID of the Service Mesh instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c08ba3fd1e6484b0f8cc1ad8fe10d****</para>
                /// </summary>
                [NameInMap("ServiceMeshId")]
                [Validation(Required=false)]
                public string ServiceMeshId { get; set; }

                /// <summary>
                /// <para>The status of the service mesh.</para>
                /// 
                /// <b>Example:</b>
                /// <para>running</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

                /// <summary>
                /// <para>The time when the service mesh was last modified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2020-06-03T14:48:54+08:00</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

                /// <summary>
                /// <para>The version number of the service mesh.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1.7.4.0-gfb34ba99-aliyun</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The specifications of the service mesh.</para>
            /// </summary>
            [NameInMap("Spec")]
            [Validation(Required=false)]
            public DescribeServiceMeshDetailResponseBodyServiceMeshSpec Spec { get; set; }
            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpec : TeaModel {
                /// <summary>
                /// <para>The load balancing information.</para>
                /// </summary>
                [NameInMap("LoadBalancer")]
                [Validation(Required=false)]
                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecLoadBalancer LoadBalancer { get; set; }
                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecLoadBalancer : TeaModel {
                    /// <summary>
                    /// <para>The ID of the SLB instance that is used to expose the API server to the Internet.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>lb-2zekaak10uxds44vx****</para>
                    /// </summary>
                    [NameInMap("ApiServerLoadbalancerId")]
                    [Validation(Required=false)]
                    public string ApiServerLoadbalancerId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the API server is exposed to the Internet. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: The API server is exposed to the Internet.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: The API server is not exposed to the Internet.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("ApiServerPublicEip")]
                    [Validation(Required=false)]
                    public bool? ApiServerPublicEip { get; set; }

                    /// <summary>
                    /// <para>The public IP address ID of the API server.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eip-wz9gtwau6b2aklgjk****</para>
                    /// </summary>
                    [NameInMap("ApiServerPublicEipId")]
                    [Validation(Required=false)]
                    public string ApiServerPublicEipId { get; set; }

                    /// <summary>
                    /// <para>The ID of the SLB instance for the canary version of Istio Pilot.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>lb-2zesa8qs8kbkj9jkl****</para>
                    /// </summary>
                    [NameInMap("CanaryPilotLoadBalancerId")]
                    [Validation(Required=false)]
                    public string CanaryPilotLoadBalancerId { get; set; }

                    /// <summary>
                    /// <para>The public IP address ID of the canary version of Istio Pilot.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eip-wz9gtwau6b2aklgjk****</para>
                    /// </summary>
                    [NameInMap("CanaryPilotPublicEipId")]
                    [Validation(Required=false)]
                    public string CanaryPilotPublicEipId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether Istio Pilot is exposed to the Internet. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Istio Pilot is exposed to the Internet.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Istio Pilot is not exposed to the Internet.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("PilotPublicEip")]
                    [Validation(Required=false)]
                    public bool? PilotPublicEip { get; set; }

                    /// <summary>
                    /// <para>The public IP address ID of Istio Pilot.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eip-wz9gtwau6b2aklgjk****</para>
                    /// </summary>
                    [NameInMap("PilotPublicEipId")]
                    [Validation(Required=false)]
                    public string PilotPublicEipId { get; set; }

                    /// <summary>
                    /// <para>The ID of the Server Load Balancer (SLB) instance that is used to expose Istio Pilot to the Internet.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>lb-2zesa8qs8kbkj9jkl****</para>
                    /// </summary>
                    [NameInMap("PilotPublicLoadbalancerId")]
                    [Validation(Required=false)]
                    public string PilotPublicLoadbalancerId { get; set; }

                }

                /// <summary>
                /// <para>The configurations of the service mesh.</para>
                /// </summary>
                [NameInMap("MeshConfig")]
                [Validation(Required=false)]
                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfig MeshConfig { get; set; }
                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfig : TeaModel {
                    /// <summary>
                    /// <para>The access log configurations.</para>
                    /// </summary>
                    [NameInMap("AccessLog")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigAccessLog AccessLog { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigAccessLog : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable access log. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable access log.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable access log.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The name of the access log project.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>k8s-log-b7b05d08670e41ca8c8fc0b7718f*****</para>
                        /// </summary>
                        [NameInMap("Project")]
                        [Validation(Required=false)]
                        public string Project { get; set; }

                    }

                    /// <summary>
                    /// <para>The audit information for the Service Mesh.</para>
                    /// </summary>
                    [NameInMap("Audit")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigAudit Audit { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigAudit : TeaModel {
                        /// <summary>
                        /// <para>The status of the Service Mesh audit project. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>audit_project_exist</c>: The audit project exists.</para>
                        /// </description></item>
                        /// <item><description><para><c>audit_project_not_exist</c>: The audit project does not exist.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>audit_project_not_exist</para>
                        /// </summary>
                        [NameInMap("AuditProjectStatus")]
                        [Validation(Required=false)]
                        public string AuditProjectStatus { get; set; }

                        /// <summary>
                        /// <para>Indicates whether mesh audit is enabled. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Mesh audit is enabled.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Mesh audit is disabled.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The log project for the mesh audit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>audit-project</para>
                        /// </summary>
                        [NameInMap("Project")]
                        [Validation(Required=false)]
                        public string Project { get; set; }

                    }

                    /// <summary>
                    /// <para>The collection configuration for control plane logs.</para>
                    /// </summary>
                    [NameInMap("ControlPlaneLogInfo")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigControlPlaneLogInfo ControlPlaneLogInfo { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigControlPlaneLogInfo : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether log collection for the control plane is enabled. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enabled.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disabled.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The retention period for control plane logs, in days.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>30</para>
                        /// </summary>
                        [NameInMap("LogTTL")]
                        [Validation(Required=false)]
                        public int? LogTTL { get; set; }

                        /// <summary>
                        /// <para>The name of the SLS Project for control plane log collection.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>mesh-log-cbeb85a09161b4a26ab73e0ac****</para>
                        /// </summary>
                        [NameInMap("Project")]
                        [Validation(Required=false)]
                        public string Project { get; set; }

                    }

                    /// <summary>
                    /// <para>Indicates whether to enable custom Zipkin. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Enable custom Zipkin.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Disable custom Zipkin.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("CustomizedZipkin")]
                    [Validation(Required=false)]
                    public bool? CustomizedZipkin { get; set; }

                    /// <summary>
                    /// <para>The version information.</para>
                    /// </summary>
                    [NameInMap("Edition")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigEdition Edition { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigEdition : TeaModel {
                        /// <summary>
                        /// <para>The image version of Istiod.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>v1.9.7.1-3-gb3f1ab3c9c-pro-aliyun</para>
                        /// </summary>
                        [NameInMap("IstiodImageTag")]
                        [Validation(Required=false)]
                        public string IstiodImageTag { get; set; }

                        /// <summary>
                        /// <para>The version name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Pro</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The image version of Istio Proxy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>v1.9.7.1-3-gb3f1ab3c9c-pro-aliyun</para>
                        /// </summary>
                        [NameInMap("ProxyImageTag")]
                        [Validation(Required=false)]
                        public string ProxyImageTag { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether to enable locality-based load balancing. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Locality-based load balancing is enabled.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Locality-based load balancing is disabled.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("EnableLocalityLB")]
                    [Validation(Required=false)]
                    public bool? EnableLocalityLB { get; set; }

                    /// <summary>
                    /// <para>The IP address ranges that are not intercepted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>172.16.0.0</para>
                    /// </summary>
                    [NameInMap("ExcludeIPRanges")]
                    [Validation(Required=false)]
                    public string ExcludeIPRanges { get; set; }

                    /// <summary>
                    /// <para>The inbound ports that are not intercepted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80,81</para>
                    /// </summary>
                    [NameInMap("ExcludeInboundPorts")]
                    [Validation(Required=false)]
                    public string ExcludeInboundPorts { get; set; }

                    /// <summary>
                    /// <para>The outbound ports that are not intercepted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80,81</para>
                    /// </summary>
                    [NameInMap("ExcludeOutboundPorts")]
                    [Validation(Required=false)]
                    public string ExcludeOutboundPorts { get; set; }

                    /// <summary>
                    /// <para>The feature enhancement configuration for the Service Mesh.</para>
                    /// </summary>
                    [NameInMap("ExtraConfiguration")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfiguration ExtraConfiguration { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfiguration : TeaModel {
                        /// <summary>
                        /// <para>The advanced configurations for the access log feature.</para>
                        /// </summary>
                        [NameInMap("AccessLogExtraConf")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAccessLogExtraConf AccessLogExtraConf { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAccessLogExtraConf : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether gateway log collection is enabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("GatewayEnabled")]
                            [Validation(Required=false)]
                            public bool? GatewayEnabled { get; set; }

                            /// <summary>
                            /// <para>The retention period, in days, for the access logs of the ingress gateway that are collected to SLS. For example, a value of 30 specifies a 30-day retention period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>30</para>
                            /// </summary>
                            [NameInMap("GatewayLifecycle")]
                            [Validation(Required=false)]
                            public int? GatewayLifecycle { get; set; }

                            /// <summary>
                            /// <para>Indicates whether Sidecar log collection is enabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("SidecarEnabled")]
                            [Validation(Required=false)]
                            public bool? SidecarEnabled { get; set; }

                            /// <summary>
                            /// <para>The number of days to retain Sidecar access logs in SLS. For example, a value of 30 means the logs are kept for 30 days.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>30</para>
                            /// </summary>
                            [NameInMap("SidecarLifecycle")]
                            [Validation(Required=false)]
                            public int? SidecarLifecycle { get; set; }

                        }

                        /// <summary>
                        /// <para>The configuration for the adaptive configuration push optimization feature.</para>
                        /// </summary>
                        [NameInMap("AdaptiveXdsConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfiguration AdaptiveXdsConfiguration { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfiguration : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether to enable auto scaling (HPA) for the egress gateway to optimize adaptive configuration push.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("EgressAutoscaleEnabled")]
                            [Validation(Required=false)]
                            public bool? EgressAutoscaleEnabled { get; set; }

                            /// <summary>
                            /// <para>Adaptive configuration push optimizes the CPU metric configuration for the egress gateway HPA.</para>
                            /// </summary>
                            [NameInMap("EgressHpaCpu")]
                            [Validation(Required=false)]
                            public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressHpaCpu EgressHpaCpu { get; set; }
                            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressHpaCpu : TeaModel {
                                /// <summary>
                                /// <para>The target CPU utilization for the egress gateway when you use Horizontal Pod Autoscaler (HPA) with adaptive configuration push optimization. The value must be an integer from 1 to 100. If utilization exceeds this value, the number of replicas increases. If utilization is below this value, the number of replicas decreases.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>80</para>
                                /// </summary>
                                [NameInMap("TargetAverageUtilization")]
                                [Validation(Required=false)]
                                public int? TargetAverageUtilization { get; set; }

                            }

                            /// <summary>
                            /// <para>The memory metric configuration for the egress gateway HPA, which is used for adaptive configuration push optimization.</para>
                            /// </summary>
                            [NameInMap("EgressHpaMemory")]
                            [Validation(Required=false)]
                            public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressHpaMemory EgressHpaMemory { get; set; }
                            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressHpaMemory : TeaModel {
                                /// <summary>
                                /// <para>The target memory utilization for the egress gateway&quot;s Horizontal Pod Autoscaler (HPA) when adaptive configuration push is enabled. The value must be an integer from 1 to 100. If memory usage exceeds this value, the number of replicas increases. If memory usage is below this value, the number of replicas decreases.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>80</para>
                                /// </summary>
                                [NameInMap("TargetAverageUtilization")]
                                [Validation(Required=false)]
                                public int? TargetAverageUtilization { get; set; }

                            }

                            /// <summary>
                            /// <para>The maximum number of replicas for the egress gateway when Horizontal Pod Autoscaler (HPA) is enabled to optimize adaptive configuration pushes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("EgressMaxReplica")]
                            [Validation(Required=false)]
                            public int? EgressMaxReplica { get; set; }

                            /// <summary>
                            /// <para>The minimum number of replicas for the egress gateway when Horizontal Pod Autoscaler (HPA) is enabled for adaptive configuration push optimization.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("EgressMinReplica")]
                            [Validation(Required=false)]
                            public int? EgressMinReplica { get; set; }

                            /// <summary>
                            /// <para>The number of egress gateway replicas for adaptive configuration push optimization.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("EgressReplicaCount")]
                            [Validation(Required=false)]
                            public int? EgressReplicaCount { get; set; }

                            /// <summary>
                            /// <para>Adaptive configuration push optimizes the resource configuration of the egress gateway.</para>
                            /// </summary>
                            [NameInMap("EgressResources")]
                            [Validation(Required=false)]
                            public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressResources EgressResources { get; set; }
                            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAdaptiveXdsConfigurationEgressResources : TeaModel {
                                /// <summary>
                                /// <para>The resource limits for the egress gateway that are optimized by adaptive configuration push.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{&quot;cpu&quot;:&quot;200m&quot;, &quot;memory&quot;: &quot;512Mi&quot;}</para>
                                /// </summary>
                                [NameInMap("Limits")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> Limits { get; set; }

                                /// <summary>
                                /// <para>The resource requests for the egress gateway. The adaptive configuration push feature optimizes these requests.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{&quot;cpu&quot;:&quot;100m&quot;, &quot;memory&quot;: &quot;256Mi&quot;}</para>
                                /// </summary>
                                [NameInMap("Requests")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> Requests { get; set; }

                            }

                            /// <summary>
                            /// <para>Indicates whether the adaptive configuration push optimization feature is enabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                        }

                        /// <summary>
                        /// <para>The configuration of the automatic diagnosis feature for the mesh.</para>
                        /// </summary>
                        [NameInMap("AutoDiagnosis")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAutoDiagnosis AutoDiagnosis { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationAutoDiagnosis : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to automatically diagnose the service mesh after an Istio resource is modified. If enabled, modifying any Istio resource triggers an automatic diagnosis of the service mesh after five minutes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("AutoDiagnosisEnabled")]
                            [Validation(Required=false)]
                            public bool? AutoDiagnosisEnabled { get; set; }

                        }

                        /// <summary>
                        /// <para>The ability of the data plane to access the KubeAPI.</para>
                        /// </summary>
                        [NameInMap("CRAggregationConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationCRAggregationConfiguration CRAggregationConfiguration { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationCRAggregationConfiguration : TeaModel {
                            /// <summary>
                            /// <para>Whether KubeAPI access for the data plane is enabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                        }

                        /// <summary>
                        /// <para>Indicates whether to enable access to Istio resources from the Kubernetes API of a data plane cluster. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enables this access.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disables this access.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("CRAggregationEnabled")]
                        [Validation(Required=false)]
                        public bool? CRAggregationEnabled { get; set; }

                        /// <summary>
                        /// <para>A list of label selectors for data plane namespaces used for selective service discovery.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[{&quot;matchExpressions&quot;:[{&quot;key&quot;:&quot;asm-discovery&quot;,&quot;operator&quot;:&quot;Exists&quot;}]}]</para>
                        /// </summary>
                        [NameInMap("DiscoverySelectors")]
                        [Validation(Required=false)]
                        public List<Dictionary<string, object>> DiscoverySelectors { get; set; }

                        /// <summary>
                        /// <para>The settings for the Istio resource version history feature.</para>
                        /// </summary>
                        [NameInMap("IstioCRHistory")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationIstioCRHistory IstioCRHistory { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationIstioCRHistory : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to enable the version history feature for Istio resources in ASM. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: The feature is enabled.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: The feature is not enabled.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("EnableHistory")]
                            [Validation(Required=false)]
                            public bool? EnableHistory { get; set; }

                        }

                        /// <summary>
                        /// <para>Additional Istiod configuration.</para>
                        /// </summary>
                        [NameInMap("IstiodExtraConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationIstiodExtraConfiguration IstiodExtraConfiguration { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationIstiodExtraConfiguration : TeaModel {
                            /// <summary>
                            /// <para>The labels for isolated workloads.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>name=xx,region=xx</para>
                            /// </summary>
                            [NameInMap("LabelsForOffloadedWorkloads")]
                            [Validation(Required=false)]
                            public string LabelsForOffloadedWorkloads { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to enable QUIC protocol listeners.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("PilotEnableQuicListeners")]
                            [Validation(Required=false)]
                            public bool? PilotEnableQuicListeners { get; set; }

                        }

                        /// <summary>
                        /// <para>The lifecycle of the Istio proxy.</para>
                        /// </summary>
                        [NameInMap("Lifecycle")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecycle Lifecycle { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecycle : TeaModel {
                            /// <summary>
                            /// <para>The script to execute after the Istio Proxy starts.</para>
                            /// </summary>
                            [NameInMap("postStart")]
                            [Validation(Required=false)]
                            public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStart PostStart { get; set; }
                            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStart : TeaModel {
                                /// <summary>
                                /// <para>The command to execute.</para>
                                /// </summary>
                                [NameInMap("exec")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartExec Exec { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartExec : TeaModel {
                                    /// <summary>
                                    /// <para>An array of strings that specifies the command to execute.</para>
                                    /// </summary>
                                    [NameInMap("command")]
                                    [Validation(Required=false)]
                                    public List<string> Command { get; set; }

                                }

                                /// <summary>
                                /// <para>Executes an HTTP GET request.</para>
                                /// </summary>
                                [NameInMap("httpGet")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartHttpGet HttpGet { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartHttpGet : TeaModel {
                                    /// <summary>
                                    /// <para>The endpoint to call.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>127.xx.xx.1</para>
                                    /// </summary>
                                    [NameInMap("host")]
                                    [Validation(Required=false)]
                                    public string Host { get; set; }

                                    /// <summary>
                                    /// <para>The headers to send with the network request.</para>
                                    /// </summary>
                                    [NameInMap("httpHeaders")]
                                    [Validation(Required=false)]
                                    public List<DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartHttpGetHttpHeaders> HttpHeaders { get; set; }
                                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartHttpGetHttpHeaders : TeaModel {
                                        /// <summary>
                                        /// <para>The key in the header.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>key</para>
                                        /// </summary>
                                        [NameInMap("name")]
                                        [Validation(Required=false)]
                                        public string Name { get; set; }

                                        /// <summary>
                                        /// <para>The value of the header key.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>value</para>
                                        /// </summary>
                                        [NameInMap("value")]
                                        [Validation(Required=false)]
                                        public string Value { get; set; }

                                    }

                                    /// <summary>
                                    /// <para>The port.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>80</para>
                                    /// </summary>
                                    [NameInMap("port")]
                                    [Validation(Required=false)]
                                    public string Port { get; set; }

                                    /// <summary>
                                    /// <para>The request scheme. Valid values are <c>http</c> and <c>https</c>.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>http</para>
                                    /// </summary>
                                    [NameInMap("scheme")]
                                    [Validation(Required=false)]
                                    public string Scheme { get; set; }

                                }

                                /// <summary>
                                /// <para>Sends a request using a TCP socket.</para>
                                /// </summary>
                                [NameInMap("tcpSocket")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartTcpSocket TcpSocket { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePostStartTcpSocket : TeaModel {
                                    /// <summary>
                                    /// <para>The remote TCP socket address.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>127.xx.xx.1</para>
                                    /// </summary>
                                    [NameInMap("host")]
                                    [Validation(Required=false)]
                                    public string Host { get; set; }

                                    /// <summary>
                                    /// <para>The TCP socket port.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>888</para>
                                    /// </summary>
                                    [NameInMap("port")]
                                    [Validation(Required=false)]
                                    public string Port { get; set; }

                                }

                            }

                            /// <summary>
                            /// <para>The script to execute before the Istio Proxy stops.</para>
                            /// </summary>
                            [NameInMap("preStop")]
                            [Validation(Required=false)]
                            public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStop PreStop { get; set; }
                            public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStop : TeaModel {
                                /// <summary>
                                /// <para>The command to execute.</para>
                                /// </summary>
                                [NameInMap("exec")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopExec Exec { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopExec : TeaModel {
                                    /// <summary>
                                    /// <para>The command to execute. The command is an array of strings.</para>
                                    /// </summary>
                                    [NameInMap("command")]
                                    [Validation(Required=false)]
                                    public List<string> Command { get; set; }

                                }

                                /// <summary>
                                /// <para>Executes an HTTP GET request.</para>
                                /// </summary>
                                [NameInMap("httpGet")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopHttpGet HttpGet { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopHttpGet : TeaModel {
                                    /// <summary>
                                    /// <para>The endpoint to call.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>127.xx.xx.1</para>
                                    /// </summary>
                                    [NameInMap("host")]
                                    [Validation(Required=false)]
                                    public string Host { get; set; }

                                    /// <summary>
                                    /// <para>The headers to send with the network request.</para>
                                    /// </summary>
                                    [NameInMap("httpHeaders")]
                                    [Validation(Required=false)]
                                    public List<DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopHttpGetHttpHeaders> HttpHeaders { get; set; }
                                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopHttpGetHttpHeaders : TeaModel {
                                        /// <summary>
                                        /// <para>The key in the header.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>key</para>
                                        /// </summary>
                                        [NameInMap("name")]
                                        [Validation(Required=false)]
                                        public string Name { get; set; }

                                        /// <summary>
                                        /// <para>The value of the header.</para>
                                        /// 
                                        /// <b>Example:</b>
                                        /// <para>value</para>
                                        /// </summary>
                                        [NameInMap("value")]
                                        [Validation(Required=false)]
                                        public string Value { get; set; }

                                    }

                                    /// <summary>
                                    /// <para>The port.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>80</para>
                                    /// </summary>
                                    [NameInMap("port")]
                                    [Validation(Required=false)]
                                    public string Port { get; set; }

                                    /// <summary>
                                    /// <para>The scheme for the call. Valid values are <c>http</c> and <c>https</c>.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>http</para>
                                    /// </summary>
                                    [NameInMap("scheme")]
                                    [Validation(Required=false)]
                                    public string Scheme { get; set; }

                                }

                                /// <summary>
                                /// <para>Sends a request using a TCP socket.</para>
                                /// </summary>
                                [NameInMap("tcpSocket")]
                                [Validation(Required=false)]
                                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopTcpSocket TcpSocket { get; set; }
                                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationLifecyclePreStopTcpSocket : TeaModel {
                                    /// <summary>
                                    /// <para>The address.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>127.xx.xx.1</para>
                                    /// </summary>
                                    [NameInMap("host")]
                                    [Validation(Required=false)]
                                    public string Host { get; set; }

                                    /// <summary>
                                    /// <para>The port.</para>
                                    /// 
                                    /// <b>Example:</b>
                                    /// <para>888</para>
                                    /// </summary>
                                    [NameInMap("port")]
                                    [Validation(Required=false)]
                                    public string Port { get; set; }

                                }

                            }

                        }

                        /// <summary>
                        /// <para>MultiBuffer-based TLS performance optimization.</para>
                        /// </summary>
                        [NameInMap("MultiBuffer")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationMultiBuffer MultiBuffer { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationMultiBuffer : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to enable MultiBuffer-based TLS performance optimization. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Enables MultiBuffer-based TLS performance optimization.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Does not enable MultiBuffer-based TLS performance optimization.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                            /// <summary>
                            /// <para>The pull latency.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0.02s</para>
                            /// </summary>
                            [NameInMap("PollDelay")]
                            [Validation(Required=false)]
                            public string PollDelay { get; set; }

                        }

                        /// <summary>
                        /// <para>The configuration for automatic node feature discovery.</para>
                        /// </summary>
                        [NameInMap("NFDConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationNFDConfiguration NFDConfiguration { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationNFDConfiguration : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether the automatic discovery of node features is enabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the feature-related labels on the nodes are purged when automatic node feature discovery is disabled.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("NFDLabelPruned")]
                            [Validation(Required=false)]
                            public bool? NFDLabelPruned { get; set; }

                        }

                        /// <summary>
                        /// <para>Controls the scope of OPA injection.</para>
                        /// </summary>
                        [NameInMap("OPAScopeInjection")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationOPAScopeInjection OPAScopeInjection { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationOPAScopeInjection : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to enable scope control for OPA injection.</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Enables scope control for OPA injection.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Disables scope control for OPA injection.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("OPAScopeInjected")]
                            [Validation(Required=false)]
                            public bool? OPAScopeInjected { get; set; }

                        }

                        /// <summary>
                        /// <para>The ASM Lab configuration.</para>
                        /// </summary>
                        [NameInMap("Playground")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationPlayground Playground { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationPlayground : TeaModel {
                            /// <summary>
                            /// <para>The ASM Lab scenario.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ewmaLb</para>
                            /// </summary>
                            [NameInMap("Scene")]
                            [Validation(Required=false)]
                            public string Scene { get; set; }

                        }

                        /// <summary>
                        /// <para>The resource limit for the istio-init init container.</para>
                        /// </summary>
                        [NameInMap("SidecarProxyInitResourceLimit")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationSidecarProxyInitResourceLimit SidecarProxyInitResourceLimit { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationSidecarProxyInitResourceLimit : TeaModel {
                            /// <summary>
                            /// <para>The CPU resource limit for the istio-init container.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2000m</para>
                            /// </summary>
                            [NameInMap("ResourceCPULimit")]
                            [Validation(Required=false)]
                            public string ResourceCPULimit { get; set; }

                            /// <summary>
                            /// <para>The memory resource limit for the istio-init container.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1024Mi</para>
                            /// </summary>
                            [NameInMap("ResourceMemoryLimit")]
                            [Validation(Required=false)]
                            public string ResourceMemoryLimit { get; set; }

                        }

                        /// <summary>
                        /// <para>The resources required by the istio-init init container.</para>
                        /// </summary>
                        [NameInMap("SidecarProxyInitResourceRequest")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationSidecarProxyInitResourceRequest SidecarProxyInitResourceRequest { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigExtraConfigurationSidecarProxyInitResourceRequest : TeaModel {
                            /// <summary>
                            /// <para>The CPU resource request for the istio-init init container.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10m</para>
                            /// </summary>
                            [NameInMap("ResourceCPURequest")]
                            [Validation(Required=false)]
                            public string ResourceCPURequest { get; set; }

                            /// <summary>
                            /// <para>The memory resource required for the istio-init init container.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10Mi</para>
                            /// </summary>
                            [NameInMap("ResourceMemoryRequest")]
                            [Validation(Required=false)]
                            public string ResourceMemoryRequest { get; set; }

                        }

                        /// <summary>
                        /// <para>The wait time before the Istio proxy is terminated.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5s</para>
                        /// </summary>
                        [NameInMap("TerminationDrainDuration")]
                        [Validation(Required=false)]
                        public string TerminationDrainDuration { get; set; }

                    }

                    /// <summary>
                    /// <para>The IP address ranges that are included.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>192.168.0.0/16</para>
                    /// </summary>
                    [NameInMap("IncludeIPRanges")]
                    [Validation(Required=false)]
                    public string IncludeIPRanges { get; set; }

                    /// <summary>
                    /// <para>Kubernetes API support.</para>
                    /// </summary>
                    [NameInMap("K8sNewAPIsSupport")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigK8sNewAPIsSupport K8sNewAPIsSupport { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigK8sNewAPIsSupport : TeaModel {
                        /// <summary>
                        /// <para>Specifies whether to enable Gateway API. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Gateway API is enabled.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Gateway API is disabled.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("GatewayAPIEnabled")]
                        [Validation(Required=false)]
                        public bool? GatewayAPIEnabled { get; set; }

                    }

                    /// <summary>
                    /// <para>The mesh topology configurations.</para>
                    /// </summary>
                    [NameInMap("Kiali")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigKiali Kiali { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigKiali : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable the mesh topology. You must first enable the collection of Prometheus monitoring metrics. If this parameter is set to <c>false</c>, the value of this parameter is automatically set to <c>false</c>. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable the mesh topology.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable the mesh topology.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The endpoint of the mesh topology service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>http://<c>1.2.**.**</c>:20001</para>
                        /// </summary>
                        [NameInMap("Url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                    /// <summary>
                    /// <para>The configuration for cross-region load balancing.</para>
                    /// </summary>
                    [NameInMap("LocalityLB")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigLocalityLB LocalityLB { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigLocalityLB : TeaModel {
                        /// <summary>
                        /// <para>The configuration for distributing traffic across regions.</para>
                        /// <remarks>
                        /// <para>You can configure either <c>Distribute</c> or <c>Failover</c>, but not both.</para>
                        /// </remarks>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[{&quot;from&quot;:&quot;cn-shanghai&quot;,&quot;to&quot;:{&quot;cn-hangzhou/<em>&quot;:50,&quot;cn-shanghai/</em>&quot;:25,&quot;cn-zhangjiakou/<em>&quot;:25}},{&quot;from&quot;:&quot;cn-hangzhou&quot;,&quot;to&quot;:{&quot;cn-hangzhou/</em>&quot;:50,&quot;cn-shanghai/<em>&quot;:25,&quot;cn-zhangjiakou/</em>&quot;:25}}]</para>
                        /// </summary>
                        [NameInMap("Distribute")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Distribute { get; set; }

                        /// <summary>
                        /// <para>Specifies whether to enable cross-region load balancing.</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enables cross-region load balancing.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disables cross-region load balancing.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The cross-region failover configuration.</para>
                        /// <remarks>
                        /// <para>This parameter is mutually exclusive with <c>Distribute</c>. For example, if you configure <c>Failover</c>, you cannot configure <c>Distribute</c>.</para>
                        /// </remarks>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;failover&quot;:[{&quot;from&quot;:&quot;cn-hangzhou&quot;,&quot;to&quot;:&quot;cn-shanghai&quot;}]}</para>
                        /// </summary>
                        [NameInMap("Failover")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Failover { get; set; }

                        /// <summary>
                        /// <para>The list of failover priorities for locality load balancing.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[&quot;topology.istio.io/network&quot;,&quot;topology.kubernetes.io/region&quot;,&quot;topology.kubernetes.io/zone&quot;,&quot;topology.istio.io/subzone&quot;]</para>
                        /// </summary>
                        [NameInMap("FailoverPriority")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> FailoverPriority { get; set; }

                    }

                    /// <summary>
                    /// <para>The MSE configurations.</para>
                    /// </summary>
                    [NameInMap("MSE")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigMSE MSE { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigMSE : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable MSE. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable MSE.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable MSE.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                    }

                    /// <summary>
                    /// <para>The information about the Open Policy Agent (OPA) plug-in.</para>
                    /// </summary>
                    [NameInMap("OPA")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigOPA OPA { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigOPA : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether the OPA plug-in is integrated. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: The OPA plug-in is integrated.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: The OPA plug-in is not integrated.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The CPU resource limit for the OPA proxy container.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitCPU")]
                        [Validation(Required=false)]
                        public string LimitCPU { get; set; }

                        /// <summary>
                        /// <para>The memory resource limit for the OPA proxy container.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>512Mi</para>
                        /// </summary>
                        [NameInMap("LimitMemory")]
                        [Validation(Required=false)]
                        public string LimitMemory { get; set; }

                        /// <summary>
                        /// <para>The log level of the OPA proxy container.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>info</para>
                        /// </summary>
                        [NameInMap("LogLevel")]
                        [Validation(Required=false)]
                        public string LogLevel { get; set; }

                        /// <summary>
                        /// <para>The CPU resource requested by the OPA proxy container.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("RequestCPU")]
                        [Validation(Required=false)]
                        public string RequestCPU { get; set; }

                        /// <summary>
                        /// <para>The memory resource requested by the OPA proxy container.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1024Mi</para>
                        /// </summary>
                        [NameInMap("RequestMemory")]
                        [Validation(Required=false)]
                        public string RequestMemory { get; set; }

                    }

                    /// <summary>
                    /// <para>The outbound traffic policy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>ALLOW_ANY</c>: Allow access to all external services.</para>
                    /// </description></item>
                    /// <item><description><para><c>REGISTRY_ONLY</c>: Only allow access to services that are registered in the mesh.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALLOW_ANY</para>
                    /// </summary>
                    [NameInMap("OutboundTrafficPolicy")]
                    [Validation(Required=false)]
                    public string OutboundTrafficPolicy { get; set; }

                    /// <summary>
                    /// <para>The Pilot configurations.</para>
                    /// </summary>
                    [NameInMap("Pilot")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilot Pilot { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilot : TeaModel {
                        /// <summary>
                        /// <para>The configurations for accessing external services.</para>
                        /// </summary>
                        [NameInMap("ConfigSource")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilotConfigSource ConfigSource { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilotConfigSource : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether to access external services. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Access external services.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Do not access external services.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                            /// <summary>
                            /// <para>The ID of the Nacos instance that provides external service information.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>mse-cn-tl326******</para>
                            /// </summary>
                            [NameInMap("NacosID")]
                            [Validation(Required=false)]
                            public string NacosID { get; set; }

                        }

                        /// <summary>
                        /// <para>The Pilot feature configurations.</para>
                        /// </summary>
                        [NameInMap("Feature")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilotFeature Feature { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPilotFeature : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether to enable the Secret Discovery Service (SDS). Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Enable SDS.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Disable SDS.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("EnableSDSServer")]
                            [Validation(Required=false)]
                            public bool? EnableSDSServer { get; set; }

                            /// <summary>
                            /// <para>Indicates whether to filter gateway configurations. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Filter gateway configurations.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Do not filter gateway configurations.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("FilterGatewayClusterConfig")]
                            [Validation(Required=false)]
                            public bool? FilterGatewayClusterConfig { get; set; }

                        }

                        /// <summary>
                        /// <para>Indicates whether HTTP 1.0 is supported. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: HTTP 1.0 is supported.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: HTTP 1.0 is not supported.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Http10Enabled")]
                        [Validation(Required=false)]
                        public bool? Http10Enabled { get; set; }

                        /// <summary>
                        /// <para>The sampling percentage of Tracing Analysis.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100</para>
                        /// </summary>
                        [NameInMap("TraceSampling")]
                        [Validation(Required=false)]
                        public float? TraceSampling { get; set; }

                    }

                    /// <summary>
                    /// <para>The Prometheus configurations.</para>
                    /// </summary>
                    [NameInMap("Prometheus")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPrometheus Prometheus { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigPrometheus : TeaModel {
                        /// <summary>
                        /// <para>The endpoint of the Prometheus service. This parameter is automatically populated when you use an external Prometheus instance.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="http://prometheus:9090">http://prometheus:9090</a></para>
                        /// </summary>
                        [NameInMap("ExternalUrl")]
                        [Validation(Required=false)]
                        public string ExternalUrl { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to use an external Prometheus instance. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Use an external Prometheus instance.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Do not use an external Prometheus instance.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("UseExternal")]
                        [Validation(Required=false)]
                        public bool? UseExternal { get; set; }

                    }

                    /// <summary>
                    /// <para>The protocol support configurations.</para>
                    /// </summary>
                    [NameInMap("ProtocolSupport")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigProtocolSupport ProtocolSupport { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigProtocolSupport : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable DubboFilter. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable DubboFilter.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable DubboFilter.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("DubboFilterEnabled")]
                        [Validation(Required=false)]
                        public bool? DubboFilterEnabled { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to enable MysqlFilter. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable MysqlFilter.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable MysqlFilter.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("MysqlFilterEnabled")]
                        [Validation(Required=false)]
                        public bool? MysqlFilterEnabled { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to enable RedisFilter. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable RedisFilter.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable RedisFilter.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("RedisFilterEnabled")]
                        [Validation(Required=false)]
                        public bool? RedisFilterEnabled { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to enable ThriftFilter. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable ThriftFilter.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable ThriftFilter.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("ThriftFilterEnabled")]
                        [Validation(Required=false)]
                        public bool? ThriftFilterEnabled { get; set; }

                    }

                    /// <summary>
                    /// <para>The proxy configuration.</para>
                    /// </summary>
                    [NameInMap("Proxy")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigProxy Proxy { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigProxy : TeaModel {
                        /// <summary>
                        /// <para>The path to the sidecar access log file.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/dev/stdout</para>
                        /// </summary>
                        [NameInMap("AccessLogFile")]
                        [Validation(Required=false)]
                        public string AccessLogFile { get; set; }

                        /// <summary>
                        /// <para>The format of the sidecar access log.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;authority_for&quot;:&quot;%REQ(:AUTHORITY)%&quot;,&quot;bytes_received&quot;:&quot;%BYTES_RECEIVED%&quot;,&quot;bytes_sent&quot;:&quot;%BYTES_SENT%&quot;,&quot;downstream_local_address&quot;:&quot;%DOWNSTREAM_LOCAL_ADDRESS%&quot;,&quot;downstream_remote_address&quot;:&quot;%DOWNSTREAM_REMOTE_ADDRESS%&quot;,&quot;duration&quot;:&quot;%DURATION%&quot;,&quot;istio_policy_status&quot;:&quot;%DYNAMIC_METADATA(istio.mixer:status)%&quot;,&quot;method&quot;:&quot;%REQ(:METHOD)%&quot;,&quot;path&quot;:&quot;%REQ(X-ENVOY-ORIGINAL-PATH?:PATH)%&quot;,&quot;protocol&quot;:&quot;%PROTOCOL%&quot;,&quot;request_id&quot;:&quot;%REQ(X-REQUEST-ID)%&quot;,&quot;requested_server_name&quot;:&quot;%REQUESTED_SERVER_NAME%&quot;,&quot;response_code&quot;:&quot;%RESPONSE_CODE%&quot;,&quot;response_flags&quot;:&quot;%RESPONSE_FLAGS%&quot;,&quot;route_name&quot;:&quot;%ROUTE_NAME%&quot;,&quot;start_time&quot;:&quot;%START_TIME%&quot;,&quot;trace_id&quot;:&quot;%REQ(X-B3-TRACEID)%&quot;,&quot;upstream_cluster&quot;:&quot;%UPSTREAM_CLUSTER%&quot;,&quot;upstream_host&quot;:&quot;%UPSTREAM_HOST%&quot;,&quot;upstream_local_address&quot;:&quot;%UPSTREAM_LOCAL_ADDRESS%&quot;,&quot;upstream_service_time&quot;:&quot;%RESP(X-ENVOY-UPSTREAM-SERVICE-TIME)%&quot;,&quot;upstream_transport_failure_reason&quot;:&quot;%UPSTREAM_TRANSPORT_FAILURE_REASON%&quot;,&quot;user_agent&quot;:&quot;%REQ(USER-AGENT)%&quot;,&quot;x_forwarded_for&quot;:&quot;%REQ(X-FORWARDED-FOR)%&quot;}</para>
                        /// </summary>
                        [NameInMap("AccessLogFormat")]
                        [Validation(Required=false)]
                        public string AccessLogFormat { get; set; }

                        /// <summary>
                        /// <para>Specifies whether to enable the gRPC Access Log Service (ALS) for Envoy. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enables the service.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disables the service.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("AccessLogServiceEnabled")]
                        [Validation(Required=false)]
                        public bool? AccessLogServiceEnabled { get; set; }

                        /// <summary>
                        /// <para>The address of the gRPC Access Log Service (ALS) for Envoy.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.0.0.0</para>
                        /// </summary>
                        [NameInMap("AccessLogServiceHost")]
                        [Validation(Required=false)]
                        public string AccessLogServiceHost { get; set; }

                        /// <summary>
                        /// <para>The port for the Envoy gRPC Access Log Service (ALS).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>9999</para>
                        /// </summary>
                        [NameInMap("AccessLogServicePort")]
                        [Validation(Required=false)]
                        public int? AccessLogServicePort { get; set; }

                        /// <summary>
                        /// <para>The trust domain.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>cluster.domain</para>
                        /// </summary>
                        [NameInMap("ClusterDomain")]
                        [Validation(Required=false)]
                        public string ClusterDomain { get; set; }

                        /// <summary>
                        /// <para>Specifies whether DNS Proxying is enabled. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: DNS Proxying is enabled.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: DNS Proxying is disabled.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EnableDNSProxying")]
                        [Validation(Required=false)]
                        public bool? EnableDNSProxying { get; set; }

                        /// <summary>
                        /// <para>The CPU resource limit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2000m</para>
                        /// </summary>
                        [NameInMap("LimitCPU")]
                        [Validation(Required=false)]
                        public string LimitCPU { get; set; }

                        /// <summary>
                        /// <para>The memory limit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1024Mi</para>
                        /// </summary>
                        [NameInMap("LimitMemory")]
                        [Validation(Required=false)]
                        public string LimitMemory { get; set; }

                        /// <summary>
                        /// <para>The requested CPU resource.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>100m</para>
                        /// </summary>
                        [NameInMap("RequestCPU")]
                        [Validation(Required=false)]
                        public string RequestCPU { get; set; }

                        /// <summary>
                        /// <para>The requested memory resource.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>128Mi</para>
                        /// </summary>
                        [NameInMap("RequestMemory")]
                        [Validation(Required=false)]
                        public string RequestMemory { get; set; }

                    }

                    /// <summary>
                    /// <para>The configurations of the sidecar injector.</para>
                    /// </summary>
                    [NameInMap("SidecarInjector")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigSidecarInjector SidecarInjector { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigSidecarInjector : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable automatic sidecar injection using pod annotations. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable automatic sidecar injection using pod annotations.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable automatic sidecar injection using pod annotations.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("AutoInjectionPolicyEnabled")]
                        [Validation(Required=false)]
                        public bool? AutoInjectionPolicyEnabled { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to enable automatic sidecar injection for all namespaces. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Enable automatic sidecar injection for all namespaces.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Disable automatic sidecar injection for all namespaces.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EnableNamespacesByDefault")]
                        [Validation(Required=false)]
                        public bool? EnableNamespacesByDefault { get; set; }

                        /// <summary>
                        /// <para>The CNI configurations.</para>
                        /// </summary>
                        [NameInMap("InitCNIConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigSidecarInjectorInitCNIConfiguration InitCNIConfiguration { get; set; }
                        public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigSidecarInjectorInitCNIConfiguration : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether to enable CNI. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: Enable CNI.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: Disable CNI.</para>
                            /// </description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Enabled")]
                            [Validation(Required=false)]
                            public bool? Enabled { get; set; }

                            /// <summary>
                            /// <para>The excluded namespaces.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>kube-system,istio-system</para>
                            /// </summary>
                            [NameInMap("ExcludeNamespaces")]
                            [Validation(Required=false)]
                            public string ExcludeNamespaces { get; set; }

                        }

                        /// <summary>
                        /// <para>The CPU resource limit for the sidecar injector pod.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>4000m</para>
                        /// </summary>
                        [NameInMap("LimitCPU")]
                        [Validation(Required=false)]
                        public string LimitCPU { get; set; }

                        /// <summary>
                        /// <para>The memory resource limit for the sidecar injector pod.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2048Mi</para>
                        /// </summary>
                        [NameInMap("LimitMemory")]
                        [Validation(Required=false)]
                        public string LimitMemory { get; set; }

                        /// <summary>
                        /// <para>The CPU resource requested by the sidecar injector pod.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1000m</para>
                        /// </summary>
                        [NameInMap("RequestCPU")]
                        [Validation(Required=false)]
                        public string RequestCPU { get; set; }

                        /// <summary>
                        /// <para>The memory resource requested by the sidecar injector pod.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>512Mi</para>
                        /// </summary>
                        [NameInMap("RequestMemory")]
                        [Validation(Required=false)]
                        public string RequestMemory { get; set; }

                        /// <summary>
                        /// <para>The number of replicas of the component that is responsible for sidecar injection. Default value: <c>1</c>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("SidecarInjectorNum")]
                        [Validation(Required=false)]
                        public int? SidecarInjectorNum { get; set; }

                        /// <summary>
                        /// <para>Other configurations for automatic sidecar injection, in YAML format. For more information, see <a href="https://help.aliyun.com/document_detail/186136.html">Enable automatic sidecar injection using flexible methods</a>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;injectedAnnotations&quot;:{&quot;test/istio-init&quot;:&quot;runtime/default2&quot;,&quot;test/istio-proxy&quot;:&quot;runtime/default&quot;},&quot;replicaCount&quot;:2,&quot;nodeSelector&quot;:{&quot;beta.kubernetes.io/os&quot;:&quot;linux&quot;}}</para>
                        /// </summary>
                        [NameInMap("SidecarInjectorWebhookAsYaml")]
                        [Validation(Required=false)]
                        public string SidecarInjectorWebhookAsYaml { get; set; }

                    }

                    /// <summary>
                    /// <para>Indicates whether to collect Prometheus monitoring metrics. We recommend that you use <a href="https://arms.console.aliyun.com/">Managed Service for Prometheus</a>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Collect Prometheus monitoring metrics.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Do not collect Prometheus monitoring metrics.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Telemetry")]
                    [Validation(Required=false)]
                    public bool? Telemetry { get; set; }

                    /// <summary>
                    /// <para>Indicates whether to enable Tracing Analysis. You must activate <a href="https://tracing-analysis.console.aliyun.com/">Managed Service for OpenTelemetry</a>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Enable Tracing Analysis.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Disable Tracing Analysis.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Tracing")]
                    [Validation(Required=false)]
                    public bool? Tracing { get; set; }

                    /// <summary>
                    /// <para>The WebAssemblyFilter configuration.</para>
                    /// </summary>
                    [NameInMap("WebAssemblyFilterDeployment")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigWebAssemblyFilterDeployment WebAssemblyFilterDeployment { get; set; }
                    public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecMeshConfigWebAssemblyFilterDeployment : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether WebAssemblyFilter is enabled. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: WebAssemblyFilter is enabled.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: WebAssemblyFilter is not enabled.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                    }

                }

                /// <summary>
                /// <para>The network configurations of the service mesh.</para>
                /// </summary>
                [NameInMap("Network")]
                [Validation(Required=false)]
                public DescribeServiceMeshDetailResponseBodyServiceMeshSpecNetwork Network { get; set; }
                public class DescribeServiceMeshDetailResponseBodyServiceMeshSpecNetwork : TeaModel {
                    /// <summary>
                    /// <para>The security group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-2ze384sxttxbctnj****</para>
                    /// </summary>
                    [NameInMap("SecurityGroupId")]
                    [Validation(Required=false)]
                    public string SecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The virtual switches.</para>
                    /// </summary>
                    [NameInMap("VSwitches")]
                    [Validation(Required=false)]
                    public List<string> VSwitches { get; set; }

                    /// <summary>
                    /// <para>The virtual private cloud (VPC) ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vpc-2zew0rajjkmxy2369****</para>
                    /// </summary>
                    [NameInMap("VpcId")]
                    [Validation(Required=false)]
                    public string VpcId { get; set; }

                }

            }

        }

    }

}
