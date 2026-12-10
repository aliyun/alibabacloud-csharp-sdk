// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class RenderAlertMetricShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The filter condition values.</para>
        /// </summary>
        [NameInMap("filterValues")]
        [Validation(Required=false)]
        public string FilterValuesShrink { get; set; }

        /// <summary>
        /// <para>The actual values of the parameters. This parameter is required if user input is involved, such as INPUT_PARAM or SELECT_PARAM types. Read-only text parameters of the TEXT_PARAM type do not need to be provided.</para>
        /// </summary>
        [NameInMap("paramValues")]
        [Validation(Required=false)]
        public string ParamValuesShrink { get; set; }

    }

}
