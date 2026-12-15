// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListCnameResponse : TeaModel {
        [NameInMap("headers")]
        [Validation(Required=false)]
        public Dictionary<string, string> Headers { get; set; }

        [NameInMap("statusCode")]
        [Validation(Required=false)]
        public int? StatusCode { get; set; }

        [NameInMap("body")]
        [Validation(Required=false)]
        public List<ListCnameResponseBody> Body { get; set; }
        public class ListCnameResponseBody : TeaModel {
            /// <summary>
            /// <para>The bound custom domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>logs.example.com</para>
            /// </summary>
            [NameInMap("domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The last modification time of the custom domain name configuration. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796702400</para>
            /// </summary>
            [NameInMap("lastModified")]
            [Validation(Required=false)]
            public long? LastModified { get; set; }

            /// <summary>
            /// <para>The domain name binding status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>Enabled</c>: Enabled.</description></item>
            /// <item><description><c>Disabled</c>: Disabled.</description></item>
            /// <item><description><c>Blocked</c>: Blocked.</description></item>
            /// <item><description><c>Forbidden</c>: Forbidden.</description></item>
            /// <item><description><c>Unknown</c>: Unknown.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The metadata object of the hosted HTTPS certificate. This field is not returned if no HTTPS certificate is hosted for the domain name.</para>
            /// </summary>
            [NameInMap("certificate")]
            [Validation(Required=false)]
            public ListCnameResponseBodyCertificate Certificate { get; set; }
            public class ListCnameResponseBodyCertificate : TeaModel {
                /// <summary>
                /// <para>The certificate source type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>CAS</c>: Alibaba Cloud Certificate Management Service.</description></item>
                /// <item><description><c>Upload</c>: Manually uploaded by using OpenAPI.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CAS</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The unique identifier of the certificate in Alibaba Cloud Certificate Management Service. This field is returned only when certificate.type is set to CAS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678-cn-hangzhou</para>
                /// </summary>
                [NameInMap("certIdentifier")]
                [Validation(Required=false)]
                public string CertIdentifier { get; set; }

                /// <summary>
                /// <para>The status of the hosted certificate. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>Enabled</c>: Enabled.</description></item>
                /// <item><description><c>Disabled</c>: Disabled.</description></item>
                /// <item><description><c>Review</c>: Under review.</description></item>
                /// <item><description><c>Unknown</c>: Unknown.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Enabled</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The time when the certificate was hosted for the current custom domain name. The value is a string in GMT format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Tue, 08 Dec 2026 04:10:00 GMT</para>
                /// </summary>
                [NameInMap("creationDate")]
                [Validation(Required=false)]
                public string CreationDate { get; set; }

                /// <summary>
                /// <para>The certificate fingerprint. The value is a colon-separated uppercase hexadecimal string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8C:CD:27:71:22:62:CF:0A:22:3A:2B:14:22:19:9C:19:AF:6A:5F:FE</para>
                /// </summary>
                [NameInMap("fingerprint")]
                [Validation(Required=false)]
                public string Fingerprint { get; set; }

                /// <summary>
                /// <para>The start time of the certificate validity period. The value is a string in GMT format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Mar 7 00:00:00 2026 GMT</para>
                /// </summary>
                [NameInMap("validStartDate")]
                [Validation(Required=false)]
                public string ValidStartDate { get; set; }

                /// <summary>
                /// <para>The end time of the certificate validity period. The value is a string in GMT format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Mar 7 23:59:59 2027 GMT</para>
                /// </summary>
                [NameInMap("validEndDate")]
                [Validation(Required=false)]
                public string ValidEndDate { get; set; }

            }

        }

    }

}
