// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Body : TeaModel {
        /// <summary>
        /// <para>The human body boundary object.</para>
        /// </summary>
        [NameInMap("Boundary")]
        [Validation(Required=false)]
        public Boundary Boundary { get; set; }

        /// <summary>
        /// <para>The confidence level of the human body. A higher confidence level indicates greater reliability. A value greater than 0.8 is considered reliable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.82</para>
        /// </summary>
        [NameInMap("Confidence")]
        [Validation(Required=false)]
        public float? Confidence { get; set; }

    }

}
