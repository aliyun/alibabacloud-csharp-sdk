// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class CreateServiceMeshRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable access log. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables access log.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables access log.</para>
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
        /// <para>Specifies whether to enable or disable access log. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>&quot;&quot;: Disables access log.</para>
        /// </description></item>
        /// <item><description><para><c>/dev/stdout</c>: Enables access log.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>/dev/stdout</para>
        /// </summary>
        [NameInMap("AccessLogFile")]
        [Validation(Required=false)]
        public string AccessLogFile { get; set; }

        /// <summary>
        /// <para>The custom format of access logs. This parameter is available only if you enable access log. The value must be a JSON string that contains the following keys: authority_for, bytes_received, bytes_sent, downstream_local_address, downstream_remote_address, duration, istio_policy_status, method, path, protocol, requested_server_name, response_code, response_flags, route_name, start_time, trace_id, upstream_cluster, upstream_host, upstream_local_address, upstream_service_time, upstream_transport_failure_reason, user_agent, and x_forwarded_for.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;authority_for&quot;:&quot;%REQ(:AUTHORITY)%&quot;,&quot;bytes_received&quot;:&quot;%BYTES_RECEIVED%&quot;,&quot;bytes_sent&quot;:&quot;%BYTES_SENT%&quot;,&quot;downstream_local_address&quot;:&quot;%DOWNSTREAM_LOCAL_ADDRESS%&quot;,&quot;downstream_remote_address&quot;:&quot;%DOWNSTREAM_REMOTE_ADDRESS%&quot;,&quot;duration&quot;:&quot;%DURATION%&quot;,&quot;istio_policy_status&quot;:&quot;%DYNAMIC_METADATA(istio.mixer:status)%&quot;,&quot;method&quot;:&quot;%REQ(:METHOD)%&quot;,&quot;path&quot;:&quot;%REQ(X-ENVOY-ORIGINAL-PATH?:PATH)%&quot;,&quot;protocol&quot;:&quot;%PROTOCOL%&quot;,&quot;request_id&quot;:&quot;%REQ(X-REQUEST-ID)%&quot;,&quot;requested_server_name&quot;:&quot;%REQUESTED_SERVER_NAME%&quot;,&quot;response_code&quot;:&quot;%RESPONSE_CODE%&quot;,&quot;response_flags&quot;:&quot;%RESPONSE_FLAGS%&quot;,&quot;route_name&quot;:&quot;%ROUTE_NAME%&quot;,&quot;start_time&quot;:&quot;%START_TIME%&quot;,&quot;trace_id&quot;:&quot;%REQ(X-B3-TRACEID)%&quot;,&quot;upstream_cluster&quot;:&quot;%UPSTREAM_CLUSTER%&quot;,&quot;upstream_host&quot;:&quot;%UPSTREAM_HOST%&quot;,&quot;upstream_local_address&quot;:&quot;%UPSTREAM_LOCAL_ADDRESS%&quot;,&quot;upstream_service_time&quot;:&quot;%RESP(X-ENVOY-UPSTREAM-SERVICE-TIME)%&quot;,&quot;upstream_transport_failure_reason&quot;:&quot;%UPSTREAM_TRANSPORT_FAILURE_REASON%&quot;,&quot;user_agent&quot;:&quot;%REQ(USER-AGENT)%&quot;,&quot;x_forwarded_for&quot;:&quot;%REQ(X-FORWARDED-FOR)%&quot;}</para>
        /// </summary>
        [NameInMap("AccessLogFormat")]
        [Validation(Required=false)]
        public string AccessLogFormat { get; set; }

        /// <summary>
        /// <para>The Simple Log Service project for access log collection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh-log-cf245a429b6ff4b6e97f20797758*****</para>
        /// </summary>
        [NameInMap("AccessLogProject")]
        [Validation(Required=false)]
        public string AccessLogProject { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the gRPC Access Log Service (ALS) for Envoy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the gRPC ALS for Envoy.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the gRPC ALS for Envoy.</para>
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
        /// <para>The endpoint of the gRPC ALS for Envoy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.0.0.0</para>
        /// </summary>
        [NameInMap("AccessLogServiceHost")]
        [Validation(Required=false)]
        public string AccessLogServiceHost { get; set; }

        /// <summary>
        /// <para>The port of the gRPC ALS for Envoy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9999</para>
        /// </summary>
        [NameInMap("AccessLogServicePort")]
        [Validation(Required=false)]
        public int? AccessLogServicePort { get; set; }

        /// <summary>
        /// <para>The specification of the Server Load Balancer (SLB) instance that is bound to the API server. Valid values: <c>slb.s1.small</c>, <c>slb.s2.small</c>, <c>slb.s2.medium</c>, <c>slb.s3.small</c>, <c>slb.s3.medium</c>, and <c>slb.s3.large</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>slb.s1.small</para>
        /// </summary>
        [NameInMap("ApiServerLoadBalancerSpec")]
        [Validation(Required=false)]
        public string ApiServerLoadBalancerSpec { get; set; }

        /// <summary>
        /// <para>Specifies whether to expose the API server to the Internet. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Exposes the API server to the Internet.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not expose the API server to the Internet.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// <remarks>
        /// <para>If this parameter is set to false, you cannot access the API server of the cluster from the Internet.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ApiServerPublicEip")]
        [Validation(Required=false)]
        public bool? ApiServerPublicEip { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service project that is used for mesh audit.</para>
        /// <para>Default value: mesh-log-{meshId}.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh-log-xxxx</para>
        /// </summary>
        [NameInMap("AuditProject")]
        [Validation(Required=false)]
        public string AuditProject { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable auto-renewal for the subscription SLB instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables auto-renewal.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables auto-renewal.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoRenew")]
        [Validation(Required=false)]
        public bool? AutoRenew { get; set; }

        /// <summary>
        /// <para>This parameter is valid only if you set <c>ChargeType</c> to <c>PrePay</c>. The auto-renewal period. If the subscription duration is less than one year, the value of this parameter indicates the number of months for which you want to renew the instance. If the subscription duration is more than one year, the value of this parameter indicates the number of years for which you want to renew the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("AutoRenewPeriod")]
        [Validation(Required=false)]
        public int? AutoRenewPeriod { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable data plane clusters to access Istio resources using the Kubernetes API. This feature is available only for ASM instances of v1.9.7.93 or later. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables data plane clusters to access Istio resources.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables data plane clusters to access Istio resources.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CRAggregationEnabled")]
        [Validation(Required=false)]
        public bool? CRAggregationEnabled { get; set; }

        /// <summary>
        /// <para>The certificate chain from the CA certificate to the root certificate. The chain must contain at least two certificates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded PEM certificate chain.</para>
        /// </summary>
        [NameInMap("CertChain")]
        [Validation(Required=false)]
        public string CertChain { get; set; }

        /// <summary>
        /// <para>The billing method of the SLB instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>PayOnDemand</c>: Pay-as-you-go.</para>
        /// </description></item>
        /// <item><description><para><c>PrePay</c>: Subscription.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PrePay</para>
        /// </summary>
        [NameInMap("ChargeType")]
        [Validation(Required=false)]
        public string ChargeType { get; set; }

        /// <summary>
        /// <para>The cluster domain.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster.local</para>
        /// </summary>
        [NameInMap("ClusterDomain")]
        [Validation(Required=false)]
        public string ClusterDomain { get; set; }

        /// <summary>
        /// <para>The specification of the Service Mesh instance. Valid values:</para>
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
        /// <para>Specifies whether to enable an external service registry. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables an external service registry.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables an external service registry.</para>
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
        /// <para>Specifies whether to enable control plane log collection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables control plane log collection.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables control plane log collection.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ControlPlaneLogEnabled")]
        [Validation(Required=false)]
        public bool? ControlPlaneLogEnabled { get; set; }

        /// <summary>
        /// <para>The Simple Log Service project for control plane log collection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh-log-cf245a429b6ff4b6e97f20797758*****</para>
        /// </summary>
        [NameInMap("ControlPlaneLogProject")]
        [Validation(Required=false)]
        public string ControlPlaneLogProject { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a self-managed Prometheus system. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Uses a self-managed Prometheus system.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not use a self-managed Prometheus system.</para>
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
        /// <item><description><para><c>true</c>: Uses a self-managed Zipkin system.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Uses Alibaba Cloud Tracing Analysis.</para>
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
        /// <para>Specifies whether to enable DNS proxy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables DNS proxy.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables DNS proxy.</para>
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
        /// <para>Specifies whether to enable the Dubbo filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the Dubbo filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the Dubbo filter.</para>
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
        /// <para>The edition of the ASM instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Pro</para>
        /// </summary>
        [NameInMap("Edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the ACMG mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableACMG")]
        [Validation(Required=false)]
        public bool? EnableACMG { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Ambient Mesh mode for the Service Mesh instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableAmbient")]
        [Validation(Required=false)]
        public bool? EnableAmbient { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable mesh audit. To enable this feature, you must first activate <a href="https://sls.console.aliyun.com/">Simple Log Service</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables mesh audit.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables mesh audit.</para>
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
        /// <para>Specifies whether to enable the history version management feature for Istio resources in ASM. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the history version management feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the history version management feature.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableCRHistory")]
        [Validation(Required=false)]
        public bool? EnableCRHistory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Secret Discovery Service (SDS). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables SDS.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables SDS.</para>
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
        /// <para>The IP address ranges that are not allowed to access the proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100.100.10*.***</para>
        /// </summary>
        [NameInMap("ExcludeIPRanges")]
        [Validation(Required=false)]
        public string ExcludeIPRanges { get; set; }

        /// <summary>
        /// <para>A comma-separated list of inbound ports to be excluded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,81</para>
        /// </summary>
        [NameInMap("ExcludeInboundPorts")]
        [Validation(Required=false)]
        public string ExcludeInboundPorts { get; set; }

        /// <summary>
        /// <para>A comma-separated list of outbound ports to be excluded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80,81</para>
        /// </summary>
        [NameInMap("ExcludeOutboundPorts")]
        [Validation(Required=false)]
        public string ExcludeOutboundPorts { get; set; }

        /// <summary>
        /// <para>The CA certificate in Base64-encoded format. This parameter is typically used to migrate a self-managed Istio cluster to ASM. The value corresponds to the content of the ca-cert.pem file in the istio-ca-secret secret, which is in the istio-system namespace of the self-managed Istio cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ca cert content, base64 encoding format</para>
        /// </summary>
        [NameInMap("ExistingCaCert")]
        [Validation(Required=false)]
        public string ExistingCaCert { get; set; }

        /// <summary>
        /// <para>The CA private key in Base64-encoded format. This parameter is typically used to migrate a self-managed Istio cluster to ASM. The value corresponds to the content of the ca-key.pem file in the istio-ca-secret secret, which is in the istio-system namespace of the self-managed Istio cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ca key content, base64 encoding format</para>
        /// </summary>
        [NameInMap("ExistingCaKey")]
        [Validation(Required=false)]
        public string ExistingCaKey { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The type of the existing certificate:</para>
        /// <list type="bullet">
        /// <item><description><para>1: A self-signed certificate of Istiod. This corresponds to the istio-ca-secret secret in the istio-system namespace. If you use this type, you must also provide the <c>ExistingCaCert</c> and <c>ExsitingCaKey</c> parameters.</para>
        /// </description></item>
        /// <item><description><para>2: An external certificate of Istiod. For more information, see <a href="https://istio.io/latest/docs/tasks/security/cert-management/plugin-ca-cert/">plugin ca cert</a>. This generally corresponds to the cacerts secret in the istio-system namespace. If you use this type, you must also provide the <c>ExisingRootCaCert</c> and <c>ExisingRootCaKey</c> parameters.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExistingCaType")]
        [Validation(Required=false)]
        [Obsolete]
        public string ExistingCaType { get; set; }

        /// <summary>
        /// <para>The existing root certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Root certificate content in base64 encoding</para>
        /// </summary>
        [NameInMap("ExistingRootCaCert")]
        [Validation(Required=false)]
        public string ExistingRootCaCert { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The private key that corresponds to the existing root certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Root key content, base64 encoding format</para>
        /// </summary>
        [NameInMap("ExistingRootCaKey")]
        [Validation(Required=false)]
        [Obsolete]
        public string ExistingRootCaKey { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable gateway configuration filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables gateway configuration filtering.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables gateway configuration filtering.</para>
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
        /// <para>Specifies whether to enable the Gateway API. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the Gateway API.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the Gateway API.</para>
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
        /// <para>When you create a Service Mesh instance, you can add a cluster to the instance. If you do not specify this parameter, no cluster is added. The cluster must be in the same VPC and vSwitch as the Service Mesh instance, and must have the same domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACK clusterid</para>
        /// </summary>
        [NameInMap("GuestCluster")]
        [Validation(Required=false)]
        public string GuestCluster { get; set; }

        /// <summary>
        /// <para>The IP address ranges that are allowed to access the proxy.</para>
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
        /// <para>The Istio version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.5.4.1-g5960ec40-aliyun</para>
        /// </summary>
        [NameInMap("IstioVersion")]
        [Validation(Required=false)]
        public string IstioVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the mesh topology feature. To enable this feature, you must first enable Prometheus monitoring. If Prometheus monitoring is disabled, this feature is forcibly disabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the mesh topology feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the mesh topology feature.</para>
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
        /// <para>The configurations of locality load balancing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;failover&quot;:[{&quot;from&quot;:&quot;cn-hangzhou&quot;,&quot;to&quot;:&quot;cn-shanghai&quot;}]}</para>
        /// </summary>
        [NameInMap("LocalityLBConf")]
        [Validation(Required=false)]
        public string LocalityLBConf { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable locality load balancing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables locality load balancing.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables locality load balancing.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("LocalityLoadBalancing")]
        [Validation(Required=false)]
        public bool? LocalityLoadBalancing { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Microservices Engine (MSE). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables MSE.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables MSE.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("MSEEnabled")]
        [Validation(Required=false)]
        public bool? MSEEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable TLS performance optimization that is based on MultiBuffer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the feature.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the feature.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>true</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("MultiBufferEnabled")]
        [Validation(Required=false)]
        public bool? MultiBufferEnabled { get; set; }

        /// <summary>
        /// <para>The synchronization period of the MultiBuffer enabling status. Default value: <c>30s</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30s</para>
        /// </summary>
        [NameInMap("MultiBufferPollDelay")]
        [Validation(Required=false)]
        public string MultiBufferPollDelay { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the MySQL filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the MySQL filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the MySQL filter.</para>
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
        /// <para>The name of the Service Mesh instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mesh1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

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
        /// <para>The memory resource limit of the OPA proxy container. You can use the standard Kubernetes memory format. For example, 1 Mi indicates 1024 KB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("OPALimitMemory")]
        [Validation(Required=false)]
        public string OPALimitMemory { get; set; }

        /// <summary>
        /// <para>The log level of the OPA proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>info</para>
        /// </summary>
        [NameInMap("OPALogLevel")]
        [Validation(Required=false)]
        public string OPALogLevel { get; set; }

        /// <summary>
        /// <para>The CPU resource request of the OPA proxy container. You can use the standard Kubernetes CPU format. For example, 1 indicates one vCPU.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("OPARequestCPU")]
        [Validation(Required=false)]
        public string OPARequestCPU { get; set; }

        /// <summary>
        /// <para>The memory resource request of the OPA proxy container. You can use the standard Kubernetes memory format. For example, 1 Mi indicates 1024 KB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>512Mi</para>
        /// </summary>
        [NameInMap("OPARequestMemory")]
        [Validation(Required=false)]
        public string OPARequestMemory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable OPA. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables OPA.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables OPA.</para>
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
        /// <item><description><para><c>true</c>: Integrates with the OPA plug-in.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not integrate with the OPA plug-in.</para>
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
        /// <para>This parameter is valid only if you set <c>ChargeType</c> to <c>PrePay</c>. The subscription duration of the SLB instance. Unit: months. If you want to purchase the instance for one year, enter 12.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The specification of the SLB instance that is bound to Istio Pilot of the control plane. Valid values: <c>slb.s1.small</c>, <c>slb.s2.small</c>, <c>slb.s2.medium</c>, <c>slb.s3.small</c>, <c>slb.s3.medium</c>, and <c>slb.s3.large</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>slb.s1.small</para>
        /// </summary>
        [NameInMap("PilotLoadBalancerSpec")]
        [Validation(Required=false)]
        public string PilotLoadBalancerSpec { get; set; }

        /// <summary>
        /// <para>The playground scenario. If you specify this parameter, an ASM playground instance is created. Valid value:</para>
        /// <list type="bullet">
        /// <item><description>ewmaLb: the exponentially weighted moving average (EWMA) load balancing scenario</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ewmaLb</para>
        /// </summary>
        [NameInMap("PlaygroundScene")]
        [Validation(Required=false)]
        public string PlaygroundScene { get; set; }

        /// <summary>
        /// <para>The endpoint of the self-managed Prometheus system.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://prometheus:9090">http://prometheus:9090</a></para>
        /// </summary>
        [NameInMap("PrometheusUrl")]
        [Validation(Required=false)]
        public string PrometheusUrl { get; set; }

        /// <summary>
        /// <para>The CPU resource limit of the proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000m</para>
        /// </summary>
        [NameInMap("ProxyLimitCPU")]
        [Validation(Required=false)]
        public string ProxyLimitCPU { get; set; }

        /// <summary>
        /// <para>The memory resource limit of the proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024Mi</para>
        /// </summary>
        [NameInMap("ProxyLimitMemory")]
        [Validation(Required=false)]
        public string ProxyLimitMemory { get; set; }

        /// <summary>
        /// <para>The CPU resource request of the proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100m</para>
        /// </summary>
        [NameInMap("ProxyRequestCPU")]
        [Validation(Required=false)]
        public string ProxyRequestCPU { get; set; }

        /// <summary>
        /// <para>The memory resource request of the proxy container.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128Mi</para>
        /// </summary>
        [NameInMap("ProxyRequestMemory")]
        [Validation(Required=false)]
        public string ProxyRequestMemory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Redis filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the Redis filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the Redis filter.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RedisFilterEnabled")]
        [Validation(Required=false)]
        public bool? RedisFilterEnabled { get; set; }

        /// <summary>
        /// <para>The ID of the region where the Service Mesh instance resides.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The tags to add to the Service Mesh instance. The following information is included:</para>
        /// <list type="bullet">
        /// <item><description><para>key: The tag key.</para>
        /// </description></item>
        /// <item><description><para>value: The tag value.</para>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateServiceMeshRequestTag> Tag { get; set; }
        public class CreateServiceMeshRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable Prometheus monitoring. We recommend that you use <a href="https://arms.console.aliyun.com/">Managed Service for Prometheus</a>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables Prometheus monitoring.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables Prometheus monitoring.</para>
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
        /// <para>Specifies whether to enable the Thrift filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the Thrift filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the Thrift filter.</para>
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
        /// <para>The tracing sampling percentage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TraceSampling")]
        [Validation(Required=false)]
        public float? TraceSampling { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Tracing Analysis. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables Tracing Analysis.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables Tracing Analysis.</para>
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
        /// <para>Specifies whether to use an existing certificate authority (CA) certificate and private key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseExistingCA")]
        [Validation(Required=false)]
        public bool? UseExistingCA { get; set; }

        /// <summary>
        /// <para>The virtual switch ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vsw-xzegf5dndkbf4m6eg****&quot;]</para>
        /// </summary>
        [NameInMap("VSwitches")]
        [Validation(Required=false)]
        public string VSwitches { get; set; }

        /// <summary>
        /// <para>The virtual private cloud (VPC) ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-xzelac2tw4ic7wz31****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the WebAssembly filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Enables the WebAssembly filter.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Disables the WebAssembly filter.</para>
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
