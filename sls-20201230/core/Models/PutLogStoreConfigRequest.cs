// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PutLogStoreConfigRequest : TeaModel {
        /// <summary>
        /// <para>The header keys used to extract the source IP address when writing to the Logstore. The order of the keys is sensitive, but the case is insensitive. After configuration, you must enable the appendMeta feature of the Logstore to record the source public IP address for the configuration to take effect. The IP address is extracted from the request headers based on the configured keys and added to the log tags.</para>
        /// </summary>
        [NameInMap("clientIpHeaders")]
        [Validation(Required=false)]
        public List<string> ClientIpHeaders { get; set; }

    }

}
