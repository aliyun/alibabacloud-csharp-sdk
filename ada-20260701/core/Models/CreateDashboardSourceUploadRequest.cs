// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CreateDashboardSourceUploadRequest : TeaModel {
        /// <summary>
        /// <para>The Object Storage Service (OSS) upload endpoint type. Valid values: <c>PUBLIC</c> (Internet endpoint, default) and <c>VPC</c> (Alibaba Cloud internal VPC endpoint).</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>The exact byte size of the envelope JSON file to be uploaded, in bytes. Valid values: 1 to 2097152 (2 MiB). The actual size of the uploaded file must strictly match this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048</para>
        /// </summary>
        [NameInMap("SizeBytes")]
        [Validation(Required=false)]
        public int? SizeBytes { get; set; }

    }

}
