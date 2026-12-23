// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class CreateAtiAgentRegisterInfoRequest : TeaModel {
        /// <summary>
        /// <para>The description of the agent capabilities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Payment service</para>
        /// </summary>
        [NameInMap("AgentDescription")]
        [Validation(Required=false)]
        public string AgentDescription { get; set; }

        /// <summary>
        /// <para>The display name of the agent.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestAgent</para>
        /// </summary>
        [NameInMap("AgentDisplayName")]
        [Validation(Required=false)]
        public string AgentDisplayName { get; set; }

        /// <summary>
        /// <para>The domain name of the endpoint that the agent uses to provide external services.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("AgentHost")]
        [Validation(Required=false)]
        public string AgentHost { get; set; }

        /// <summary>
        /// <para>The subdomain of the agent endpoint. This is required only in shared domain name mode and is used to uniquely identify the agent under the shared parent domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agent.example.com</para>
        /// </summary>
        [NameInMap("AgentSubHost")]
        [Validation(Required=false)]
        public string AgentSubHost { get; set; }

        /// <summary>
        /// <para>The version of the agent.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.1</para>
        /// </summary>
        [NameInMap("AgentVersion")]
        [Validation(Required=false)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// <para>Ensures idempotency. The same value takes effect only once within 3 minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cC.....</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The domain name mode of the agent, which is used to determine the relationship between the access hostname and the identity hostname. In independent domain name mode, the two are the same. In shared domain name mode, an additional subdomain must be used as the identity hostname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INDEPENDENT</para>
        /// </summary>
        [NameInMap("DomainMode")]
        [Validation(Required=false)]
        public string DomainMode { get; set; }

        /// <summary>
        /// <para>The endpoint information of the agent.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;AgentUrl&quot;:&quot;<a href="https://www.example.com/mcp%22,%22Protocol%22:%22A2A%22,%22Transports%22:%5B%22STREAMABLE-HTTP%22%5D%7D%5D">https://www.example.com/mcp&quot;,&quot;Protocol&quot;:&quot;A2A&quot;,&quot;Transports&quot;:[&quot;STREAMABLE-HTTP&quot;]}]</a></para>
        /// </summary>
        [NameInMap("Endpoints")]
        [Validation(Required=false)]
        public List<CreateAtiAgentRegisterInfoRequestEndpoints> Endpoints { get; set; }
        public class CreateAtiAgentRegisterInfoRequestEndpoints : TeaModel {
            /// <summary>
            /// <para>The actual service address of the agent endpoint, which is the HTTPS entry point for the online agent. This field is required and can be up to 500 characters in length.</para>
            /// <list type="bullet">
            /// <item><description>Example: <a href="https://my-agent.example.com/mcp">https://my-agent.example.com/mcp</a></description></item>
            /// </list>
            /// <para>Purpose: After a caller discovers the agent through DNS, the caller can use this URL to initiate a connection directly. This is the actual online address of the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.example.com/mcp">https://www.example.com/mcp</a></para>
            /// </summary>
            [NameInMap("AgentUrl")]
            [Validation(Required=false)]
            public string AgentUrl { get; set; }

            /// <summary>
            /// <para>An optional URL that points to the metadata description file of the agent, which is typically in JSON format. Purpose: This URL allows other agents or clients to automatically discover the capability descriptions of the agent before connecting, including:</para>
            /// <list type="bullet">
            /// <item><description>Features supported by the agent</description></item>
            /// <item><description>Input/output formats</description></item>
            /// <item><description>Version information</description></item>
            /// <item><description>Other capability declarations</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>// <a href="https://my-agent.example.com/.well-known/agent.json">https://my-agent.example.com/.well-known/agent.json</a>
            /// {
            ///   &quot;name&quot;: &quot;Smart Customer Service Assistant&quot;,
            ///   &quot;version&quot;: &quot;1.2.0&quot;,
            ///   &quot;protocol&quot;: &quot;MCP&quot;,
            ///   &quot;description&quot;: &quot;An intelligent customer service agent that provides product consultation, order inquiry, and after-sales services.&quot;,
            ///   &quot;capabilities&quot;: {
            ///     &quot;tools&quot;: [
            ///       { &quot;name&quot;: &quot;order_query&quot;, &quot;description&quot;: &quot;Query order status&quot; },
            ///       { &quot;name&quot;: &quot;product_search&quot;, &quot;description&quot;: &quot;Search product information&quot; },
            ///       { &quot;name&quot;: &quot;refund_request&quot;, &quot;description&quot;: &quot;Initiate a refund request&quot; }
            ///     ],
            ///     &quot;resources&quot;: [
            ///       { &quot;uri&quot;: &quot;faq://knowledge-base&quot;, &quot;description&quot;: &quot;FAQ knowledge base&quot; }
            ///     ]
            ///   },
            ///   &quot;endpoint&quot;: {
            ///     &quot;url&quot;: &quot;<a href="https://my-agent.example.com/mcp">https://my-agent.example.com/mcp</a>&quot;,
            ///     &quot;transport&quot;: [&quot;STREAMABLE-HTTP&quot;, &quot;SSE&quot;]
            ///   },
            ///   &quot;policy&quot;: {
            ///     &quot;authentication&quot;: &quot;mTLS&quot;,
            ///     &quot;rateLimit&quot;: &quot;100/min&quot;
            ///   }
            /// }</para>
            /// </summary>
            [NameInMap("MetadataUrl")]
            [Validation(Required=false)]
            public string MetadataUrl { get; set; }

            /// <summary>
            /// <para>Specifies the communication protocol standard that the agent endpoint follows, which determines how callers interact with the agent:
            /// Protocol | Description</para>
            /// <list type="bullet">
            /// <item><description>MCP: Model Context Protocol, an agent tool calling protocol introduced by Anthropic.</description></item>
            /// <item><description>A2A: Agent-to-Agent Protocol, a cross-agent communication protocol introduced by Google.</description></item>
            /// <item><description>OpenAPI: Standard RESTful API specification (Swagger/OpenAPI).</description></item>
            /// </list>
            /// <para>Purpose: Other agents or clients use this protocol identifier to determine how to communicate with the agent. For example, the MCP protocol uses the MCP SDK, A2A uses the A2A SDK, and OpenAPI uses standard HTTP requests.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A2A</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The transport method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;STREAMABLE-HTTP&quot;]</para>
            /// </summary>
            [NameInMap("Transports")]
            [Validation(Required=false)]
            public List<string> Transports { get; set; }

        }

        /// <summary>
        /// <para>The ID of the real-name verified registrant. Obtain this ID by calling the real-name verification API operation or from the ATS console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2072277378616354816</para>
        /// </summary>
        [NameInMap("RegistrantId")]
        [Validation(Required=false)]
        public string RegistrantId { get; set; }

    }

}
