// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ClearAIAgentVoiceprintRequest : TeaModel {
        /// <summary>
        /// <para>The voiceprint registration mode. Default value: Explicit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Explicit</para>
        /// </summary>
        [NameInMap("RegistrationMode")]
        [Validation(Required=false)]
        public string RegistrationMode { get; set; }

        /// <summary>
        /// <para>The identity identifier used to uniquely identify a voiceprint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vp_1699123456_8527</para>
        /// </summary>
        [NameInMap("VoiceprintId")]
        [Validation(Required=false)]
        public string VoiceprintId { get; set; }

    }

}
