// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeIstioGatewayRouteDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The description of the routing rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo route</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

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
        /// <para>The route priority. The smaller the integer, the higher the priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31d3a0f0-07ed-4f6e-9004-1804498c****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the routing rule.</para>
        /// </summary>
        [NameInMap("RouteDetail")]
        [Validation(Required=false)]
        public DescribeIstioGatewayRouteDetailResponseBodyRouteDetail RouteDetail { get; set; }
        public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetail : TeaModel {
            /// <summary>
            /// <para>The list of domain names to match.</para>
            /// </summary>
            [NameInMap("Domains")]
            [Validation(Required=false)]
            public List<string> Domains { get; set; }

            /// <summary>
            /// <para>The advanced configuration options for HTTP routing.</para>
            /// </summary>
            [NameInMap("HTTPAdvancedOptions")]
            [Validation(Required=false)]
            public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptions HTTPAdvancedOptions { get; set; }
            public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptions : TeaModel {
                /// <summary>
                /// <para>The proxy for the virtual service traffic.</para>
                /// </summary>
                [NameInMap("Delegate")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsDelegate Delegate { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsDelegate : TeaModel {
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
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFault Fault { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFault : TeaModel {
                    /// <summary>
                    /// <para>Aborts a request in advance with a pre-specified error code.</para>
                    /// </summary>
                    [NameInMap("Abort")]
                    [Validation(Required=false)]
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultAbort Abort { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultAbort : TeaModel {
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
                        /// <para>The percentage of requests to be aborted with the provided error code.</para>
                        /// </summary>
                        [NameInMap("Percentage")]
                        [Validation(Required=false)]
                        public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultAbortPercentage Percentage { get; set; }
                        public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultAbortPercentage : TeaModel {
                            /// <summary>
                            /// <para>The percentage of requests to be aborted, specified as a decimal.</para>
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
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultDelay Delay { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultDelay : TeaModel {
                        /// <summary>
                        /// <para>The exponential delay. The wait time is 2 raised to the power of the input value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("ExponentialDelay")]
                        [Validation(Required=false)]
                        public string ExponentialDelay { get; set; }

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
                        public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultDelayPercentage Percentage { get; set; }
                        public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsFaultDelayPercentage : TeaModel {
                            /// <summary>
                            /// <para>The percentage of requests to which the delay is injected, specified as a decimal.</para>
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
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsHTTPRedirect HTTPRedirect { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsHTTPRedirect : TeaModel {
                    /// <summary>
                    /// <para>The value used to overwrite the authority or host of the URL during redirection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>newratings.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Authority")]
                    [Validation(Required=false)]
                    public string Authority { get; set; }

                    /// <summary>
                    /// <para>The HTTP status code to use in the redirection response. The default is 301.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>301</para>
                    /// </summary>
                    [NameInMap("RedirectCode")]
                    [Validation(Required=false)]
                    public int? RedirectCode { get; set; }

                    /// <summary>
                    /// <para>The value used to overwrite the path of the URL during redirection.</para>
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
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsMirror Mirror { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsMirror : TeaModel {
                    /// <summary>
                    /// <para>The name of the service in the service registry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>reviews.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Host")]
                    [Validation(Required=false)]
                    public string Host { get; set; }

                    /// <summary>
                    /// <para>The name of the service subset.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>v1</para>
                    /// </summary>
                    [NameInMap("Subset")]
                    [Validation(Required=false)]
                    public string Subset { get; set; }

                }

                /// <summary>
                /// <para>The percentage of traffic to mirror.</para>
                /// </summary>
                [NameInMap("MirrorPercentage")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsMirrorPercentage MirrorPercentage { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsMirrorPercentage : TeaModel {
                    /// <summary>
                    /// <para>The percentage of traffic to mirror, specified as a decimal.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.2</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public float? Value { get; set; }

                }

                /// <summary>
                /// <para>The request retry configuration.</para>
                /// </summary>
                [NameInMap("Retries")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRetries Retries { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRetries : TeaModel {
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
                    /// <para>The condition for a retry, such as <c>connect-failure,refused-stream,503</c>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>connect-failure,refused-stream,503</para>
                    /// </summary>
                    [NameInMap("RetryOn")]
                    [Validation(Required=false)]
                    public string RetryOn { get; set; }

                    /// <summary>
                    /// <para>The settings for retrying requests to other localities.</para>
                    /// </summary>
                    [NameInMap("RetryRemoteLocalities")]
                    [Validation(Required=false)]
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRetriesRetryRemoteLocalities RetryRemoteLocalities { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRetriesRetryRemoteLocalities : TeaModel {
                        /// <summary>
                        /// <para>Specifies whether to retry requests to other localities. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><para><c>true</c>: Retries requests to other localities.</para>
                        /// </description></item>
                        /// <item><description><para><c>false</c>: Does not retry requests to other localities.</para>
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
                /// <para>The virtual service rewrite.</para>
                /// </summary>
                [NameInMap("Rewrite")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRewrite Rewrite { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailHTTPAdvancedOptionsRewrite : TeaModel {
                    /// <summary>
                    /// <para>The value used to rewrite the Authority or Host header.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>newratings.default.svc.cluster.local</para>
                    /// </summary>
                    [NameInMap("Authority")]
                    [Validation(Required=false)]
                    public string Authority { get; set; }

                    /// <summary>
                    /// <para>The value used to rewrite the path or prefix of the URI.</para>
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
            /// <para>If this parameter is set to `true`, the raw YAML contains features that are not supported by the current interface.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasUnsafeFeatures")]
            [Validation(Required=false)]
            public bool? HasUnsafeFeatures { get; set; }

            /// <summary>
            /// <para>The route matching rules.</para>
            /// </summary>
            [NameInMap("MatchRequest")]
            [Validation(Required=false)]
            public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequest MatchRequest { get; set; }
            public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequest : TeaModel {
                /// <summary>
                /// <para>The list of request headers to match.</para>
                /// </summary>
                [NameInMap("Headers")]
                [Validation(Required=false)]
                public List<DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestHeaders> Headers { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestHeaders : TeaModel {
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
                public List<DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestTLSMatchAttributes> TLSMatchAttributes { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestTLSMatchAttributes : TeaModel {
                    /// <summary>
                    /// <para>The list of Server Name Indication (SNI) hosts.</para>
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
                /// <para>The URI matching rule.</para>
                /// </summary>
                [NameInMap("URI")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestURI URI { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailMatchRequestURI : TeaModel {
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
            /// <para>The raw YAML of the VirtualService, serialized as a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("RawVSRoute")]
            [Validation(Required=false)]
            public string RawVSRoute { get; set; }

            /// <summary>
            /// <para>The list of weighted destinations for the Layer 4 routing rule.</para>
            /// </summary>
            [NameInMap("RouteDestinations")]
            [Validation(Required=false)]
            public List<DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinations> RouteDestinations { get; set; }
            public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinations : TeaModel {
                /// <summary>
                /// <para>The destination that uniquely identifies the service instance to which the request or connection is forwarded.</para>
                /// </summary>
                [NameInMap("Destination")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsDestination Destination { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsDestination : TeaModel {
                    /// <summary>
                    /// <para>The name of the service in the service registry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>reviews</para>
                    /// </summary>
                    [NameInMap("Host")]
                    [Validation(Required=false)]
                    public string Host { get; set; }

                    /// <summary>
                    /// <para>The list of ports.</para>
                    /// </summary>
                    [NameInMap("Port")]
                    [Validation(Required=false)]
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsDestinationPort Port { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsDestinationPort : TeaModel {
                        /// <summary>
                        /// <para>The port on the host to be addressed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>443</para>
                        /// </summary>
                        [NameInMap("Number")]
                        [Validation(Required=false)]
                        public int? Number { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the service subset.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>v1</para>
                    /// </summary>
                    [NameInMap("Subset")]
                    [Validation(Required=false)]
                    public string Subset { get; set; }

                }

                /// <summary>
                /// <para>The request and response headers to be manipulated.</para>
                /// </summary>
                [NameInMap("Headers")]
                [Validation(Required=false)]
                public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeaders Headers { get; set; }
                public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeaders : TeaModel {
                    /// <summary>
                    /// <para>The request headers to manipulate.</para>
                    /// </summary>
                    [NameInMap("Request")]
                    [Validation(Required=false)]
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeadersRequest Request { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeadersRequest : TeaModel {
                        /// <summary>
                        /// <para>Adds a value to the header.</para>
                        /// </summary>
                        [NameInMap("Add")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Add { get; set; }

                        /// <summary>
                        /// <para>The values to remove from the header.</para>
                        /// </summary>
                        [NameInMap("Remove")]
                        [Validation(Required=false)]
                        public List<string> Remove { get; set; }

                        /// <summary>
                        /// <para>Overwrites the header specified by the key with the given value.</para>
                        /// </summary>
                        [NameInMap("Set")]
                        [Validation(Required=false)]
                        public Dictionary<string, string> Set { get; set; }

                    }

                    /// <summary>
                    /// <para>The processing to perform before a response is returned.</para>
                    /// </summary>
                    [NameInMap("Response")]
                    [Validation(Required=false)]
                    public DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeadersResponse Response { get; set; }
                    public class DescribeIstioGatewayRouteDetailResponseBodyRouteDetailRouteDestinationsHeadersResponse : TeaModel {
                        /// <summary>
                        /// <para>Adds a value to the header.</para>
                        /// </summary>
                        [NameInMap("Add")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Add { get; set; }

                        /// <summary>
                        /// <para>The values to remove from the header.</para>
                        /// </summary>
                        [NameInMap("Remove")]
                        [Validation(Required=false)]
                        public List<string> Remove { get; set; }

                        /// <summary>
                        /// <para>Overwrites the header specified by the key with the given value.</para>
                        /// </summary>
                        [NameInMap("Set")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Set { get; set; }

                    }

                }

                /// <summary>
                /// <para>The traffic weight. The value ranges from 1 to 100.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("Weight")]
                [Validation(Required=false)]
                public int? Weight { get; set; }

            }

            /// <summary>
            /// <para>The name of the routing rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-route</para>
            /// </summary>
            [NameInMap("RouteName")]
            [Validation(Required=false)]
            public string RouteName { get; set; }

            /// <summary>
            /// <para>The type of the routing rule. Valid values: <c>HTTP</c>, <c>TLS</c>, and <c>TCP</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("RouteType")]
            [Validation(Required=false)]
            public string RouteType { get; set; }

        }

        /// <summary>
        /// <para>The status of the gateway routing rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>0</c>: The routing rule is published.</para>
        /// </description></item>
        /// <item><description><para><c>1</c>: The routing rule is unpublished.</para>
        /// </description></item>
        /// <item><description><para><c>2</c>: An error occurred when the routing rule was created or updated.</para>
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
