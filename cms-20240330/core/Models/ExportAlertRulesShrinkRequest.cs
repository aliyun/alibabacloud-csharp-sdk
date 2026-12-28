// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ExportAlertRulesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of alert rule IDs to be exported. The query parameter uses a JSON array, and each element is a string.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("alertRuleIds")]
        [Validation(Required=false)]
        public string AlertRuleIdsShrink { get; set; }

        /// <summary>
        /// <para>The export format of the alert rules. The value is case-insensitive. By default, <c>json</c> is used to export rules. If you set this parameter to <c>yaml</c>, an empty list is returned. Other values result in a parameter error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>json</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public string Format { get; set; }

    }

}
