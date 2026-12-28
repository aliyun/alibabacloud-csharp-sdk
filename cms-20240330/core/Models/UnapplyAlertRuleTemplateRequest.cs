// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UnapplyAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to execute the operation asynchronously. If you set this parameter to <c>true</c>, the initial result is returned immediately and the cancellation is executed in the background. If you set this parameter to <c>false</c>, the system waits for the processing to complete and returns the result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("async")]
        [Validation(Required=false)]
        public string Async { get; set; }

        /// <summary>
        /// <para>The call source identifier. For the health service, pass <c>health</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>health</para>
        /// </summary>
        [NameInMap("bizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The parameters for canceling the application of a Runbook, passed as a JSON object string. runbookSetName is a required key that indicates the Runbook set name. You can use runbookDomain, runbookTemplateName, and runbookRuleName to limit the scope. When specifying multiple rules, omit runbookRuleName and pass a string array of rule names through runbookRuleNameList.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;runbookSetName&quot;:&quot;demo-runbook&quot;,&quot;runbookTemplateName&quot;:&quot;demo-template&quot;,&quot;runbookRuleName&quot;:&quot;demo-rule&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The request language identifier. <c>zh</c> indicates Chinese, and <c>en</c> indicates English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The source type of the alert rule template. When canceling the application by Runbook, pass <c>Runbook</c> and leave uuid empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Runbook</para>
        /// </summary>
        [NameInMap("sourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The historical identifier of the alert rule template. The method of directly canceling the application by identifier is deprecated. The field example is only used to identify the format of the historical identifier. For current requests, omit uuid, set sourceType to <c>Runbook</c>, and specify the scope of the cancellation through body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-6f3a2d10-9c48-4b7e-8a63-5d2c0e71f924</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

        /// <summary>
        /// <para>The name of the CloudMonitor workspace where the alert rules to be deleted are located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
