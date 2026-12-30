// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateAlertRuleTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The updated alert rule template.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public AlertRuleTemplate Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>a553bbf8-4899-4532-820a-b2836567659d</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
