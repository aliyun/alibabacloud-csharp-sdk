// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class HttpRoute : TeaModel {
        /// <summary>
        /// <para>The backend service.</para>
        /// </summary>
        [NameInMap("backend")]
        [Validation(Required=false)]
        public Backend Backend { get; set; }

        /// <summary>
        /// <para>Specifies whether the route is a built-in system route.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("builtin")]
        [Validation(Required=false)]
        public string Builtin { get; set; }

        /// <summary>
        /// <para>The creation time. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1726649310593</para>
        /// </summary>
        [NameInMap("createTimestamp")]
        [Validation(Required=false)]
        public long? CreateTimestamp { get; set; }

        /// <summary>
        /// <para>The deployment status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Deployed</para>
        /// </summary>
        [NameInMap("deployStatus")]
        [Validation(Required=false)]
        public string DeployStatus { get; set; }

        /// <summary>
        /// <para>The route description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product center staging route</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ExtProc service selection actually mounted for fixed dynamic forwarding routes. This field is not returned when there is no matching binding.</para>
        /// </summary>
        [NameInMap("dfpConfig")]
        [Validation(Required=false)]
        public HttpRouteDfpConfig DfpConfig { get; set; }
        public class HttpRouteDfpConfig : TeaModel {
            /// <summary>
            /// <para>The ExtProc gRPC service ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>svc-cr8k0udlhtgt80sh7png</para>
            /// </summary>
            [NameInMap("serviceId")]
            [Validation(Required=false)]
            public string ServiceId { get; set; }

        }

        /// <summary>
        /// <para>The list of domain name information.</para>
        /// </summary>
        [NameInMap("domainInfos")]
        [Validation(Required=false)]
        public List<HttpRouteDomainInfos> DomainInfos { get; set; }
        public class HttpRouteDomainInfos : TeaModel {
            /// <summary>
            /// <para>The domain name ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-cr3v7dllhtgi9s***</para>
            /// </summary>
            [NameInMap("domainId")]
            [Validation(Required=false)]
            public string DomainId { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>itemcenter.dev</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The domain name protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The environment context of the routing.</para>
        /// </summary>
        [NameInMap("environmentInfo")]
        [Validation(Required=false)]
        public HttpRouteEnvironmentInfo EnvironmentInfo { get; set; }
        public class HttpRouteEnvironmentInfo : TeaModel {
            /// <summary>
            /// <para>The alias of the environment name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Product center staging environment</para>
            /// </summary>
            [NameInMap("alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The environment ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env-crhq1u5lhtgju***</para>
            /// </summary>
            [NameInMap("environmentId")]
            [Validation(Required=false)]
            public string EnvironmentId { get; set; }

            /// <summary>
            /// <para>The gateway information.</para>
            /// </summary>
            [NameInMap("gatewayInfo")]
            [Validation(Required=false)]
            public HttpRouteEnvironmentInfoGatewayInfo GatewayInfo { get; set; }
            public class HttpRouteEnvironmentInfoGatewayInfo : TeaModel {
                /// <summary>
                /// <para>The gateway instance edition. Valid values: Professional, Serverless, MultiTenantServerless, and Unknown.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MultiTenantServerless</para>
                /// </summary>
                [NameInMap("gatewayEdition")]
                [Validation(Required=false)]
                public string GatewayEdition { get; set; }

                /// <summary>
                /// <para>The gateway ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gw-cqoohqtlh***</para>
                /// </summary>
                [NameInMap("gatewayId")]
                [Validation(Required=false)]
                public string GatewayId { get; set; }

                /// <summary>
                /// <para>The gateway name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>itemcenter-gateway</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The environment name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>itemcenter-pre</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of default second-level domain names for the environment.</para>
            /// </summary>
            [NameInMap("subDomains")]
            [Validation(Required=false)]
            public List<HttpRouteEnvironmentInfoSubDomains> SubDomains { get; set; }
            public class HttpRouteEnvironmentInfoSubDomains : TeaModel {
                /// <summary>
                /// <para>The domain name ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d-cqu19hdlhtgjuv4***</para>
                /// </summary>
                [NameInMap("domainId")]
                [Validation(Required=false)]
                public string DomainId { get; set; }

                /// <summary>
                /// <para>The domain name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env-crmic3llht***-cn-hangzhou-vpc.alicloudapi.com</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The domain name access type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Internet</para>
                /// </summary>
                [NameInMap("networkType")]
                [Validation(Required=false)]
                public string NetworkType { get; set; }

                /// <summary>
                /// <para>The domain name protocol.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HTTP</para>
                /// </summary>
                [NameInMap("protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to show only the default domain names of the environment that have been successfully published. If this parameter is set to true and no default domain name is returned, it indicates that no default entry has been published. If this parameter is not returned, the original semantics of candidate domain names for the environment are used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("subDomainsPublished")]
            [Validation(Required=false)]
            public bool? SubDomainsPublished { get; set; }

        }

        /// <summary>
        /// <para>The route publish status.</para>
        /// </summary>
        [NameInMap("gatewayStatus")]
        [Validation(Required=false)]
        public Dictionary<string, string> GatewayStatus { get; set; }

        /// <summary>
        /// <para>The matching rules for the route.</para>
        /// </summary>
        [NameInMap("match")]
        [Validation(Required=false)]
        public HttpRouteMatch Match { get; set; }

        /// <summary>
        /// <para>The MCP service information.</para>
        /// </summary>
        [NameInMap("mcpServerInfo")]
        [Validation(Required=false)]
        public HttpRouteMcpServerInfo McpServerInfo { get; set; }
        public class HttpRouteMcpServerInfo : TeaModel {
            /// <summary>
            /// <para>The creation type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Nacos</para>
            /// </summary>
            [NameInMap("createFromType")]
            [Validation(Required=false)]
            public string CreateFromType { get; set; }

            /// <summary>
            /// <para>The Nacos instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>import-001</para>
            /// </summary>
            [NameInMap("importInstanceId")]
            [Validation(Required=false)]
            public string ImportInstanceId { get; set; }

            /// <summary>
            /// <para>The Nacos MCP server identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mcp-002</para>
            /// </summary>
            [NameInMap("importMcpServerId")]
            [Validation(Required=false)]
            public string ImportMcpServerId { get; set; }

            /// <summary>
            /// <para>The Nacos namespace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("importNamespace")]
            [Validation(Required=false)]
            public string ImportNamespace { get; set; }

            /// <summary>
            /// <para>The MCP routing information.</para>
            /// </summary>
            [NameInMap("mcpRouteConfig")]
            [Validation(Required=false)]
            public HttpRouteMcpServerInfoMcpRouteConfig McpRouteConfig { get; set; }
            public class HttpRouteMcpServerInfoMcpRouteConfig : TeaModel {
                /// <summary>
                /// <para>The URI path exposed by the MCP route.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mcp</para>
                /// </summary>
                [NameInMap("exposedUriPath")]
                [Validation(Required=false)]
                public string ExposedUriPath { get; set; }

                /// <summary>
                /// <para>The MCP protocol type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SSE</para>
                /// </summary>
                [NameInMap("protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

            }

            /// <summary>
            /// <para>The MCP server metadata configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;config&quot;:{}}</para>
            /// </summary>
            [NameInMap("mcpServerConfig")]
            [Validation(Required=false)]
            public string McpServerConfig { get; set; }

        }

        /// <summary>
        /// <para>The route name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>itemcenter-pre-route</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The saved inline policies returned by GetHttpApiRoute and ListHttpApiRoutes. Draft modifications take effect upon the next successful publish.</para>
        /// </summary>
        [NameInMap("policyConfigs")]
        [Validation(Required=false)]
        public List<HttpApiPolicyConfigs> PolicyConfigs { get; set; }

        /// <summary>
        /// <para>The version of the current policy list returned by GetHttpApiRoute. You can pass this value to expectedPolicyRevision when updating.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4f53cda18c2baa0c0354bb5f9a3ecbe5ed12ab4d8e11ba873c2f11161202b945</para>
        /// </summary>
        [NameInMap("policyRevision")]
        [Validation(Required=false)]
        public string PolicyRevision { get; set; }

        /// <summary>
        /// <para>The HTTP API route ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr-crf5l7tlhtgp91t***</para>
        /// </summary>
        [NameInMap("routeId")]
        [Validation(Required=false)]
        public string RouteId { get; set; }

        /// <summary>
        /// <para>The update time. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1726819895636</para>
        /// </summary>
        [NameInMap("updateTimestamp")]
        [Validation(Required=false)]
        public long? UpdateTimestamp { get; set; }

    }

}
