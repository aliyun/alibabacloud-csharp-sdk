// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BMed20261218.Models
{
    public class MedicalModelInferenceRequest : TeaModel {
        /// <summary>
        /// <para>Required. Specify requestId, sessionId, and historyOwner. If the credential is not bound to a fixed application, you must also specify appId.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public MedicalModelInferenceRequestCommunication Communication { get; set; }
        public class MedicalModelInferenceRequestCommunication : TeaModel {
            /// <summary>
            /// <para>Conditionally required. If the credential is bound to a fixed application, you can omit this parameter. If you specify this parameter, the value must be the same as the bound value. This parameter is required if the credential is not bound to an application. If the credential restricts available applications, specify an authorized application ID. Otherwise, you can specify a custom name. The value must be a non-empty string up to 256 UTF-16 code units in length. It cannot contain leading or trailing whitespace characters or control characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>Optional string. If omitted, no default value is added and the parameter is passed as is. This parameter is not used for authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>medical-qa</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>Required. GATEWAY indicates that the service manages the history. CLIENT indicates that you provide the history. To ensure session persistence, keep the value consistent within the same session.</para>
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
            /// <para>med-model-text-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>Required. Generate the value for the first call and reuse it for subsequent calls in the same session. The value must be 1 to 128 characters in length and can contain only letters, digits, periods, underscores, and hyphens. Colons are not allowed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>med-model-text-001-session</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>Optional object. If omitted, the user identity remains anonymous. If explicitly provided, the value is verified based on the credential rules.</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public MedicalModelInferenceRequestCommunicationUserInfo UserInfo { get; set; }
            public class MedicalModelInferenceRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>Optional string. The value can be up to 256 UTF-16 code units in length. For media requests, the value must be non-empty and cannot contain control characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>Optional. The value must be a non-empty string up to 256 UTF-16 code units in length. It cannot contain leading or trailing whitespace characters or control characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no default value is added.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>Optional string. If omitted, no default value is added.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SampleUser</para>
                /// </summary>
                [NameInMap("userName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

            }

        }

        /// <summary>
        /// <para>Required. Specify an object that contains messages.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public MedicalModelInferenceRequestData Data { get; set; }
        public class MedicalModelInferenceRequestData : TeaModel {
            /// <summary>
            /// <para>Required. Provide a non-empty array of messages in conversation order. Each item must contain role and content. The last message must be the user message for the current turn.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<MedicalModelInferenceRequestDataMessages> Messages { get; set; }
            public class MedicalModelInferenceRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>Required. For initial debugging, you can pass non-empty text. Other content types must meet the authorization and format requirements of the selected service.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>What does the hemoglobin item in the physical examination report mean?</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>Required. Set this parameter to user for the current message. For historical messages, set this parameter to user or assistant in conversation order.</para>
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
        /// <para>Required. Specify modelName. We recommend that you explicitly specify the Boolean value for responseStreaming.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public MedicalModelInferenceRequestParams Params { get; set; }
        public class MedicalModelInferenceRequestParams : TeaModel {
            /// <summary>
            /// <para>Required. Set this parameter to med_qwen4-vl-125 for Plus or qwen3-vl-32-fec7xzpvec for Flash. Select one activated model for each request. The value is case-sensitive and cannot contain leading or trailing whitespace characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>med_qwen4-vl-125</para>
            /// </summary>
            [NameInMap("modelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>Optional. After you enable voice output, set this parameter to the Boolean value true to read the response aloud. If you set this parameter to false or omit it, audio is not requested.</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>We recommend that you explicitly specify a JSON Boolean value. A value of false returns a complete JSON object, and a value of true returns an SSE stream. If omitted, the service returns an SSE stream if the received Accept header contains text/event-stream or X-DashScope-SSE is set to enable. Otherwise, the service returns a complete JSON object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

        }

    }

}
