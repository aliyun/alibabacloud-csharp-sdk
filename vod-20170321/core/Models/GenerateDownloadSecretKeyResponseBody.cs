// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class GenerateDownloadSecretKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The generated secure download key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3f8a1c9d7b2e4a6f05c8d91b7e3a2f60</para>
        /// </summary>
        [NameInMap("AppEncryptKey")]
        [Validation(Required=false)]
        public string AppEncryptKey { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E99B9BAD-7F9D-552B-A689-B72E92EA040E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
