// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class InvokeGymActionRequest : TeaModel {
        /// <summary>
        /// <para>The name of the gym action. Currently, only smoke is supported, which asynchronously triggers a cloud smoke test.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The extended parameters for the action. When the action is set to smoke, the following parameters are supported: sampleInput (a JSON object or string) and force (a Boolean value, default value: false).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sampleInput&quot;:{&quot;query&quot;:&quot;Return the connectivity self-check response&quot;},&quot;force&quot;:false}</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public Dictionary<string, object> Params { get; set; }

        /// <summary>
        /// <para>The optional trigger ID for the action. The ID must be 1 to 64 characters in length and is deduplicated within 24 hours. If you omit this parameter, the server generates the ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>smoke-001</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

        /// <summary>
        /// <para>The optional client token for idempotency. The token can contain up to 64 ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gym-action-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
