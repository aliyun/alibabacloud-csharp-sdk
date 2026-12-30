// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class PointInt64 : TeaModel {
        /// <summary>
        /// <para>The distance of the vertex X-coordinate from the left edge, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("X")]
        [Validation(Required=false)]
        public long? X { get; set; }

        /// <summary>
        /// <para>The distance of the vertex Y-coordinate from the top edge, in pixels (px).</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Y")]
        [Validation(Required=false)]
        public long? Y { get; set; }

    }

}
