// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class WebofficeWatermark : TeaModel {
        /// <summary>
        /// <para>The color and opacity of the text watermark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rgba(192, 192, 192, 0.6)</para>
        /// </summary>
        [NameInMap("FillStyle")]
        [Validation(Required=false)]
        public string FillStyle { get; set; }

        /// <summary>
        /// <para>The font information of the text watermark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bold 20px Serif</para>
        /// </summary>
        [NameInMap("Font")]
        [Validation(Required=false)]
        public string Font { get; set; }

        /// <summary>
        /// <para>The horizontal spacing of the text watermark, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Horizontal")]
        [Validation(Required=false)]
        public long? Horizontal { get; set; }

        /// <summary>
        /// <para>The rotation angle of the text watermark, in radians.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-0.7853982</para>
        /// </summary>
        [NameInMap("Rotate")]
        [Validation(Required=false)]
        public float? Rotate { get; set; }

        /// <summary>
        /// <para>The watermark type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>0: no watermark</para>
        /// </description></item>
        /// <item><description><para>1: text watermark</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public long? Type { get; set; }

        /// <summary>
        /// <para>The text of the text watermark.</para>
        /// <remarks>
        /// <para>You can specify this parameter only when Type is set to 1.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public string Value { get; set; }

        /// <summary>
        /// <para>The vertical spacing of the text watermark, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Vertical")]
        [Validation(Required=false)]
        public long? Vertical { get; set; }

    }

}
