// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Boundary : TeaModel {
        /// <summary>
        /// <para>The height in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("Height")]
        [Validation(Required=false)]
        public long? Height { get; set; }

        /// <summary>
        /// <para>The distance of the vertex X-coordinate from the left edge, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Left")]
        [Validation(Required=false)]
        public long? Left { get; set; }

        /// <summary>
        /// <para>The closed polygon area enclosed by multiple points. This is valid when the boundary describes a polygon box instead of a rectangular box. &gt;Notice: This field and the rectangular area parameters composed of Width, Height, Left, and Top are mutually exclusive. The boundary description can only be a rectangular box or a polygon box, and the specific type matches the shape of the box content.</para>
        /// </summary>
        [NameInMap("Polygon")]
        [Validation(Required=false)]
        public List<PointInt64> Polygon { get; set; }

        /// <summary>
        /// <para>The distance of the vertex Y-coordinate from the top edge, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("Top")]
        [Validation(Required=false)]
        public long? Top { get; set; }

        /// <summary>
        /// <para>The width in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Width")]
        [Validation(Required=false)]
        public long? Width { get; set; }

    }

}
