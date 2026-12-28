// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class ReportSyntheticFileUploadedResponseBody : TeaModel {
        /// <summary>
        /// <para>The report result of the CA certificate file for site monitoring. A value of <c>true</c> indicates that the uploaded file passed the check and was stored and registered. A value of <c>false</c> indicates that the file check, storage, or registration failed.</para>
        /// </summary>
        [NameInMap("FileReportResult")]
        [Validation(Required=false)]
        public bool? FileReportResult { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>5C772A91-3F6E-4D2B-8AE7-49C196027F33</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
