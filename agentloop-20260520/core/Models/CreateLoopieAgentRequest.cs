// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateLoopieAgentRequest : TeaModel {
        /// <summary>
        /// <para>The description of the agent. The existing description is not updated when you repeatedly create the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AgentLoop global assistant</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The business name of the Loopie assistant. This parameter is required. Set this parameter to agentloop_bot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agentloop_bot</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
