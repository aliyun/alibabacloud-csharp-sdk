// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AlterShareReceiversRequest : TeaModel {
        /// <summary>
        /// <para>The list of added receivers.</para>
        /// </summary>
        [NameInMap("addedReceivers")]
        [Validation(Required=false)]
        public List<string> AddedReceivers { get; set; }

        /// <summary>
        /// <para>The list of removed receivers.</para>
        /// </summary>
        [NameInMap("removedReceivers")]
        [Validation(Required=false)]
        public List<string> RemovedReceivers { get; set; }

    }

}
