// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class CpuHighAgentStreamResponseRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the input parameters for the high CPU agent service. Convert the standard LLM API input parameter dictionary to a string and pass it in the llmParamString parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;llmParamString&quot;: &quot;{&quot;messages&quot;: [{&quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;Machine i-67890 of User12345 has high CPU usage in the last 2 minutes. Please analyze the cause based on the flame graph information of the last 2 minutes.&quot;}]}&quot;</para>
        /// </summary>
        [NameInMap("llmParamString")]
        [Validation(Required=false)]
        public string LlmParamString { get; set; }

    }

}
