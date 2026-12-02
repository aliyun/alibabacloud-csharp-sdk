// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRcsSignMenuByVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The details returned when access is denied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code of the request. A value of OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data, which includes <c>MenuContent</c> (the menu content in JSON format).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;MenuContent&quot;: &quot;{\n  &quot;menu&quot;: {\n    &quot;entries&quot;: [\n      {\n        &quot;reply&quot;: {\n          &quot;displayText&quot;: &quot;Business consultation&quot;,\n          &quot;postback&quot;: { &quot;data&quot;: &quot;e1f2a3b4-c5d6-7890-ef12-345678901234&quot; }\n        }\n      },\n      {\n        &quot;menu&quot;: {\n          &quot;displayText&quot;: &quot;More services&quot;,\n          &quot;entries&quot;: [\n            {\n              &quot;reply&quot;: {\n                &quot;displayText&quot;: &quot;Plan query&quot;,\n                &quot;postback&quot;: { &quot;data&quot;: &quot;f2a3b4c5-d6e7-8901-f234-567890123456&quot; }\n              }\n            }\n          ]\n        }\n      }\n    ]\n  }\n}&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public Dictionary<string, object> Data { get; set; }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A90E4451-FED7-49D2-87C8-00700A8C4D0D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call is successful.</description></item>
        /// <item><description><b>false</b>: The call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
