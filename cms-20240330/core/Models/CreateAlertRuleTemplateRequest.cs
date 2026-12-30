// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The flat request body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;templateName&quot;:&quot;prometheus-target-down&quot;,&quot;schemaVersion&quot;:&quot;v2&quot;,&quot;ruleConfigs&quot;:&quot;{&quot;datasourceConfig&quot;:{&quot;type&quot;:&quot;PROMETHEUS&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;},&quot;queryConfig&quot;:{&quot;type&quot;:&quot;PROMETHEUS_SINGLE_QUERY&quot;,&quot;expr&quot;:&quot;up == 0&quot;}}&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The business source (monitoring type). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CI: CloudInsight.</description></item>
        /// <item><description>CMS_ENT: Hybrid Cloud Monitoring.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CMS_ENT</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The structured request body.</para>
        /// </summary>
        [NameInMap("templateBody")]
        [Validation(Required=false)]
        public AlertRuleTemplateBody TemplateBody { get; set; }

    }

}
