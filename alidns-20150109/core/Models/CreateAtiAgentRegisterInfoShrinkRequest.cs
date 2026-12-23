// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class CreateAtiAgentRegisterInfoShrinkRequest : TeaModel {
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
        public string EndpointsShrink { get; set; }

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
