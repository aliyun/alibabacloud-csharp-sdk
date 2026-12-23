// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateLoopieThreadRequest : TeaModel {
        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter does not take effect. Specify the AgentSpace to which the session belongs by using attributes.agentspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-space</para>
        /// </summary>
        [NameInMap("agentspace")]
        [Validation(Required=false)]
        public string Agentspace { get; set; }

        /// <summary>
        /// <para>The attributes of the session. For a global assistant session, you must set agentspace to the name of the AgentSpace, entry_type to global_assistant, and business_region to the ID of the region where your business is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;agentspace&quot;:&quot;demo-space&quot;,&quot;entry_type&quot;:&quot;global_assistant&quot;,&quot;business_region&quot;:&quot;cn-beijing&quot;}</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>The title of the session, which helps identify the session in the session list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analyze evaluation results</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>Optional. The workspace and Simple Log Service project associated with the session. You do not need to specify this parameter when you use the global assistant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;demo-workspace&quot;,&quot;project&quot;:&quot;demo-project&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public CreateLoopieThreadRequestVariables Variables { get; set; }
        public class CreateLoopieThreadRequestVariables : TeaModel {
            /// <summary>
            /// <para>The name of the Simple Log Service project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-project</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The name of the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

    }

}
