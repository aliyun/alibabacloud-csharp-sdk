// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The flat request body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;uuid&quot;:&quot;template-fe802a16-663a-4d63-bade-2b2a9908f2f7&quot;,&quot;description&quot;:&quot;CPU usage alert template description&quot;}</para>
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

        /// <summary>
        /// <para>The unique identifier of the custom alert rule template to update. If uuid is also provided in the request body, the value of this query parameter takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-fe802a16-663a-4d63-bade-2b2a9908f2f7</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
