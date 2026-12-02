// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeNamespaceScopeSidecarConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The Sidecar Proxy configurations for the namespace.</para>
        /// </summary>
        [NameInMap("ConfigPatches")]
        [Validation(Required=false)]
        public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatches ConfigPatches { get; set; }
        public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatches : TeaModel {
            /// <summary>
            /// <para>The number of worker threads for the istio-proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Concurrency")]
            [Validation(Required=false)]
            public int? Concurrency { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable core dump for the sidecar proxy container. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: Enables core dump.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: Disables core dump.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableCoreDump")]
            [Validation(Required=false)]
            public bool? EnableCoreDump { get; set; }

            /// <summary>
            /// <para>The inbound traffic ports to exclude from sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>82</para>
            /// </summary>
            [NameInMap("ExcludeInboundPorts")]
            [Validation(Required=false)]
            public string ExcludeInboundPorts { get; set; }

            /// <summary>
            /// <para>The outbound traffic IP ranges to exclude from sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.3/31</para>
            /// </summary>
            [NameInMap("ExcludeOutboundIPRanges")]
            [Validation(Required=false)]
            public string ExcludeOutboundIPRanges { get; set; }

            /// <summary>
            /// <para>The outbound traffic ports to exclude from sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>81</para>
            /// </summary>
            [NameInMap("ExcludeOutboundPorts")]
            [Validation(Required=false)]
            public string ExcludeOutboundPorts { get; set; }

            /// <summary>
            /// <para>Specifies whether the application container should wait for the istio-proxy container to be ready before starting. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: Wait for the istio-proxy container to be ready.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: Do not wait for the istio-proxy container to be ready.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HoldApplicationUntilProxyStarts")]
            [Validation(Required=false)]
            public bool? HoldApplicationUntilProxyStarts { get; set; }

            /// <summary>
            /// <para>The inbound traffic ports to include in sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>83</para>
            /// </summary>
            [NameInMap("IncludeInboundPorts")]
            [Validation(Required=false)]
            public string IncludeInboundPorts { get; set; }

            /// <summary>
            /// <para>The outbound traffic IP ranges to include in sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.4/31</para>
            /// </summary>
            [NameInMap("IncludeOutboundIPRanges")]
            [Validation(Required=false)]
            public string IncludeOutboundIPRanges { get; set; }

            /// <summary>
            /// <para>The outbound traffic ports to include in sidecar proxy interception.</para>
            /// 
            /// <b>Example:</b>
            /// <para>84</para>
            /// </summary>
            [NameInMap("IncludeOutboundPorts")]
            [Validation(Required=false)]
            public string IncludeOutboundPorts { get; set; }

            /// <summary>
            /// <para>The traffic interception mode for the sidecar. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>REDIRECT</c>: The default mode. The sidecar proxy uses iptables redirection to intercept traffic.</para>
            /// </description></item>
            /// <item><description><para><c>TPROXY</c>: The transparent proxy mode. The sidecar proxy uses TPROXY to intercept traffic.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TPROXY</para>
            /// </summary>
            [NameInMap("InterceptionMode")]
            [Validation(Required=false)]
            public string InterceptionMode { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the DNS proxy feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: Enables the DNS proxy feature.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: Disables the DNS proxy feature.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IstioDNSProxyEnabled")]
            [Validation(Required=false)]
            public bool? IstioDNSProxyEnabled { get; set; }

            /// <summary>
            /// <para>The lifecycle of the sidecar proxy, defined as a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;postStart&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;pilot-agent&quot;,&quot;wait&quot;]}},&quot;preStop&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;/bin/sh&quot;,&quot;-c&quot;,&quot;sleep 15&quot;]}}}</para>
            /// </summary>
            [NameInMap("LifecycleStr")]
            [Validation(Required=false)]
            public string LifecycleStr { get; set; }

            /// <summary>
            /// <para>The log level. Valid values: <c>info</c>, <c>debug</c>, <c>trace</c>, and <c>error</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>info</para>
            /// </summary>
            [NameInMap("LogLevel")]
            [Validation(Required=false)]
            public string LogLevel { get; set; }

            /// <summary>
            /// <para>Specifies whether to run the sidecar proxy container in privileged mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: The sidecar proxy container runs in privileged mode.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: The sidecar proxy container does not run in privileged mode.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Privileged")]
            [Validation(Required=false)]
            public bool? Privileged { get; set; }

            /// <summary>
            /// <para>Additional environment variables for the sidecar proxy. The keys are the variable names and the values are their corresponding values.</para>
            /// </summary>
            [NameInMap("ProxyMetadata")]
            [Validation(Required=false)]
            public Dictionary<string, string> ProxyMetadata { get; set; }

            /// <summary>
            /// <para>The metrics for Envoy monitoring.</para>
            /// </summary>
            [NameInMap("ProxyStatsMatcher")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesProxyStatsMatcher ProxyStatsMatcher { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesProxyStatsMatcher : TeaModel {
                /// <summary>
                /// <para>The prefixes for the metrics to be included in Envoy monitoring.</para>
                /// </summary>
                [NameInMap("InclusionPrefixes")]
                [Validation(Required=false)]
                public List<string> InclusionPrefixes { get; set; }

                /// <summary>
                /// <para>The regular expressions for including metrics in Envoy monitoring.</para>
                /// </summary>
                [NameInMap("InclusionRegexps")]
                [Validation(Required=false)]
                public List<string> InclusionRegexps { get; set; }

                /// <summary>
                /// <para>The suffixes for the metrics to be included in Envoy monitoring.</para>
                /// </summary>
                [NameInMap("InclusionSuffixes")]
                [Validation(Required=false)]
                public List<string> InclusionSuffixes { get; set; }

            }

            /// <summary>
            /// <para>The number of consecutive failed readiness probes before the sidecar proxy container is marked as not ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ReadinessFailureThreshold")]
            [Validation(Required=false)]
            public int? ReadinessFailureThreshold { get; set; }

            /// <summary>
            /// <para>The delay in seconds before the first readiness probe is run on the sidecar proxy container.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ReadinessInitialDelaySeconds")]
            [Validation(Required=false)]
            public int? ReadinessInitialDelaySeconds { get; set; }

            /// <summary>
            /// <para>The interval in seconds between readiness probes for the sidecar proxy container.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ReadinessPeriodSeconds")]
            [Validation(Required=false)]
            public int? ReadinessPeriodSeconds { get; set; }

            /// <summary>
            /// <para>The runtime parameters for the Envoy proxy.</para>
            /// </summary>
            [NameInMap("RuntimeValues")]
            [Validation(Required=false)]
            public Dictionary<string, string> RuntimeValues { get; set; }

            /// <summary>
            /// <para>The configurations for SMC-R optimization.</para>
            /// </summary>
            [NameInMap("SMCConfiguration")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSMCConfiguration SMCConfiguration { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSMCConfiguration : TeaModel {
                /// <summary>
                /// <para>Enables or disables SMC-R optimization. SMC-R improves cross-node communication performance and requires Alibaba Cloud Linux 3 and an elastic Remote Direct Memory Access (eRDMA) network device on the node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The settings for dynamically scaling sidecar resources based on a specified percentage.</para>
            /// </summary>
            [NameInMap("ScaledSidecarResource")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesScaledSidecarResource ScaledSidecarResource { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesScaledSidecarResource : TeaModel {
                /// <summary>
                /// <para>The baseline container for calculating sidecar resources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>app</para>
                /// </summary>
                [NameInMap("ContainerRef")]
                [Validation(Required=false)]
                public string ContainerRef { get; set; }

                /// <summary>
                /// <para>The calculation strategy for sidecar resources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PercentageRef</para>
                /// </summary>
                [NameInMap("ResourceCalculationStrategy")]
                [Validation(Required=false)]
                public string ResourceCalculationStrategy { get; set; }

                /// <summary>
                /// <para>The resource percentage for the sidecar.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("ResourcePercentage")]
                [Validation(Required=false)]
                public int? ResourcePercentage { get; set; }

            }

            /// <summary>
            /// <para>The resource settings for the sidecar proxy container, specified as ACK dynamic overcommitment resources. These settings are used when the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>.</para>
            /// </summary>
            [NameInMap("SidecarProxyAckSloResource")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyAckSloResource SidecarProxyAckSloResource { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyAckSloResource : TeaModel {
                /// <summary>
                /// <para>The resource limits for the sidecar proxy container, specified as ACK dynamic overcommitment resources. These settings apply when the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>. The object can contain keys for the following resource types:</para>
                /// <list type="bullet">
                /// <item><description><para><c>kubernetes.io/batch-cpu</c>: The CPU resources of the ACK overcommitment type. Unit: millicores.</para>
                /// </description></item>
                /// <item><description><para><c>kubernetes.io/batch-memory</c>: The memory resources of the ACK overcommitment type.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("Limits")]
                [Validation(Required=false)]
                public Dictionary<string, string> Limits { get; set; }

                /// <summary>
                /// <para>The resource requests for the sidecar proxy container, specified as ACK dynamic overcommitment resources. These settings apply when the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>. The object can contain keys for the following resource types:</para>
                /// <list type="bullet">
                /// <item><description><para><c>kubernetes.io/batch-cpu</c>: The CPU resources of the ACK overcommitment type. Unit: millicores.</para>
                /// </description></item>
                /// <item><description><para><c>kubernetes.io/batch-memory</c>: The memory resources of the ACK overcommitment type.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("Requests")]
                [Validation(Required=false)]
                public Dictionary<string, string> Requests { get; set; }

            }

            /// <summary>
            /// <para>The resource limit and resource request for the sidecar proxy init container, specified as ACK (Alibaba Cloud Container Service for Kubernetes) dynamic overcommitment resources. These settings apply if the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>.</para>
            /// </summary>
            [NameInMap("SidecarProxyInitAckSloResource")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitAckSloResource SidecarProxyInitAckSloResource { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitAckSloResource : TeaModel {
                /// <summary>
                /// <para>The resource limits for the sidecar proxy init container, specified as ACK dynamic overcommitment resources. These settings apply when the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>. The object can contain keys for the following resource types:</para>
                /// <list type="bullet">
                /// <item><description><para><c>kubernetes.io/batch-cpu</c>: The CPU resources of the ACK overcommitment type. Unit: millicores.</para>
                /// </description></item>
                /// <item><description><para><c>kubernetes.io/batch-memory</c>: The memory resources of the ACK overcommitment type.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("Limits")]
                [Validation(Required=false)]
                public Dictionary<string, string> Limits { get; set; }

                /// <summary>
                /// <para>The resource requests for the sidecar proxy init container, specified as ACK dynamic overcommitment resources. These settings apply when the pod has the ACK dynamic overcommitment label <c>labelkoordinator.sh/qosClass</c>. The object can contain keys for the following resource types:</para>
                /// <list type="bullet">
                /// <item><description><para><c>kubernetes.io/batch-cpu</c>: The CPU resources of the ACK overcommitment type. Unit: millicores.</para>
                /// </description></item>
                /// <item><description><para><c>kubernetes.io/batch-memory</c>: The memory resources of the ACK overcommitment type.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("Requests")]
                [Validation(Required=false)]
                public Dictionary<string, string> Requests { get; set; }

            }

            /// <summary>
            /// <para>The resource limits for the sidecar proxy init container.</para>
            /// </summary>
            [NameInMap("SidecarProxyInitResourceLimit")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitResourceLimit SidecarProxyInitResourceLimit { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitResourceLimit : TeaModel {
                /// <summary>
                /// <para>The CPU resource limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2000 m</para>
                /// </summary>
                [NameInMap("ResourceCPULimit")]
                [Validation(Required=false)]
                public string ResourceCPULimit { get; set; }

                /// <summary>
                /// <para>The memory resource limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50 Mi</para>
                /// </summary>
                [NameInMap("ResourceMemoryLimit")]
                [Validation(Required=false)]
                public string ResourceMemoryLimit { get; set; }

            }

            /// <summary>
            /// <para>The resource requests for the sidecar proxy init container.</para>
            /// </summary>
            [NameInMap("SidecarProxyInitResourceRequest")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitResourceRequest SidecarProxyInitResourceRequest { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyInitResourceRequest : TeaModel {
                /// <summary>
                /// <para>The CPU resource request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60 m</para>
                /// </summary>
                [NameInMap("ResourceCPURequest")]
                [Validation(Required=false)]
                public string ResourceCPURequest { get; set; }

                /// <summary>
                /// <para>The memory resource request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30 Mi</para>
                /// </summary>
                [NameInMap("ResourceMemoryRequest")]
                [Validation(Required=false)]
                public string ResourceMemoryRequest { get; set; }

            }

            /// <summary>
            /// <para>The resource limits for the sidecar proxy container.</para>
            /// </summary>
            [NameInMap("SidecarProxyResourceLimit")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyResourceLimit SidecarProxyResourceLimit { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyResourceLimit : TeaModel {
                /// <summary>
                /// <para>The CPU resource limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2000 m</para>
                /// </summary>
                [NameInMap("ResourceCPULimit")]
                [Validation(Required=false)]
                public string ResourceCPULimit { get; set; }

                /// <summary>
                /// <para>The memory resource limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50 Mi</para>
                /// </summary>
                [NameInMap("ResourceMemoryLimit")]
                [Validation(Required=false)]
                public string ResourceMemoryLimit { get; set; }

            }

            /// <summary>
            /// <para>The resource requests for the sidecar proxy container.</para>
            /// </summary>
            [NameInMap("SidecarProxyResourceRequest")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyResourceRequest SidecarProxyResourceRequest { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesSidecarProxyResourceRequest : TeaModel {
                /// <summary>
                /// <para>The CPU resource request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60 m</para>
                /// </summary>
                [NameInMap("ResourceCPURequest")]
                [Validation(Required=false)]
                public string ResourceCPURequest { get; set; }

                /// <summary>
                /// <para>The Memory Resource Request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30 Mi</para>
                /// </summary>
                [NameInMap("ResourceMemoryRequest")]
                [Validation(Required=false)]
                public string ResourceMemoryRequest { get; set; }

            }

            /// <summary>
            /// <para>The termination drain duration for the sidecar proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6s</para>
            /// </summary>
            [NameInMap("TerminationDrainDuration")]
            [Validation(Required=false)]
            public string TerminationDrainDuration { get; set; }

            /// <summary>
            /// <para>The custom tracing configurations.</para>
            /// </summary>
            [NameInMap("Tracing")]
            [Validation(Required=false)]
            public DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesTracing Tracing { get; set; }
            public class DescribeNamespaceScopeSidecarConfigResponseBodyConfigPatchesTracing : TeaModel {
                /// <summary>
                /// <para>The custom tags to add to reported traces. The key is the custom tag name. The value is a JSON object that defines how to obtain the tag&quot;s value. You can source the value in one of the following ways:</para>
                /// <list type="bullet">
                /// <item><description><para><c>literal</c>: The tag has a static value. The JSON object must contain a <c>value</c> field to specify the literal value. For example: <c>{&quot;value&quot;:&quot;test&quot;}</c>.</para>
                /// </description></item>
                /// <item><description><para><c>header</c>: The tag takes its value from a request header. The JSON object must contain <c>name</c> and <c>defaultValue</c> fields. The <c>name</c> field specifies the name of the request header, and the <c>defaultValue</c> field provides a fallback value. For example: <c>{&quot;name&quot;:&quot;test&quot;,&quot;defaultValue&quot;:&quot;test&quot;}</c>.</para>
                /// </description></item>
                /// <item><description><para><c>environment</c>: The tag takes its value from an environment variable. The JSON object must contain <c>name</c> and <c>defaultValue</c> fields. The <c>name</c> field specifies the name of the environment variable, and the <c>defaultValue</c> field provides a fallback value. For example: <c>{&quot;name&quot;:&quot;test&quot;,&quot;defaultValue&quot;:&quot;test&quot;}</c>.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;test&quot;:{&quot;literal&quot;:{&quot;value&quot;:&quot;test&quot;}}}</para>
                /// </summary>
                [NameInMap("CustomTags")]
                [Validation(Required=false)]
                public Dictionary<string, object> CustomTags { get; set; }

                /// <summary>
                /// <para>The maximum length of the tracing tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("MaxPathTagLength")]
                [Validation(Required=false)]
                public int? MaxPathTagLength { get; set; }

                /// <summary>
                /// <para>The sampling rate for tracing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99.8</para>
                /// </summary>
                [NameInMap("Sampling")]
                [Validation(Required=false)]
                public double? Sampling { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31d3a0f0-07ed-4f6e-9004-1804498c****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
