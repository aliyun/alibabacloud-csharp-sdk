// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class AuditRuleConfig : TeaModel {
        /// <summary>
        /// <para>Specifies whether the entire policy is enabled. When disabled, the specific configuration is retained.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The unique and stable business identifier within the workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instruction_risk_detection</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The display name, which must be 1 to 80 characters in length. The names of built-in policies are provided by the folder.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Command risk detection</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The version number maintained by the server. The value is 0 for unsaved built-in policies.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>The display group of the policy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InstructionSecurity</para>
        /// </summary>
        [NameInMap("ruleGroup")]
        [Validation(Required=false)]
        public string RuleGroup { get; set; }

        /// <summary>
        /// <para>The open JSON object. Member names, nested structures, and business validations are defined by the corresponding policy module, and the API transmits them based on the original hierarchy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sources&quot;:[&quot;user_input&quot;,&quot;tool_result&quot;]}</para>
        /// </summary>
        [NameInMap("ruleJson")]
        [Validation(Required=false)]
        public Dictionary<string, object> RuleJson { get; set; }

        /// <summary>
        /// <para>The policy type returned by the server. Valid values: builtIn: built-in policy, custom: custom policy.</para>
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
