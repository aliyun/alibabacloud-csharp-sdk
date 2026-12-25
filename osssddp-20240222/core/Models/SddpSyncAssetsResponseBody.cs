// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpSyncAssetsResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the asset synchronization request is accepted. A value of true indicates that the synchronization request has been sent and the assets will be updated subsequently.</para>
        /// </summary>
        [NameInMap("Accepted")]
        [Validation(Required=false)]
        public bool? Accepted { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
