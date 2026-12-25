// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ExportAlertRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of exported alert rules. Each element is a JSON object that represents a rule. If no rules are found, an empty array is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<object> Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>8d79aa18-21f9-4ff5-a6ec-ca4fd88cb718</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
