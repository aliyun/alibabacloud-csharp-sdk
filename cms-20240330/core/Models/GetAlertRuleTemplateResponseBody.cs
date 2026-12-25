// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAlertRuleTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the queried alert rule template.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public AlertRuleTemplate Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>A83F1C42-6B5E-4D19-9F02-78C0A1B3D5E7</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
