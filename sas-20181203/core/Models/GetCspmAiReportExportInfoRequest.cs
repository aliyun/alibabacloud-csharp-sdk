// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCspmAiReportExportInfoRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the export task. Obtain the value from the ExportId parameter returned by the ExportCspmAiReport operation. The value is a 32-character hexadecimal string. This parameter is required. If the value is empty, does not exist, or does not belong to the current account, the InvalidParam error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3f5c9d2e7b1486092d4f6a8c0e2b4d6</para>
        /// </summary>
        [NameInMap("ExportId")]
        [Validation(Required=false)]
        public string ExportId { get; set; }

    }

}
