// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class GetUserGatewaysResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denial details.</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public GetUserGatewaysResponseBodyAccessDeniedDetail AccessDeniedDetail { get; set; }
        public class GetUserGatewaysResponseBodyAccessDeniedDetail : TeaModel {
            /// <summary>
            /// <para>The API operation name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dms-dg:GetUserGateways</para>
            /// </summary>
            [NameInMap("AuthAction")]
            [Validation(Required=false)]
            public string AuthAction { get; set; }

            /// <summary>
            /// <para>The identity used for authentication in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23894333884425****</para>
            /// </summary>
            [NameInMap("AuthPrincipalDisplayName")]
            [Validation(Required=false)]
            public string AuthPrincipalDisplayName { get; set; }

            /// <summary>
            /// <para>The owner ID of the authenticated principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1218522260143***</para>
            /// </summary>
            [NameInMap("AuthPrincipalOwnerId")]
            [Validation(Required=false)]
            public string AuthPrincipalOwnerId { get; set; }

            /// <summary>
            /// <para>The type of the authenticated principal.</para>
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
            /// <para>AQFprivgaa4r4EEyRDc1QjgxLUY2QkMtNTZDNS1BMkFELTQ5NEUzNURBMjQwNQ==</para>
            /// </summary>
            [NameInMap("EncodedDiagnosticMessage")]
            [Validation(Required=false)]
            public string EncodedDiagnosticMessage { get; set; }

            /// <summary>
            /// <para>The reason for the authentication failure.</para>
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
        /// <para>The number of gateways created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Gateway exception, please launch local dg first</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        [NameInMap("GatewayList")]
        [Validation(Required=false)]
        public GetUserGatewaysResponseBodyGatewayList GatewayList { get; set; }
        public class GetUserGatewaysResponseBodyGatewayList : TeaModel {
            [NameInMap("Gateway")]
            [Validation(Required=false)]
            public List<GetUserGatewaysResponseBodyGatewayListGateway> Gateway { get; set; }
            public class GetUserGatewaysResponseBodyGatewayListGateway : TeaModel {
                /// <summary>
                /// <para>创建用户id</para>
                /// </summary>
                [NameInMap("CreatorId")]
                [Validation(Required=false)]
                public string CreatorId { get; set; }

                /// <summary>
                /// <para>网关版本</para>
                /// </summary>
                [NameInMap("DgVersion")]
                [Validation(Required=false)]
                public string DgVersion { get; set; }

                /// <summary>
                /// <para>网关异常信息</para>
                /// </summary>
                [NameInMap("ExceptionMsg")]
                [Validation(Required=false)]
                public string ExceptionMsg { get; set; }

                /// <summary>
                /// <para>网关的描述</para>
                /// </summary>
                [NameInMap("GatewayDesc")]
                [Validation(Required=false)]
                public string GatewayDesc { get; set; }

                /// <summary>
                /// <para>网关的编号</para>
                /// </summary>
                [NameInMap("GatewayId")]
                [Validation(Required=false)]
                public string GatewayId { get; set; }

                /// <summary>
                /// <para>网关的名称</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("GatewayName")]
                [Validation(Required=false)]
                public string GatewayName { get; set; }

                /// <summary>
                /// <para>异常实例数量</para>
                /// </summary>
                [NameInMap("NumOfExceptionInstance")]
                [Validation(Required=false)]
                public int? NumOfExceptionInstance { get; set; }

                /// <summary>
                /// <para>运行中实例数量</para>
                /// </summary>
                [NameInMap("NumOfRunningInstance")]
                [Validation(Required=false)]
                public int? NumOfRunningInstance { get; set; }

                /// <summary>
                /// <para>地域的编号</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>网关的状态</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>用户的编号</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID, which is used to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>41FC4DFE-EA8A-5A56-A16C-F607C3409C79</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the request is successful. Valid values:</para>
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
