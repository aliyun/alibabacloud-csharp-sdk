// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class WatermarkSpec : TeaModel {
        /// <summary>
        /// <para>The column for the event time property.</para>
        /// 
        /// <b>Example:</b>
        /// <para>time</para>
        /// </summary>
        [NameInMap("column")]
        [Validation(Required=false)]
        public string Column { get; set; }

        /// <summary>
        /// <para>The watermark expression.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INTERVAL &quot;5&quot; SECOND</para>
        /// </summary>
        [NameInMap("watermarkExpression")]
        [Validation(Required=false)]
        public string WatermarkExpression { get; set; }

        /// <summary>
        /// <para>The watermark type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PERIODIC</para>
        /// </summary>
        [NameInMap("watermarkType")]
        [Validation(Required=false)]
        public string WatermarkType { get; set; }

    }

}
