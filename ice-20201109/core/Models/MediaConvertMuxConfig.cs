// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class MediaConvertMuxConfig : TeaModel {
        /// <summary>
        /// <para>The segment configuration field. For more information, see the Segment details.</para>
        /// <para>This parameter takes effect only when Container is set to m3u8, hls-fmp4, mpd, or cmaf.</para>
        /// </summary>
        [NameInMap("Segment")]
        [Validation(Required=false)]
        public MediaConvertSegment Segment { get; set; }

    }

}
