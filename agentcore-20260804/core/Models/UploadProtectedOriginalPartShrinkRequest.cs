// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalPartShrinkRequest : TeaModel {
        /// <summary>
        /// <para>每片 4 MiB，末片可小于 4 MiB。同一资产 ID 和文件校验值可以乱序上传和重试。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

    }

}
