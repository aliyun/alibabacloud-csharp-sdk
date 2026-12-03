// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoRemakeRenderJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the unified video remake task. You can use GetVideoRemakeRenderJob to query the progress and obtain the final video.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The tracking identifier for this submission request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-4321-ABCD-123456789012</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
