// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DeleteDiskPoolResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of cloud disks in the DiskPool. If the value is greater than 0, the DiskPool cannot be released.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DiskCount")]
        [Validation(Required=false)]
        public long? DiskCount { get; set; }

        /// <summary>
        /// <para>The request ID. This ID is returned regardless of whether the API call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1C00637-AC84-5EFD-89B5-D5CE39F0F2B1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
