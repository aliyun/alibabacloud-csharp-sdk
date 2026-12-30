// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class UpdateEgressProxyGatewayAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The listeners to add.</para>
        /// <para>Listeners in the same gateway instance cannot use the same port.</para>
        /// </summary>
        [NameInMap("AddListenerProperties")]
        [Validation(Required=false)]
        public List<UpdateEgressProxyGatewayAttributeRequestAddListenerProperties> AddListenerProperties { get; set; }
        public class UpdateEgressProxyGatewayAttributeRequestAddListenerProperties : TeaModel {
            /// <summary>
            /// <para>The listener port number.</para>
            /// <para>Valid values: <b>1</b> to <b>65535</b>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The protocol type of the listener. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>HTTP</b>: HTTP.</para>
            /// </description></item>
            /// <item><description><para><b>HTTPS</b>: HTTPS.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value, but you must ensure that it is unique among different requests. The client token can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>Note If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request is unique.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The ID of the default egress IP pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eppool-gw80d96a96ca0b00****</para>
        /// </summary>
        [NameInMap("DefaultEgressProxyIpPoolId")]
        [Validation(Required=false)]
        public string DefaultEgressProxyIpPoolId { get; set; }

        /// <summary>
        /// <para>The description of the egress proxy gateway instance.</para>
        /// <para>The description must be 2 to 256 characters in length and can contain Chinese characters, letters, digits, commas (,), periods (.), semicolons (;), forward slashes (/), at signs (@), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: performs a dry run without updating the gateway information. The system checks whether required parameters are specified, the request format is valid, and service limits are met. If the request fails the dry run, an error message is returned. If the request passes the dry run, the DryRunOperation error code is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): performs a dry run and sends the actual request. If the request passes the dry run, an HTTP 2xx status code is returned and the operation is performed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the egress proxy gateway instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epg-gw80bb6a94f835db****</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayId")]
        [Validation(Required=false)]
        public string EgressProxyGatewayId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy gateway instance.</para>
        /// <para>The name must be 2 to 128 characters in length. It must start with a letter or a Chinese character and can contain Chinese characters, letters, digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("EgressProxyGatewayName")]
        [Validation(Required=false)]
        public string EgressProxyGatewayName { get; set; }

        /// <summary>
        /// <para>The listeners to remove.</para>
        /// </summary>
        [NameInMap("RemoveListenerProperties")]
        [Validation(Required=false)]
        public List<UpdateEgressProxyGatewayAttributeRequestRemoveListenerProperties> RemoveListenerProperties { get; set; }
        public class UpdateEgressProxyGatewayAttributeRequestRemoveListenerProperties : TeaModel {
            /// <summary>
            /// <para>The listener port number.</para>
            /// <para>Valid values: <b>1</b> to <b>65535</b>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8080</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The protocol type of the listener. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>HTTP</b>: HTTP.</para>
            /// </description></item>
            /// <item><description><para><b>HTTPS</b>: HTTPS.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTPS</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

        }

        /// <summary>
        /// <para>The TLS interception configuration of the egress proxy gateway instance.</para>
        /// </summary>
        [NameInMap("TlsInterceptProperties")]
        [Validation(Required=false)]
        public UpdateEgressProxyGatewayAttributeRequestTlsInterceptProperties TlsInterceptProperties { get; set; }
        public class UpdateEgressProxyGatewayAttributeRequestTlsInterceptProperties : TeaModel {
            /// <summary>
            /// <para>The ID of the private CA certificate.</para>
            /// <list type="bullet">
            /// <item><description>This parameter is required when <b>TlsInterceptMode</b> is set to <b>enable</b>.</description></item>
            /// <item><description>Do not specify this parameter when <b>TlsInterceptMode</b> is set to <b>disable</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1f01a6f9-a0e7-64e5-9d3c-29c056****</para>
            /// </summary>
            [NameInMap("PrivateCaCertificateId")]
            [Validation(Required=false)]
            public string PrivateCaCertificateId { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable TLS interception. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>enable</b>: enables TLS interception.</para>
            /// </description></item>
            /// <item><description><para><b>disable</b>: disables TLS interception.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>enable</para>
            /// </summary>
            [NameInMap("TlsInterceptMode")]
            [Validation(Required=false)]
            public string TlsInterceptMode { get; set; }

        }

    }

}
