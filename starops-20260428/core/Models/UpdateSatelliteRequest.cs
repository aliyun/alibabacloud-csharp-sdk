// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class UpdateSatelliteRequest : TeaModel {
        /// <summary>
        /// <para>The new description. If this parameter is not passed, the original value is retained. If an empty string is passed, the description is cleared. It cannot exceed 1,024 bytes in size and does not support 4-byte characters such as emojis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Environment agent in the production network</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The new name of the environment agent. If this parameter is not passed, the original value is retained. If this parameter is passed, it cannot be empty or contain only whitespace characters, cannot exceed 256 bytes in size, and does not support 4-byte characters such as emojis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-network</para>
        /// </summary>
        [NameInMap("satelliteName")]
        [Validation(Required=false)]
        public string SatelliteName { get; set; }

    }

}
