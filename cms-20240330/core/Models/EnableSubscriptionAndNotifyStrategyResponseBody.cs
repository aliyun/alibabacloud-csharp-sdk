// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableSubscriptionAndNotifyStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>a5197a2c-3b8e-41d6-9f2c-6a907f34b528</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the enable operation was successful. A value of <c>true</c> indicates success, and a value of <c>false</c> indicates failure.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The ID of the subscription and notification policy enabled in this request, which is the same as the <c>uuid</c> in the request path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4f9c63bd08da4ec4b6ee1df0a9b7c152</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
