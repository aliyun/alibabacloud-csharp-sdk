// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateNamespaceScopeSidecarConfigRequest : TeaModel {
        /// <summary>
        /// <para>The concurrency settings for the istio-proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public int? Concurrency { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable core dumps for the sidecar proxy container. A core dump captures the memory state when a program crashes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables core dumps for the sidecar proxy container.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables core dumps for the sidecar proxy container.</para>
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
        /// <para>The IP address ranges for outbound access that are not intercepted, corresponding to <c>global.proxy.excludelPRanges</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.16.0.0/12</para>
        /// </summary>
        [NameInMap("ExcludeIPRanges")]
        [Validation(Required=false)]
        public string ExcludeIPRanges { get; set; }

        /// <summary>
        /// <para>The inbound traffic ports that bypass the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>82</para>
        /// </summary>
        [NameInMap("ExcludeInboundPorts")]
        [Validation(Required=false)]
        public string ExcludeInboundPorts { get; set; }

        /// <summary>
        /// <para>The outbound traffic ports that bypass the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>81</para>
        /// </summary>
        [NameInMap("ExcludeOutboundPorts")]
        [Validation(Required=false)]
        public string ExcludeOutboundPorts { get; set; }

        /// <summary>
        /// <para>Specifies whether to wait for the istio-proxy to start before the application starts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: waits for the istio-proxy to start before the application starts.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: does not wait for the istio-proxy to start before the application starts.</para>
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
        /// <para>The IP address ranges for outbound access that are intercepted, corresponding to <c>global.proxy.includelPRanges</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("IncludeIPRanges")]
        [Validation(Required=false)]
        public string IncludeIPRanges { get; set; }

        /// <summary>
        /// <para>The inbound traffic ports that are routed through the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>83</para>
        /// </summary>
        [NameInMap("IncludeInboundPorts")]
        [Validation(Required=false)]
        public string IncludeInboundPorts { get; set; }

        /// <summary>
        /// <para>The outbound traffic ports that are routed through the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>84</para>
        /// </summary>
        [NameInMap("IncludeOutboundPorts")]
        [Validation(Required=false)]
        public string IncludeOutboundPorts { get; set; }

        /// <summary>
        /// <para>The interception policy of the sidecar proxy for inbound traffic. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>REDIRECT</c>: the default interception policy. The sidecar proxy intercepts inbound traffic by using redirection.</description></item>
        /// <item><description><c>TPROXY</c>: the transparent proxy interception policy. The sidecar proxy intercepts inbound traffic in transparent proxy mode.</description></item>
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
        /// <item><description><para><c>true</c>: enables the DNS proxy feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the DNS proxy feature.</para>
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
        /// <para>The lifecycle settings of the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;postStart&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;pilot-agent&quot;,&quot;wait&quot;]}},&quot;preStop&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;/bin/sh&quot;,&quot;-c&quot;,&quot;sleep 15&quot;]}}}</para>
        /// </summary>
        [NameInMap("Lifecycle")]
        [Validation(Required=false)]
        public string Lifecycle { get; set; }

        /// <summary>
        /// <para>The log level. Valid values: <c>info</c>, <c>debug</c>, <c>tracing</c>, and <c>error</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>info</para>
        /// </summary>
        [NameInMap("LogLevel")]
        [Validation(Required=false)]
        public string LogLevel { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The post-start hook parameters for the istio-proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;exec&quot;:{&quot;command&quot;:[&quot;pilot-agent&quot;,&quot;wait&quot;]}}</para>
        /// </summary>
        [NameInMap("PostStart")]
        [Validation(Required=false)]
        public string PostStart { get; set; }

        /// <summary>
        /// <para>The pre-stop hook parameters for the istio-proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;exec&quot;:{&quot;command&quot;:[&quot;/bin/sh&quot;,&quot;-c&quot;,&quot;sleep 15&quot;]}}</para>
        /// </summary>
        [NameInMap("PreStop")]
        [Validation(Required=false)]
        public string PreStop { get; set; }

        /// <summary>
        /// <para>Specifies whether to run the sidecar proxy container in privileged mode in its security context. Valid values:</para>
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
        /// <para>The CPU resource limit for the sidecar proxy init container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the CPU resource limit for the sidecar proxy init container. Unit: millicore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000</para>
        /// </summary>
        [NameInMap("ProxyInitAckSloCPUResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitAckSloCPUResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum CPU resource request for the sidecar proxy init container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the minimum CPU resource request for the sidecar proxy init container. Unit: millicore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("ProxyInitAckSloCPUResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitAckSloCPUResourceRequest { get; set; }

        /// <summary>
        /// <para>The memory resource limit for the sidecar proxy init container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the memory resource limit for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048Mi</para>
        /// </summary>
        [NameInMap("ProxyInitAckSloMemoryResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitAckSloMemoryResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum memory resource request for the sidecar proxy init container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the minimum memory resource request for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128Mi</para>
        /// </summary>
        [NameInMap("ProxyInitAckSloMemoryResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitAckSloMemoryResourceRequest { get; set; }

        /// <summary>
        /// <para>The CPU resource limit for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000 m</para>
        /// </summary>
        [NameInMap("ProxyInitCPUResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitCPUResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum CPU resource request for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60 m</para>
        /// </summary>
        [NameInMap("ProxyInitCPUResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitCPUResourceRequest { get; set; }

        /// <summary>
        /// <para>The memory resource limit for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50 Mi</para>
        /// </summary>
        [NameInMap("ProxyInitMemoryResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitMemoryResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum memory resource request for the sidecar proxy init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30 Mi</para>
        /// </summary>
        [NameInMap("ProxyInitMemoryResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitMemoryResourceRequest { get; set; }

        /// <summary>
        /// <para>The additional environment variables added to the sidecar proxy, represented as a JSON object. The keys and values in the JSON object represent the keys and values of the environment variables added to the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;EXIT_ON_ZERO_ACTIVE_CONNECTIONS&quot;:&quot;true&quot;}</para>
        /// </summary>
        [NameInMap("ProxyMetadata")]
        [Validation(Required=false)]
        public string ProxyMetadata { get; set; }

        /// <summary>
        /// <para>The metrics used for Envoy monitoring and statistics, represented in JSON format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;inclusionPrefixes&quot;: [ &quot;cluster.outbound&quot;, &quot;cluster_manager&quot;, &quot;listener_manager&quot;, &quot;server&quot;, &quot;cluster.xds-grpc&quot; ], &quot;inclusionRegexps&quot;: [ &quot;listener.<em>.downstream_cx_total&quot;, &quot;listener.</em>.downstream_cx_active&quot; ] }</para>
        /// </summary>
        [NameInMap("ProxyStatsMatcher")]
        [Validation(Required=false)]
        public string ProxyStatsMatcher { get; set; }

        /// <summary>
        /// <para>The minimum number of consecutive failed readiness probes required to consider the sidecar proxy container not ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ReadinessFailureThreshold")]
        [Validation(Required=false)]
        public int? ReadinessFailureThreshold { get; set; }

        /// <summary>
        /// <para>The wait time before the readiness probe starts for the sidecar proxy container. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ReadinessInitialDelaySeconds")]
        [Validation(Required=false)]
        public int? ReadinessInitialDelaySeconds { get; set; }

        /// <summary>
        /// <para>The interval between two consecutive readiness probes for the sidecar proxy container. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ReadinessPeriodSeconds")]
        [Validation(Required=false)]
        public int? ReadinessPeriodSeconds { get; set; }

        /// <summary>
        /// <para>The Envoy runtime parameters in the sidecar proxy. The value is a serialized JSON string of an object, where the keys are the Envoy runtime parameters and the values are the corresponding parameter values.</para>
        /// <para>Currently, the following runtime parameter can be configured:</para>
        /// <list type="bullet">
        /// <item><description>global_downstream_max_connections: the maximum number of downstream connections allowed by Envoy.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;overload.global_downstream_max_connections&quot;:&quot;65536&quot;}</para>
        /// </summary>
        [NameInMap("RuntimeValues")]
        [Validation(Required=false)]
        public string RuntimeValues { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable SMC-R optimization. SMC-R optimization improves cross-node communication performance and relies on Alibaba Cloud Linux 3 and eRDMA network devices on nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SMCEnabled")]
        [Validation(Required=false)]
        public bool? SMCEnabled { get; set; }

        /// <summary>
        /// <para>The dynamic configuration of sidecar resources by proportion.</para>
        /// </summary>
        [NameInMap("ScaledSidecarResource")]
        [Validation(Required=false)]
        public UpdateNamespaceScopeSidecarConfigRequestScaledSidecarResource ScaledSidecarResource { get; set; }
        public class UpdateNamespaceScopeSidecarConfigRequestScaledSidecarResource : TeaModel {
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
            /// <para>The resource calculation strategy for the sidecar.</para>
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
        /// <para>The ASM instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca04bc38979214bf2882be79d39b4****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The CPU resource limit for the sidecar proxy container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the CPU resource limit for the sidecar proxy container. Unit: millicore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000</para>
        /// </summary>
        [NameInMap("SidecarProxyAckSloCPUResourceLimit")]
        [Validation(Required=false)]
        public string SidecarProxyAckSloCPUResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum CPU resource request for the sidecar proxy container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the minimum CPU resource request for the sidecar proxy container. Unit: millicore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("SidecarProxyAckSloCPUResourceRequest")]
        [Validation(Required=false)]
        public string SidecarProxyAckSloCPUResourceRequest { get; set; }

        /// <summary>
        /// <para>The memory resource limit for the sidecar proxy container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the memory resource limit for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048Mi</para>
        /// </summary>
        [NameInMap("SidecarProxyAckSloMemoryResourceLimit")]
        [Validation(Required=false)]
        public string SidecarProxyAckSloMemoryResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum memory resource request for the sidecar proxy container in the form of ACK dynamic resource overcommitment. When a pod has the ACK dynamic resource overcommitment label <c>labelkoordinator.sh/qosClass</c>, this value is used to set the minimum memory resource request for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128Mi</para>
        /// </summary>
        [NameInMap("SidecarProxyAckSloMemoryResourceRequest")]
        [Validation(Required=false)]
        public string SidecarProxyAckSloMemoryResourceRequest { get; set; }

        /// <summary>
        /// <para>The CPU resource limit for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000 m</para>
        /// </summary>
        [NameInMap("SidecarProxyCPUResourceLimit")]
        [Validation(Required=false)]
        public string SidecarProxyCPUResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum CPU resource request for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60 m</para>
        /// </summary>
        [NameInMap("SidecarProxyCPUResourceRequest")]
        [Validation(Required=false)]
        public string SidecarProxyCPUResourceRequest { get; set; }

        /// <summary>
        /// <para>The memory resource limit for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50 Mi</para>
        /// </summary>
        [NameInMap("SidecarProxyMemoryResourceLimit")]
        [Validation(Required=false)]
        public string SidecarProxyMemoryResourceLimit { get; set; }

        /// <summary>
        /// <para>The minimum memory resource request for the sidecar proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30 Mi</para>
        /// </summary>
        [NameInMap("SidecarProxyMemoryResourceRequest")]
        [Validation(Required=false)]
        public string SidecarProxyMemoryResourceRequest { get; set; }

        /// <summary>
        /// <para>The termination drain duration of the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6s</para>
        /// </summary>
        [NameInMap("TerminationDrainDuration")]
        [Validation(Required=false)]
        public string TerminationDrainDuration { get; set; }

        /// <summary>
        /// <para>The custom tracing configuration. You must serialize the tracing configuration into a JSON string. The tracing configuration includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><para><c>sampling</c>: the sampling rate for tracing, of the Double type.</para>
        /// </description></item>
        /// <item><description><para><c>custom_tags</c>: the custom tracing tags, of the Map type. The key is the key of the custom tracing tag, of the String type. The value is the value of the custom tracing tag, of the JSON object type. You can specify one of the following fields:</para>
        /// <list type="bullet">
        /// <item><description><c>literal</c>: the tracing tag value is a fixed value, of the JSON object type. It must contain the <c>value</c> field to specify the fixed literal value, such as <c>{&quot;value&quot;:&quot;test&quot;}</c>.</description></item>
        /// <item><description><c>header</c>: the tracing tag value is obtained from a specified request header, of the JSON object type. It must contain the <c>name</c> and <c>defaultValue</c> fields to specify the name of the request header and the default value when the header is not found, such as <c>{&quot;name&quot;:&quot;test&quot;,&quot;defaultValue&quot;:&quot;test&quot;}</c>.</description></item>
        /// <item><description><c>environment</c>: the tracing tag value is obtained from a specified environment variable, of the JSON object type. It must contain the <c>name</c> and <c>defaultValue</c> fields to specify the name of the environment variable and the default value when the variable is not found, such as <c>{&quot;name&quot;:&quot;test&quot;,&quot;defaultValue&quot;:&quot;test&quot;}</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sampling&quot;:99.8,&quot;custom_tags&quot;:{&quot;test&quot;:{&quot;literal&quot;:{&quot;value&quot;:&quot;testnamespace&quot;}}}}</para>
        /// </summary>
        [NameInMap("Tracing")]
        [Validation(Required=false)]
        public string Tracing { get; set; }

    }

}
