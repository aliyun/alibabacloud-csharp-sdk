// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMyFocusResourceShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Filters the results by the specified resource types. If this parameter is omitted, all watched resources of the current caller are queried.</para>
        /// </summary>
        [NameInMap("resTypes")]
        [Validation(Required=false)]
        public string ResTypesShrink { get; set; }

    }

}
