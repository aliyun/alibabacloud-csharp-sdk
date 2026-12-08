// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class MultiModalAsyncCancelRequest : TeaModel {
        /// <summary>
        /// <para>The type of the moderation service. Valid values:
        /// audio_stream_security_check</para>
        /// 
        /// <b>Example:</b>
        /// <para>audio_stream_security_check</para>
        /// </summary>
        [NameInMap("Service")]
        [Validation(Required=false)]
        public string Service { get; set; }

        /// <summary>
        /// <para>The set of parameters required by the moderation service, in JSON string format.</para>
        /// <para>taskId: required. The task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;taskId&quot;:&quot;au_s_xxx&quot;}</para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

    }

}
