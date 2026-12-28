// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class ActiveContactChannelResponseBody : TeaModel {
        /// <summary>
        /// <para>The business result code of the activation request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the processing result for the activation request. This field may be omitted if the activation is successful. The example only illustrates the meaning of success, and the actual text is subject to the response. Use the Success field to determine whether the activation was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to track the processing status of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-5E6F-4789-8ABC-0123456789AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the activation was successful. A value of <c>true</c> indicates success.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
