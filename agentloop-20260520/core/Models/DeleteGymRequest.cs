// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class DeleteGymRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to skip the occupancy check before deletion. Default value: false. If there are in-progress tasks or unrestored baselines, a 409 GymInUse error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

    }

}
