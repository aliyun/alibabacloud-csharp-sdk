// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class KdtreeOption : TeaModel {
        /// <summary>
        /// <para>The compression level. Valid values: 0 to 10. A larger value indicates better detail effects and a higher compression ratio.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("CompressionLevel")]
        [Validation(Required=false)]
        public int? CompressionLevel { get; set; }

        /// <summary>
        /// <para>The library name. Currently, Kdtree only supports draco. Default value: draco.</para>
        /// 
        /// <b>Example:</b>
        /// <para>draco</para>
        /// </summary>
        [NameInMap("LibraryName")]
        [Validation(Required=false)]
        public string LibraryName { get; set; }

        /// <summary>
        /// <para>The number of quantization bits. Valid values: 0 to 31. A larger value preserves more details. A value of 0 indicates that vertex compression is not performed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("QuantizationBits")]
        [Validation(Required=false)]
        public int? QuantizationBits { get; set; }

    }

}
