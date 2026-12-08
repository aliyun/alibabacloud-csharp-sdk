// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class GetExportTransferFileRecordsResultResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the export task is complete.</para>
        /// </summary>
        [NameInMap("IsCompleted")]
        [Validation(Required=false)]
        public bool? IsCompleted { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A87DBB05-653A-5E4B-B72B-5F4A1E07****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The URL of the exported result file.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-shanghai.aliyuncs.com/export_folder//export-transferfile-auditlogs.csv">https://example-bucket.oss-cn-shanghai.aliyuncs.com/export_folder//export-transferfile-auditlogs.csv</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

    }

}
