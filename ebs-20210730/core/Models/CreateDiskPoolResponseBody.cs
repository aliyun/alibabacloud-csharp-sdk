// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class CreateDiskPoolResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the disk pool instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dp-xdsssafsda</para>
        /// </summary>
        [NameInMap("DiskPoolId")]
        [Validation(Required=false)]
        public string DiskPoolId { get; set; }

        /// <summary>
        /// <para>The order ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50155660025****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The request ID. This parameter is returned regardless of whether the call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17EE62D8-064E-5404-8B0D-72122478****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
