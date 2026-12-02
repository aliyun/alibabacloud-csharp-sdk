// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateMeshFeatureRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable access log collection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables access log collection.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables access log collection.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessLogEnabled")]
        [Validation(Required=false)]
        public bool? AccessLogEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable access logs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>&quot;&quot;</c>: disables access logs.</para>
        /// </description></item>
        /// <item><description><para><c>/dev/stdout</c>: enables access logs.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>“”</para>
        /// </summary>
        [NameInMap("AccessLogFile")]
        [Validation(Required=false)]
        public string AccessLogFile { get; set; }

        /// <summary>
        /// <para>The custom format of access logs. This parameter is ignored if access log collection is disabled. The value must be a JSON string. The JSON string must contain the following keys: authority_for, bytes_received, bytes_sent, downstream_local_address, downstream_remote_address, duration, istio_policy_status, method, path, protocol, requested_server_name, response_code, response_flags, route_name, start_time, trace_id, upstream_cluster, upstream_host, upstream_local_address, upstream_service_time, upstream_transport_failure_reason, user_agent, and x_forwarded_for.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;authority_for&quot;:&quot;%REQ(:AUTHORITY)%&quot;,&quot;bytes_received&quot;:&quot;%BYTES_RECEIVED%&quot;,&quot;bytes_sent&quot;:&quot;%BYTES_SENT%&quot;,&quot;downstream_local_address&quot;:&quot;%DOWNSTREAM_LOCAL_ADDRESS%&quot;,&quot;downstream_remote_address&quot;:&quot;%DOWNSTREAM_REMOTE_ADDRESS%&quot;,&quot;duration&quot;:&quot;%DURATION%&quot;,&quot;istio_policy_status&quot;:&quot;%DYNAMIC_METADATA(istio.mixer:status)%&quot;,&quot;method&quot;:&quot;%REQ(:METHOD)%&quot;,&quot;path&quot;:&quot;%REQ(X-ENVOY-ORIGINAL-PATH?:PATH)%&quot;,&quot;protocol&quot;:&quot;%PROTOCOL%&quot;,&quot;request_id&quot;:&quot;%REQ(X-REQUEST-ID)%&quot;,&quot;requested_server_name&quot;:&quot;%REQUESTED_SERVER_NAME%&quot;,&quot;response_code&quot;:&quot;%RESPONSE_CODE%&quot;,&quot;response_flags&quot;:&quot;%RESPONSE_FLAGS%&quot;,&quot;route_name&quot;:&quot;%ROUTE_NAME%&quot;,&quot;start_time&quot;:&quot;%START_TIME%&quot;,&quot;trace_id&quot;:&quot;%REQ(X-B3-TRACEID)%&quot;,&quot;upstream_cluster&quot;:&quot;%UPSTREAM_CLUSTER%&quot;,&quot;upstream_host&quot;:&quot;%UPSTREAM_HOST%&quot;,&quot;upstream_local_address&quot;:&quot;%UPSTREAM_LOCAL_ADDRESS%&quot;,&quot;upstream_service_time&quot;:&quot;%RESP(X-ENVOY-UPSTREAM-SERVICE-TIME)%&quot;,&quot;upstream_transport_failure_reason&quot;:&quot;%UPSTREAM_TRANSPORT_FAILURE_REASON%&quot;,&quot;user_agent&quot;:&quot;%REQ(USER-AGENT)%&quot;,&quot;x_forwarded_for&quot;:&quot;%REQ(X-FORWARDED-FOR)%&quot;}</para>
        /// </summary>
        [NameInMap("AccessLogFormat")]
        [Validation(Required=false)]
        public string AccessLogFormat { get; set; }

        /// <summary>
        /// <para>Specifies whether to collect the access logs of the ASM gateway to Simple Log Service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessLogGatewayEnabled")]
        [Validation(Required=false)]
        public bool? AccessLogGatewayEnabled { get; set; }

        /// <summary>
        /// <para>The retention period of the access logs of the ingress gateway that are collected in SLS. Unit: days. For example, <c>30</c> indicates 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("AccessLogGatewayLifecycle")]
        [Validation(Required=false)]
        public int? AccessLogGatewayLifecycle { get; set; }

        /// <summary>
        /// <para>The custom SLS project to which access logs are collected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh-log-cf245a429b6ff4b6e97f20797758e****</para>
        /// </summary>
        [NameInMap("AccessLogProject")]
        [Validation(Required=false)]
        public string AccessLogProject { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the gRPC Access Log Service (ALS) of Envoy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the gRPC ALS of Envoy.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the gRPC ALS of Envoy.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessLogServiceEnabled")]
        [Validation(Required=false)]
        public bool? AccessLogServiceEnabled { get; set; }

        /// <summary>
        /// <para>The endpoint of the gRPC ALS of Envoy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.0.0.0</para>
        /// </summary>
        [NameInMap("AccessLogServiceHost")]
        [Validation(Required=false)]
        public string AccessLogServiceHost { get; set; }

        /// <summary>
        /// <para>The port of the gRPC ALS of Envoy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9999</para>
        /// </summary>
        [NameInMap("AccessLogServicePort")]
        [Validation(Required=false)]
        public int? AccessLogServicePort { get; set; }

        /// <summary>
        /// <para>Specifies whether to collect the access logs of the sidecar proxy to Simple Log Service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessLogSidecarEnabled")]
        [Validation(Required=false)]
        public bool? AccessLogSidecarEnabled { get; set; }

        /// <summary>
        /// <para>The retention period of the access logs of the sidecar proxy that are collected in SLS. Unit: days. For example, <c>30</c> indicates 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("AccessLogSidecarLifecycle")]
        [Validation(Required=false)]
        public int? AccessLogSidecarLifecycle { get; set; }

        /// <summary>
        /// <para>The SLS project that is used for mesh audit.</para>
        /// <para>Default value: <c>mesh-log-{meshId}</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh-log-c08ba3fd1e64xxb0f8cc1ad8****</para>
        /// </summary>
        [NameInMap("AuditProject")]
        [Validation(Required=false)]
        public string AuditProject { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic sidecar proxy injection using pod annotations. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables automatic sidecar proxy injection using pod annotations.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables automatic sidecar proxy injection using pod annotations.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoInjectionPolicyEnabled")]
        [Validation(Required=false)]
        public bool? AutoInjectionPolicyEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable data plane clusters to access Istio resources using the Kubernetes API. This feature is available only for ASM instances of v1.9.7.93 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CRAggregationEnabled")]
        [Validation(Required=false)]
        public bool? CRAggregationEnabled { get; set; }

        /// <summary>
        /// <para>The certificate chain from the CA certificate to the root certificate. The certificate chain must contain at least two certificates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded PEM certificate chain.</para>
        /// </summary>
        [NameInMap("CertChain")]
        [Validation(Required=false)]
        public string CertChain { get; set; }

        /// <summary>
        /// <para>The instance type of the service mesh. Valid values:</para>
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
        /// <para>Specifies whether to enable Container Network Interface (CNI). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables CNI.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables CNI.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CniEnabled")]
        [Validation(Required=false)]
        public bool? CniEnabled { get; set; }

        /// <summary>
        /// <para>The namespaces that are excluded from CNI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kube-system</para>
        /// </summary>
        [NameInMap("CniExcludeNamespaces")]
        [Validation(Required=false)]
        public string CniExcludeNamespaces { get; set; }

        /// <summary>
        /// <para>The degree of parallelism for the sidecar proxy on the data plane.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public int? Concurrency { get; set; }

        /// <summary>
        /// <para>Specifies whether to use an external service registry. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: uses an external service registry.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: does not use an external service registry.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ConfigSourceEnabled")]
        [Validation(Required=false)]
        public bool? ConfigSourceEnabled { get; set; }

        /// <summary>
        /// <para>The ID of the Nacos instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mse-cn-tl326******</para>
        /// </summary>
        [NameInMap("ConfigSourceNacosID")]
        [Validation(Required=false)]
        public string ConfigSourceNacosID { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a self-managed Prometheus instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: uses a self-managed Prometheus instance.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: does not use a self-managed Prometheus instance.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CustomizedPrometheus")]
        [Validation(Required=false)]
        public bool? CustomizedPrometheus { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a self-managed Zipkin system. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: uses a self-managed Zipkin system.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: does not use a self-managed Zipkin system.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CustomizedZipkin")]
        [Validation(Required=false)]
        public bool? CustomizedZipkin { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable DNS proxying. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables DNS proxying.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables DNS proxying.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DNSProxyingEnabled")]
        [Validation(Required=false)]
        public bool? DNSProxyingEnabled { get; set; }

        /// <summary>
        /// <para>The default scheduling configurations that ASM delivers to the data plane components. You can configure <c>nodeSelector</c> and <c>tolerations</c> in the JSON format.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><para>Modifying this parameter is a high-risk operation. This operation restarts all data plane components in the ASM instance. Proceed with caution.</para>
        /// </description></item>
        /// <item><description><para>These configurations do not apply to ASM gateways. To configure scheduling for an ASM gateway, specify the scheduling configurations in the gateway settings.</para>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;tolerations&quot;:[{&quot;key&quot;:&quot;test-taints&quot;, &quot;operator&quot;:&quot;Exists&quot;, &quot;effect&quot;:&quot;NoSchedule&quot;}], &quot;nodeSelector&quot;:{&quot;kubernetes.io/hostname&quot;:&quot;test-nodes&quot;}}</para>
        /// </summary>
        [NameInMap("DefaultComponentsScheduleConfig")]
        [Validation(Required=false)]
        public string DefaultComponentsScheduleConfig { get; set; }

        /// <summary>
        /// <para>The label selectors for the namespaces of the data plane. The selectors are used for selective service discovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;matchExpressions&quot;:[{&quot;key&quot;:&quot;asm-discovery&quot;,&quot;operator&quot;:&quot;Exists&quot;}]}]</para>
        /// </summary>
        [NameInMap("DiscoverySelectors")]
        [Validation(Required=false)]
        public string DiscoverySelectors { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Dubbo filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the Dubbo filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the Dubbo filter.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DubboFilterEnabled")]
        [Validation(Required=false)]
        public bool? DubboFilterEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable mesh audit. To enable this feature, you must activate <a href="https://sls.console.aliyun.com/">Simple Log Service</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables mesh audit.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables mesh audit.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableAudit")]
        [Validation(Required=false)]
        public bool? EnableAudit { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic diagnostics for the service mesh. If you enable this feature, the service mesh is automatically diagnosed when you modify an Istio resource in the service mesh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableAutoDiagnosis")]
        [Validation(Required=false)]
        public bool? EnableAutoDiagnosis { get; set; }

        /// <summary>
        /// <para>Specifies whether to load the bootstrap configurations before the sidecar proxy starts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableBootstrapXdsAgent")]
        [Validation(Required=false)]
        public bool? EnableBootstrapXdsAgent { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the history revision management feature for Istio resources in Service Mesh (ASM).</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableCRHistory")]
        [Validation(Required=false)]
        public bool? EnableCRHistory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic sidecar proxy injection for all namespaces. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables automatic sidecar proxy injection for all namespaces.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables automatic sidecar proxy injection for all namespaces.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableNamespacesByDefault")]
        [Validation(Required=false)]
        public bool? EnableNamespacesByDefault { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Secret Discovery Service (SDS). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the SDS.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the SDS.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableSDSServer")]
        [Validation(Required=false)]
        public bool? EnableSDSServer { get; set; }

        /// <summary>
        /// <para>The IP address ranges for which outbound traffic is not intercepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100.100.XXX.XXX</para>
        /// </summary>
        [NameInMap("ExcludeIPRanges")]
        [Validation(Required=false)]
        public string ExcludeIPRanges { get; set; }

        /// <summary>
        /// <para>A comma-separated list of inbound ports that are excluded from redirection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,81</para>
        /// </summary>
        [NameInMap("ExcludeInboundPorts")]
        [Validation(Required=false)]
        public string ExcludeInboundPorts { get; set; }

        /// <summary>
        /// <para>A comma-separated list of outbound ports that are excluded from redirection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,81</para>
        /// </summary>
        [NameInMap("ExcludeOutboundPorts")]
        [Validation(Required=false)]
        public string ExcludeOutboundPorts { get; set; }

        /// <summary>
        /// <para>The new CA certificate. You can modify this parameter only if you used a custom certificate when you created the service mesh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded PEM certificate.</para>
        /// </summary>
        [NameInMap("ExistingCaCert")]
        [Validation(Required=false)]
        public string ExistingCaCert { get; set; }

        /// <summary>
        /// <para>The new CA key. You can modify this parameter only if you used a custom certificate when you created the service mesh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded PEM private key.</para>
        /// </summary>
        [NameInMap("ExistingCaKey")]
        [Validation(Required=false)]
        public string ExistingCaKey { get; set; }

        /// <summary>
        /// <para>The new root certificate. You can modify this parameter only if you used a custom certificate when you created the service mesh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded PEM certificate.</para>
        /// </summary>
        [NameInMap("ExistingRootCaCert")]
        [Validation(Required=false)]
        public string ExistingRootCaCert { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable gateway configuration filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables gateway configuration filtering.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables gateway configuration filtering.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("FilterGatewayClusterConfig")]
        [Validation(Required=false)]
        public bool? FilterGatewayClusterConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Gateway API. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables Gateway API.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables Gateway API.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("GatewayAPIEnabled")]
        [Validation(Required=false)]
        public bool? GatewayAPIEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to wait for the sidecar proxy container to start before the application container starts when a pod is being started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("HoldApplicationUntilProxyStarts")]
        [Validation(Required=false)]
        public bool? HoldApplicationUntilProxyStarts { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable support for HTTP 1.0. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables support for HTTP 1.0.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables support for HTTP 1.0.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Http10Enabled")]
        [Validation(Required=false)]
        public bool? Http10Enabled { get; set; }

        /// <summary>
        /// <para>The IP address ranges for which outbound traffic is intercepted.</para>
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
        /// <para>The inbound ports for which traffic is redirected to the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,81</para>
        /// </summary>
        [NameInMap("IncludeInboundPorts")]
        [Validation(Required=false)]
        public string IncludeInboundPorts { get; set; }

        /// <summary>
        /// <para>The outbound ports for which traffic is redirected to the sidecar proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000,8001</para>
        /// </summary>
        [NameInMap("IncludeOutboundPorts")]
        [Validation(Required=false)]
        public string IncludeOutboundPorts { get; set; }

        /// <summary>
        /// <para>Specifies whether to create a Classic Load Balancer (CLB) instance for accessing the ASM mesh topology.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IntegrateKiali")]
        [Validation(Required=false)]
        public bool? IntegrateKiali { get; set; }

        /// <summary>
        /// <para>The mode of inbound traffic interception by the sidecar proxy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>REDIRECT</c>: the default interception mode. The sidecar proxy intercepts inbound traffic using redirection.</para>
        /// </description></item>
        /// <item><description><para><c>TPROXY</c>: the transparent proxy mode. The sidecar proxy intercepts inbound traffic using a transparent proxy.</para>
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
        /// <para>If you enable the mesh topology feature and use ARMS Prometheus to collect metrics, and the ARMS Prometheus instance has a token-based authentication configuration, you can use this parameter to specify the authentication token. This authorizes the mesh topology to access the ARMS Prometheus instance.
        /// The value is a JSON-encoded string. The key in the JSON object is the ID of the data plane cluster, and the value is the authentication token of the ARMS Prometheus instance that is installed in the data plane cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;c31e3b******5634b&quot;:&quot;token_example&quot;}</para>
        /// </summary>
        [NameInMap("KialiArmsAuthTokens")]
        [Validation(Required=false)]
        public string KialiArmsAuthTokens { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the mesh topology feature. To enable this feature, you must first enable Prometheus to collect metrics. If you disable Prometheus to collect metrics, this feature is forcibly disabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the mesh topology feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the mesh topology feature.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("KialiEnabled")]
        [Validation(Required=false)]
        public bool? KialiEnabled { get; set; }

        /// <summary>
        /// <para>If you enable the mesh topology feature and create a CLB instance to access the mesh topology, you can use this parameter to configure the CLB instance for the mesh topology service in different clusters using annotations.</para>
        /// <para>The value is a JSON-encoded string. The key in the JSON object is the ID of the data plane cluster, and the value is the annotation of the mesh topology service in the data plane cluster.</para>
        /// <para>For more information about how to configure a CLB instance using annotations, see &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/container-service-for-kubernetes/latest/use-annotations-to-configure-load-balancing-1">Use annotations to configure a Classic Load Balancer (CLB) instance</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;c31e3b******5634b&quot;:{&quot;service.beta.kubernetes.io/alibaba-cloud-loadbalancer-address-type&quot;:&quot;intranet&quot;}}</para>
        /// </summary>
        [NameInMap("KialiServiceAnnotations")]
        [Validation(Required=false)]
        public string KialiServiceAnnotations { get; set; }

        /// <summary>
        /// <para>The labels of the workloads that are offloaded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name=xx,region=xx</para>
        /// </summary>
        [NameInMap("LabelsForOffloadedWorkloads")]
        [Validation(Required=false)]
        public string LabelsForOffloadedWorkloads { get; set; }

        /// <summary>
        /// <para>The lifecycle of the istio-proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;postStart&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;pilot-agent&quot;,&quot;wait&quot;]}},&quot;preStop&quot;:{&quot;exec&quot;:{&quot;command&quot;:[&quot;/bin/sh&quot;,&quot;-c&quot;,&quot;sleep 15&quot;]}}}</para>
        /// </summary>
        [NameInMap("Lifecycle")]
        [Validation(Required=false)]
        public string Lifecycle { get; set; }

        /// <summary>
        /// <para>The configurations of locality-based load balancing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>failover</c>: the configurations of cross-region failover. Example:</description></item>
        /// </list>
        /// <pre><c>    failover: [//  struct, the configurations of cross-region failover.
        ///         {
        ///             // When a service in the China (Beijing) region fails, traffic is transferred to the same service in the China (Hangzhou) region.
        ///             from: &quot;cn-beijing&quot;, 
        ///             to: &quot;cn-hangzhou&quot;,
        ///         }
        ///     ]
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><c>distribute</c>: the configurations of cross-region traffic distribution. Example:</description></item>
        /// </list>
        /// <pre><c>distribute: [ // struct, the configurations of cross-region traffic distribution.
        ///         {
        ///             // For traffic that is routed to the China (Beijing) region, 70% of the traffic is allocated to the China (Beijing) region and 30% is allocated to the China (Hangzhou) region.
        ///             &quot;from&quot;: &quot;cn-beijing&quot;,
        ///             &quot;to&quot;: {
        ///                 &quot;cn-beijing&quot;: 70,
        ///                 &quot;cn-hangzhou&quot;: 30,
        ///             }
        ///         }
        ///     ]
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;failover&quot;:[{&quot;from&quot;:&quot;cn-hangzhou&quot;,&quot;to&quot;:&quot;cn-shanghai&quot;}]}</para>
        /// </summary>
        [NameInMap("LocalityLBConf")]
        [Validation(Required=false)]
        public string LocalityLBConf { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable locality-based load balancing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables locality-based load balancing.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables locality-based load balancing.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("LocalityLoadBalancing")]
        [Validation(Required=false)]
        public bool? LocalityLoadBalancing { get; set; }

        /// <summary>
        /// <para>The log level of the sidecar proxy on the data plane. The log levels are sorted in ascending order of the log verbosity: <c>none</c>, <c>error</c>, <c>warn</c>, <c>info</c>, and <c>debug</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>info</para>
        /// </summary>
        [NameInMap("LogLevel")]
        [Validation(Required=false)]
        public string LogLevel { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>Specifies whether to enable Microservices Engine (MSE). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables MSE.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables MSE.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("MSEEnabled")]
        [Validation(Required=false)]
        [Obsolete]
        public bool? MSEEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the MultiBuffer-based acceleration feature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("MultiBufferEnabled")]
        [Validation(Required=false)]
        public bool? MultiBufferEnabled { get; set; }

        /// <summary>
        /// <para>The polling delay for the MultiBuffer feature. The default value is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.02s</para>
        /// </summary>
        [NameInMap("MultiBufferPollDelay")]
        [Validation(Required=false)]
        public string MultiBufferPollDelay { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the MySQL filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the MySQL filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the MySQL filter.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("MysqlFilterEnabled")]
        [Validation(Required=false)]
        public bool? MysqlFilterEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic node feature discovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("NFDEnabled")]
        [Validation(Required=false)]
        public bool? NFDEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to remove the feature labels from nodes when you disable automatic node feature discovery.</para>
        /// <para>This parameter is required only when you set <c>NFDEnabled</c> to <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("NFDLabelPruned")]
        [Validation(Required=false)]
        public bool? NFDLabelPruned { get; set; }

        /// <summary>
        /// <para>The maximum number of CPU cores that are allowed for the pod responsible for OPA proxy injection. For example, <c>1000m</c> indicates one CPU core.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000m</para>
        /// </summary>
        [NameInMap("OPAInjectorCPULimit")]
        [Validation(Required=false)]
        public string OPAInjectorCPULimit { get; set; }

        /// <summary>
        /// <para>The minimum number of CPU cores that are requested by the pod responsible for OPA proxy injection. For example, <c>1000m</c> indicates one CPU core.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80m</para>
        /// </summary>
        [NameInMap("OPAInjectorCPURequirement")]
        [Validation(Required=false)]
        public string OPAInjectorCPURequirement { get; set; }

        /// <summary>
        /// <para>The maximum memory that is allowed for the pod responsible for OPA proxy injection. For example, <c>1024Mi</c> indicates 1024 MB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("OPAInjectorMemoryLimit")]
        [Validation(Required=false)]
        public string OPAInjectorMemoryLimit { get; set; }

        /// <summary>
        /// <para>The minimum memory that is requested by the pod responsible for OPA proxy injection. For example, <c>50Mi</c> indicates 50 MB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50Mi</para>
        /// </summary>
        [NameInMap("OPAInjectorMemoryRequirement")]
        [Validation(Required=false)]
        public string OPAInjectorMemoryRequirement { get; set; }

        /// <summary>
        /// <para>The CPU resource limit of the OPA proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("OPALimitCPU")]
        [Validation(Required=false)]
        public string OPALimitCPU { get; set; }

        /// <summary>
        /// <para>The memory resource limit of the OPA proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("OPALimitMemory")]
        [Validation(Required=false)]
        public string OPALimitMemory { get; set; }

        /// <summary>
        /// <para>The log level of the OPA proxy container. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>info</c>: outputs all information.</para>
        /// </description></item>
        /// <item><description><para><c>debug</c>: outputs debugging information and error messages.</para>
        /// </description></item>
        /// <item><description><para><c>error</c>: outputs only error messages.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>info</para>
        /// </summary>
        [NameInMap("OPALogLevel")]
        [Validation(Required=false)]
        public string OPALogLevel { get; set; }

        /// <summary>
        /// <para>The CPU resource request of the OPA proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("OPARequestCPU")]
        [Validation(Required=false)]
        public string OPARequestCPU { get; set; }

        /// <summary>
        /// <para>The memory resource request of the OPA proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>512Mi</para>
        /// </summary>
        [NameInMap("OPARequestMemory")]
        [Validation(Required=false)]
        public string OPARequestMemory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable OPA injection scope control. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables OPA injection scope control.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables OPA injection scope control.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("OPAScopeInjected")]
        [Validation(Required=false)]
        public bool? OPAScopeInjected { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable OPA. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables OPA.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables OPA.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("OpaEnabled")]
        [Validation(Required=false)]
        public bool? OpaEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to integrate with the Open Policy Agent (OPA) plug-in. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: integrates with the OPA plug-in.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: does not integrate with the OPA plug-in.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("OpenAgentPolicy")]
        [Validation(Required=false)]
        public bool? OpenAgentPolicy { get; set; }

        /// <summary>
        /// <para>The policy for accessing external services. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>ALLOW_ANY</c>: allows access to all external services.</para>
        /// </description></item>
        /// <item><description><para><c>REGISTRY_ONLY</c>: allows access to only the services that are registered with the service mesh.</para>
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
        /// <para>Specifies whether to enable HTTP/3 support.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PilotEnableQuicListeners")]
        [Validation(Required=false)]
        public bool? PilotEnableQuicListeners { get; set; }

        /// <summary>
        /// <para>The endpoint of the Prometheus service. If you do not use a self-managed Prometheus instance, use the endpoint of an ARMS Prometheus instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://prometheus:9090">http://prometheus:9090</a></para>
        /// </summary>
        [NameInMap("PrometheusUrl")]
        [Validation(Required=false)]
        public string PrometheusUrl { get; set; }

        /// <summary>
        /// <para>The CPU resource limit of the istio-init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000m</para>
        /// </summary>
        [NameInMap("ProxyInitCPUResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitCPUResourceLimit { get; set; }

        /// <summary>
        /// <para>The CPU resource request of the istio-init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10m</para>
        /// </summary>
        [NameInMap("ProxyInitCPUResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitCPUResourceRequest { get; set; }

        /// <summary>
        /// <para>The memory resource limit of the istio-init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("ProxyInitMemoryResourceLimit")]
        [Validation(Required=false)]
        public string ProxyInitMemoryResourceLimit { get; set; }

        /// <summary>
        /// <para>The memory resource request of the istio-init container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10Mi</para>
        /// </summary>
        [NameInMap("ProxyInitMemoryResourceRequest")]
        [Validation(Required=false)]
        public string ProxyInitMemoryResourceRequest { get; set; }

        /// <summary>
        /// <para>The CPU resource limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000m</para>
        /// </summary>
        [NameInMap("ProxyLimitCPU")]
        [Validation(Required=false)]
        public string ProxyLimitCPU { get; set; }

        /// <summary>
        /// <para>The memory resource limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("ProxyLimitMemory")]
        [Validation(Required=false)]
        public string ProxyLimitMemory { get; set; }

        /// <summary>
        /// <para>The CPU resources required by the proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100m</para>
        /// </summary>
        [NameInMap("ProxyRequestCPU")]
        [Validation(Required=false)]
        public string ProxyRequestCPU { get; set; }

        /// <summary>
        /// <para>The memory resources required by the proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128Mi</para>
        /// </summary>
        [NameInMap("ProxyRequestMemory")]
        [Validation(Required=false)]
        public string ProxyRequestMemory { get; set; }

        /// <summary>
        /// <para>The additional metrics that are reported by the sidecar proxy on the data plane.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;inclusionRegexps&quot;:&quot;.<em>adaptive_concurrency.</em>&quot;}</para>
        /// </summary>
        [NameInMap("ProxyStatsMatcher")]
        [Validation(Required=false)]
        public string ProxyStatsMatcher { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Redis filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the Redis filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the Redis filter.
        /// Default value: <c>false</c>.</para>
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
        /// <para>Specifies whether to install SMC acceleration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SMCEnabled")]
        [Validation(Required=false)]
        public bool? SMCEnabled { get; set; }

        /// <summary>
        /// <para>The ID of the service mesh.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cb8963379255149cb98c8686f274x****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The CPU resource limit of the sidecar injector pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4000m</para>
        /// </summary>
        [NameInMap("SidecarInjectorLimitCPU")]
        [Validation(Required=false)]
        public string SidecarInjectorLimitCPU { get; set; }

        /// <summary>
        /// <para>The memory resource limit of the sidecar injector pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048Mi</para>
        /// </summary>
        [NameInMap("SidecarInjectorLimitMemory")]
        [Validation(Required=false)]
        public string SidecarInjectorLimitMemory { get; set; }

        /// <summary>
        /// <para>The CPU resource request of the sidecar injector pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000m</para>
        /// </summary>
        [NameInMap("SidecarInjectorRequestCPU")]
        [Validation(Required=false)]
        public string SidecarInjectorRequestCPU { get; set; }

        /// <summary>
        /// <para>The memory resource request of the sidecar injector pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>512Mi</para>
        /// </summary>
        [NameInMap("SidecarInjectorRequestMemory")]
        [Validation(Required=false)]
        public string SidecarInjectorRequestMemory { get; set; }

        /// <summary>
        /// <para>Other configurations for automatic sidecar proxy injection. The value must be in the YAML format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;injectedAnnotations&quot;:{&quot;test/istio-init&quot;:&quot;runtime/default2&quot;,&quot;test/istio-proxy&quot;:&quot;runtime/default&quot;},&quot;replicaCount&quot;:2,&quot;nodeSelector&quot;:{&quot;beta.kubernetes.io/os&quot;:&quot;linux&quot;}}</para>
        /// </summary>
        [NameInMap("SidecarInjectorWebhookAsYaml")]
        [Validation(Required=false)]
        public string SidecarInjectorWebhookAsYaml { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Prometheus to collect metrics. We recommend that you use <a href="https://arms.console.aliyun.com/">Managed Service for Prometheus</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables Prometheus to collect metrics.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables Prometheus to collect metrics.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Telemetry")]
        [Validation(Required=false)]
        public bool? Telemetry { get; set; }

        /// <summary>
        /// <para>The duration for which the istio-proxy container waits for connections to drain before termination. For example, a value of 5s indicates 5 seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5s</para>
        /// </summary>
        [NameInMap("TerminationDrainDuration")]
        [Validation(Required=false)]
        public string TerminationDrainDuration { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Thrift filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the Thrift filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the Thrift filter.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ThriftFilterEnabled")]
        [Validation(Required=false)]
        public bool? ThriftFilterEnabled { get; set; }

        /// <summary>
        /// <para>The custom tags for Tracing Analysis. The value must be a JSON string. The structure is as follows:</para>
        /// <pre><c>{
        ///     &quot;name1&quot;: CustomTag,
        ///     &quot;name2&quot;: CustomTag
        /// }
        /// </c></pre>
        /// <para>The CustomTag structure can be literal, header, or environment. Select one of them.</para>
        /// <pre><c>{
        ///     &quot;literal&quot;: {
        ///         &quot;value&quot;: &quot;static field&quot;
        ///     }
        ///     &quot;header&quot;: {
        ///         &quot;name&quot;: &quot;HEADER name&quot;,
        ///         &quot;defaultValue&quot;: &quot;The default value to use if the specified header does not exist.&quot;
        ///     }
        ///     &quot;environment&quot;: {
        ///         &quot;name&quot;: &quot;Environment variable name&quot;,
        ///         &quot;defaultValue&quot;: &quot;The default value to use if the specified environment variable does not exist.&quot;
        ///     }
        /// }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;mytag&quot;: {&quot;literal&quot;:{&quot;value&quot;:&quot;test&quot;}}}</para>
        /// </summary>
        [NameInMap("TraceCustomTags")]
        [Validation(Required=false)]
        public string TraceCustomTags { get; set; }

        /// <summary>
        /// <para>The maximum length of the URI of the request that is contained in the `HttpUrl` span tag. Default value: <c>256</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>256</para>
        /// </summary>
        [NameInMap("TraceMaxPathTagLength")]
        [Validation(Required=false)]
        public string TraceMaxPathTagLength { get; set; }

        /// <summary>
        /// <para>The sampling percentage for Tracing Analysis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TraceSampling")]
        [Validation(Required=false)]
        public float? TraceSampling { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Tracing Analysis. To enable this feature, you must activate <a href="https://tracing-analysis.console.aliyun.com/">Managed Service for OpenTelemetry</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables Tracing Analysis.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables Tracing Analysis.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Tracing")]
        [Validation(Required=false)]
        public bool? Tracing { get; set; }

        /// <summary>
        /// <para>The maximum number of CPU cores that are allowed for the proxy service for exporting Tracing Analysis data. For example, <c>1000m</c> indicates one CPU core.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000Mi</para>
        /// </summary>
        [NameInMap("TracingOnExtZipkinLimitCPU")]
        [Validation(Required=false)]
        public string TracingOnExtZipkinLimitCPU { get; set; }

        /// <summary>
        /// <para>The maximum memory that is allowed for the proxy service for exporting Tracing Analysis data. For example, <c>1Mi</c> indicates 1 MB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("TracingOnExtZipkinLimitMemory")]
        [Validation(Required=false)]
        public string TracingOnExtZipkinLimitMemory { get; set; }

        /// <summary>
        /// <para>The number of replicas for the proxy service that exports Tracing Analysis data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TracingOnExtZipkinReplicaCount")]
        [Validation(Required=false)]
        public string TracingOnExtZipkinReplicaCount { get; set; }

        /// <summary>
        /// <para>The minimum number of CPU cores that are requested by the proxy service for exporting Tracing Analysis data. For example, <c>1000m</c> indicates one CPU core.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200m</para>
        /// </summary>
        [NameInMap("TracingOnExtZipkinRequestCPU")]
        [Validation(Required=false)]
        public string TracingOnExtZipkinRequestCPU { get; set; }

        /// <summary>
        /// <para>The minimum memory that is requested by the proxy service for exporting Tracing Analysis data. For example, <c>1Mi</c> indicates 1 MB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200Mi</para>
        /// </summary>
        [NameInMap("TracingOnExtZipkinRequestMemory")]
        [Validation(Required=false)]
        public string TracingOnExtZipkinRequestMemory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the WebAssembly filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: enables the WebAssembly filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: disables the WebAssembly filter.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WebAssemblyFilterEnabled")]
        [Validation(Required=false)]
        public bool? WebAssemblyFilterEnabled { get; set; }

    }

}
