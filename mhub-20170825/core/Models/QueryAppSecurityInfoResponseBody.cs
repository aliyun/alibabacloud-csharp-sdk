// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class QueryAppSecurityInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The security information of the application.</para>
        /// </summary>
        [NameInMap("AppSecurityInfo")]
        [Validation(Required=false)]
        public QueryAppSecurityInfoResponseBodyAppSecurityInfo AppSecurityInfo { get; set; }
        public class QueryAppSecurityInfoResponseBodyAppSecurityInfo : TeaModel {
            /// <summary>
            /// <para>The AppKey of the application, which uniquely identifies the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("AppKey")]
            [Validation(Required=false)]
            public string AppKey { get; set; }

            /// <summary>
            /// <para>The AppSecret of the application, which is used for signature authentication in API requests.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc123abc123</para>
            /// </summary>
            [NameInMap("AppSecret")]
            [Validation(Required=false)]
            public string AppSecret { get; set; }

            /// <summary>
            /// <para>The extended security configuration information of the application.</para>
            /// </summary>
            [NameInMap("ExtConfig")]
            [Validation(Required=false)]
            public QueryAppSecurityInfoResponseBodyAppSecurityInfoExtConfig ExtConfig { get; set; }
            public class QueryAppSecurityInfoResponseBodyAppSecurityInfoExtConfig : TeaModel {
                /// <summary>
                /// <para>The RSA public key used by the remote log service for log encryption.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCoWtUqVpUj0ked9Gs+nM9cem2TKoW4hARfuUX3L2vH3mMaMLPkWpEhJeKBoxBaE6p5JFICOPfFuVNDrpdyEmzYj62+gI54MLi2efh2iz/Y+MhrhpjD40Yyk8rChwDwVv4HL8S04W4v1kh+dKHmHc8Pns2+aPdsdB4TPjSGjhiwhQIDAQAB</para>
                /// </summary>
                [NameInMap("TlogRsaSecret")]
                [Validation(Required=false)]
                public string TlogRsaSecret { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>126D4DDD-05A5-49B1-B18C-39C4A929BFB2</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
