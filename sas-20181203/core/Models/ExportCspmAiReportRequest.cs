// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ExportCspmAiReportRequest : TeaModel {
        /// <summary>
        /// <para><b>Specifies whether to forcibly re-export.</b> Default value: <c>false</c>.</para>
        /// </summary>
        [NameInMap("Force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para><b>The idempotency key.</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>export-rpt-202605190001-001</para>
        /// </summary>
        [NameInMap("IdempotentKey")]
        [Validation(Required=false)]
        public string IdempotentKey { get; set; }

        /// <summary>
        /// <para><b>The CSPM AI report task ID.</b></para>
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
