// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateIstioGatewayRoutesRequest : TeaModel {
        /// <summary>
        /// <para>The description of the route.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo route</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The information about the gateway route.</para>
        /// </summary>
        [NameInMap("GatewayRoute")]
        [Validation(Required=false)]
        public UpdateIstioGatewayRoutesRequestGatewayRoute GatewayRoute { get; set; }
        public class UpdateIstioGatewayRoutesRequestGatewayRoute : TeaModel {
            /// <summary>
            /// <para>The list of domain names for the request.</para>
            /// </summary>
            [NameInMap("Domains")]
            [Validation(Required=false)]
            public List<string> Domains { get; set; }

            /// <summary>
            /// <para>The advanced settings for HTTP routing.</para>
            /// </summary>
            [NameInMap("HTTPAdvancedOptions")]
            [Validation(Required=false)]
            public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptions HTTPAdvancedOptions { get; set; }
            public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptions : TeaModel {
                /// <summary>
                /// <para>The delegate virtual service.</para>
                /// </summary>
                [NameInMap("Delegate")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsDelegate Delegate { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsDelegate : TeaModel {
                    /// <summary>
                    /// <para>The name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>reviews</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The namespace.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>default</para>
                    /// </summary>
                    [NameInMap("Namespace")]
                    [Validation(Required=false)]
                    public string Namespace { get; set; }

                }

                /// <summary>
                /// <para>The fault injection settings.</para>
                /// </summary>
                [NameInMap("Fault")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFault Fault { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFault : TeaModel {
                    /// <summary>
                    /// <para>Aborts a request with a specified error code in advance.</para>
                    /// </summary>
                    [NameInMap("Abort")]
                    [Validation(Required=false)]
                    public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultAbort Abort { get; set; }
                    public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultAbort : TeaModel {
                        /// <summary>
                        /// <para>The HTTP status code.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>400</para>
                        /// </summary>
                        [NameInMap("HttpStatus")]
                        [Validation(Required=false)]
                        public int? HttpStatus { get; set; }

                        /// <summary>
                        /// <para>The percentage of requests to be aborted with the specified error code.</para>
                        /// </summary>
                        [NameInMap("Percentage")]
                        [Validation(Required=false)]
                        public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultAbortPercentage Percentage { get; set; }
                        public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultAbortPercentage : TeaModel {
                            /// <summary>
                            /// <para>The percentage of requests to be aborted with the specified error code. The value is a decimal.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0.1</para>
                            /// </summary>
                            [NameInMap("Value")]
                            [Validation(Required=false)]
                            public float? Value { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The delay settings.</para>
                    /// </summary>
                    [NameInMap("Delay")]
                    [Validation(Required=false)]
                    public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultDelay Delay { get; set; }
                    public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultDelay : TeaModel {
                        /// <summary>
                        /// <para>The fixed delay time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5s</para>
                        /// </summary>
                        [NameInMap("FixedDelay")]
                        [Validation(Required=false)]
                        public string FixedDelay { get; set; }

                        /// <summary>
                        /// <para>The percentage of requests to which the delay is injected.</para>
                        /// </summary>
                        [NameInMap("Percentage")]
                        [Validation(Required=false)]
                        public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultDelayPercentage Percentage { get; set; }
                        public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsFaultDelayPercentage : TeaModel {
                            /// <summary>
                            /// <para>The percentage of requests to which the delay is injected. The value is a decimal.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0.1</para>
                            /// </summary>
                            [NameInMap("Value")]
                            [Validation(Required=false)]
                            public float? Value { get; set; }

                        }

                    }

                }

                /// <summary>
                /// <para>The HTTP redirection.</para>
                /// </summary>
                [NameInMap("HTTPRedirect")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsHTTPRedirect HTTPRedirect { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsHTTPRedirect : TeaModel {
                    /// <summary>
                    /// <para>The value to be used to overwrite the authority or host of the URL during redirection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>newratings.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Authority")]
                    [Validation(Required=false)]
                    public string Authority { get; set; }

                    /// <summary>
                    /// <para>The HTTP status code to be used in the redirection response. The default status code is 301.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>301</para>
                    /// </summary>
                    [NameInMap("RedirectCode")]
                    [Validation(Required=false)]
                    public int? RedirectCode { get; set; }

                    /// <summary>
                    /// <para>The value to be used to overwrite the path of the URL during redirection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/getProductRatings</para>
                    /// </summary>
                    [NameInMap("Uri")]
                    [Validation(Required=false)]
                    public string Uri { get; set; }

                }

                /// <summary>
                /// <para>Mirrors HTTP traffic to another destination in addition to forwarding the requests to the intended destination.</para>
                /// </summary>
                [NameInMap("Mirror")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsMirror Mirror { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsMirror : TeaModel {
                    /// <summary>
                    /// <para>The name of the service in the registry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>reviews.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Host")]
                    [Validation(Required=false)]
                    public string Host { get; set; }

                    /// <summary>
                    /// <para>The name of the subset of the service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>v1</para>
                    /// </summary>
                    [NameInMap("Subset")]
                    [Validation(Required=false)]
                    public string Subset { get; set; }

                }

                /// <summary>
                /// <para>The percentage of traffic to be mirrored.</para>
                /// </summary>
                [NameInMap("MirrorPercentage")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsMirrorPercentage MirrorPercentage { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsMirrorPercentage : TeaModel {
                    /// <summary>
                    /// <para>The percentage of traffic to be mirrored. The value is a decimal.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.2</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public float? Value { get; set; }

                }

                /// <summary>
                /// <para>The configurations for request retries.</para>
                /// </summary>
                [NameInMap("Retries")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRetries Retries { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRetries : TeaModel {
                    /// <summary>
                    /// <para>The number of retries allowed for a given request.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("Attempts")]
                    [Validation(Required=false)]
                    public int? Attempts { get; set; }

                    /// <summary>
                    /// <para>The timeout period for each retry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2s</para>
                    /// </summary>
                    [NameInMap("PerTryTimeout")]
                    [Validation(Required=false)]
                    public string PerTryTimeout { get; set; }

                    /// <summary>
                    /// <para>The flag that specifies whether to retry the request to other locations. Example: <c>connect-failure,refused-stream,503</c>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>connect-failure,refused-stream,503</para>
                    /// </summary>
                    [NameInMap("RetryOn")]
                    [Validation(Required=false)]
                    public string RetryOn { get; set; }

                    /// <summary>
                    /// <para>The flag that specifies whether to retry the request to other locations.</para>
                    /// </summary>
                    [NameInMap("RetryRemoteLocalities")]
                    [Validation(Required=false)]
                    public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRetriesRetryRemoteLocalities RetryRemoteLocalities { get; set; }
                    public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRetriesRetryRemoteLocalities : TeaModel {
                        /// <summary>
                        /// <para>The flag that specifies whether to retry the request to other locations. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Retries the request to other locations.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Does not retry the request to other locations.</para>
                        /// </description></item>
                        /// </list>
                        /// <para>Default value: <c>false</c>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public bool? Value { get; set; }

                    }

                }

                /// <summary>
                /// <para>The virtual service to be rewritten.</para>
                /// </summary>
                [NameInMap("Rewrite")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRewrite Rewrite { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteHTTPAdvancedOptionsRewrite : TeaModel {
                    /// <summary>
                    /// <para>The value to be used to overwrite the authority or host header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>newratings.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Authority")]
                    [Validation(Required=false)]
                    public string Authority { get; set; }

                    /// <summary>
                    /// <para>The value to be used to overwrite the path or prefix of the URI.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/getProductRatings</para>
                    /// </summary>
                    [NameInMap("Uri")]
                    [Validation(Required=false)]
                    public string Uri { get; set; }

                }

                /// <summary>
                /// <para>The timeout period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5s</para>
                /// </summary>
                [NameInMap("Timeout")]
                [Validation(Required=false)]
                public string Timeout { get; set; }

            }

            /// <summary>
            /// <para>The route matching rules.</para>
            /// </summary>
            [NameInMap("MatchRequest")]
            [Validation(Required=false)]
            public UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequest MatchRequest { get; set; }
            public class UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequest : TeaModel {
                /// <summary>
                /// <para>The list of request headers to match.</para>
                /// </summary>
                [NameInMap("Headers")]
                [Validation(Required=false)]
                public List<UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestHeaders> Headers { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestHeaders : TeaModel {
                    /// <summary>
                    /// <para>The content to match in the header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>v1</para>
                    /// </summary>
                    [NameInMap("MatchingContent")]
                    [Validation(Required=false)]
                    public string MatchingContent { get; set; }

                    /// <summary>
                    /// <para>The matching mode for the header value. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>exact</c>: exact match.</para>
                    /// </description></item>
                    /// <item><description><para><c>prefix</c>: prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><c>regex</c>: regular expression match.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>exact</para>
                    /// </summary>
                    [NameInMap("MatchingMode")]
                    [Validation(Required=false)]
                    public string MatchingMode { get; set; }

                    /// <summary>
                    /// <para>The key of the header to match.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>x-request-id</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of ports.</para>
                /// </summary>
                [NameInMap("Ports")]
                [Validation(Required=false)]
                public List<int?> Ports { get; set; }

                /// <summary>
                /// <para>The list of Transport Layer Security (TLS) connection matching attributes.</para>
                /// </summary>
                [NameInMap("TLSMatchAttributes")]
                [Validation(Required=false)]
                public List<UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestTLSMatchAttributes> TLSMatchAttributes { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestTLSMatchAttributes : TeaModel {
                    /// <summary>
                    /// <para>The list of Server Name Indication (SNI) values.</para>
                    /// </summary>
                    [NameInMap("SNIHosts")]
                    [Validation(Required=false)]
                    public List<string> SNIHosts { get; set; }

                    /// <summary>
                    /// <para>The TLS port.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>443</para>
                    /// </summary>
                    [NameInMap("TLSPort")]
                    [Validation(Required=false)]
                    public int? TLSPort { get; set; }

                }

                /// <summary>
                /// <para>The URI matching rules.</para>
                /// </summary>
                [NameInMap("URI")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestURI URI { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteMatchRequestURI : TeaModel {
                    /// <summary>
                    /// <para>The content to match.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/ratings/v2/</para>
                    /// </summary>
                    [NameInMap("MatchingContent")]
                    [Validation(Required=false)]
                    public string MatchingContent { get; set; }

                    /// <summary>
                    /// <para>The matching mode for the routing rule. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><c>exact</c>: exact match.</para>
                    /// </description></item>
                    /// <item><description><para><c>prefix</c>: prefix match.</para>
                    /// </description></item>
                    /// <item><description><para><c>regex</c>: regular expression match.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>prefix</para>
                    /// </summary>
                    [NameInMap("MatchingMode")]
                    [Validation(Required=false)]
                    public string MatchingMode { get; set; }

                }

            }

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
            /// <para>The raw YAML of the virtual service, which is serialized into a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("RawVSRoute")]
            [Validation(Required=false)]
            public object RawVSRoute { get; set; }

            /// <summary>
            /// <para>The list of weighted destinations for the Layer 4 routing rule.</para>
            /// </summary>
            [NameInMap("RouteDestinations")]
            [Validation(Required=false)]
            public List<UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinations> RouteDestinations { get; set; }
            public class UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinations : TeaModel {
                /// <summary>
                /// <para>The destination that uniquely identifies the service instance to which requests or connections are forwarded.</para>
                /// </summary>
                [NameInMap("Destination")]
                [Validation(Required=false)]
                public UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinationsDestination Destination { get; set; }
                public class UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinationsDestination : TeaModel {
                    /// <summary>
                    /// <para>The name of the service in the registry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>reviews</para>
                    /// </summary>
                    [NameInMap("Host")]
                    [Validation(Required=false)]
                    public string Host { get; set; }

                    /// <summary>
                    /// <para>The port of the destination service.</para>
                    /// <remarks>
                    /// <para>You do not need to specify this parameter if the destination service has only one port. If the destination service has multiple ports, you must specify a port number.</para>
                    /// </remarks>
                    /// </summary>
                    [NameInMap("Port")]
                    [Validation(Required=false)]
                    public UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinationsDestinationPort Port { get; set; }
                    public class UpdateIstioGatewayRoutesRequestGatewayRouteRouteDestinationsDestinationPort : TeaModel {
                        /// <summary>
                        /// <para>The port number.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>80</para>
                        /// </summary>
                        [NameInMap("Number")]
                        [Validation(Required=false)]
                        public int? Number { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the subset of the service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>v1</para>
                    /// </summary>
                    [NameInMap("Subset")]
                    [Validation(Required=false)]
                    public string Subset { get; set; }

                }

                /// <summary>
                /// <para>The weight of the service subset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("Weight")]
                [Validation(Required=false)]
                public int? Weight { get; set; }

            }

            /// <summary>
            /// <para>The name of the route.</para>
            /// 
            /// <b>Example:</b>
            /// <para>reviews-v2-routes</para>
            /// </summary>
            [NameInMap("RouteName")]
            [Validation(Required=false)]
            public string RouteName { get; set; }

            /// <summary>
            /// <para>The route type. Valid values: <c>HTTP</c>, <c>TLS</c>, and <c>TCP</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("RouteType")]
            [Validation(Required=false)]
            public string RouteType { get; set; }

        }

        /// <summary>
        /// <para>The name of the ASM gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ingressgateway</para>
        /// </summary>
        [NameInMap("IstioGatewayName")]
        [Validation(Required=false)]
        public string IstioGatewayName { get; set; }

        /// <summary>
        /// <para>The route priority. The value is an integer. A smaller value indicates a higher priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The ID of the ASM instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c08ba3fd1e6484b0f8cc1ad8fe10d****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The status of the gateway route. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>0</c>: The gateway route is in service.</para>
        /// </description></item>
        /// <item><description><para><c>1</c>: The gateway route is unpublished.</para>
        /// </description></item>
        /// <item><description><para><c>2</c>: An error occurred when the gateway route was created or updated.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
