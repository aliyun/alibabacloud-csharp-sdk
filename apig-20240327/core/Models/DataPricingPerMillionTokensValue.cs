// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DataPricingPerMillionTokensValue : TeaModel {
        /// <summary>
        /// <para>The input tokens with a cache miss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public double? Input { get; set; }

        /// <summary>
        /// <para>The credits unit price per million output tokens.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("output")]
        [Validation(Required=false)]
        public double? Output { get; set; }

        /// <summary>
        /// <para>The input tokens with a cache hit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.5</para>
        /// </summary>
        [NameInMap("cachedInput")]
        [Validation(Required=false)]
        public double? CachedInput { get; set; }

    }

}
