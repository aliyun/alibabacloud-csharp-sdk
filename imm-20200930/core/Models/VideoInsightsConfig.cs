// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class VideoInsightsConfig : TeaModel {
        [NameInMap("Caption")]
        [Validation(Required=false)]
        public VideoInsightsCaptionConfig Caption { get; set; }

        [NameInMap("Label")]
        [Validation(Required=false)]
        public VideoInsightsLabelConfig Label { get; set; }

        [NameInMap("MultiStream")]
        [Validation(Required=false)]
        public VideoInsightsMultiStreamConfig MultiStream { get; set; }

    }

}
