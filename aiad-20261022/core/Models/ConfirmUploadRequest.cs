// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ConfirmUploadRequest : TeaModel {
        /// <summary>
        /// <para>The upload record ID, which can be used to confirm the upload or reference the file.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upl_5811457b1f3949239c7183159b67a2ec</para>
        /// </summary>
        [NameInMap("UploadRecordId")]
        [Validation(Required=false)]
        public string UploadRecordId { get; set; }

    }

}
