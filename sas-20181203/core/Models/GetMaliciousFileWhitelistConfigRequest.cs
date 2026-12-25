// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetMaliciousFileWhitelistConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the whitelist rule for sensitive file alerts in agentless detection.</para>
        /// <remarks>
        /// <para>Note: This parameter is actually required. If it is not provided, the API returns InvalidParam (HTTP 400) with the error message The parameter configId should not be null.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ConfigId")]
        [Validation(Required=false)]
        public long? ConfigId { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
