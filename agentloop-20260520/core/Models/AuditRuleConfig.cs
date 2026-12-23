// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class AuditRuleConfig : TeaModel {
        /// <summary>
        /// <para>整条规则的总开关。关闭时保留专属配置。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>空间内唯一且稳定的业务标识。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instruction_risk_detection</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>展示名称，长度为 1～80 个字符。内置规则名称由目录提供。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>指令风险检测</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>服务端维护的版本号，尚未保存的内置规则为 0。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>规则的展示分组。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InstructionSecurity</para>
        /// </summary>
        [NameInMap("ruleGroup")]
        [Validation(Required=false)]
        public string RuleGroup { get; set; }

        /// <summary>
        /// <para>开放的 JSON 对象。成员名、嵌套结构和业务校验由对应规则模块定义，接口按原有层级传递。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sources&quot;:[&quot;user_input&quot;,&quot;tool_result&quot;]}</para>
        /// </summary>
        [NameInMap("ruleJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> RuleJson { get; set; }

        /// <summary>
        /// <para>由服务端返回。builtIn 为内置规则，custom 为自定义规则。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>builtIn</para>
        /// </summary>
        [NameInMap("ruleKind")]
        [Validation(Required=false)]
        public string RuleKind { get; set; }

    }

}
