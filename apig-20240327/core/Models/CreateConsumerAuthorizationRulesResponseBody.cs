// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateConsumerAuthorizationRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. If the request is successful, Ok is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data, which contains the list of IDs of the newly created consumer authorization rules.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateConsumerAuthorizationRulesResponseBodyData Data { get; set; }
        public class CreateConsumerAuthorizationRulesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of consumer authorization rule IDs.</para>
            /// </summary>
            [NameInMap("consumerAuthorizationRuleIds")]
            [Validation(Required=false)]
            public List<string> ConsumerAuthorizationRuleIds { get; set; }

        }

        /// <summary>
        /// <para>The response message, which describes the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3ACFC7A7-45A9-58CF-B2D5-765B60254695</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
