// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ImportAlertRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The business response code in the response body. The value is 200 when batch processing results are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The processing results of the current batch import. total is the number of rules processed individually, successCount is the number of successful imports, skippedCount is the number of skipped or failed rules, and results contains the individual processing results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;total&quot;:1,&quot;successCount&quot;:1,&quot;skippedCount&quot;:0,&quot;results&quot;:[{&quot;ruleName&quot;:&quot;[node-alerts] HighCpuUsage&quot;,&quot;ruleId&quot;:&quot;2e3a241a-2b97-4d30-8454-4087ac104a5e&quot;,&quot;errorInfo&quot;:&quot;Imported successfully&quot;,&quot;success&quot;:true}]}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public object Data { get; set; }

        /// <summary>
        /// <para>The error description when the entire batch import fails. An example is the field-level error cause when the rule list is empty, which corresponds to ParameterInvalid (HTTP 400). The final prompt from the gateway may include a prefix. This field is omitted when batch results are returned normally. For the processing description of a single rule, see data.results[].errorInfo.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No rules to import</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>6B175268-4F7A-4C18-9B2A-3D56E259F0C1</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the batch import request successfully returned processing results. When the value is true, you can check data.results[].success to confirm whether each rule was imported successfully.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
