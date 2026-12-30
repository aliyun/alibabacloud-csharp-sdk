// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Label : TeaModel {
        /// <summary>
        /// <para>The centrality score of the label, which indicates whether the label represents the main subject in the image. Valid values: 0 to 1. A higher value indicates a higher confidence that the label represents the main subject of the image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.877</para>
        /// </summary>
        [NameInMap("CentricScore")]
        [Validation(Required=false)]
        public float? CentricScore { get; set; }

        /// <summary>
        /// <para>The event clips.</para>
        /// </summary>
        [NameInMap("Clips")]
        [Validation(Required=false)]
        public List<Clip> Clips { get; set; }

        /// <summary>
        /// <para>The label alias.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Seat</para>
        /// </summary>
        [NameInMap("LabelAlias")]
        [Validation(Required=false)]
        public string LabelAlias { get; set; }

        /// <summary>
        /// <para>The confidence level of the label. Valid values: 0 (lowest confidence) to 1 (highest confidence).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.95</para>
        /// </summary>
        [NameInMap("LabelConfidence")]
        [Validation(Required=false)]
        public float? LabelConfidence { get; set; }

        /// <summary>
        /// <para>The label level. Valid values: 1, 2, and 3, which indicate the first-level, second-level, and third-level labels, respectively.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("LabelLevel")]
        [Validation(Required=false)]
        public long? LabelLevel { get; set; }

        /// <summary>
        /// <para>The label name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Chair</para>
        /// </summary>
        [NameInMap("LabelName")]
        [Validation(Required=false)]
        public string LabelName { get; set; }

        /// <summary>
        /// <para>The language of the label, in BCP 47 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-Hans</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The parent label name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Furniture</para>
        /// </summary>
        [NameInMap("ParentLabelName")]
        [Validation(Required=false)]
        public string ParentLabelName { get; set; }

    }

}
