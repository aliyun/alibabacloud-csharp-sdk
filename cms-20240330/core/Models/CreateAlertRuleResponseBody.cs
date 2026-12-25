// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateAlertRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique ID of the newly created alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a809e3c7-5db6-451a-80f8-bd0f07cf84a2</para>
        /// </summary>
        [NameInMap("alertRuleId")]
        [Validation(Required=false)]
        public string AlertRuleId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>3430AE20-AFFF-597C-B553-2DF04B2933AA</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
