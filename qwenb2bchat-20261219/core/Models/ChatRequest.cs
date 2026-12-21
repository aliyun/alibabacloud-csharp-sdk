// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261219.Models
{
    public class ChatRequest : TeaModel {
        /// <summary>
        /// <para>Required. Specify requestId, sessionId, and historyOwner. If a fixed application is not bound, you must also specify appId.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatRequestCommunication Communication { get; set; }
        public class ChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>Conditionally required. You can omit this parameter if the credential is bound to a fixed application. If you specify this parameter, the value must match the bound value. This parameter is required if no application is bound. If the credential restricts available applications, specify an authorized application ID. Otherwise, you can customize the name. The value must be a non-empty string of up to 256 UTF-16 code units. It cannot contain leading or trailing whitespace characters or control characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>Optional string. If omitted, no default value is added and the parameter is passed as is. Empty strings are allowed, but null or non-string values are not accepted. Example: customer-service. This parameter is not used as a trusted authentication identity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>Required. GATEWAY indicates that the service manages the history. CLIENT indicates that you provide the history. Ensure session persistence by keeping this value consistent within the same session.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>Required. Use the same value as the X-Request-Id request header. The value must be 1 to 128 characters in length and can contain only letters, digits, periods, underscores, and hyphens. Colons are not allowed. The value cannot start with gw-ingress-.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>Required. Generate the value for the first call and reuse it for subsequent calls in the same session. The value must be 1 to 128 characters in length and can contain only letters, digits, periods, underscores, and hyphens. Colons are not allowed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-session-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>Optional object. If omitted, the user identity remains anonymous. This parameter is not automatically required even if user mapping is configured. Explicit user values are validated based on the credential binding and delegation rules. Other fields are optional context.</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public ChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class ChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>Optional string. The value can contain up to 256 UTF-16 code units. Null is not accepted. Passing an empty string for plain text requests can pass gateway validation. If the current or historical messages contain media, the value must be a non-blank string without control characters when provided. Omit this parameter if it is not used. Example: device-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>You can always omit this parameter. If omitted, the user remains anonymous and user memory is disabled. This parameter is not automatically required even if user mapping is configured. If explicitly provided, the value is validated based on the user binding and delegation rules of the business credential. This is not an Alibaba Cloud UID. The value must be a non-empty string of up to 256 characters and cannot contain leading or trailing whitespace characters or control characters. Example: user-001.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no default value is added. This is the business user IP address declared by the customer and is not used to replace the trusted source IP address identified by the gateway. Empty strings are allowed, but null is not accepted. Example: 192.0.2.10.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no default value is added. Empty strings are allowed, but null is not accepted. Example: Sample user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("userName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

            }

        }

        /// <summary>
        /// <para>Required object. Only messages are accepted. No default value is provided.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatRequestData Data { get; set; }
        public class ChatRequestData : TeaModel {
            /// <summary>
            /// <para>Required non-empty array. For GATEWAY, pass only the user message for the current turn. For CLIENT, you can pass paired user and assistant historical messages first, followed by the user message for the current turn.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatRequestDataMessages> Messages { get; set; }
            public class ChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>Required. For text, you can pass a string directly or use a content block with type=text and fill in the text field. If image input is activated, use a content block with type=image_url and fill in the imageUrl field. Image references can be non-empty strings or objects containing only the url field. The value must be an HTTPS image URL accessible by the service or a complete Base64 data URL. The type=image and the image field with the same name are compatible. For each block, specify only the type and the corresponding content field. The assistant history accepts only text. If file input is activated for the agent in use, provide the file URL according to the integration conventions of the agent. For image examples, see Appendix A.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hello, please tell me about today&quot;s tech news</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>Required. The value can only be user or assistant and is case-sensitive. Both hosting modes must end with the user message for the current turn. Values such as system, tool, unknown roles, or two consecutive user messages are not accepted. The assistant role can only contain text history.</para>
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
        /// <para>Optional. Explicitly specify the Boolean value for responseStreaming. enableThinking controls deep thinking. For standard conversations in the Professional Edition, you can omit medQa and studyQa. The system selects medical Q&amp;A or study tutoring based on the question. Set the corresponding switch to false to disable the capability. Specifying a study agent requires additional authorization.</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public ChatRequestParams Params { get; set; }
        public class ChatRequestParams : TeaModel {
            /// <summary>
            /// <para>Optional. Use the exact string debug_level=DEBUG1 to request debugging and diagnostics. When public diagnostics results are generated, you can read them in data.debug. Fields can be omitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>debug_level=DEBUG1</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>Optional. Use the string true or false. For standard conversations, we recommend that you use the Boolean parameter enableThinking. If both are passed, enableThinking takes precedence.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>Omit this field for standard conversations. If authorized, you can set this parameter to study_qa to specify the study agent. If you are not authorized, an HTTP 403 error and PERMISSION_ERROR are returned. To directly call medical services, use MedicalAgentChat of Qwen Health.</para>
            /// 
            /// <b>Example:</b>
            /// <para>study_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>Optional Boolean value. Controls mixed text and image output when enabled by the selected agent. The gateway retains and passes down this parameter. The default behavior and supported card types follow the agent contract, and no unified default is assumed. Public messages and cards are still parsed based on mimeType and metaData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enableTextImageMixed")]
            [Validation(Required=false)]
            public bool? EnableTextImageMixed { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public int? MaxTokens { get; set; }

            /// <summary>
            /// <para>Optional. If voice output is activated, set this parameter to true to read the answer aloud. Set this parameter to false or omit it to disable audio output.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>Explicitly specify a JSON Boolean value. Set this parameter to false to return a full JSON response, or true to return an SSE stream. If omitted, the service returns an SSE stream if the received Accept header includes text/event-stream or X-DashScope-SSE is set to enable. Otherwise, a full JSON response is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("temperature")]
            [Validation(Required=false)]
            public float? Temperature { get; set; }

            /// <summary>
            /// <para>Optional. The support status, range, default value, and combination constraints are determined by the selected agent. The gateway does not fabricate a unified default value.</para>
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
