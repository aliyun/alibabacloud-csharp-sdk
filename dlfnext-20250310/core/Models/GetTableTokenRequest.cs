// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class GetTableTokenRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the access is over the internal network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("isInternal")]
        [Validation(Required=false)]
        public bool? IsInternal { get; set; }

    }

}
