// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class OCRContents : TeaModel {
        /// <summary>
        /// <para>The boundary.</para>
        /// </summary>
        [NameInMap("Boundary")]
        [Validation(Required=false)]
        public Boundary Boundary { get; set; }

        /// <summary>
        /// <para>The confidence level of the text. Valid values range from 0 (lowest confidence) to 1 (highest confidence).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.8254936695098877</para>
        /// </summary>
        [NameInMap("Confidence")]
        [Validation(Required=false)]
        public float? Confidence { get; set; }

        /// <summary>
        /// <para>The text content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Welcome to Intelligent Media Management</para>
        /// </summary>
        [NameInMap("Contents")]
        [Validation(Required=false)]
        public string Contents { get; set; }

        /// <summary>
        /// <para>The language in BCP 47 format. This parameter is not supported in the current version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-hans</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

    }

}
