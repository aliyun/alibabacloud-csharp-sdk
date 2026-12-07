// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListBindAccountLessLoginUserResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code that indicates the business processing result. You can use this code along with the error message for troubleshooting when a call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of users with password-free logon.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListBindAccountLessLoginUserResponseBodyData> Data { get; set; }
        public class ListBindAccountLessLoginUserResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of terminals with password-free logon.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("BindCount")]
            [Validation(Required=false)]
            public int? BindCount { get; set; }

            /// <summary>
            /// <para>The list of terminals restricted for logon.</para>
            /// </summary>
            [NameInMap("Clients")]
            [Validation(Required=false)]
            public List<ListBindAccountLessLoginUserResponseBodyDataClients> Clients { get; set; }
            public class ListBindAccountLessLoginUserResponseBodyDataClients : TeaModel {
                /// <summary>
                /// <para>The terminal type. Valid values: 1: Zero client. 2: Soft client.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ClientType")]
                [Validation(Required=false)]
                public int? ClientType { get; set; }

                /// <summary>
                /// <para>The serial number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ODN49YQCPQYC****</para>
                /// </summary>
                [NameInMap("SerialNumber")]
                [Validation(Required=false)]
                public string SerialNumber { get; set; }

                /// <summary>
                /// <para>uuid</para>
                /// 
                /// <b>Example:</b>
                /// <para>04873D3898B51A7DF2455C1E1DC9****</para>
                /// </summary>
                [NameInMap("Uuid")]
                [Validation(Required=false)]
                public string Uuid { get; set; }

            }

            /// <summary>
            /// <para>The convenience account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-001</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

            /// <summary>
            /// <para>Indicates whether the terminal is bound for password-free logon.</para>
            /// </summary>
            [NameInMap("IsBindDevice")]
            [Validation(Required=false)]
            public bool? IsBindDevice { get; set; }

            /// <summary>
            /// <para>The user type. Valid values: SIMPLE, AD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SIMPLE</para>
            /// </summary>
            [NameInMap("UserType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>parameter error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. Valid values: true: Successful. false: Failed.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
