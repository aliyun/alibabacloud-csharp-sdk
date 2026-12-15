// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalShrinkRequest : TeaModel {
        /// <summary>
        /// <para>传输使用 Base64，解码后的原始文件为 1 字节至 50 MiB。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

    }

}
