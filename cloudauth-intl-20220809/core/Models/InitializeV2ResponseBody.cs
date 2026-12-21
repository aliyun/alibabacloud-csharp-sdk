// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class InitializeV2ResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>86C40EC3-5940-5F47-995C-BFE90B70E540</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The return result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public InitializeV2ResponseBodyResult Result { get; set; }
        public class InitializeV2ResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The client configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yJ6aW1JZCI6****</para>
            /// </summary>
            [NameInMap("ClientCfg")]
            [Validation(Required=false)]
            public string ClientCfg { get; set; }

            /// <summary>
            /// <para>The standard encryption protocol for authentication.</para>
            /// <remarks>
            /// <para>This field is required when you integrate an H5 web page by using an embedded iframe.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>hksb7ba1b28130d24e015d*********</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The unique identifier of the authentication request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4ab0b***cbde97</para>
            /// </summary>
            [NameInMap("TransactionId")]
            [Validation(Required=false)]
            public string TransactionId { get; set; }

            /// <summary>
            /// <para>The web authentication URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>http****</para>
            /// </summary>
            [NameInMap("TransactionUrl")]
            [Validation(Required=false)]
            public string TransactionUrl { get; set; }

        }

    }

}
