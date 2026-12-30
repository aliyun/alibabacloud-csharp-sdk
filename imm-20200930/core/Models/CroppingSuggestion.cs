// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CroppingSuggestion : TeaModel {
        /// <summary>
        /// <para>The aspect ratio for image cropping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2:3</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The cropping boundary information.</para>
        /// </summary>
        [NameInMap("Boundary")]
        [Validation(Required=false)]
        public Boundary Boundary { get; set; }

        /// <summary>
        /// <para>The confidence level. Valid values: 0 to 1, where 0 indicates the lowest confidence and 1 indicates the highest confidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.742</para>
        /// </summary>
        [NameInMap("Confidence")]
        [Validation(Required=false)]
        public float? Confidence { get; set; }

    }

}
