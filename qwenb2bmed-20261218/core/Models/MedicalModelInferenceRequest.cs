// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BMed20261218.Models
{
    public class MedicalModelInferenceRequest : TeaModel {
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
        /// <para>可选字符串，省略不补值，原样传递；不作为鉴权身份。</para>
        /// 
        /// <b>Example:</b>
        /// <para>medical-qa</para>
        /// </summary>
        [NameInMap("appScene")]
        [Validation(Required=false)]
        public string AppScene { get; set; }

        /// <summary>
        /// <para>必填。GATEWAY 表示服务管理历史，CLIENT 表示您自行提供历史。同一会话保持一致。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GATEWAY</para>
        /// </summary>
        [NameInMap("historyOwner")]
        [Validation(Required=false)]
        public string HistoryOwner { get; set; }

        /// <summary>
        /// <para>必填。与请求头 X-Request-Id 使用同一个值。限 1–128 位英文字母、数字、点、下划线和连字符，不含冒号。不能以 gw-ingress- 开头。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>med-model-text-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>必填。首次调用自行生成，同一会话续聊时复用。限 1–128 位英文字母、数字、点、下划线和连字符，不含冒号。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>med-model-text-001-session</para>
        /// </summary>
        [NameInMap("sessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>可选对象，省略用户身份保持匿名；显式提供时按凭据规则校验。</para>
        /// </summary>
        [NameInMap("userInfo")]
        [Validation(Required=false)]
        public MedicalModelInferenceRequestUserInfo UserInfo { get; set; }
        public class MedicalModelInferenceRequestUserInfo : TeaModel {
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

        /// <summary>
        /// <para>必填。按对话顺序提供非空消息数组，每项包含 role 和 content，最后一条为本轮 user 消息。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("messages")]
        [Validation(Required=false)]
        public List<MedicalModelInferenceRequestMessages> Messages { get; set; }
        public class MedicalModelInferenceRequestMessages : TeaModel {
            /// <summary>
            /// <para>必填。首次调试可传非空文本，其他内容类型须符合所选服务的授权和格式要求。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>体检报告中的血红蛋白这一项是什么意思？</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public object Content { get; set; }

            /// <summary>
            /// <para>必填。本轮消息填 user，历史消息按对话顺序填写 user 或 assistant。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

        }

        /// <summary>
        /// <para>必填。Plus 填 med_qwen4-vl-125，Flash 填 qwen3-vl-32-fec7xzpvec。每次请求选择一个已开通的模型。取值区分大小写，首尾不能有空白字符。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>med_qwen4-vl-125</para>
        /// </summary>
        [NameInMap("modelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>可选。开通语音输出后，传布尔值 true 朗读回答。传 false 或省略时不请求音频。</para>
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

    }

}
