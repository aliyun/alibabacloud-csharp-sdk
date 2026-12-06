// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alb20200616.Models
{
    public class UpdateAddressIpVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the asynchronous change task. This parameter is returned after an actual change is submitted and can be used to query the task status. If the target version is the same as the current version, no asynchronous task ID is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2829a2c0-47e3-4b52-bed7-ae41c0******</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0D******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
