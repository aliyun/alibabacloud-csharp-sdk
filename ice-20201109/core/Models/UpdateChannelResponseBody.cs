// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateChannelResponseBody : TeaModel {
        /// <summary>
        /// <para>The channel information.</para>
        /// </summary>
        [NameInMap("Channel")]
        [Validation(Required=false)]
        public ChannelAssemblyChannel Channel { get; set; }

        /// <summary>
        /// <para><b>The request ID.</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx-xxxx-xxxxx-xxxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
