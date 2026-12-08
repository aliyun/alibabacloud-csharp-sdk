// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetGymRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to read the OSS snapshot and return gym.assets. Default value: false, which indicates that only metadata is read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("includeAssets")]
        [Validation(Required=false)]
        public bool? IncludeAssets { get; set; }

    }

}
