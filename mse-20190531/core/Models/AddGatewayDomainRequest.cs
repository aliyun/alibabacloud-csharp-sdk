// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class AddGatewayDomainRequest : TeaModel {
        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>The content of the CA certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE-----
        /// MIIDSzCCAjOgAwIBAgIUAngAo2mZE3uw2TFdzajHtkDaUqkwDQYJKoZIhvcNAQEL
        /// BQAwNTEhMB8GA1UEAwwYRXhhbXBsZSBEb2N1bWVudGF0aW9uIENBMRAwDgYDVQQK
        /// DAdFeGFtcGxlMB4XDTI2MTEwOTEwNDMwMFoXDTM2MTEwNjEwNDMwMFowNTEhMB8G
        /// A1UEAwwYRXhhbXBsZSBEb2N1bWVudGF0aW9uIENBMRAwDgYDVQQKDAdFeGFtcGxl
        /// MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA6QboIT4iLGkDjP2zqrQH
        /// KlN05Xp3z/XN49XblFonqp3gnc25pPo+E/lwyNUcO3f8mqOd1lOQuPng+1ObmOsA
        /// t1OhrpW/oW+OuFs0sWd154uV9Vuc+YaOX9Mho+Qr8Z2jH8Pycgz5reYQiDRCWtz3
        /// L+f2MUM5kGfYQq3BVvvi1qggl5eP7wWSvyTEq46SJy8uCmCUsdVmXVlJnmS8sW5J
        /// brQtzbQez8Of1xa9qZnjbeC7B8XRJkTcmnK0E/ldUMdxAEeq9wHgRuaQyIuFzGqP
        /// md4BRfIrDhwbtI/vTFhIw1zfjo18nw8A4dAEHVbaRtI+ibSOxJSzZBjNy4qmjchI
        /// JQIDAQABo1MwUTAdBgNVHQ4EFgQULK2QNZfuVGESi84fz1yr8g0kZEkwHwYDVR0j
        /// BBgwFoAULK2QNZfuVGESi84fz1yr8g0kZEkwDwYDVR0TAQH/BAUwAwEB/zANBgkq
        /// hkiG9w0BAQsFAAOCAQEAnht5RsasmZiOeknLWB+/T5uzLNOpy9n3E7Axj3dV/bp0
        /// eG7tLeGgyFwIYZ17Hl9cpLOYuHBshG7TQUP2c+Ji3LWWY8IwGKgf8rNMWVMMNROm
        /// 5IVfJc8wpAt2yY9brtZgxRX1xVVj+/GE9weXcswK4wJo0iXVQLqh6whq8g9NB2QO
        /// sbJtEdXGdHnyZlhodox4ActdIKlQcfa3wagup/1uCU4Zrv1b2T7nep98nJGg2Tza
        /// xGD1IVb97Zs9Z3yhzZBWYgsvk3BEf//MUPKd2gPSvETSIHBQH2kRKbIrBvCZxP1C
        /// cPbbKj9sMRMi0u7g2eRkljl7Pqv2TqKU5UqVh4zWVQ==
        /// -----END CERTIFICATE-----</para>
        /// </summary>
        [NameInMap("CaCertIdentifier")]
        [Validation(Required=false)]
        public string CaCertIdentifier { get; set; }

        /// <summary>
        /// <para>The certificate ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6828169-cn-hangzhou</para>
        /// </summary>
        [NameInMap("CertIdentifier")]
        [Validation(Required=false)]
        public string CertIdentifier { get; set; }

        /// <summary>
        /// <para>The unique ID of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-86575c0bc9f04ecfbacb92b8e392****</para>
        /// </summary>
        [NameInMap("GatewayUniqueId")]
        [Validation(Required=false)]
        public string GatewayUniqueId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable <c>Http2</c>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>open</c>: enables <c>Http2</c>.</description></item>
        /// <item><description><c>close</c>: disables <c>Http2</c>.</description></item>
        /// <item><description><c>globalConfig</c>: uses the global configuration.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>close</para>
        /// </summary>
        [NameInMap("Http2")]
        [Validation(Required=false)]
        public string Http2 { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable mTLS.</para>
        /// </summary>
        [NameInMap("MtlsEnabled")]
        [Validation(Required=false)]
        public bool? MtlsEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable HTTPS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("MustHttps")]
        [Validation(Required=false)]
        public bool? MustHttps { get; set; }

        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test.com</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The protocol type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>HTTP</c></description></item>
        /// <item><description><c>HTTPS</c></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HTTP</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The TLS cipher suite configuration.</para>
        /// </summary>
        [NameInMap("TlsCipherSuitesConfigJSON")]
        [Validation(Required=false)]
        public AddGatewayDomainRequestTlsCipherSuitesConfigJSON TlsCipherSuitesConfigJSON { get; set; }
        public class AddGatewayDomainRequestTlsCipherSuitesConfigJSON : TeaModel {
            /// <summary>
            /// <para>The cipher suite configuration type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEFAULT</para>
            /// </summary>
            [NameInMap("ConfigType")]
            [Validation(Required=false)]
            public string ConfigType { get; set; }

            /// <summary>
            /// <para>The list of cipher suite names.</para>
            /// </summary>
            [NameInMap("TlsCipherSuites")]
            [Validation(Required=false)]
            public List<string> TlsCipherSuites { get; set; }

        }

        /// <summary>
        /// <para>The maximum TLS version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TLS 1.3</para>
        /// </summary>
        [NameInMap("TlsMax")]
        [Validation(Required=false)]
        public string TlsMax { get; set; }

        /// <summary>
        /// <para>The minimum TLS version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TLS 1.0</para>
        /// </summary>
        [NameInMap("TlsMin")]
        [Validation(Required=false)]
        public string TlsMin { get; set; }

    }

}
