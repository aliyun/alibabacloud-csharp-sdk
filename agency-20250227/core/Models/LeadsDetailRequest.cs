// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsDetailRequest : TeaModel {
        /// <summary>
        /// <para>The lead ID.</para>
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
