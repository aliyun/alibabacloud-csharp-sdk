// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteFileDetectCustomEventNameRequest : TeaModel {
        /// <summary>
        /// <para>The list of threat label IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("IdList")]
        [Validation(Required=false)]
        public List<long?> IdList { get; set; }

    }

}
