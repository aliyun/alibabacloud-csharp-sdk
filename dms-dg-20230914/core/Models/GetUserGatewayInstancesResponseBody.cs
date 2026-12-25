// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class GetUserGatewayInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public GetUserGatewayInstancesResponseBodyAccessDeniedDetail AccessDeniedDetail { get; set; }
        public class GetUserGatewayInstancesResponseBodyAccessDeniedDetail : TeaModel {
            /// <summary>
            /// <para>The API operation name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dms-dg:GetUserGatewayInstances</para>
            /// </summary>
            [NameInMap("AuthAction")]
            [Validation(Required=false)]
            public string AuthAction { get; set; }

            /// <summary>
            /// <para>The identity identifier used for authentication in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23894333884425****</para>
            /// </summary>
            [NameInMap("AuthPrincipalDisplayName")]
            [Validation(Required=false)]
            public string AuthPrincipalDisplayName { get; set; }

            /// <summary>
            /// <para>The ID of the principal owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1218522260143***</para>
            /// </summary>
            [NameInMap("AuthPrincipalOwnerId")]
            [Validation(Required=false)]
            public string AuthPrincipalOwnerId { get; set; }

            /// <summary>
            /// <para>The type of the principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SubUser</para>
            /// </summary>
            [NameInMap("AuthPrincipalType")]
            [Validation(Required=false)]
            public string AuthPrincipalType { get; set; }

            /// <summary>
            /// <para>The encoded complete diagnostic message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AQEAAAAAaKvGBjQwQzQ3OUI0LUVDNjQtNTIwQi1CRENDLTY5MDVDQ0Y3N0MxRA==</para>
            /// </summary>
            [NameInMap("EncodedDiagnosticMessage")]
            [Validation(Required=false)]
            public string EncodedDiagnosticMessage { get; set; }

            /// <summary>
            /// <para>The cause of the authentication failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ExplicitDeny</para>
            /// </summary>
            [NameInMap("NoPermissionType")]
            [Validation(Required=false)]
            public string NoPermissionType { get; set; }

            /// <summary>
            /// <para>The type of the policy that caused the authentication failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COST_OPTIMIZED</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

        }

        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Gateway exception, please launch local dg first</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The list of gateway node instances.</para>
        /// </summary>
        [NameInMap("GatewayInstanceList")]
        [Validation(Required=false)]
        public List<GetUserGatewayInstancesResponseBodyGatewayInstanceList> GatewayInstanceList { get; set; }
        public class GetUserGatewayInstancesResponseBodyGatewayInstanceList : TeaModel {
            /// <summary>
            /// <para>The connection type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>internet</para>
            /// </summary>
            [NameInMap("ConnectEndpointType")]
            [Validation(Required=false)]
            public string ConnectEndpointType { get; set; }

            /// <summary>
            /// <para>The version of the daemon process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.0</para>
            /// </summary>
            [NameInMap("CurrentDaemonVersion")]
            [Validation(Required=false)]
            public string CurrentDaemonVersion { get; set; }

            /// <summary>
            /// <para>The version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.0</para>
            /// </summary>
            [NameInMap("CurrentVersion")]
            [Validation(Required=false)]
            public string CurrentVersion { get; set; }

            /// <summary>
            /// <para>The endpoint address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.XX.XX</para>
            /// </summary>
            [NameInMap("EndPoint")]
            [Validation(Required=false)]
            public string EndPoint { get; set; }

            /// <summary>
            /// <para>The gateway ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dg-159t17m19ps0****</para>
            /// </summary>
            [NameInMap("GatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>The gateway node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dg-node-wJOb0tO-gaaWFCug****</para>
            /// </summary>
            [NameInMap("GatewayInstanceId")]
            [Validation(Required=false)]
            public string GatewayInstanceId { get; set; }

            /// <summary>
            /// <para>The status of the gateway node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>STOPPED</para>
            /// </summary>
            [NameInMap("GatewayInstanceStatus")]
            [Validation(Required=false)]
            public string GatewayInstanceStatus { get; set; }

            /// <summary>
            /// <para>The timestamp when the gateway node was last updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1699330233000</para>
            /// </summary>
            [NameInMap("LastUpdateTime")]
            [Validation(Required=false)]
            public long? LastUpdateTime { get; set; }

            /// <summary>
            /// <para>The local IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.XX.XX</para>
            /// </summary>
            [NameInMap("LocalIP")]
            [Validation(Required=false)]
            public string LocalIP { get; set; }

            /// <summary>
            /// <para>The message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The host.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("OutputIP")]
            [Validation(Required=false)]
            public string OutputIP { get; set; }

            /// <summary>
            /// <para>The region where the gateway node is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which is used to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>514F794F-7E30-5DAA-97C0-0B0D75DA0259</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.                                 </description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
