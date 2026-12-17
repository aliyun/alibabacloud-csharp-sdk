// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryJobListRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the transcoding jobs.</para>
        /// <list type="bullet">
        /// <item><description>You can specify up to 10 IDs at a time. Separate multiple IDs with commas (,).</description></item>
        /// <item><description>You can obtain the IDs from <b>Job Management</b> in the <a href="https://mps.console.aliyun.com/overview">ApsaraVideo Media Processing console</a> or from the response parameters of the <a href="https://help.aliyun.com/document_detail/29226.html">Submit a transcoding job</a> operation.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the <c>InvalidParameter</c> error code is returned.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>bb558c1cc25b45309aab5be44d19****,d1ce4d3efcb549419193f50f1fcd****</para>
        /// </summary>
        [NameInMap("JobIds")]
        [Validation(Required=false)]
        public string JobIds { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
