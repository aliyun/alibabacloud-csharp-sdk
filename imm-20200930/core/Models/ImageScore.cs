// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class ImageScore : TeaModel {
        /// <summary>
        /// <para>The overall quality score of the image. This score is automatically evaluated by AI and is primarily based on subjective aesthetics. It is affected by multiple factors such as composition, brightness, contrast, color, and clarity. The value ranges from 0 to 1. A higher value indicates better quality.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.736</para>
        /// </summary>
        [NameInMap("OverallQualityScore")]
        [Validation(Required=false)]
        public float? OverallQualityScore { get; set; }

    }

}
