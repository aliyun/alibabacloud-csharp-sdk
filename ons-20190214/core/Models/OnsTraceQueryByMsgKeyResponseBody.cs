// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsTraceQueryByMsgKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the query task. You must call the <a href="https://help.aliyun.com/document_detail/59832.html">OnsTraceGetResult</a> operation with this task ID to obtain the detailed results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>272967562652883649157096685****</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>The ID of the request. This is a common parameter. Each request has a unique ID that you can use to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8654231-122A-4DBD-801F-38E35538****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
