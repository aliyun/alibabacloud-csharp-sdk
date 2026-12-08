// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ChatMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The answer content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The disk usage of instance rm-bp14as9914vd3**** that you asked about is 23%, so capacity expansion is not required at this time. If you need to view the detailed configuration or performance monitoring of a specific instance, or perform other operations, let me know your specific requirements</para>
        /// </summary>
        [NameInMap("Answer")]
        [Validation(Required=false)]
        public string Answer { get; set; }

        /// <summary>
        /// <para>The tool invocation approval status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pending</para>
        /// </summary>
        [NameInMap("ApprovalStatus")]
        [Validation(Required=false)]
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// <para>The tool invocation ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>call-example</para>
        /// </summary>
        [NameInMap("CallId")]
        [Validation(Required=false)]
        public string CallId { get; set; }

        /// <summary>
        /// <para>The conversation ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9cbbe885-b240-4803-9d15-6781a3fd****</para>
        /// </summary>
        [NameInMap("ConversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1763986004</para>
        /// </summary>
        [NameInMap("CreatedAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The tool invocation description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Search ContextDB records</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MysqlIOException</para>
        /// </summary>
        [NameInMap("Event")]
        [Validation(Required=false)]
        public string Event { get; set; }

        /// <summary>
        /// <para>The message ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60b335ca-124d-4ee1-864b-de554987****</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The message ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oas8pwy2-slxw-sf98-bx83-cb2hkktl****</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

        /// <summary>
        /// <para>The query mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This will be deprecated in the future. You can ignore it</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FE9C65D7-930F-57A5-A207-8C396329****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The tool approval round ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>round-example</para>
        /// </summary>
        [NameInMap("RoundId")]
        [Validation(Required=false)]
        public string RoundId { get; set; }

        /// <summary>
        /// <para>The asynchronous task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01c3d43d-9466-4bd5-8196-4cbbce08****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The tool invocation parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;: &quot;实例磁盘使用率&quot;}</para>
        /// </summary>
        [NameInMap("ToolArguments")]
        [Validation(Required=false)]
        public Dictionary<string, object> ToolArguments { get; set; }

        /// <summary>
        /// <para>The tool name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>contextdb.search</para>
        /// </summary>
        [NameInMap("ToolName")]
        [Validation(Required=false)]
        public string ToolName { get; set; }

    }

}
