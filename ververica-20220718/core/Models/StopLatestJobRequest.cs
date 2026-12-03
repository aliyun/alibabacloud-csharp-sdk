// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class StopLatestJobRequest : TeaModel {
        /// <summary>
        /// <para>The parameters for stopping the instance.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public StopJobRequestBody Body { get; set; }

    }

}
