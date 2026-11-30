// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261121.Models
{
    public class ChatRequest : TeaModel {
        /// <summary>
        /// <para>The required object that carries the business request ID, customer session, and history ownership. The business application or user identity is provided according to credential binding or delegation rules. It is not a container for POP system UIDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatRequestCommunication Communication { get; set; }
        public class ChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>The conditionally required field, which depends on the application authorization of the business credentials. It can be omitted for fixed applications. If provided, it must match the bound value. In delegation scenarios, provide it according to the authorization. The identity value must be non-empty, up to 256 characters long, and contain no leading or trailing whitespace or control characters. Example: example-app.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>The optional string. If omitted, no value is added, and it is passed as is. Empty strings are allowed, but null or non-string values are not accepted. Example: customer-service. It is not used as a trusted authentication identity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>The required field for each turn, which must be GATEWAY or CLIENT. It is case-sensitive and has no default value. For GATEWAY, pass only the <c>user</c> message for the current turn. For CLIENT, pass the paired <c>user</c> and <c>assistant</c> history and the <c>user</c> message for the current turn. It cannot be switched after the first determination; otherwise, a 409 error is returned. It can only be placed in communication.historyOwner, not at the top level or in params.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>The required field, which must be exactly the same as X-Request-Id. It must match the pattern [A-Za-z0-9._:-]{1,128} and must not use the gw-ingress- prefix. Example: chat-20261118-001. It is used for correlation and is not an execution deduplication token.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-20261118-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The required field. The session ID created by the customer, which must match the pattern [A-Za-z0-9._:-]{1,512}. Example: conversation-001. Reuse it to continue the conversation in the same session, and keep the same identity and historyOwner. No default value. It is different from the business user ID, order number, or service instance ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>conversation-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The optional object. If omitted, the user identity remains anonymous. It does not become required simply because user mapping is configured. Explicit user values are verified according to credential binding or delegation rules. Other fields are optional context.</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public ChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class ChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>The optional string, up to 256 UTF-16 code units. Null is not accepted. Passing an empty string for plain text requests can pass gateway verification. If the current turn or history messages contain media, it must be a non-blank string without control characters when provided. Omit it when not in use. Example: device-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>This field can always be omitted. If omitted, the user remains anonymous and user memory is not enabled. It does not automatically become required when user mapping is configured. If explicitly provided, it is verified according to the user binding or delegation rules of the business credentials. It is not an Alibaba Cloud UID. It must be non-empty, up to 256 characters long, and contain no leading or trailing whitespace or control characters. Example: user-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>The optional string. If omitted, no value is added. It is the business user IP declared by the customer and is not used to replace the trusted source IP identified by the gateway. Empty strings are allowed, but null is not accepted. Example: 192.0.2.10.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>The optional string. If omitted, no value is added. Empty strings are allowed, but null is not accepted. Example: Sample User.</para>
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
        /// <para>The required object that only accepts messages. No default value.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatRequestData Data { get; set; }
        public class ChatRequestData : TeaModel {
            /// <summary>
            /// <para>The required non-empty array. For GATEWAY, there is exactly one <c>user</c> message for the current turn per round. For CLIENT, there are zero to multiple complete pairs of <c>user</c> and <c>assistant</c> history, followed by the <c>user</c> message for the current turn. The number of history entries is limited by the tenant policy. Each message can only have role and content.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatRequestDataMessages> Messages { get; set; }
            public class ChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>The required field. For text, you can directly pass a string or use a content block with type=text and fill in the text field. When image input is enabled, use a content block with type=image_url and fill in the imageUrl field. Image references can be non-empty strings or objects containing only url. The value must be an HTTPS image URL accessible to the service or a complete Base64 data URL. The compatible type=image and the identically named image field are supported. For each block, fill in only the type and the corresponding content field. The <c>assistant</c> history only accepts text. If you have confirmed that the agent in use has the file input capability enabled, provide the file URL according to the integration conventions of the agent. For image examples, see Appendix A.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hello, please introduce today&quot;s technology news</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>The required field, which can only be user or assistant. It is case-sensitive. Both hosting modes end with the <c>user</c> message for the current turn. system, tool, unknown roles, or two consecutive <c>user</c> messages are not accepted. The <c>assistant</c> history can only contain text.</para>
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
        /// <para>The optional business parameter object, which cannot be null. responseStreaming selects the response format, and historyOwner is filled in communication. Agent extensions forward JSON values and are used only when explicitly agreed upon by the selected agent. The extension types, allowed values, default values, and combination constraints are subject to the integration conventions of the selected agent.</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public ChatRequestParams Params { get; set; }
        public class ChatRequestParams : TeaModel {
            /// <summary>
            /// <para>The optional field. Use the exact string debug_level=DEBUG1 to request joint debugging diagnostics. When public diagnostic results are generated, they can be read in data.debug. Fields are allowed to be missing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>debug_level=DEBUG1</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>The optional string. The exact string true requests deep thinking. The string false or omission uses normal routing. The JSON Boolean value true does not enable deep thinking in the hub. Deep thinking also requires the corresponding capability to be enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>The optional string that selects the agent to use for the current turn. It must be an exact match for the authorization scope. It cannot be null, blank, or contain leading or trailing whitespace characters. If there is no authorization, a 403 DIRECT_AGENT_FORBIDDEN error is returned. Use med_qa for medical Q&amp;A with authorization and study_qa for learning Q&amp;A. If omitted, the default service processing method is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>med_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>The optional Boolean value that controls text-and-image mixed output when enabled by the selected agent. The gateway retains and passes it down. The default behavior and supported card types are subject to the agent contract. Do not assume a unified default. Public messages and cards are still parsed according to mimeType and metaData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enableTextImageMixed")]
            [Validation(Required=false)]
            public bool? EnableTextImageMixed { get; set; }

            /// <summary>
            /// <para>The optional field. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public int? MaxTokens { get; set; }

            /// <summary>
            /// <para>The optional JSON Boolean value. true requests the gateway to read the business response aloud. The HTTP audio resource must be enabled, and the response must contain readable text. false or omission does not request additional speech. The JSON response may contain audioFrames, and SSE may have separate audio events.</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>The optional JSON Boolean value. false returns a complete JSON response at once, and true returns SSE. If omitted, SSE is used if the actual back-to-origin Accept header includes text/event-stream or X-DashScope-SSE is enable. Otherwise, JSON is used. Strings, numbers, and null are all invalid. Explicitly passing a value is recommended.</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

            /// <summary>
            /// <para>The optional field. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("temperature")]
            [Validation(Required=false)]
            public float? Temperature { get; set; }

            /// <summary>
            /// <para>The optional field. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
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
