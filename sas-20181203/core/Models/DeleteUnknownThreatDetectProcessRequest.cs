// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteUnknownThreatDetectProcessRequest : TeaModel {
        /// <summary>
        /// <para>The list of process IDs. This parameter is required. If it is not provided, the service returns InvalidId (HTTP 400) with the error message: Id must not be null idList must not be null!</para>
        /// </summary>
        [NameInMap("ProcessIdList")]
        [Validation(Required=false)]
        public List<string> ProcessIdList { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
