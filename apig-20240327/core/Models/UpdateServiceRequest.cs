// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateServiceRequest : TeaModel {
        /// <summary>
        /// <para>The list of domain names or static addresses.</para>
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
        /// <para>Removes a custom upstream API key from the current configuration. The index starts from 1. You must specify expectedConfigRevision. The order of the remaining keys is preserved, and at least one key must be retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("apiKeyIndexToRemove")]
        [Validation(Required=false)]
        public int? ApiKeyIndexToRemove { get; set; }

        /// <summary>
        /// <para>The list of KMS reference names to append. This parameter is only available in Reference mode. KMS content is not read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;my-kms-ref&quot;]</para>
        /// </summary>
        [NameInMap("apiKeyReferencesToAdd")]
        [Validation(Required=false)]
        public List<string> ApiKeyReferencesToAdd { get; set; }

        /// <summary>
        /// <para>The list of API keys to append. This parameter is only available in Custom API Key mode for AI services. It must be used with fully masked apiKeys or omitted apiKeys. Existing keys are not read or returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sk-xxxxxxxx&quot;]</para>
        /// </summary>
        [NameInMap("apiKeysToAdd")]
        [Validation(Required=false)]
        public List<string> ApiKeysToAdd { get; set; }

        /// <summary>
        /// <para>The DNS server addresses.</para>
        /// </summary>
        [NameInMap("dnsServers")]
        [Validation(Required=false)]
        public List<string> DnsServers { get; set; }

        /// <summary>
        /// <para>The conditional update version for the AI service. If not specified, the call is compatible with earlier versions. If the version changes, Conflict.ServiceConfigurationChanged is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7e4f52a9b0c34d16a268e913f5c2087b</para>
        /// </summary>
        [NameInMap("expectedConfigRevision")]
        [Validation(Required=false)]
        public string ExpectedConfigRevision { get; set; }

        /// <summary>
        /// <para>The health check configuration of the service.</para>
        /// </summary>
        [NameInMap("healthCheckConfig")]
        [Validation(Required=false)]
        public UpdateServiceRequestHealthCheckConfig HealthCheckConfig { get; set; }
        public class UpdateServiceRequestHealthCheckConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable health checks for the service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The list of normal HTTP status codes returned by requests. This parameter is required when the protocol is HTTP.</para>
            /// </summary>
            [NameInMap("expectedStatuses")]
            [Validation(Required=false)]
            public List<string> ExpectedStatuses { get; set; }

            /// <summary>
            /// <para>The healthy threshold for health checks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("healthyThreshold")]
            [Validation(Required=false)]
            public int? HealthyThreshold { get; set; }

            /// <summary>
            /// <para>The domain name for health checks. This parameter is optional and can be configured when the protocol is HTTP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dev.itemcener.com</para>
            /// </summary>
            [NameInMap("httpHost")]
            [Validation(Required=false)]
            public string HttpHost { get; set; }

            /// <summary>
            /// <para>The request path for health checks. This parameter is required when the protocol is HTTP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/healthz</para>
            /// </summary>
            [NameInMap("httpPath")]
            [Validation(Required=false)]
            public string HttpPath { get; set; }

            /// <summary>
            /// <para>The health check interval. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public int? Interval { get; set; }

            /// <summary>
            /// <para>The protocol for health checks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The response timeout period for health checks. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("timeout")]
            [Validation(Required=false)]
            public int? Timeout { get; set; }

            /// <summary>
            /// <para>The unhealthy threshold for health checks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22</para>
            /// </summary>
            [NameInMap("unhealthyThreshold")]
            [Validation(Required=false)]
            public int? UnhealthyThreshold { get; set; }

        }

        /// <summary>
        /// <para>The health check threshold.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("healthyPanicThreshold")]
        [Validation(Required=false)]
        public float? HealthyPanicThreshold { get; set; }

        /// <summary>
        /// <para>The model provider ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mp-xxx****</para>
        /// </summary>
        [NameInMap("modelProviderId")]
        [Validation(Required=false)]
        public string ModelProviderId { get; set; }

        /// <summary>
        /// <para>The parameter settings for passive health checks.</para>
        /// </summary>
        [NameInMap("outlierDetectionConfig")]
        [Validation(Required=false)]
        public UpdateServiceRequestOutlierDetectionConfig OutlierDetectionConfig { get; set; }
        public class UpdateServiceRequestOutlierDetectionConfig : TeaModel {
            /// <summary>
            /// <para>The initial isolation duration after a node is ejected, such as 30 seconds. The isolation time is calculated as k × base_ejection_time, where k starts at 1. The isolation time increases with each ejection (k increases by 1) and gradually decreases if consecutive health checks are normal (k decreases by 1).</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("baseEjectionTime")]
            [Validation(Required=false)]
            public int? BaseEjectionTime { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable outlier detection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The panic threshold.</para>
            /// <para>When the proportion of healthy nodes in the service is greater than the panic threshold, health checks take effect normally. Requests are sent only to healthy nodes and not to ejected nodes.
            /// When the proportion of healthy nodes in the service is less than or equal to the panic threshold, health checks are effectively disabled. Requests are sent to all nodes, including ejected nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failurePercentageMinimumHosts")]
            [Validation(Required=false)]
            public int? FailurePercentageMinimumHosts { get; set; }

            /// <summary>
            /// <para>The failure rate threshold. When the proportion of failed requests for a node reaches this threshold, the system triggers the ejection mechanism for the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("failurePercentageThreshold")]
            [Validation(Required=false)]
            public int? FailurePercentageThreshold { get; set; }

            /// <summary>
            /// <para>The detection interval.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public int? Interval { get; set; }

        }

        /// <summary>
        /// <para>The port information.</para>
        /// </summary>
        [NameInMap("ports")]
        [Validation(Required=false)]
        public List<UpdateServiceRequestPorts> Ports { get; set; }
        public class UpdateServiceRequestPorts : TeaModel {
            /// <summary>
            /// <para>The port name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>catalog</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The port number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TCP|UDP</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The protocol of the service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HTTP</para>
        /// </summary>
        [NameInMap("protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>Specifies whether to access backend services through a VPC. If omitted, the original setting is retained.</para>
        /// </summary>
        [NameInMap("useSocks5Proxy")]
        [Validation(Required=false)]
        public bool? UseSocks5Proxy { get; set; }

    }

}
