// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Boundary : TeaModel {
        /// <summary>
        /// <para>Height</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("Height")]
        [Validation(Required=false)]
        public long? Height { get; set; }

        /// <summary>
        /// <para>Left</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Left")]
        [Validation(Required=false)]
        public long? Left { get; set; }

        /// <summary>
        /// <para>The polygon coordinate list.</para>
        /// </summary>
        [NameInMap("Polygon")]
        [Validation(Required=false)]
        public List<PointInt64> Polygon { get; set; }

        /// <summary>
        /// <para>Top</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("Top")]
        [Validation(Required=false)]
        public long? Top { get; set; }

        /// <summary>
        /// <para>Width</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Width")]
        [Validation(Required=false)]
        public long? Width { get; set; }

    }

}
