// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListSmartVoiceGroupsRequest : TeaModel {
        /// <summary>
        /// <para>The voice type. If this parameter is left empty, the voices of small models are returned. Valid values: Cosyvoice: returns the sample voices of the Cosyvoice large model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CosyVoice</para>
        /// </summary>
        [NameInMap("VoiceType")]
        [Validation(Required=false)]
        public string VoiceType { get; set; }

    }

}
