// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertRuleTemplateBody : TeaModel {
        /// <summary>
        /// <para>模板描述</para>
        /// 
        /// <b>Example:</b>
        /// <para>CPU 使用率持续高于 80% 的告警模板</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>业务级 key-value 标签，JSON 对象字符串，如 {&quot;env&quot;:&quot;prod&quot;}，缺省为空对象；空串等价于不传</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;prod&quot;}</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public string Labels { get; set; }

        /// <summary>
        /// <para>规则配置，v2 wire JSON 对象字符串，顶层必须包含 datasourceConfig</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;datasourceConfig&quot;:{&quot;type&quot;:&quot;PROMETHEUS&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;},&quot;queryConfig&quot;:{&quot;type&quot;:&quot;PROMQL_QUERY&quot;,&quot;expr&quot;:&quot;up == 0&quot;}}</para>
        /// </summary>
        [NameInMap("ruleConfigs")]
        [Validation(Required=false)]
        public string RuleConfigs { get; set; }

        /// <summary>
        /// <para>场景标签，JSON 数组字符串，如 [&quot;Runbook&quot;]，缺省为空数组；空串等价于不传</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Runbook&quot;]</para>
        /// </summary>
        [NameInMap("scenes")]
        [Validation(Required=false)]
        public string Scenes { get; set; }

        /// <summary>
        /// <para>模板 schema 版本，缺省为 v2；v1 已被后端拒绝</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("schemaVersion")]
        [Validation(Required=false)]
        public string SchemaVersion { get; set; }

        /// <summary>
        /// <para>模板启用状态：1 启用，0 禁用；缺省为 1</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>模板名称</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cpu-high-template</para>
        /// </summary>
        [NameInMap("templateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
