// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class MLServiceAnalysisParam : TeaModel {
        /// <summary>
        /// <para>input</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///     &quot;key&quot;: &quot;value&quot;
        /// }]</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public List<Dictionary<string, string>> Input { get; set; }

        /// <summary>
        /// <para>parameter</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;is_struct&quot;:&quot;true&quot;,&quot;use_gpu&quot;:&quot;false&quot;,&quot;max_fields&quot;:&quot;1&quot;}</para>
        /// </summary>
        [NameInMap("parameter")]
        [Validation(Required=false)]
        public Dictionary<string, string> Parameter { get; set; }

    }

}
