// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class Service : TeaModel {
        /// <summary>
        /// <para>The address information, such as an IP address or domain name list.</para>
        /// </summary>
        [NameInMap("addresses")]
        [Validation(Required=false)]
        public List<string> Addresses { get; set; }

        /// <summary>
        /// <para>The agent service configuration.</para>
        /// </summary>
        [NameInMap("agentServiceConfig")]
        [Validation(Required=false)]
        public AgentServiceConfig AgentServiceConfig { get; set; }

        /// <summary>
        /// <para>The AI service configuration.</para>
        /// </summary>
        [NameInMap("aiServiceConfig")]
        [Validation(Required=false)]
        public AiServiceConfig AiServiceConfig { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725617840096</para>
        /// </summary>
        [NameInMap("createTimestamp")]
        [Validation(Required=false)]
        public long? CreateTimestamp { get; set; }

        /// <summary>
        /// <para>The list of DNS servers.</para>
        /// </summary>
        [NameInMap("dnsServers")]
        [Validation(Required=false)]
        public List<string> DnsServers { get; set; }

        /// <summary>
        /// <para>The CloudFlow execution method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>StartExecution</para>
        /// </summary>
        [NameInMap("expressType")]
        [Validation(Required=false)]
        public string ExpressType { get; set; }

        /// <summary>
        /// <para>The gateway instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-xxxx</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The service group name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>publich</para>
        /// </summary>
        [NameInMap("groupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The health check configuration.</para>
        /// </summary>
        [NameInMap("healthCheck")]
        [Validation(Required=false)]
        public ServiceHealthCheck HealthCheck { get; set; }

        /// <summary>
        /// <para>The health check status. Valid values: Healthy and Unhealthy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Healthy</para>
        /// </summary>
        [NameInMap("healthStatus")]
        [Validation(Required=false)]
        public string HealthStatus { get; set; }

        /// <summary>
        /// <para>The healthy panic threshold.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("healthyPanicThreshold")]
        [Validation(Required=false)]
        public float? HealthyPanicThreshold { get; set; }

        /// <summary>
        /// <para>The label information of the service.</para>
        /// </summary>
        [NameInMap("labelDetails")]
        [Validation(Required=false)]
        public List<LabelDetail> LabelDetails { get; set; }

        /// <summary>
        /// <para>The model provider resource ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mp-xxxx</para>
        /// </summary>
        [NameInMap("modelProviderId")]
        [Validation(Required=false)]
        public string ModelProviderId { get; set; }

        /// <summary>
        /// <para>The service name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-service</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The outlier instance ejection configuration.</para>
        /// </summary>
        [NameInMap("outlierDetection")]
        [Validation(Required=false)]
        public ServiceOutlierDetection OutlierDetection { get; set; }
        public class ServiceOutlierDetection : TeaModel {
            /// <summary>
            /// <para>The base ejection time in seconds. Valid values: 1 to 3600.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("baseEjectionTime")]
            [Validation(Required=false)]
            public int? BaseEjectionTime { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The minimum number of hosts. The value must be greater than or equal to 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failurePercentageMinimumHosts")]
            [Validation(Required=false)]
            public int? FailurePercentageMinimumHosts { get; set; }

            /// <summary>
            /// <para>The failure percentage threshold. Valid values: 1 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("failurePercentageThreshold")]
            [Validation(Required=false)]
            public int? FailurePercentageThreshold { get; set; }

            /// <summary>
            /// <para>The detection interval in seconds. Valid values: 1 to 3600.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public int? Interval { get; set; }

        }

        /// <summary>
        /// <para>The ejected endpoints.</para>
        /// </summary>
        [NameInMap("outlierEndpoints")]
        [Validation(Required=false)]
        public List<string> OutlierEndpoints { get; set; }

        /// <summary>
        /// <para>The list of port information.</para>
        /// </summary>
        [NameInMap("ports")]
        [Validation(Required=false)]
        public List<ServicePorts> Ports { get; set; }
        public class ServicePorts : TeaModel {
            /// <summary>
            /// <para>The port name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-service</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The port number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8080</para>
            /// </summary>
            [NameInMap("port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The protocol. Valid values: TCP and UDP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TCP</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The Terms of Service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HTTP</para>
        /// </summary>
        [NameInMap("protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The function qualifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LATEST</para>
        /// </summary>
        [NameInMap("qualifier")]
        [Validation(Required=false)]
        public string Qualifier { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-xxx</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The masked error code in the runtime details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RuntimeEndpointTimeout</para>
        /// </summary>
        [NameInMap("runtimeDetailErrorCode")]
        [Validation(Required=false)]
        public string RuntimeDetailErrorCode { get; set; }

        /// <summary>
        /// <para>The runtime detail status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("runtimeDetailStatus")]
        [Validation(Required=false)]
        public string RuntimeDetailStatus { get; set; }

        /// <summary>
        /// <para>The fully qualified domain name (FQDN) of the service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-service.default.svc.cluster.local</para>
        /// </summary>
        [NameInMap("serviceFQDN")]
        [Validation(Required=false)]
        public string ServiceFQDN { get; set; }

        /// <summary>
        /// <para>The unique service ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>svc-cr6pk4tlhtgm***</para>
        /// </summary>
        [NameInMap("serviceId")]
        [Validation(Required=false)]
        public string ServiceId { get; set; }

        /// <summary>
        /// <para>The ExtProc reference status in the service list. This parameter is not returned if the relationship read fails.</para>
        /// </summary>
        [NameInMap("serviceMetaData")]
        [Validation(Required=false)]
        public ServiceServiceMetaData ServiceMetaData { get; set; }
        public class ServiceServiceMetaData : TeaModel {
            /// <summary>
            /// <para>Specifies whether the current service is referenced by the explicit DFP ExtProc binding of the gateway.</para>
            /// </summary>
            [NameInMap("dfpReferenced")]
            [Validation(Required=false)]
            public bool? DfpReferenced { get; set; }

            /// <summary>
            /// <para>Specifies whether the current service is referenced by the ExtProc configuration of the same user and gateway.</para>
            /// </summary>
            [NameInMap("extProc")]
            [Validation(Required=false)]
            public bool? ExtProc { get; set; }

        }

        /// <summary>
        /// <para>The service source type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MSE_NACOS</para>
        /// </summary>
        [NameInMap("sourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The unhealthy endpoints.</para>
        /// </summary>
        [NameInMap("unhealthyEndpoints")]
        [Validation(Required=false)]
        public List<string> UnhealthyEndpoints { get; set; }

        /// <summary>
        /// <para>The update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1725868548440</para>
        /// </summary>
        [NameInMap("updateTimestamp")]
        [Validation(Required=false)]
        public long? UpdateTimestamp { get; set; }

        /// <summary>
        /// <para>Specifies whether to access backend services through a VPC. If this parameter is not returned, the historical egress rules are used.</para>
        /// </summary>
        [NameInMap("useSocks5Proxy")]
        [Validation(Required=false)]
        public bool? UseSocks5Proxy { get; set; }

        /// <summary>
        /// <para>The list of service versions.</para>
        /// </summary>
        [NameInMap("versions")]
        [Validation(Required=false)]
        public List<ServiceVersions> Versions { get; set; }
        public class ServiceVersions : TeaModel {
            /// <summary>
            /// <para>The list of version labels.</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public List<ServiceVersionsLabels> Labels { get; set; }
            public class ServiceVersionsLabels : TeaModel {
                /// <summary>
                /// <para>The label key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>version</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The label value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The version name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

    }

}
