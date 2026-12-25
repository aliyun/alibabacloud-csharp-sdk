// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ApplyAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to execute the operation in the background. A value of <c>true</c> indicates that the operation is submitted for background execution and the initial processing result is immediately returned. A value of <c>false</c> indicates synchronous execution and returns the processing result of the current operation. Default value: <c>false</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("async")]
        [Validation(Required=false)]
        public string Async { get; set; }

        /// <summary>
        /// <para>The call source for delivering the alert rule. For example, <c>health</c> indicates the health business.</para>
        /// 
        /// <b>Example:</b>
        /// <para>health</para>
        /// </summary>
        [NameInMap("bizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The positioning and filtering conditions for the Runbook template, specified as a JSON string. <c>runbookSetName</c> is the required name of the rule set, and <c>runbookDomain</c> is the domain to which the rule set belongs. You can use <c>runbookTemplateName</c> and <c>runbookRuleName</c> to filter templates or rules. When specifying multiple rules, you can use <c>runbookRuleNameList</c>, but a single rule name takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;runbookDomain&quot;:&quot;acs&quot;,&quot;runbookSetName&quot;:&quot;acs.cms.demo.health&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>Specifies the language for the display name, summary, and description of the alert rule. A value of <c>zh</c> indicates Chinese, and a value of <c>en</c> indicates English. Default value: <c>zh</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The source type of the alert rule template. Set this parameter to <c>Runbook</c> when applying a Runbook template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Runbook</para>
        /// </summary>
        [NameInMap("sourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The UUID of the alert rule template. Omit this parameter when applying a template through Runbook.</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

        /// <summary>
        /// <para>The target workspace to which the alert rule template is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-cms-0000000000000000-cn-shanghai</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
