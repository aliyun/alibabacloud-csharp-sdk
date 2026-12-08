// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class GetExportTransferFileRecordsResultRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the file transfer record export task to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>63f19b4c-27d0-4e85-b6a2-9cd817e4****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
