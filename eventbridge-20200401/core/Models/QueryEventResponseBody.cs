// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eventbridge20200401.Models
{
    public class QueryEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code. Valid values:</para>
        /// <para>200: The request was successful.</para>
        /// <para>Other values indicate that the request failed. For information about error codes, see Error codes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The content of the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;aliyunaccountid&quot;:&quot;1000000000000000&quot;,&quot;aliyunoriginalaccountid&quot;:&quot;1000000000000000&quot;,&quot;aliyunpublishtime&quot;:&quot;2026-11-30T09:24:46.774Z&quot;,&quot;aliyunregionid&quot;:&quot;cn-hangzhou&quot;,&quot;data&quot;:{&quot;test&quot;:true},&quot;datacontenttype&quot;:&quot;application/json&quot;,&quot;id&quot;:&quot;my-event-evidence-1130&quot;,&quot;source&quot;:&quot;my.test&quot;,&quot;specversion&quot;:&quot;1.0&quot;,&quot;type&quot;:&quot;my.test&quot;}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public Dictionary<string, object> Data { get; set; }

        /// <summary>
        /// <para>The error message that is returned if the request failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EventBusNotExist</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>580A938B-6107-586C-8EC7-F22EEBEDA9E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values: true and false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
