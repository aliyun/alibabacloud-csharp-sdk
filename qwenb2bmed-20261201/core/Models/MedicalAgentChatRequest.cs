// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BMed20261201.Models
{
    public class MedicalAgentChatRequest : TeaModel {
        /// <summary>
        /// <para>必填对象，承载业务请求号、客户会话和历史归属；业务应用/用户身份按凭据规则提供。</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public MedicalAgentChatRequestCommunication Communication { get; set; }
        public class MedicalAgentChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>未绑定固定应用的凭据必填，传入您自定义的非空应用标识（如 my-app）；已配置固定应用绑定的凭据可省略，显式传入时须与绑定值一致。最多 256 个 UTF-16 代码单元，首尾无空白且不含控制字符。</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>可选字符串，省略不补值，原样传递；不作为鉴权身份。</para>
            /// 
            /// <b>Example:</b>
            /// <para>medical-qa</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>每轮必填 GATEWAY 或 CLIENT，区分大小写。GATEWAY 仅传本轮 user；CLIENT 按 user/assistant 成对携带历史并追加本轮 user。同一会话不可中途切换。</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>必填，与请求头 X-Request-Id 完全一致；允许 1 至 128 位字母、数字或 . _ : -，不得使用保留前缀 gw-ingress-。</para>
            /// 
            /// <b>Example:</b>
            /// <para>med-req-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>必填，客户创建的会话 ID，匹配 [A-Za-z0-9._:-]{1,512}。同一会话续聊复用并保持相同身份与 historyOwner。</para>
            /// 
            /// <b>Example:</b>
            /// <para>med-session-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>可选对象，省略用户身份保持匿名；显式提供时按凭据规则校验。</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public MedicalAgentChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class MedicalAgentChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>可选字符串，最多 256 个 UTF-16 代码单元；媒体请求实际填写时须非空白且不含控制字符。</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>可选，非空且最多 256 个 UTF-16 代码单元，首尾无空白且不含控制字符。</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>可选字符串，省略不补值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>可选字符串，省略不补值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>示例用户</para>
                /// </summary>
                [NameInMap("userName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

            }

        }

        /// <summary>
        /// <para>必填对象，仅接受 messages。</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public MedicalAgentChatRequestData Data { get; set; }
        public class MedicalAgentChatRequestData : TeaModel {
            /// <summary>
            /// <para>必填非空数组。GATEWAY 仅传本轮一条 user；CLIENT 按 user/assistant 成对提供历史并追加本轮 user。</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<MedicalAgentChatRequestDataMessages> Messages { get; set; }
            public class MedicalAgentChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>必填。文本可直接传字符串，也可使用 type=text 与 type=image_url 内容块数组（支持 HTTPS 图片 URL 或完整 Base64 Data URL）。</para>
                /// 
                /// <b>Example:</b>
                /// <para>体检报告中的血红蛋白这一项是什么意思？</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>必填，仅 user 或 assistant，区分大小写；最后一条须为本轮 user，assistant 仅支持文本。</para>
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
        /// <para>必填对象，须显式包含 directAgent（med_qa 或已授权的 medical_report）与布尔值 responseStreaming（false 返回完整 JSON，true 返回 SSE）；扩展参数按已开通服务约定填写。</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public MedicalAgentChatRequestParams Params { get; set; }
        public class MedicalAgentChatRequestParams : TeaModel {
            /// <summary>
            /// <para>可选字符串。精确字符串 true 开启深度思考，字符串 false 或省略关闭。JSON 布尔值 true 不会开启深度思考。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>必填字符串，区分大小写且首尾无空白。支持 med_qa（医疗问答）或已授权的 medical_report（体检报告解读）。</para>
            /// 
            /// <b>Example:</b>
            /// <para>med_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>可选 JSON 布尔值。业务已开通 HTTP 音频输出时，true 请求合成音频，false 或省略不主动请求。</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>必填 JSON 布尔值：false 返回一次完整 JSON，true 返回 SSE 流式响应。即使设置了 Accept 或 X-DashScope-SSE，也必须显式传入本字段。</para>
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
