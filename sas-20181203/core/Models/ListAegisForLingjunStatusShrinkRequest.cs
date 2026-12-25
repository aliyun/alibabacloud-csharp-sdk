// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAegisForLingjunStatusShrinkRequest : TeaModel {
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of UUIDs that uniquely identify Lingjun bare metal instances.</para>
        /// <para>This parameter is required. If this parameter is not provided, the service returns an HTTP 400 fault with the error message &quot;illegal parameter, param is uuids&quot;.</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string UuidsShrink { get; set; }

    }

}
