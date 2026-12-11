// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class CreateSatelliteRequest : TeaModel {
        /// <summary>
        /// <para>The description of the environment agent. It cannot exceed 1,024 bytes in length and does not support 4-byte characters such as emojis. Default value: an empty string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Environment agent in the production network</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the environment agent. It cannot be empty or contain only whitespace characters. It cannot exceed 256 bytes in length and does not support 4-byte characters such as emojis.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-network</para>
        /// </summary>
        [NameInMap("satelliteName")]
        [Validation(Required=false)]
        public string SatelliteName { get; set; }

    }

}
