// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CompleteProtectedOriginalUploadShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The original document information. You must use the same asset ID, file size, and checksum as those used when uploading the chunks.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

    }

}
