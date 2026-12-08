// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetMessagesResponseBodyData> Data { get; set; }
        public class GetMessagesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The reply.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The disk usage of instance rm-bp14as9914vd3**** is 23%, so no expansion is required at this time. If you need to view the detailed configuration or performance monitoring of a specific instance, or perform other operations, let me know</para>
            /// </summary>
            [NameInMap("Answer")]
            [Validation(Required=false)]
            public string Answer { get; set; }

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
            /// <para>The time when the message was created. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1763986004</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The list of events.</para>
            /// </summary>
            [NameInMap("Events")]
            [Validation(Required=false)]
            public List<GetMessagesResponseBodyDataEvents> Events { get; set; }
            public class GetMessagesResponseBodyDataEvents : TeaModel {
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
                /// <para>conversation-example</para>
                /// </summary>
                [NameInMap("ConversationId")]
                [Validation(Required=false)]
                public string ConversationId { get; set; }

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
                /// <para>The message ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>message-example</para>
                /// </summary>
                [NameInMap("MessageId")]
                [Validation(Required=false)]
                public string MessageId { get; set; }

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

                /// <summary>
                /// <para>The content carried by the event. The content varies based on the event type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The user asks about the storage expansion method for instance pgm-example12345678 (PostgreSQL, cn-hangzhou). First retrieve relevant documents, then query the instance configuration.</para>
                /// <para>The current session is in read-only mode, providing only operation instructions without executing changes</para>
                /// </summary>
                [NameInMap("answer")]
                [Validation(Required=false)]
                public string Answer { get; set; }

                /// <summary>
                /// <para>The event type. For example, thinking indicates a thinking event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>thinking</para>
                /// </summary>
                [NameInMap("event")]
                [Validation(Required=false)]
                public string Event { get; set; }

            }

            /// <summary>
            /// <para>The feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>like</para>
            /// </summary>
            [NameInMap("Feedback")]
            [Validation(Required=false)]
            public string Feedback { get; set; }

            /// <summary>
            /// <para>The time when the message generation was completed. The value is a UNIX timestamp in seconds. This field is empty if the generation is not complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767323076</para>
            /// </summary>
            [NameInMap("GenerationFinishedAt")]
            [Validation(Required=false)]
            public string GenerationFinishedAt { get; set; }

            /// <summary>
            /// <para>The time when the message started to be generated. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767323045</para>
            /// </summary>
            [NameInMap("GenerationStartedAt")]
            [Validation(Required=false)]
            public string GenerationStartedAt { get; set; }

            /// <summary>
            /// <para>The message generation status. For example, completed indicates that the generation is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>completed</para>
            /// </summary>
            [NameInMap("GenerationStatus")]
            [Validation(Required=false)]
            public string GenerationStatus { get; set; }

            /// <summary>
            /// <para>The message ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>84dc9f9b-424a-404d-9c36-35e9d000****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The ID of the last sent streaming event. You can use this ID to identify the output progress.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5561345587003-4</para>
            /// </summary>
            [NameInMap("LastSentEntryId")]
            [Validation(Required=false)]
            public string LastSentEntryId { get; set; }

            /// <summary>
            /// <para>The list of attachments associated with this message.</para>
            /// </summary>
            [NameInMap("MessageFiles")]
            [Validation(Required=false)]
            public List<GetMessagesResponseBodyDataMessageFiles> MessageFiles { get; set; }
            public class GetMessagesResponseBodyDataMessageFiles : TeaModel {
                /// <summary>
                /// <para>The ID of the message attachment record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ac6bff58-75b7-43b2-8149-7dcc1c57cf11</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The link used to preview the attachment.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/3493759g.png?x-oss-date=20260102T030405Z&x-oss-expires=723&x-oss-signature-version=OSS4********A256&x-oss-credential=PC******zb&x-oss-signature=">https://example.com/3493759g.png?x-oss-date=20260102T030405Z&amp;x-oss-expires=723&amp;x-oss-signature-version=OSS4********A256&amp;x-oss-credential=PC******zb&amp;x-oss-signature=</a></para>
                /// </summary>
                [NameInMap("PreviewUrl")]
                [Validation(Required=false)]
                public string PreviewUrl { get; set; }

                /// <summary>
                /// <para>The attachment type. For example, image indicates an image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>image</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The uploaded file ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>file-example</para>
                /// </summary>
                [NameInMap("UploadFileId")]
                [Validation(Required=false)]
                public string UploadFileId { get; set; }

            }

            /// <summary>
            /// <para>The query statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>What is the disk usage of instance rm-bp14as9914vd3****, and does it need to be expanded?</para>
            /// </summary>
            [NameInMap("Query")]
            [Validation(Required=false)]
            public string Query { get; set; }

            /// <summary>
            /// <para>The retrieved resources.</para>
            /// </summary>
            [NameInMap("RetrieverResources")]
            [Validation(Required=false)]
            public List<object> RetrieverResources { get; set; }

            /// <summary>
            /// <para>The streaming output ID used during message generation. This field can be empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xa:stream:msg:7f4a9b2c-63de-4e81-9a27-5cb8d103e6f2</para>
            /// </summary>
            [NameInMap("StreamKey")]
            [Validation(Required=false)]
            public string StreamKey { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether there is a next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("HasMore")]
        [Validation(Required=false)]
        public bool? HasMore { get; set; }

        /// <summary>
        /// <para>The maximum number of query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public long? Limit { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FE9C65D7-930F-57A5-A207-8C396329****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
