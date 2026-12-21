// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ExportCspmAiReportRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to forcibly re-export the report. Default value: <c>false</c>.</para>
        /// </summary>
        [NameInMap("Force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para>The idempotency key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>export-rpt-202605190001-001</para>
        /// </summary>
        [NameInMap("IdempotentKey")]
        [Validation(Required=false)]
        public string IdempotentKey { get; set; }

        /// <summary>
        /// <para>The task ID of the CSPM AI report.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rpt_202605190001</para>
        /// </summary>
        [NameInMap("ReportId")]
        [Validation(Required=false)]
        public string ReportId { get; set; }

    }

}
