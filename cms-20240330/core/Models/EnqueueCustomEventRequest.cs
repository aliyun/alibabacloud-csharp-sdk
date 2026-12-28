// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnqueueCustomEventRequest : TeaModel {
        /// <summary>
        /// <para>The raw event content to report. Use a non-empty JSON object for a single event, or an array of non-empty JSON objects for batch events. Event fields are transformed according to the mapping rules of the selected event integration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;ALERT&quot;,&quot;source&quot;:&quot;regression-test&quot;,&quot;subject&quot;:&quot;Regression test event&quot;,&quot;severity&quot;:&quot;WARNING&quot;,&quot;status&quot;:&quot;OCCURRED&quot;,&quot;data&quot;:{&quot;test&quot;:true}}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the transformed event details. Set this parameter to true to verify the field mapping results of the event integration.</para>
        /// </summary>
        [NameInMap("debug")]
        [Validation(Required=false)]
        public bool? Debug { get; set; }

        /// <summary>
        /// <para>The request signature. Required if a signature key is configured for the event integration. Concatenate the timestamp, a line feed (
        /// ), and the integration signature key in sequence. Calculate the HMAC-SHA256 hash using the key, with the input encoded in UTF-8 and the result encoded in Base64. When appending the signature to the request URL, URL-encode the query parameter value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4kFwVxOoHHd2sIrATw9l4JMkW3XsQiFfCsSIl9PjM7s=</para>
        /// </summary>
        [NameInMap("sign")]
        [Validation(Required=false)]
        public string Sign { get; set; }

        /// <summary>
        /// <para>The timestamp string used for signing. If a signature key is configured for the event integration, pass a timestamp that matches the signature calculation. You can use a Unix timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1798002000000</para>
        /// </summary>
        [NameInMap("timestamp")]
        [Validation(Required=false)]
        public string Timestamp { get; set; }

    }

}
