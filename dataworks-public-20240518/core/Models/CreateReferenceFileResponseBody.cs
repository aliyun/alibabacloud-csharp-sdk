// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateReferenceFileResponseBody : TeaModel {
        /// <summary>
        /// <para>The BFF response code. The string <c>200</c> indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The reference file for which the upload task has been accepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;FileName&quot;:&quot;knowledge.md&quot;}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateReferenceFileResponseBodyData Data { get; set; }
        public class CreateReferenceFileResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the file for which the upload task has been accepted. You must query the final upload status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>knowledge.md</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

        }

        /// <summary>
        /// <para>The description of the BFF request result. This parameter may be empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000-ABCD-1234</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
