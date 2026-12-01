// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ChatRequest : TeaModel {
        /// <summary>
        /// <para>Required. An object that carries the business request ID, customer session, and history ownership. The business application or user identity is provided according to the credential binding or delegation rules. It is not a container for POP system UIDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatRequestCommunication Communication { get; set; }
        public class ChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>Conditionally required. It depends on the application authorization of the business credentials. You can omit it for fixed applications. If provided, it must be consistent with the bound value. In delegation scenarios, provide it according to the authorization. The identity value must be non-empty, up to 256 characters long, and contain no leading or trailing whitespace or control characters. Example: example-app.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>Optional. A string. If omitted, no value is added, and it is passed as is. Empty strings are allowed, but null or non-string values are not accepted. Example: customer-service. It is not used as a trusted authentication identity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>Required for each turn. The value must be GATEWAY or CLIENT, and it is case-sensitive. There is no default value. For GATEWAY, pass only the user message for the current turn. For CLIENT, pass paired user and assistant history messages and the user message for the current turn. It cannot be switched after the first determination. Otherwise, a 409 error is returned. It can only be placed in communication.historyOwner, not at the top level or in params.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>Required. It must be exactly the same as X-Request-Id. The format is [A-Za-z0-9._:-]{1,128}. The gw-ingress- prefix is not allowed. Example: chat-20261118-001. It is used for correlation and is not an execution deduplication token.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-20261118-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>Required. The session ID created by the customer, which matches [A-Za-z0-9._:-]{1,512}. Example: conversation-001. Reuse it for continued conversations in the same session, and keep the same identity and historyOwner. There is no default value. It is different from the business user ID, order number, or service instance ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>conversation-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>Optional. An object. If omitted, the user identity remains anonymous. It does not become required simply because user mapping is configured. Explicit user values are verified according to the credential binding or delegation rules. Other fields are optional context.</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public ChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class ChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>Optional. A string of up to 256 UTF-16 code units. Null is not accepted. Passing an empty string for plain text requests can pass the gateway verification. If the current turn or history messages contain media, the provided string must be non-blank and contain no control characters. Omit it when not in use. Example: device-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>You can always omit it. If omitted, the user remains anonymous and user memory is not enabled. It does not automatically become required because user mapping is configured. If explicitly provided, it is verified according to the user binding or delegation rules of the business credentials. It is not an Alibaba Cloud UID. It must be non-empty, up to 256 characters long, and contain no leading or trailing whitespace or control characters. Example: user-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>Optional. A string. If omitted, no value is added. It is the business user IP declared by the customer and is not used to replace the trusted source IP identified by the gateway. Empty strings are allowed, but null is not accepted. Example: 192.0.2.10.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>Optional. A string. If omitted, no value is added. Empty strings are allowed, but null is not accepted. Example: Sample User.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample User</para>
                /// </summary>
                [NameInMap("userName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

            }

        }

        /// <summary>
        /// <para>Required. An object that accepts only messages. There is no default value.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatRequestData Data { get; set; }
        public class ChatRequestData : TeaModel {
            /// <summary>
            /// <para>Required. A non-empty array. For GATEWAY, each turn contains exactly one user message for the current turn. For CLIENT, it contains zero to multiple complete pairs of user and assistant history messages, followed by the user message for the current turn. The number of history messages is limited by the tenant policy. Each message can only have role and content.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatRequestDataMessages> Messages { get; set; }
            public class ChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>Required. For text, you can directly pass a string or use a content block with type=text and fill in text. When image input is enabled, use a content block with type=image_url and fill in imageUrl. Image references can be non-empty strings or objects containing only url. The value must be an HTTPS image URL accessible to the service or a complete Base64 data URL. The compatible type=image and the field with the same name image are supported. For each block, fill in only the type and the corresponding content field. assistant history accepts only text. If you have confirmed that the agent you are using has the file input capability enabled, provide the file URL according to the integration conventions of the agent. For image examples, see Appendix A.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hello, please introduce today&quot;s tech news</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>Required. Only user or assistant is allowed, and it is case-sensitive. Both hosting modes end with the user message for the current turn. system, tool, unknown roles, or two consecutive user messages are not accepted. assistant messages can only contain text history.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("role")]
                [Validation(Required=false)]
                public string Role { get; set; }

            }

        }

        /// <summary>
        /// <para>Optional. A business parameter object. It cannot be null. responseStreaming selects the response format, and historyOwner is filled in communication. Agent extensions forward JSON values and are used only after explicit agreement with the selected agent. The extension types, allowed values, default values, and combination constraints are subject to the integration conventions of the selected agent.</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public ChatRequestParams Params { get; set; }
        public class ChatRequestParams : TeaModel {
            /// <summary>
            /// <para>Optional. Use the exact string debug_level=DEBUG1 to request debugging and diagnostics. When public diagnostic results are generated, you can read them in data.debug. Fields are allowed to be missing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>debug_level=DEBUG1</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>Optional. A string. The exact string true requests deep thinking. The string false or omission uses normal routing. The JSON boolean value true does not enable deep thinking in the hub. Deep thinking also requires the corresponding capability to be enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>Optional. A string of characters that selects the agent to be used for the current turn. It must be an exact match for the scope of authorization. It cannot be null, blank, or contain leading or trailing whitespace. If unauthorized, a 403 DIRECT_AGENT_FORBIDDEN error is returned. For authorized medical Q&amp;A, use med_qa. For study Q&amp;A, use study_qa. If omitted, the default service processing method is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>med_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>Optional. A boolean value that controls the mixed output of text and images when the selected agent has this feature enabled. The gateway retains and passes it down. The default behavior and supported card types are subject to the agent contract. A unified default is not assumed. Public messages and cards are still parsed according to mimeType and metaData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enableTextImageMixed")]
            [Validation(Required=false)]
            public bool? EnableTextImageMixed { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public int? MaxTokens { get; set; }

            /// <summary>
            /// <para>Optional. A JSON boolean value. A value of true requests the gateway to read the business response aloud. The HTTP audio resource must be enabled, and the response must contain readable text. A value of false or omission does not request additional speech. The JSON response may contain audioFrames, and SSE may have separate audio events.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>Optional. A JSON boolean value. A value of false returns a complete JSON response at once, and true returns SSE. If omitted, SSE is used if the actual back-to-origin Accept header contains text/event-stream or X-DashScope-SSE is enable. Otherwise, JSON is used. Strings, numbers, and null are invalid. It is recommended to explicitly pass a value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("temperature")]
            [Validation(Required=false)]
            public float? Temperature { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.8</para>
            /// </summary>
            [NameInMap("topP")]
            [Validation(Required=false)]
            public float? TopP { get; set; }

        }

    }

}
