// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class StreamAgentEventsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the event ID after which to start receiving events for breakpoint resumption. If this parameter is not specified, the reception starts from the beginning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>evt_00***2gh8</para>
        /// </summary>
        [NameInMap("LastEventId")]
        [Validation(Required=false)]
        public string LastEventId { get; set; }

    }

}
