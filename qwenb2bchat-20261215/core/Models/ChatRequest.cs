// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261215.Models
{
    public class ChatRequest : TeaModel {
        /// <summary>
        /// <para>必填。填写 requestId、sessionId 和 historyOwner。未绑定固定应用时还要填写 appId。</para>
        /// </summary>
        [NameInMap("communication")]
        [Validation(Required=false)]
        public ChatRequestCommunication Communication { get; set; }
        public class ChatRequestCommunication : TeaModel {
            /// <summary>
            /// <para>条件必填。凭据已绑定固定应用时可省略，填写时须与绑定值一致。未绑定时必填。若凭据限制了可用应用，请填写已获授权的应用标识，否则可自行命名。使用非空字符串，最长 256 个 UTF-16 代码单元，首尾不能有空白字符，不能含控制字符。</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-app</para>
            /// </summary>
            [NameInMap("appId")]
            [Validation(Required=false)]
            public string AppId { get; set; }

            /// <summary>
            /// <para>可选字符串，省略不补值，原样传递；允许空串，不接受 null 或非字符串。例 customer-service。不作为可信鉴权身份。</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service</para>
            /// </summary>
            [NameInMap("appScene")]
            [Validation(Required=false)]
            public string AppScene { get; set; }

            /// <summary>
            /// <para>必填。GATEWAY 表示服务管理历史，CLIENT 表示您自行提供历史。同一会话保持一致。</para>
            /// 
            /// <b>Example:</b>
            /// <para>GATEWAY</para>
            /// </summary>
            [NameInMap("historyOwner")]
            [Validation(Required=false)]
            public string HistoryOwner { get; set; }

            /// <summary>
            /// <para>必填。与请求头 X-Request-Id 使用同一个值。限 1–128 位英文字母、数字、点、下划线和连字符，不含冒号。不能以 gw-ingress- 开头。</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-example-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>必填。首次调用自行生成，同一会话续聊时复用。限 1–128 位英文字母、数字、点、下划线和连字符，不含冒号。</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat-session-001</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>可选对象，省略用户身份保持匿名，不因配置用户映射而必填。显式用户值按凭据绑定/委托规则校验；其他字段是可选上下文。</para>
            /// </summary>
            [NameInMap("userInfo")]
            [Validation(Required=false)]
            public ChatRequestCommunicationUserInfo UserInfo { get; set; }
            public class ChatRequestCommunicationUserInfo : TeaModel {
                /// <summary>
                /// <para>可选字符串，最多 256 个 UTF-16 代码单元，不接受 null。纯文本请求传空字符串可通过网关校验。如果本轮或历史消息包含媒体，提供时须为非空白且不含控制字符的字符串。不使用时省略。例 device-001。</para>
                /// 
                /// <b>Example:</b>
                /// <para>device-001</para>
                /// </summary>
                [NameInMap("deviceId")]
                [Validation(Required=false)]
                public string DeviceId { get; set; }

                /// <summary>
                /// <para>始终可省略，省略保持匿名且不启用用户记忆；不因配置了用户映射自动变成必填。显式提供按业务凭据的用户绑定/委托规则校验。不是阿里云 UID；非空、最长256字符、无首尾空白或控制字符。例 user-001。</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>可选字符串，省略不补值；客户声明的业务用户 IP，不用于替代网关识别的可信来源 IP。允许空串，不接受 null。例 192.0.2.10。</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10</para>
                /// </summary>
                [NameInMap("userIp")]
                [Validation(Required=false)]
                public string UserIp { get; set; }

                /// <summary>
                /// <para>可选字符串，省略不补值；允许空串，不接受 null。例 示例用户。</para>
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
        /// <para>必填对象，仅接受 messages。没有默认值。</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChatRequestData Data { get; set; }
        public class ChatRequestData : TeaModel {
            /// <summary>
            /// <para>必填非空数组。GATEWAY 每轮只传本轮 user 消息。CLIENT 可先传成对的 user 和 assistant 历史消息，再附本轮 user 消息。</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<ChatRequestDataMessages> Messages { get; set; }
            public class ChatRequestDataMessages : TeaModel {
                /// <summary>
                /// <para>必填。文本可直接传字符串，也可使用 type=text 的内容块并填写 text。已开通图片输入时，使用 type=image_url 的内容块并填写 imageUrl。图片引用可用非空字符串或仅含 url 的对象，取值为服务可访问的 HTTPS 图片地址或完整 Base64 Data URL。兼容 type=image 和同名 image 字段。每块只填写 type 和对应的内容字段，assistant 历史仅接受文本。已确认所用 Agent 开通文件输入时，按该 Agent 的接入约定提供文件 URL。图片示例见附录 A。</para>
                /// 
                /// <b>Example:</b>
                /// <para>你好，请介绍一下今天的科技新闻。</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public object Content { get; set; }

                /// <summary>
                /// <para>必填，仅 user 或 assistant，区分大小写。两种托管模式都以本轮 user 结尾；不接受 system、tool、未知角色或连续两条 user。assistant 只能是文本历史。</para>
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
        /// <para>可选。建议显式填写布尔值 responseStreaming。enableThinking 控制深度思考。专业版普通对话可省略 medQa 和 studyQa，系统根据问题选择医疗问答或学习辅导。将对应开关设为 false 可关闭该能力。指定学习 Agent 需另获授权。</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public ChatRequestParams Params { get; set; }
        public class ChatRequestParams : TeaModel {
            /// <summary>
            /// <para>可选。使用精确字符串 debug_level=DEBUG1 请求联调诊断。公开诊断结果产生时可在 data.debug 中读取，字段允许缺省。</para>
            /// 
            /// <b>Example:</b>
            /// <para>debug_level=DEBUG1</para>
            /// </summary>
            [NameInMap("debug")]
            [Validation(Required=false)]
            public object Debug { get; set; }

            /// <summary>
            /// <para>可选。使用字符串 &quot;true&quot; 或 &quot;false&quot;。普通对话推荐使用布尔参数 enableThinking，同时传入时以 enableThinking 为准。</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("deepthink")]
            [Validation(Required=false)]
            public string Deepthink { get; set; }

            /// <summary>
            /// <para>普通对话省略此字段。如已获授权，可填 study_qa 指定学习 Agent。未获授权时返回 HTTP 403 和 PERMISSION_ERROR。直接调用医疗服务请使用千问健康的 MedicalAgentChat。</para>
            /// 
            /// <b>Example:</b>
            /// <para>study_qa</para>
            /// </summary>
            [NameInMap("directAgent")]
            [Validation(Required=false)]
            public string DirectAgent { get; set; }

            /// <summary>
            /// <para>可选布尔值，所选 Agent 已开放时控制图文混排输出。网关保留并下传；缺省行为与支持的卡片类型按 Agent 契约，不假定统一默认。公开消息和卡片仍按 mimeType/metaData 解析。</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enableTextImageMixed")]
            [Validation(Required=false)]
            public bool? EnableTextImageMixed { get; set; }

            /// <summary>
            /// <para>可选，支持情况、范围、缺省和组合约束由所选 Agent 决定；网关不虚构统一默认。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public int? MaxTokens { get; set; }

            /// <summary>
            /// <para>可选。开通语音输出后，传布尔值 true 朗读回答。传 false 或省略时不请求音频。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("outputAudio")]
            [Validation(Required=false)]
            public bool? OutputAudio { get; set; }

            /// <summary>
            /// <para>建议显式填写 JSON 布尔值。false 返回完整 JSON，true 返回 SSE。省略时，若服务收到的 Accept 包含 text/event-stream 或 X-DashScope-SSE 为 enable，则返回 SSE，否则返回完整 JSON。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("responseStreaming")]
            [Validation(Required=false)]
            public bool? ResponseStreaming { get; set; }

            /// <summary>
            /// <para>可选，支持情况、范围、缺省和组合约束由所选 Agent 决定；网关不虚构统一默认。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.7</para>
            /// </summary>
            [NameInMap("temperature")]
            [Validation(Required=false)]
            public float? Temperature { get; set; }

            /// <summary>
            /// <para>可选，支持情况、范围、缺省和组合约束由所选 Agent 决定；网关不虚构统一默认。</para>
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
