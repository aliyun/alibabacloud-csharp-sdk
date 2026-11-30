// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class AiModel : TeaModel {
        /// <summary>
        /// <para>The comment on the AI model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order prediction model</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The input data structure of the AI model.</para>
        /// </summary>
        [NameInMap("inputSchema")]
        [Validation(Required=false)]
        public Schema InputSchema { get; set; }

        /// <summary>
        /// <para>The name of the AI model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order_prediction</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The configuration items of the AI model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;:&quot;value&quot;}</para>
        /// </summary>
        [NameInMap("options")]
        [Validation(Required=false)]
        public Dictionary<string, string> Options { get; set; }

        /// <summary>
        /// <para>The output data structure of the AI model.</para>
        /// </summary>
        [NameInMap("outputSchema")]
        [Validation(Required=false)]
        public Schema OutputSchema { get; set; }

    }

}
