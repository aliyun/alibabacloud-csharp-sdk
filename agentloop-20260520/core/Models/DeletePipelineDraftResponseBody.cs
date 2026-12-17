// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class DeletePipelineDraftResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether a record was actually deleted. A value of true indicates that the record was deleted. A value of false indicates that the draft did not originally exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("deleted")]
        [Validation(Required=false)]
        public bool? Deleted { get; set; }

        /// <summary>
        /// <para>The request ID used to trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-4D4E-8F60-0123456789AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
