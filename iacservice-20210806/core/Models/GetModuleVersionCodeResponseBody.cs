// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class GetModuleVersionCodeResponseBody : TeaModel {
        /// <summary>
        /// <para>The temporary download URL for the archive of the specified template version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>http:xx</para>
        /// </summary>
        [NameInMap("downloadUrl")]
        [Validation(Required=false)]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4759A6CA-4960-53FF-A1B5-AC45D3408994</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
