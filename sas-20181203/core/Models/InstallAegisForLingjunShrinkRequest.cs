// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class InstallAegisForLingjunShrinkRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of UUIDs that uniquely identify the Lingjun bare metal instances.</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string UuidsShrink { get; set; }

    }

}
