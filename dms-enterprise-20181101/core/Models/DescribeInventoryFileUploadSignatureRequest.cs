// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class DescribeInventoryFileUploadSignatureRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token for the upload directory. You can pass an inventory task draft ID or a client-generated UUID. If not specified, the server generates a random directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inventory-draft-20260613</para>
        /// </summary>
        [NameInMap("JobToken")]
        [Validation(Required=false)]
        public string JobToken { get; set; }

    }

}
