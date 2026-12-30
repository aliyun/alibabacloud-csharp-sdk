// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateAlertRuleTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The alert rule template information returned upon successful creation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public AlertRuleTemplate Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>A73C8D61-5B24-4FA1-9C62-0B3D5478E21F</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
