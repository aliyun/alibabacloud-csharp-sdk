// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshesResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the service meshes.</para>
        /// </summary>
        [NameInMap("ServiceMeshes")]
        [Validation(Required=false)]
        public List<DescribeServiceMeshesResponseBodyServiceMeshes> ServiceMeshes { get; set; }
        public class DescribeServiceMeshesResponseBodyServiceMeshes : TeaModel {
            /// <summary>
            /// <para>The instance type of the Service Mesh instance. Valid values:</para>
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
            public DescribeServiceMeshesResponseBodyServiceMeshesEndpoints Endpoints { get; set; }
            public class DescribeServiceMeshesResponseBodyServiceMeshesEndpoints : TeaModel {
                /// <summary>
                /// <para>The internal endpoint of the API server.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://192.168.xx.xx:6443">https://192.168.xx.xx:6443</a></para>
                /// </summary>
                [NameInMap("IntranetApiServerEndpoint")]
                [Validation(Required=false)]
                public string IntranetApiServerEndpoint { get; set; }

                /// <summary>
                /// <para>The internal endpoint of Istio Pilot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.xx.xx:15011</para>
                /// </summary>
                [NameInMap("IntranetPilotEndpoint")]
                [Validation(Required=false)]
                public string IntranetPilotEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint of the API server.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://123.56.xx.xx:6443">https://123.56.xx.xx:6443</a></para>
                /// </summary>
                [NameInMap("PublicApiServerEndpoint")]
                [Validation(Required=false)]
                public string PublicApiServerEndpoint { get; set; }

                /// <summary>
                /// <para>The public endpoint of the Istio Pilot for the mesh instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xx.xx.xx.xx</para>
                /// </summary>
                [NameInMap("PublicPilotEndpoint")]
                [Validation(Required=false)]
                public string PublicPilotEndpoint { get; set; }

                /// <summary>
                /// <para>The endpoint of the reverse tunnel. This parameter is deprecated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>none</para>
                /// </summary>
                [NameInMap("ReverseTunnelEndpoint")]
                [Validation(Required=false)]
                public string ReverseTunnelEndpoint { get; set; }

            }

            /// <summary>
            /// <para>The ID of the cloud service instance that created the mesh.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cc3e96f249d124eb38b72718ec5*****</para>
            /// </summary>
            [NameInMap("OwnerId")]
            [Validation(Required=false)]
            public string OwnerId { get; set; }

            /// <summary>
            /// <para>The type of the cloud service that created the mesh. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>ackone</c>: The mesh is created by ACK One.</para>
            /// </description></item>
            /// <item><description><para>If this parameter is empty, the mesh is created by a user.</para>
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
            public DescribeServiceMeshesResponseBodyServiceMeshesServiceMeshInfo ServiceMeshInfo { get; set; }
            public class DescribeServiceMeshesResponseBodyServiceMeshesServiceMeshInfo : TeaModel {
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
                /// <para>test</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The edition of the service mesh instance before commercialization. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>Pro</c>: Professional Edition.</para>
                /// </description></item>
                /// <item><description><para><c>Default</c>: Standard Edition.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Pro</para>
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
                /// <para>The service mesh ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cb8963379255149cb98c8686f274x****</para>
                /// </summary>
                [NameInMap("ServiceMeshId")]
                [Validation(Required=false)]
                public string ServiceMeshId { get; set; }

                /// <summary>
                /// <para>The status of the service mesh.</para>
                /// 
                /// <b>Example:</b>
                /// <para>success</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

                /// <summary>
                /// <para>The time when the service mesh was last modified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2020-04-21T09:42:20+08:00</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

                /// <summary>
                /// <para>The version of the service mesh.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The specifications.</para>
            /// </summary>
            [NameInMap("Spec")]
            [Validation(Required=false)]
            public DescribeServiceMeshesResponseBodyServiceMeshesSpec Spec { get; set; }
            public class DescribeServiceMeshesResponseBodyServiceMeshesSpec : TeaModel {
                /// <summary>
                /// <para>The Server Load Balancer information.</para>
                /// </summary>
                [NameInMap("LoadBalancer")]
                [Validation(Required=false)]
                public DescribeServiceMeshesResponseBodyServiceMeshesSpecLoadBalancer LoadBalancer { get; set; }
                public class DescribeServiceMeshesResponseBodyServiceMeshesSpecLoadBalancer : TeaModel {
                    /// <summary>
                    /// <para>The ID of the Server Load Balancer instance that is used to expose the API server.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>lb-2zekaak10uxds44vx****</para>
                    /// </summary>
                    [NameInMap("ApiServerLoadbalancerId")]
                    [Validation(Required=false)]
                    public string ApiServerLoadbalancerId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether to expose the API server to the internet. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: The API server is exposed to the internet.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: The API server is not exposed to the internet.</para>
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
                    /// <para>Indicates whether to expose Istio Pilot to the internet. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Istio Pilot is exposed to the internet.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Istio Pilot is not exposed to the internet.</para>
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
                    /// <para>The ID of the Server Load Balancer instance that is used to expose Istio Pilot.</para>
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
                public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfig MeshConfig { get; set; }
                public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfig : TeaModel {
                    /// <summary>
                    /// <para>The extended configurations of the Service Mesh instance.</para>
                    /// </summary>
                    [NameInMap("ExtraConfiguration")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigExtraConfiguration ExtraConfiguration { get; set; }
                    public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigExtraConfiguration : TeaModel {
                        /// <summary>
                        /// <para>The configurations of the ASM lab. This parameter is valid only for ASM lab instances.</para>
                        /// </summary>
                        [NameInMap("Playground")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigExtraConfigurationPlayground Playground { get; set; }
                        public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigExtraConfigurationPlayground : TeaModel {
                            /// <summary>
                            /// <para>The ID of the ASM lab scenario.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ewmaLb</para>
                            /// </summary>
                            [NameInMap("Scene")]
                            [Validation(Required=false)]
                            public string Scene { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>Indicates whether to enable locality load balancing. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Locality load balancing is enabled.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Locality load balancing is not enabled.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Mtls")]
                    [Validation(Required=false)]
                    public bool? Mtls { get; set; }

                    /// <summary>
                    /// <para>The outbound traffic policy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>ALLOW_ANY</c>: allows access to services outside the mesh.</para>
                    /// </description></item>
                    /// <item><description><para><c>REGISTRY_ONLY</c>: allows access to only services that are registered in the mesh.</para>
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
                    /// <para>The control plane configurations.</para>
                    /// </summary>
                    [NameInMap("Pilot")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigPilot Pilot { get; set; }
                    public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigPilot : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable HTTP 1.0. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: HTTP 1.0 is supported.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: HTTP 1.0 is not supported.</para>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("Http10Enabled")]
                        [Validation(Required=false)]
                        public bool? Http10Enabled { get; set; }

                        /// <summary>
                        /// <para>The sample rate for Tracing Analysis.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.2</para>
                        /// </summary>
                        [NameInMap("TraceSampling")]
                        [Validation(Required=false)]
                        public float? TraceSampling { get; set; }

                    }

                    /// <summary>
                    /// <para>The configurations of the sidecar injector.</para>
                    /// </summary>
                    [NameInMap("SidecarInjector")]
                    [Validation(Required=false)]
                    public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigSidecarInjector SidecarInjector { get; set; }
                    public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigSidecarInjector : TeaModel {
                        /// <summary>
                        /// <para>Indicates whether to enable automatic sidecar injection using pod annotations.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("AutoInjectionPolicyEnabled")]
                        [Validation(Required=false)]
                        public bool? AutoInjectionPolicyEnabled { get; set; }

                        /// <summary>
                        /// <para>Indicates whether to enable automatic sidecar injection for all namespaces.</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Automatic sidecar injection is enabled for all namespaces.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Automatic sidecar injection is not enabled for all namespaces.</para>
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
                        /// <para>The configurations of Container Network Interface (CNI) initialization.</para>
                        /// </summary>
                        [NameInMap("InitCNIConfiguration")]
                        [Validation(Required=false)]
                        public DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigSidecarInjectorInitCNIConfiguration InitCNIConfiguration { get; set; }
                        public class DescribeServiceMeshesResponseBodyServiceMeshesSpecMeshConfigSidecarInjectorInitCNIConfiguration : TeaModel {
                            /// <summary>
                            /// <para>Indicates whether the istio-init container has privileged permissions for traffic redirection to istio-proxy. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><para><c>true</c>: The istio-init container does not have privileged permissions.</para>
                            /// </description></item>
                            /// <item><description><para><c>false</c>: The istio-init container has privileged permissions.</para>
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
                            /// <para>The namespaces that are excluded from the Istio pod check.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>default,foo</para>
                            /// </summary>
                            [NameInMap("ExcludeNamespaces")]
                            [Validation(Required=false)]
                            public string ExcludeNamespaces { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The mode.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("StrictMtls")]
                    [Validation(Required=false)]
                    public bool? StrictMtls { get; set; }

                    /// <summary>
                    /// <para>Indicates whether to enable Prometheus to collect metrics. (Managed Service for Prometheus is recommended.) Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Prometheus is enabled to collect metrics.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Prometheus is not enabled to collect metrics.</para>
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
                    /// <para>Indicates whether to enable Tracing Analysis. To enable this feature, activate Managed Service for OpenTelemetry. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>true</c>: Tracing Analysis is enabled.</para>
                    /// </description></item>
                    /// <item><description><para><c>false</c>: Tracing Analysis is not enabled.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Tracing")]
                    [Validation(Required=false)]
                    public bool? Tracing { get; set; }

                }

                /// <summary>
                /// <para>The network configurations of the service mesh.</para>
                /// </summary>
                [NameInMap("Network")]
                [Validation(Required=false)]
                public DescribeServiceMeshesResponseBodyServiceMeshesSpecNetwork Network { get; set; }
                public class DescribeServiceMeshesResponseBodyServiceMeshesSpecNetwork : TeaModel {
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
                    /// <para>The list of virtual switch IDs.</para>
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

            /// <summary>
            /// <para>The collection of tags.</para>
            /// </summary>
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public List<DescribeServiceMeshesResponseBodyServiceMeshesTag> Tag { get; set; }
            public class DescribeServiceMeshesResponseBodyServiceMeshesTag : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yahaha</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the mesh can be upgraded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Upgradable")]
            [Validation(Required=false)]
            public bool? Upgradable { get; set; }

        }

    }

}
