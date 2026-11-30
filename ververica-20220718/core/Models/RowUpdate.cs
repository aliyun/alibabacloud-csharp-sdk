// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class RowUpdate : TeaModel {
        /// <summary>
        /// <para>The changed row data.</para>
        /// </summary>
        [NameInMap("row")]
        [Validation(Required=false)]
        public Row Row { get; set; }

        /// <summary>
        /// <para>The change type of the row data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ROW_KIND_INSERT</para>
        /// </summary>
        [NameInMap("rowKind")]
        [Validation(Required=false)]
        public string RowKind { get; set; }

    }

}
