// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class Row : TeaModel {
        /// <summary>
        /// <para>The list of cells corresponding to each column in the row.</para>
        /// </summary>
        [NameInMap("cells")]
        [Validation(Required=false)]
        public List<Cell> Cells { get; set; }

    }

}
