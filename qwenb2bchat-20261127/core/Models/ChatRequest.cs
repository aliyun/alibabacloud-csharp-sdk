// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ChatRequest : TeaModel {
        /// <summary>
        /// <para>Required object. Carries the business request ID, customer session, and history ownership. The business application or user identity is provided according to credential binding or delegation rules. It is not a container for POP system UIDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatRequestCommunication Communication { get; set; }
        public class ChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>Conditionally required, depending on the application authorization of the business credentials. Can be omitted for fixed applications. If provided, it must match the bound value. Provided according to authorization in delegation scenarios. The identity value must be non-empty, up to 256 characters, and contain no leading or trailing whitespace or control characters. Example: example-app.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>Optional string. If omitted, no value is added and it is passed as is. Empty strings are allowed, but null or non-strings are not accepted. Example: customer-service. Not used as a trusted authentication identity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>Required for each turn. GATEWAY or CLIENT, case-sensitive, no default. For GATEWAY, pass only the user message for the current turn. For CLIENT, pass paired user/assistant history and the user message for the current turn. Cannot be switched after the initial determination, otherwise a 409 error is returned. Must be placed in communication.historyOwner, not at the top level or in params.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>Required. Must be exactly the same as X-Request-Id. The format is [A-Za-z0-9._:-]{1,128}. The gw-ingress- prefix is not allowed. Example: chat-20261118-001. Used for correlation, not as an execution deduplication token.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-20261118-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>Required. The session ID created by the customer, matching [A-Za-z0-9._:-]{1,512}, such as conversation-001. Reused when continuing the conversation in the same session, keeping the same identity and historyOwner. No default value. It is different from the business user identifier, order number, or service instance ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>conversation-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>Optional object. If omitted, the user identity remains anonymous. It does not become required simply because user mapping is configured. Explicit user values are validated against credential binding/delegation rules. Other fields are optional context.</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public ChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class ChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>Optional string, up to 256 UTF-16 code units. null is not accepted. Passing an empty string for plain text requests can pass gateway validation. If the current turn or history messages contain media, it must be a non-whitespace string without control characters when provided. Omit if not used. Example: device-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>Can always be omitted. If omitted, the user remains anonymous and user memory is not enabled. It does not automatically become required because user mapping is configured. If explicitly provided, it is validated against the user binding/delegation rules of the business credentials. Not an Alibaba Cloud UID. Must be non-empty, up to 256 characters, and contain no leading or trailing whitespace or control characters. Example: user-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no value is added. The business user IP declared by the customer, not used to replace the trusted source IP identified by the gateway. Empty strings are allowed, but null is not accepted. Example: 192.0.2.10.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no value is added. Empty strings are allowed, but null is not accepted. Example: Sample User.</para>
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
        /// <para>Required object. Only messages is accepted. No default value.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatRequestData Data { get; set; }
        public class ChatRequestData : TeaModel {
            /// <summary>
            /// <para>Required non-empty array. For GATEWAY, exactly one user message for the current turn per round. For CLIENT, zero to multiple complete pairs of user/assistant history, followed by the user message for the current turn. The number of history messages is limited by the tenant policy. Each message can only have role and content.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatRequestDataMessages> Messages { get; set; }
            public class ChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>Required. For text, you can directly pass a string, or use a content block with type=text and fill in text. When image input is enabled, use a content block with type=image_url and fill in imageUrl. Image references can be non-empty strings or objects containing only url, with the value being an HTTPS image URL accessible by the service or a complete Base64 Data URL. Compatible with type=image and the identically named image field. For each block, fill in only the type and the corresponding content field. assistant history only accepts text. If you have confirmed that the agent in use has file input enabled, provide the file URL according to the integration conventions of that agent. For image examples, see Appendix A.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hello, please introduce today&quot;s tech news</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>Required. Only user or assistant, case-sensitive. Both hosting modes end with the user message for the current turn. system, tool, unknown roles, or two consecutive user messages are not accepted. assistant can only be text history.</para>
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
        /// <para>Optional business parameter object, cannot be null. responseStreaming selects the response format, and historyOwner is filled in communication. Agent extensions forward JSON values and are used only after explicit agreement with the selected agent. Extension types, allowed values, default values, and combination constraints are subject to the integration conventions of the selected agent.</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public ChatRequestParams Params { get; set; }
        public class ChatRequestParams : TeaModel {
            /// <summary>
            /// <para>Optional. Use the exact string debug_level=DEBUG1 to request joint debugging and diagnostics. When public diagnostic results are generated, they can be read in data.debug. Fields are allowed to be missing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>debug_level=DEBUG1</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>Optional string. The exact string true requests deep thinking, while the string false or omission uses normal routing. The JSON boolean value true does not enable deep thinking in the hub. Deep thinking also requires the corresponding capability to be enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>Optional string. Selects the agent to use for the current turn, which must be an exact match for the authorization scope. Cannot be null, empty, or contain leading or trailing whitespace characters. Returns 403 DIRECT_AGENT_FORBIDDEN if lacking authorization. Medical Q&amp;A with authorization uses med_qa, and learning Q&amp;A uses study_qa. If omitted, the service default processing method is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>med_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>Optional boolean value. Controls text-image mixed layout output when enabled by the selected agent. The gateway retains and passes it down. Default behavior and supported card types are subject to the agent contract, and no unified default is assumed. Public messages and cards are still parsed according to mimeType/metaData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enableTextImageMixed")]
            [Validation(Required=false)]
            public bool? EnableTextImageMixed { get; set; }

            /// <summary>
            /// <para>Optional. Support, range, default, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public int? MaxTokens { get; set; }

            /// <summary>
            /// <para>Optional JSON boolean value. true requests the gateway to read the business response aloud, requiring HTTP audio resources to be enabled and the response to contain readable text. false or omission does not request additional speech. JSON responses may contain audioFrames, and SSE may have separate audio events.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>Optional JSON boolean value. false returns a single complete JSON, and true returns SSE. If omitted, SSE is used if the actual back-to-origin Accept contains text/event-stream or X-DashScope-SSE is enable; otherwise, JSON is used. Strings, numbers, and null are all invalid. It is recommended to pass the value explicitly.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

            /// <summary>
            /// <para>Optional. Support, range, default, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("temperature")]
            [Validation(Required=false)]
            public float? Temperature { get; set; }

            /// <summary>
            /// <para>Optional. Support, range, default, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default.</para>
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
