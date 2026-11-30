// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class CreateOssUploadRequest : TeaModel {
        /// <summary>
        /// <para>幂等提交键；同一次逻辑请求重试保持不变，新请求换新值。具体必填性见本行。</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>扩展名，按配置白名单校验，可使用 .png / .mp4 等。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("FileExt")]
        [Validation(Required=false)]
        public string FileExt { get; set; }

        /// <summary>
        /// <para>文件名；媒资查询结果中为可下载名称。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>业务用途标记，非空且最长 64 字符；不是 MIME Type 枚举。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("FileType")]
        [Validation(Required=false)]
        public string FileType { get; set; }

    }

}
