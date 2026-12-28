// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ApplyAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to execute the task in the background. A value of <c>true</c> indicates that the task is submitted for background execution and the initial processing result is returned immediately. A value of <c>false</c> indicates synchronous execution and returns the current processing result. Default value: <c>false</c>.</para>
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
        /// <para>The location and filtering conditions for the Runbook template, provided as a JSON string. <c>runbookSetName</c> is the required rule set name, and <c>runbookDomain</c> is the domain of the rule set. You can use <c>runbookTemplateName</c> and <c>runbookRuleName</c> to filter templates or rules. To specify multiple rules, use <c>runbookRuleNameList</c>. A single rule name takes precedence over the list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;runbookDomain&quot;:&quot;acs&quot;,&quot;runbookSetName&quot;:&quot;acs.cms.demo.health&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The language used for the display name, summary, and description of the alert rule. Valid values: <c>zh</c> for Chinese and <c>en</c> for English. Default value: <c>zh</c>.</para>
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
