// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsProcessRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the lead. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12321</para>
        /// </summary>
        [NameInMap("LeadsId")]
        [Validation(Required=false)]
        public long? LeadsId { get; set; }

    }

}
