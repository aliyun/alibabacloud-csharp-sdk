// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertRuleTemplateBody : TeaModel {
        /// <summary>
        /// <para>The template description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alert template for CPU usage consistently exceeding 80%</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Business-level key-value labels, represented as a JSON object string, such as {&quot;env&quot;:&quot;prod&quot;}. The default value is an empty object. An empty string is equivalent to not passing this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;prod&quot;}</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public string Labels { get; set; }

        /// <summary>
        /// <para>Supported only for custom v2 templates. You can specify a resource group when creating a template, which must be confirmed through pre-authentication. If omitted, it is determined by pre-checks. When updating an existing template, you can only omit this parameter or pass the original resource group. To migrate a resource group, use ChangeResourceGroup. You cannot set or modify the resource group through labels.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-example</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The rule configuration, represented as a v2 wire JSON object string. The top level must contain datasourceConfig.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;datasourceConfig&quot;:{&quot;type&quot;:&quot;PROMETHEUS&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;},&quot;queryConfig&quot;:{&quot;type&quot;:&quot;PROMQL_QUERY&quot;,&quot;expr&quot;:&quot;up == 0&quot;}}</para>
        /// </summary>
        [NameInMap("ruleConfigs")]
        [Validation(Required=false)]
        public string RuleConfigs { get; set; }

        /// <summary>
        /// <para>Scenario tags, represented as a JSON array string, such as [&quot;Runbook&quot;]. The default value is an empty array. An empty string is equivalent to not passing this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Runbook&quot;]</para>
        /// </summary>
        [NameInMap("scenes")]
        [Validation(Required=false)]
        public string Scenes { get; set; }

        /// <summary>
        /// <para>The schema version of the template. The default value is v2. v1 is rejected by the backend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("schemaVersion")]
        [Validation(Required=false)]
        public string SchemaVersion { get; set; }

        /// <summary>
        /// <para>The enabling status of the template. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Enabled.</description></item>
        /// <item><description>0: Disabled.
        /// Default value: 1.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>Supported only for custom v2 templates. If omitted, user tags are not additionally replaced. An empty array clears user tags. A non-empty array replaces the entire set of user tags. If a key has different values in tags and labels, a parameter error is returned. A maximum of 20 tags are allowed. The key and value can be up to 64 characters in length. The key cannot be empty, duplicate, start with an underscore (_), or be acs:rm:rgId. Internal tags and resource group fields are not returned as user tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;prod&quot;}]</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

        /// <summary>
        /// <para>The template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cpu-high-template</para>
        /// </summary>
        [NameInMap("templateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
