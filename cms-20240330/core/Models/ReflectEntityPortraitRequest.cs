// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ReflectEntityPortraitRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the cognitive dimension for inference. Only one dimension can be specified. Valid values: user_input, infrastructure, compute, workload, delivery, dependency, security, resilience, and observability.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The maximum number of tokens for the answer. Default value: 3000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3000</para>
        /// </summary>
        [NameInMap("maxTokens")]
        [Validation(Required=false)]
        public int? MaxTokens { get; set; }

        /// <summary>
        /// <para>The question for inference.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>What is the auto scaling policy for the node pool of this cluster?</para>
        /// </summary>
        [NameInMap("question")]
        [Validation(Required=false)]
        public string Question { get; set; }

        /// <summary>
        /// <para>The JSON Schema that the answer is required to conform to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;object&quot;,&quot;properties&quot;:{&quot;summary&quot;:{&quot;type&quot;:&quot;string&quot;}}}</para>
        /// </summary>
        [NameInMap("responseSchema")]
        [Validation(Required=false)]
        public Dictionary<string, object> ResponseSchema { get; set; }

    }

}
