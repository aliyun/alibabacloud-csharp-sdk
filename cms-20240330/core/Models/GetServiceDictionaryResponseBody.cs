// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetServiceDictionaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The dictionary query result. The outer key is the application ID (PID), the inner key is the dictionary code, and the inner value is the text corresponding to the code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;app1&quot;:{&quot;exc1&quot;:&quot;NullPointerException&quot;}}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public Dictionary<string, object> Data { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the request ID to locate and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7c23e9a4-cd4b-4d9d-8fef-83d628fdc5a1</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
