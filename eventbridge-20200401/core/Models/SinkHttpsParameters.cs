// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eventbridge20200401.Models
{
    public class SinkHttpsParameters : TeaModel {
        /// <summary>
        /// <para>HTTP Body</para>
        /// </summary>
        [NameInMap("Body")]
        [Validation(Required=false)]
        public SinkHttpsParametersBody Body { get; set; }
        public class SinkHttpsParametersBody : TeaModel {
            /// <summary>
            /// <para>Form</para>
            /// 
            /// <b>Example:</b>
            /// <para>TEMPLATE</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>Template</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;message&quot;:&quot;${message}&quot;}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>Value</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;message&quot;:&quot;$.data.message&quot;}</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The HTTP method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>POST</para>
        /// </summary>
        [NameInMap("Method")]
        [Validation(Required=false)]
        public string Method { get; set; }

        /// <summary>
        /// <para>The network type. Valid values: PrivateNetwork and PublicNetwork.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PublicNetwork</para>
        /// </summary>
        [NameInMap("NetworkType")]
        [Validation(Required=false)]
        public string NetworkType { get; set; }

        /// <summary>
        /// <para>The security group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-a1b2c3d4e5f6g7h8i9j0</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the CA trust certificate. This parameter is required when TLS is enabled. The ID refers to the CA certificate uploaded in Certificate Management Service (CAS). It is used to verify the validity of the HTTPS server certificate and prevent man-in-the-middle attacks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;1234567-cn-hangzhou&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsCaCertId")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsCaCertId TlsCaCertId { get; set; }
        public class SinkHttpsParametersTlsCaCertId : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsCaCertId}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify the ID of the CA certificate in CAS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567-cn-hangzhou</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the client certificate. This parameter is required for mutual TLS (mTLS) authentication. The ID refers to the client certificate uploaded in CAS. After this parameter is configured, mTLS authentication is enabled, and the HTTPS server verifies the identity of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;7654321-cn-hangzhou&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsClientCertId")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsClientCertId TlsClientCertId { get; set; }
        public class SinkHttpsParametersTlsClientCertId : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsClientCertId}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify the ID of the client certificate in CAS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7654321-cn-hangzhou</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable custom TLS configuration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.
        /// If enabled, you can configure one-way or mutual TLS (mTLS) authentication by using TlsCaCertId and TlsClientCertId.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;true&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsEnabled")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsEnabled TlsEnabled { get; set; }
        public class SinkHttpsParametersTlsEnabled : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsEnabled}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify whether to enable TLS. Valid values: true and false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The allowed TLS TLS versions. Separate multiple versions with commas (,). If this parameter is not specified, the default TLS versions of the server are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;TLSv1.2,TLSv1.3&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsProtocols")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsProtocols TlsProtocols { get; set; }
        public class SinkHttpsParametersTlsProtocols : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsProtocols}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify the allowed TLS protocol versions. Separate multiple versions with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>TLSv1.2,TLSv1.3</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The name of the RAM role. This role provides authorization for the event bus EventBridge to read the certificate content in CAS. You must create the role in the Resource Access Management (RAM) console and update the Settings to set the trusted service to the event bus.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;AliyunEventBridgeAccessingCASRole&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsRoleName")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsRoleName TlsRoleName { get; set; }
        public class SinkHttpsParametersTlsRoleName : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsRoleName}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify the name of the RAM role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunEventBridgeAccessingCASRole</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to verify the hostname in the server certificate. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Verified.</description></item>
        /// <item><description>false: Not verified.
        /// Default value: true.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Value&quot;:&quot;true&quot;,&quot;Form&quot;:&quot;CONSTANT&quot;}</para>
        /// </summary>
        [NameInMap("TlsVerifyHostname")]
        [Validation(Required=false)]
        public SinkHttpsParametersTlsVerifyHostname TlsVerifyHostname { get; set; }
        public class SinkHttpsParametersTlsVerifyHostname : TeaModel {
            /// <summary>
            /// <para>The method used to generate the parameter value. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CONSTANT: Constant.</description></item>
            /// <item><description>JSONPATH: Extracted from the event content.</description></item>
            /// <item><description>TEMPLATE: Template.
            /// Default value: CONSTANT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>The template content. This parameter is required when Form is set to TEMPLATE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>${tlsVerifyHostname}</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>The parameter value. Specify whether to verify the hostname in the server certificate. Valid values: true and false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>HTTP Token</para>
        /// 
        /// <b>Example:</b>
        /// <para>token-****</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The HTTP/HTTPS URL.</para>
        /// </summary>
        [NameInMap("URL")]
        [Validation(Required=false)]
        public SinkHttpsParametersURL URL { get; set; }
        public class SinkHttpsParametersURL : TeaModel {
            /// <summary>
            /// <para>Form</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONSTANT</para>
            /// </summary>
            [NameInMap("Form")]
            [Validation(Required=false)]
            public string Form { get; set; }

            /// <summary>
            /// <para>Template</para>
            /// 
            /// <b>Example:</b>
            /// <para>https://${host}/events</para>
            /// </summary>
            [NameInMap("Template")]
            [Validation(Required=false)]
            public string Template { get; set; }

            /// <summary>
            /// <para>Value</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/events">https://example.com/events</a></para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The vSwitch IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-a1b2c3d4e5f6g7h8i9j0k</para>
        /// </summary>
        [NameInMap("VSwitchIds")]
        [Validation(Required=false)]
        public string VSwitchIds { get; set; }

        /// <summary>
        /// <para>vpc ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-a1b2c3d4e5f6g7h8i9j0k</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
