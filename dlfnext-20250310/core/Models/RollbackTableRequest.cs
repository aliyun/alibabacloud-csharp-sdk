// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class RollbackTableRequest : TeaModel {
        /// <summary>
        /// <para>The rollback instance information.</para>
        /// </summary>
        [NameInMap("instant")]
        [Validation(Required=false)]
        public FullInstant Instant { get; set; }

    }

}
