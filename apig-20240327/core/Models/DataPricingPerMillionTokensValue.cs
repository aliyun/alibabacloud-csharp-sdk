// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DataPricingPerMillionTokensValue : TeaModel {
        /// <summary>
        /// <para>The input pricing for cache misses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public double? Input { get; set; }

        /// <summary>
        /// <para>The output pricing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("output")]
        [Validation(Required=false)]
        public double? Output { get; set; }

        /// <summary>
        /// <para>The input pricing for cache hits.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.5</para>
        /// </summary>
        [NameInMap("cachedInput")]
        [Validation(Required=false)]
        public double? CachedInput { get; set; }

    }

}
