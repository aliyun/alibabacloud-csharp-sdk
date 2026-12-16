// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetBatchChangeTableOwnerStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the batch transfer task. This ID is returned after you call SubmitBatchChangeTableOwner to submit a batch transfer. You can use this ID to poll this operation and query the progress.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>524257_openapi-req-abc123</para>
        /// </summary>
        [NameInMap("BatchId")]
        [Validation(Required=false)]
        public string BatchId { get; set; }

    }

}
