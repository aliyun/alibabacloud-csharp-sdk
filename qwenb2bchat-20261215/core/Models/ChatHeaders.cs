// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261215.Models
{
    public class ChatHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>可选。完整 JSON 使用 application/json，流式响应使用 text/event-stream。建议同时显式填写 params.responseStreaming。</para>
        /// 
        /// <b>Example:</b>
        /// <para>application/json</para>
        /// </summary>
        [NameInMap("Accept")]
        [Validation(Required=false)]
        public string Accept { get; set; }

    }

}
