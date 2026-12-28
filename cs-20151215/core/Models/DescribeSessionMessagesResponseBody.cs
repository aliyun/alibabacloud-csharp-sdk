// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class DescribeSessionMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of messages. An empty array is returned if no visible messages exist.</para>
        /// </summary>
        [NameInMap("messages")]
        [Validation(Required=false)]
        public List<DescribeSessionMessagesResponseBodyMessages> Messages { get; set; }
        public class DescribeSessionMessagesResponseBodyMessages : TeaModel {
            /// <summary>
            /// <para>The tool calling parameters, returned as a string. This field may be empty if no tool is invoked or the parameters are invisible.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;name&quot;:&quot;example&quot;}</para>
            /// </summary>
            [NameInMap("arguments")]
            [Validation(Required=false)]
            public string Arguments { get; set; }

            /// <summary>
            /// <para>The message body. The content of a tool message may be truncated or hidden.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The cluster status is normal</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>The message ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a3686822-1141-46aa-a6ef-3890894b3ae3</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The reasoning content in the assistant message. This field is empty if no reasoning content is provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The cluster status must be confirmed first</para>
            /// </summary>
            [NameInMap("reasoning_content")]
            [Validation(Required=false)]
            public string ReasoningContent { get; set; }

            /// <summary>
            /// <para>The tool name. This field may be empty for non-tool messages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>skill</para>
            /// </summary>
            [NameInMap("tool_name")]
            [Validation(Required=false)]
            public string ToolName { get; set; }

            /// <summary>
            /// <para>The type of the historical message. A value of human indicates a user message, ai indicates an assistant message, and tool indicates a tool message. The values of this field differ from those of the role field in the messages parameter of the InvokeAgent request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ai</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The pagination token used to query earlier messages. If this field is empty or not returned, no earlier messages exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ==</para>
        /// </summary>
        [NameInMap("next_token")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The session ID, which is the same as the SessionID in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3ab93bc4c0f842f18f12db2ea11cbfa7</para>
        /// </summary>
        [NameInMap("session_id")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

    }

}
