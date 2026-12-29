// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpUpdateTemplateRuleStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the switch update and rule publishing for the model are successful. A value of true indicates success.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
