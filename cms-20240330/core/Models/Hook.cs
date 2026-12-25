// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class Hook : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("debug")]
        [Validation(Required=false)]
        public bool? Debug { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>检查工具调用中的命令是否安全。</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>仅为 true 时执行；未配置时不启用。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>每个 Hook 仅处理一个事件。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ToolStart</para>
        /// </summary>
        [NameInMap("event")]
        [Validation(Required=false)]
        public string Event { get; set; }

        /// <summary>
        /// <para>配置该 Hook 的同步执行、总超时、重试次数和非法返回值处理策略。</para>
        /// </summary>
        [NameInMap("execution")]
        [Validation(Required=false)]
        public HookExecution Execution { get; set; }
        public class HookExecution : TeaModel {
            /// <summary>
            /// <para>重试后 Handler 返回值仍不合法时，按 allow 或 reject 处理。</para>
            /// 
            /// <b>Example:</b>
            /// <para>allow</para>
            /// </summary>
            [NameInMap("failResult")]
            [Validation(Required=false)]
            public string FailResult { get; set; }

            /// <summary>
            /// <para>prompt 类型为提示词，bash 类型为 Bash 脚本，python3 类型为 Python 3 脚本，hint 类型为直接追加到上下文的文本；这四种类型必须提供非空 UTF-8 文本。</para>
            /// 
            /// <b>Example:</b>
            /// <para>检查当前工具调用是否安全。</para>
            /// </summary>
            [NameInMap("instruction")]
            [Validation(Required=false)]
            public string Instruction { get; set; }

            /// <summary>
            /// <para>失败后的额外尝试次数，取值范围为 0–3 次。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("maxRetry")]
            [Validation(Required=false)]
            public long? MaxRetry { get; set; }

            /// <summary>
            /// <para>超时范围为 1–30 秒，该 Hook 的全部尝试与等待共用此超时。</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("timeoutSeconds")]
            [Validation(Required=false)]
            public long? TimeoutSeconds { get; set; }

            /// <summary>
            /// <para>仅支持 prompt、bash、python3 和 hint。</para>
            /// 
            /// <b>Example:</b>
            /// <para>prompt</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>为 true 时，Hook 调用事件不发送给前端，无论是否开启 debug。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("invisible")]
        [Validation(Required=false)]
        public bool? Invisible { get; set; }

        /// <summary>
        /// <para>仅 ToolStart、ToolEnd 按实际工具名称精确匹配，支持 Read、Write、Bash、Edit 等工具名称，不支持通配符；空数组不限制工具，其他事件忽略此字段。</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Read&quot;,&quot;Write&quot;,&quot;Bash&quot;,&quot;Edit&quot;]</para>
        /// </summary>
        [NameInMap("match")]
        [Validation(Required=false)]
        public List<string> Match { get; set; }

        /// <summary>
        /// <para>仅允许数字、英文字母、下划线和连字符，不能为空；同名 Hook 仍按列表顺序独立执行。</para>
        /// 
        /// <b>Example:</b>
        /// <para>command-guard</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>v1</para>
        /// </summary>
        [NameInMap("schemaVersion")]
        [Validation(Required=false)]
        public string SchemaVersion { get; set; }

        /// <summary>
        /// <para>all 表示 Chat 和 Mission；chat 或 mission 表示仅对应场景生效。</para>
        /// 
        /// <b>Example:</b>
        /// <para>all</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

    }

}
